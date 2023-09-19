# Oboe for Unity

> Thank you for buying this wrapper plugin! If you have any question, please contact cnschwarzer@qq.com

Oboe, is an high performance audio library developed by Google. This plugin is then developed to integrate high performance audio system to Unity.

There're two design in this plugin, `Clip` mode and `Stream` mode. 

The `Clip` mode is likely Unity's original `AudioSource + AudioClip` arch, but not very same. If you only want to play clips and don't need to do any DSP, you can use this simple design. 

The `Stream` mode is just an `oboe` raw API wrapper, which means you can use `oboe` just like it's original API arch. **Except, additional works have been made to eliminate IL2CPP's native to managed callback performance impact.**

After you import, you'll see this directory:

![image-20200830135157066](Readme.assets/image-20200830135157066.png)

`/Demo` folder contains two folders that shows the basic usage of this plugin's two workflow modes: **Clip-based** and **Stream-based**.  

`/Plugins` folder contains Android `.aar` plugin file.

`/Scripts` folder contains C# codes which interacts with native side. The source code is not compiled into `.dll` as it is easy to decompile and is for your convenience hacking.

> Please check Demos' comments to understand more!

## Update Notes

### v1.6.1

- Delete pieces of testing code.
- [Important] It is recommended to pause the oboe players (both modes) in `MonoBehaviour.OnApplicationPause`, The plugin cannot capture the pausing behaviour without a receiver thus the sound keeps playing even the process goes background.

### v1.6

- **[API Change]** Due to `oboe`'s API breaking changes in v1.5 [Link](https://github.com/google/oboe/releases/tag/1.5.0), there're few API changes in `Oboe Unity` too. In a word, `AudioStreamCallback` is separated to `AudioStreamDataCallback` and `AudioStreamErrorCallback`.

- There's a problem that when the audio playback device is unplugged or disconnected, the device will be unavailable and cause an error callback, informing the user to restart the Oboe instance.

  **Fix:**

  - In Clip workflow mode, I decide to add an automatically reopen logic.
- In Stream workflow mode, I decide to do nothing, and the reopen logic needs your own implementation, as Stream mode is designed to be an API exposer.

###  v1.4

- **[API Change]** `namespace Oboe` moved to `namespace Oboe.Clip`.

- New feature: Streaming Workflow `namespace Oboe.Stream`
  - Raw oboe programming workflow in C#
  - Write/Read audio samples in a fast callback
  - Works on both Mono/IL2CPP

## Clip Mode

> Please check folder `Demo/Clip Workflow Demo` to learn how to use Oboe for Unity Clip-based workflow.

This mode's code is in `Oboe.Clip`. This mode was designed in early versions, so some API may not be very friendly. In this mode, default error handling has been implemented to handle device unplug or disconnect events.

Simple steps to use this mode:

1. Instantiate an `OboeAudioSource`

   ```csharp
   source = new OboeAudioSource(48000, PerformanceMode.LowLatency, SharingMode.Shared, AudioApi.AAudio, 384, 128);
   ```

   > Parameter's meaning can be checked by reading API's comment

2. Convert regular `AudioClip` to `OboeAudioClip`

   This step copies audio data to native side, and it can be shared between `OboeAudioClipPlayer`s , so that you can assign it to multiple `OboeAudioClipPlayer` without need of multiple copies of audio data.

   ```csharp
   clip1 = new OboeAudioClip(testClip1);
   clip2 = new OboeAudioClip(testClip2);
   ```

3. Create an `OboeAudioClipPlayer` to play `OboeAudioClip`s

   ```csharp
   player = new OboeAudioClipPlayer(clip2, true, true, false);
   ```

4. Assign it to `OboeAudioSource`

   ```csharp
   source.AddAudioPlayer(player);
   ```

5. Then you can control the playback.

    ```csharp
    player.Play();
    player.Stop();
    player.Pause();
    ```

6. Don't forget to **Dispose** to free native resources.

As you can see, the function is limited as the native oboe doesn't provide much features. So if you want to use pitch or filter function, you should use the Stream-based workflow.

### Recording
Recording is also supported in Clip-based Workflow. You need to use `OboeAudioRecorder` to read out samples.

```csharp
//Request Audio Recording Permission
Permission.RequestUserPermission(Permission.Microphone);
Permission.RequestUserPermission(Permission.ExternalStorageRead);
Permission.RequestUserPermission(Permission.ExternalStorageWrite);

recorder = new OboeAudioRecorder(48000); 

if (!recorder.Functional)
{
    Description.text = recorder.Message;
    return;
}

var Activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity"); 
string externalFileDir = Activity.Call<AndroidJavaObject>("getExternalFilesDir", "").Call<string>("getAbsolutePath");
string filePath = externalFileDir + "/tmp.pcm";  
fs = new FileStream(filePath, FileMode.Create); 
```

After requesting permissions, we use this recorder to record at 48000Hz sample rate. Then, you may need to read in a separate thread to prevent sample lost.

```csharp
//The sample is in 32-bit float format, we attempt to get 1024 samples (1024 * 1 channel / 512 * 2 channels)
float[] buffer = new float[1024];
//We need to do a conversion.
byte[] b = new byte[4096];
while(true)
{
	int ret = recorder.Read(buffer);
    //Drained.
    if (ret == 0) continue;
    //Convert
    Buffer.BlockCopy(buffer, 0, b, 0, 4096);
    //Write to filestream
    fs?.Write(b, 0, ret * 4);  
}
```

## Stream Mode

> Please check folder `Demo/Stream Workflow Demo` to learn how to use Oboe raw API.

1. Initialize Oboe environment.

   > In IL2CPP to ensure performance, we need to do some workarounds.

   ```csharp
   //You must call this method at beginning
   OboeManager.Initialize();
   ```

2. Implement your own callback handler.

   You need to extend `AudioStreamDataCallback` to implement your own callback handler. You need to fill audio data in this handler. 

   **It is strongly recommended** to implement an `Mixer` (There's an reference design in Demo). The reason is that we may have multiple clips to play, and it is not recommended to open one oboe stream per playback, so we need to mix them in advance, and then pass it to one oboe stream.

   The `Mixer` just add all playbacks and fill the native buffer. All playbacks is an instance of `IMixerProcessor`, which also defined below.

   ```csharp
   public class Mixer : AudioStreamDataCallback
   {
       public List<IMixerProcessor> processors = new List<IMixerProcessor>();
   
       public unsafe override DataCallbackResult OnAudioData(AudioStream audioStream, void* dataArray, int numFrames)
       {
           float* data = (float*)dataArray;
   
           for (int i = 0; i < numFrames; ++i)
           {
               data[i * 2] = 0;
               data[i * 2 + 1] = 0;
           } 
   
           foreach (var cp in processors)
           {
               cp.OnAudioData(audioStream, dataArray, numFrames);
           }
           return DataCallbackResult.Continue; 
       }
   }
   
   public interface IMixerProcessor
   {
       unsafe void OnAudioData(AudioStream audioStream, void* dataArray, int numFrames);
   } 
   ```

   In this callback we first need to cast `void*` to `float*`, as the sample format is defined by user, it may varies. The method `OnAudioData` is **unsafe** for performance issue, in this approach we can get zero GC. You need to enable 'unsafe' in Player Setting.

   ![image-20210912204112461](Readme.assets/image-20210912204112461.png)

   Then, we implement a `LoopAudioClipPlayer`, it reads an `Unity AudioClip`'s data, and copy them in the callback infinitely. 

   ```csharp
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
   ```

   The fun point is, we can not only add up multiple streams in mixer, but we can also do some DSP like low pass filter. As the mixer executes callbacks in sequence, we can design an `LowPassFilter` to process the previously written samples. Detailed design is included in Demo folder.

   ```csharp
   //Strero Lowpass Filter (Sample Rate 48000Hz, Passband 5kHz, Stopband 8kHz, 100 order)
   public class LowPassFilter : IMixerProcessor
   {
       private static double[] lpf5kHz = new double[101] { /* FIR Data */ };
   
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
   ```

   This class implements an 100-order FIR lowpass filter which passband frequency is 5kHz, stopband frequency is 8kHz, Sample Rate 48000Hz.

   ![image-20210912204143208](Readme.assets/image-20210912204143208.png)

   

3. Create an simple `DefaultErrorHandler` to log the errors, but do nothing more.

   ```csharp
   class DefaultErrorHandler : AudioStreamErrorCallback
   {
       public override bool OnError(AudioStream audioStream, Result result)
       {
           Debug.LogError($"OboeUnity AudioStreamErrorCallback OnError {result}");
           return false;
       }
       public override void OnErrorBeforeClose(AudioStream audioStream, Result result)
       {
           Debug.LogError($"OboeUnity AudioStreamErrorCallback OnErrorBeforeClose {result}");
       }
       public override void OnErrorAfterClose(AudioStream audioStream, Result result)
       {
           Debug.LogError($"OboeUnity AudioStreamErrorCallback OnErrorAfterClose {result}");
       }
   }
   ```

4. After implement all these data sources, we first create `Mixer` instance, and then create `AudioStreamBuilder` to build an oboe stream.

   ```csharp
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
   ```

5. We first add `LoopAudioClipPlayer`, then add `LowPassFilter` to `Mixer `.

   ```csharp
   loopPlayer = new LoopAudioClipPlayer(PlayingClip);
   lpf = new LowPassFilter();
   
   mixer.processors.Add(loopPlayer);
   mixer.processors.Add(lpf);
   ```

6. Playback control

   ```csharp
   audioStream.Start();
   ```

7. **Dispose** to release resources.

### Recording

Recording is also supported, you need to create a stream with `Direction.Input`, and read the samples in callback. Check the `Stream Workflow Demo` for a reference implementation!

### Error Handling

Error handling needs to be implemented by yourself to detect device disconnect and oboe stream restart procedure. Please check `Stream Error Handling Demo` for reference.

## Trouble Shooting

- Why some of the clips has no sound in `Clip` mode?

  Make sure the `OboeAudioSource`'s sample rate matches the clip's. You can override this in Import Setting.

  ![image-20210912234311778](Readme.assets/image-20210912234311778.png)

- Why the sound keeps playing when the application goes background?

  The Oboe library plays audio in separate process, thus the sound playing process is not paused by the system. You need to manually pause the players (either modes) in `MonoBehaviour.OnApplicationPause`.
