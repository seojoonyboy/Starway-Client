using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oboe.Stream;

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