/*******************************************
A Test Script for OboeUnity
Start from 'Start()'
Any questions email to cnschwarzer@qq.com
*******************************************/
using System;
using System.IO;
using System.Linq;
using Oboe.Clip;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class OboeUnityTester : MonoBehaviour
{
    //Misc, don't care these
    public Text Description;
    public VideoPlayer VPlayer;
    public Color EnableColor;
    public Text Latency;

    //Original Unity AudioClip
    public AudioClip testClip1, testClip2;

    //OboeAudioSource is for mixing and playing multiple OboeAudioClipPlayer(s).
    public OboeAudioSource source; 

    //OboeAudioClipPlayer is for play a single OboeAudioClip.
    public OboeAudioClipPlayer player;

    //OboeAudioClip is for containing audio data
    public OboeAudioClip clip1, clip2;

    //OboeAudioRecorder is for simple read samples from oboe
    public OboeAudioRecorder recorder; 
    public FileStream fs = null;

    void Start()
    {
        //Playing

        //1.If the source's sample rate is 48000, it means this source can only play 48000 audioclips.
        //Which means, the source with properties (48000Hz) can only play audioclips with same properties (48000Hz)
        //If you use (48000Hz) to play a (44100Hz), the pitch will be abnormal. 

        //2.To play clips which has different properties, create multiple OboeAudioSource.

        //3.However, i recommend you visit the clip's import settings at Inspector, and set 'Sample Rate Setting' to 'Override Sample Rate'
        //and specify the rate below to convert a (44100, etc..) to 48000.

        //4.For mono clips, it will automatically copy to two channels.

        //5.(< Android 9)I recommend use LowLatency, Shared, OpenSLES because it aims for general Android devices, and AAudio sometimes
        //have buffer underrun.
        source = new OboeAudioSource(48000, PerformanceMode.LowLatency, SharingMode.Shared, AudioApi.AAudio, 384, 128);

        //Use source.Functional to check whether it is functional.
        if (source.Functional) Description.text += "Successfully created.\n";
        else Description.text += "Failed to create.\n";

        //Use source.Message to obtain any string messages.
        //Currently, following calls may contains string message:
        //The constructor
        Description.text += source.Message;

        //Directly Convert AudioClip to OboeAudioClip
        clip1 = new OboeAudioClip(testClip1);
        clip2 = new OboeAudioClip(testClip2); 
    }

    public void ToggleMuteVideo(Button caller)
    {
        bool current = !VPlayer.GetDirectAudioMute(0);
        VPlayer.SetDirectAudioMute(0, current);
        caller.image.color = current ? EnableColor : Color.white;
    }

    private bool isTouchPlay = false;
    public void ToggleTouchPlay(Button caller)
    {
        isTouchPlay = !isTouchPlay;
        caller.image.color = isTouchPlay ? EnableColor : Color.white;
    }

    private bool isRecording = false;
    public void ToggleRecording(Button caller)
    {
        if (!isRecording)
        {
            //Recoding 
            //Request Audio Recording Permission
            Permission.RequestUserPermission(Permission.Microphone);
            Permission.RequestUserPermission(Permission.ExternalStorageRead);
            Permission.RequestUserPermission(Permission.ExternalStorageWrite);

            //Record at 48000 sample rate
            recorder = new OboeAudioRecorder(48000); 

            if (!recorder.Functional)
            {
                Description.text = recorder.Message;
                return;
            }

            //Write to a temp file.

            //Since recently, we cannot visit everywhere on sdcard if we targeting 28+.
            var Activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity"); 
            string externalFileDir = Activity.Call<AndroidJavaObject>("getExternalFilesDir", "").Call<string>("getAbsolutePath");
            string filePath = externalFileDir + "/tmp.pcm";
            if (Application.platform == RuntimePlatform.Android)
            {
                try
                {
                    fs = new FileStream(filePath, FileMode.Create);
                }
                catch(Exception)
                {
                    Description.text = "Open file failed\n"+filePath;
                    return;
                }
            }

            Description.text = $"Recording Audio @{recorder.Frequency}Hz, {recorder.ChannelCount} channels, IEEE 32-Bit Float Format\nWrite to {filePath}";
        }
        else
        {
            recorder.Dispose();
            fs.Close();
            fs = null;
        }

        isRecording = !isRecording;
        caller.image.color = isRecording ? EnableColor : Color.white;
    }

    private void Update()
    {
        if (isTouchPlay)
        {
            //When touch screen
            if (Input.touches.Where((t) => t.phase == UnityEngine.TouchPhase.Began).Count() != 0)
            {
                //Play a audioclip as oneshot, just like AudioSource.PlayClipAtPoint
                source.PlayOneShot(clip1);

                //It is possible to lower the latency more if you use NativeTouch in Asset Store.
                //Update: NativeTouch is now deprecated, use 2019.3's new InputSystem instead.
            }
        }

        if (isRecording)
        {
            //The sample is in 32-bit float format, we attempt to get 1024 samples (1024 * 1 channel / 512 * 2 channels)
            float[] buffer = new float[1024];
            //We need to do a conversion.
            byte[] b = new byte[4096];
            //Drain the input buffer.
            while (true)
            {
                int ret = recorder.Read(buffer);
                //Drained.
                if (ret == 0) break;
                //Convert
                Buffer.BlockCopy(buffer, 0, b, 0, 4096);
                fs?.Write(b, 0, ret * 4);
            }
        }

        Latency.text = $"Latency (AAudio Only): {source.CalculateLatencyMillis().ToString("f2")} ms";
    }

    private void OnDestroy()
    {
        fs?.Close(); 
        player.Dispose();
        source.Dispose();
        clip1.Dispose();
        clip2.Dispose();
    }

    private bool isMainPlaying = false;
    public void ToggleMainPlay(Button caller)
    {
        if (!isMainPlaying)
        {
            //Constantly play clip2 now.
            player = new OboeAudioClipPlayer(clip2, true, true, false);
            //You can use one clip on two players to save some memory
            OboeAudioClipPlayer player2 = new OboeAudioClipPlayer(clip2, false, false, false);

            //The play will not take place until you assign it to a source.
            //Please note: One source can add up to 128 players. (Contains one-shot plays)
            //Update: the 128 limit can be changed when creating OboeAudioSource
            source.AddAudioPlayer(player); 
        }
        else
        {
            //Stop playing
            player.Stop();

            //Or remove to stop playing
            source.RemoveAudioPlayer(player);

            //Release resources
            player.Dispose();
        }

        isMainPlaying = !isMainPlaying;
        caller.image.color = isMainPlaying ? EnableColor : Color.white;
    }

    public void AdjustVolume(Slider caller)
    {
        if (isMainPlaying)
        {
            player.Volume = caller.value;
        }
    }
    public void SwitchScene(string str)
    {
        SceneManager.LoadScene(str);
    }
}
