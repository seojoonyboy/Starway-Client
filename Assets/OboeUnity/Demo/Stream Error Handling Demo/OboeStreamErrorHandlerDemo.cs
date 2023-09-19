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

public class RestartErrorHandler : AudioStreamErrorCallback
{
    public OboeStreamErrorHandlerDemo Instance;
    public RestartErrorHandler(OboeStreamErrorHandlerDemo Instance)
    {
        this.Instance = Instance;
    }
    public override bool OnError(AudioStream audioStream, Result result)
    {
        Debug.LogError($"Oboe Error: {result}");

        // If disconnected, re-connect to system default device. (Bluetooth connect/disconnect, 3.5mm connect/disconnect)
        if (result == Result.ErrorDisconnected)
        { 
            audioStream.Dispose();
            Instance.Restart();
            return true;
        }
        return false;
    }
}
  
//Testing class
public class OboeStreamErrorHandlerDemo : MonoBehaviour
{
    public AudioClip PlayingClip;

    public AudioStream audioStream;

    public Mixer mixer;
    public LoopAudioClipPlayer loopPlayer;

    public void Start()
    {
        //You must call this method at beginning
        OboeManager.Initialize();

        //Loop player's state is saved between restarts.
        loopPlayer = new LoopAudioClipPlayer(PlayingClip);

        //Only oboe stream should be restarted.
        Restart();
    }

    public void Restart()
    {
        mixer = new Mixer(); 
        mixer.processors.Add(loopPlayer);
        using (AudioStreamBuilder audioStreamBuilder = new AudioStreamBuilder
        {
            Format = AudioFormat.Float,
            ChannelCount = 2,
            SampleRate = 48000,
            DataCallback = mixer,
            ErrorCallback = new RestartErrorHandler(this),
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

        audioStream.Start();
    }

    private void OnDisable()
    {
        //Don't forget to dispose audio stream! (Will try Dispose callback)
        audioStream?.Dispose();
    } 

    public void SwitchScene(string str)
    {
        SceneManager.LoadScene(str);
    } 
}
