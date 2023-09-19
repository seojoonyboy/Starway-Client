using Oboe.Stream;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.SceneManagement;

//Fill buffer with AudioClip samples
public class LoopAudioClipPlayer : IMixerProcessor
{
    public bool Pause { get; set; }
    private int ptr;
    private float[] audioData;
    public LoopAudioClipPlayer(AudioClip clip)
    {
        audioData = new float[clip.samples * clip.channels];
        clip.GetData(audioData, 0);
    }

    public unsafe void OnAudioData(AudioStream audioStream, void* dataArray, int numFrames)
    {
        float* data = (float*)dataArray;

        if (Pause)
            return;

        for (int i = 0; i < numFrames; ++i)
        {
            data[i * 2] += audioData[ptr++];
            data[i * 2 + 1] += audioData[ptr++];
            if (ptr >= audioData.Length)
                ptr = 0;
        }
    }
}

//Strero Lowpass Filter (Sample Rate 48000Hz, Passband 5kHz, Stopband 8kHz, 100 order)
public class LowPassFilter : IMixerProcessor
{
    private static double[] lpf5kHz = new double[101] { -8.9185e-06, -1.0668e-05, -4.4436e-07, 2.4748e-05, 4.8119e-05, 3.8983e-05, -2.1376e-05, -0.00010828, -0.00014939, -7.0185e-05, 0.00012907, 0.0003278, 0.00033582, 4.0764e-05, -0.00044358, -0.00077169, -0.00057612, 0.0002072, 0.0011488, 0.001501, 0.00072717, -0.00094955, -0.0024543, -0.0024705, -0.00046929, 0.0025798, 0.0045254, 0.0034371, -0.00074042, -0.0055758, -0.0073902, -0.003865, 0.003714, 0.01048, 0.010864, 0.0028046, -0.0096884, -0.018036, -0.01453, 0.0014697, 0.021093, 0.03004, 0.017806, -0.013341, -0.045957, -0.05465, -0.020083, 0.057962, 0.15667, 0.23894, 0.2709, 0.23894, 0.15667, 0.057962, -0.020083, -0.05465, -0.045957, -0.013341, 0.017806, 0.03004, 0.021093, 0.0014697, -0.01453, -0.018036, -0.0096884, 0.0028046, 0.010864, 0.01048, 0.003714, -0.003865, -0.0073902, -0.0055758, -0.00074042, 0.0034371, 0.0045254, 0.0025798, -0.00046929, -0.0024705, -0.0024543, -0.00094955, 0.00072717, 0.001501, 0.0011488, 0.0002072, -0.00057612, -0.00077169, -0.00044358, 4.0764e-05, 0.00033582, 0.0003278, 0.00012907, -7.0185e-05, -0.00014939, -0.00010828, -2.1376e-05, 3.8983e-05, 4.8119e-05, 2.4748e-05, -4.4436e-07, -1.0668e-05, -8.9185e-06 };

    public bool Enable { get; set; } = true;

    private readonly FIR l = new FIR(lpf5kHz);
    private readonly FIR r = new FIR(lpf5kHz);

    public unsafe void OnAudioData(AudioStream audioStream, void* dataArray, int numFrames)
    {
        float* data = (float*)dataArray;
        if (Enable)
        {
            for (int i = 0; i < numFrames; ++i)
            {
                data[2 * i] = (float)l.Next(data[2 * i]);
                data[2 * i + 1] = (float)r.Next(data[2 * i + 1]);
            }
        }
    }
}

//Recording
public class Recording : AudioStreamDataCallback
{
    public bool Pause { get; set; }
    private BinaryWriter bw;
    public Recording(TcpClient tcp)
    {
        bw = new BinaryWriter(tcp.GetStream());
    }

    public override unsafe DataCallbackResult OnAudioData(AudioStream audioStream, void* dataArray, int numFrames)
    {
        float* data = (float*)dataArray;

        if (Pause)
            return DataCallbackResult.Continue;

        for (int i = 0; i < numFrames; ++i)
        {
            bw.Write(data[i * 2]);
            bw.Write(data[i * 2 + 1]);
        }

        bw.BaseStream.Flush();

        return DataCallbackResult.Continue;
    }
}

public class RecordingPlayback : IMixerProcessor
{
    private BinaryReader br;
    private TcpClient tcp;

    public RecordingPlayback(TcpClient tcp)
    {
        br = new BinaryReader(tcp.GetStream());
        this.tcp = tcp;
    }

    public unsafe void OnAudioData(AudioStream audioStream, void* dataArray, int numFrames)
    {
        float* data = (float*)dataArray;

        for (int i = 0; i < numFrames; ++i)
        {
            if (tcp.Available > 8)
            {
                for (int c = 0; c < 2; ++c)
                {
                    data[i * 2 + c] += br.ReadSingle();
                }
            }
        }
    }
}

//Testing class
public class OboeStreamTester : MonoBehaviour
{
    public AudioClip PlayingClip;

    private AudioStream audioStream;

    private Mixer mixer;
    private LoopAudioClipPlayer loopPlayer;
    private LowPassFilter lpf;

    private AudioStream recordStream;
    private Recording recording;

    public void Start()
    {
        //Request Audio Recording Permission
        Permission.RequestUserPermission(Permission.Microphone);
        Permission.RequestUserPermission(Permission.ExternalStorageRead);
        Permission.RequestUserPermission(Permission.ExternalStorageWrite);

        //You must call this method at beginning
        OboeManager.Initialize();

        //Use builder to build an audio stream
        //For a simple application, we only need to create one Oboe audio stream, and mux several
        //audio clips in the callback function.
        //This is just like unity's AudioSource and AudioClip structure, the difference is that
        //you can consider Oboe's audio callback handler as an AudioSource implementation that can
        //play multiple audio clips (by muxing clips together).
        mixer = new Mixer();
        using (AudioStreamBuilder audioStreamBuilder = new AudioStreamBuilder
        {
            Format = AudioFormat.Float,
            ChannelCount = 2,
            SampleRate = 48000,
            DataCallback = mixer,
            ErrorCallback = new DefaultErrorHandler(),
            AudioApi = AudioApi.Unspecified,
            PerformanceMode = PerformanceMode.LowLatency,
            SharingMode = SharingMode.Exclusive,
            BufferCapacityInFrames = 384,
            IsFormatConversionAllowed = true,
            Direction = Direction.Output
        })
        {
            Result result = audioStreamBuilder.OpenStream(out audioStream);
            Debug.Assert(result == Result.OK);
        }

        loopPlayer = new LoopAudioClipPlayer(PlayingClip);
        lpf = new LowPassFilter();

        mixer.processors.Add(loopPlayer);
        mixer.processors.Add(lpf);

        //If you don't use using statement, don't forget to call Dispose()!
        //audioStreamBuilder.Dispose();

        //Construct an recording stream.
        //The following code is only for demo, you can implement your own thread communication program.  
        TcpListener tcpListener = new TcpListener(new IPEndPoint(IPAddress.Loopback, 54433));
        tcpListener.Start();
        TcpClient tcpClient = new TcpClient();
        var connectTask = tcpClient.ConnectAsync(IPAddress.Loopback, 54433);
        TcpClient tcpServer = tcpListener.AcceptTcpClient();
        bool connected = connectTask.Wait(1000);

        if (!connected)
            Debug.LogError("Thread TCP connect failed.");

        recording = new Recording(tcpServer);
        RecordingPlayback recordingPlayback = new RecordingPlayback(tcpClient);

        using (AudioStreamBuilder audioStreamBuilder = new AudioStreamBuilder
        {
            Format = AudioFormat.Float,
            ChannelCount = 2,
            SampleRate = 48000,
            DataCallback = recording,
            ErrorCallback = new DefaultErrorHandler(),
            AudioApi = AudioApi.Unspecified,
            PerformanceMode = PerformanceMode.LowLatency,
            SharingMode = SharingMode.Exclusive,
            BufferCapacityInFrames = 384,
            IsFormatConversionAllowed = true,
            Direction = Direction.Input
        })
        {
            // If crashed here, check APP recording permission!
            Result result = audioStreamBuilder.OpenStream(out recordStream);
            if (result == Result.ErrorInternal)
            { 
                Debug.LogError("Check if APP's recording permission is permitted.");
            }
            Debug.Assert(result == Result.OK);
        }

        mixer.processors.Add(recordingPlayback);

        //Start these streams at last to prevent modify mixer.clipPlayers which will cause collection modify exception.
        audioStream.Start();
        recordStream.Start();

        lpf.Enable = false;
        recording.Pause = true;
    }

    private void OnDisable()
    {
        //Don't forget to dispose audio stream! (Will try Dispose callback)
        audioStream?.Dispose();
        recordStream?.Dispose();
    }

    public void OnTogglePlay()
    {
        loopPlayer.Pause = !loopPlayer.Pause;
    }

    public void OnToggleLPF()
    {
        lpf.Enable = !lpf.Enable;
    }

    public void OnToggleRecording()
    {
        recording.Pause = !recording.Pause;
    }

    public void SwitchScene(string str)
    {
        SceneManager.LoadScene(str);
    }
}
