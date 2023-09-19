using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Oboe.Stream
{
    public enum ScriptBackend : int
    {
        Mono = 1,
        IL2CPP = 2
    }

    public static partial class PInvoke
    {
        [DllImport("oboeunity")]
        public static extern int O_AudioStreamBase_getChannelCount(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern Direction O_AudioStreamBase_getDirection(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern int O_AudioStreamBase_getSampleRate(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern int O_AudioStreamBase_getFramesPerCallback(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern AudioFormat O_AudioStreamBase_getFormat(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern int O_AudioStreamBase_getBufferSizeInFrames(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern int O_AudioStreamBase_getBufferCapacityInFrames(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern SharingMode O_AudioStreamBase_getSharingMode(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern PerformanceMode O_AudioStreamBase_getPerformanceMode(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern int O_AudioStreamBase_getDeviceId(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern Usage O_AudioStreamBase_getUsage(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern ContentType O_AudioStreamBase_getContentType(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern InputPreset O_AudioStreamBase_getInputPreset(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern SessionId O_AudioStreamBase_getSessionId(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern int O_AudioStreamBase_isChannelConversionAllowed(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern int O_AudioStreamBase_isFormatConversionAllowed(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern SampleRateConversionQuality O_AudioStreamBase_getSampleRateConversionQuality(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern IntPtr O_AudioStreamBase_getDataManagedCallbackInstanceGCHandle(IntPtr audioStreamBase);
        [DllImport("oboeunity")]
        public static extern IntPtr O_AudioStreamBase_getErrorManagedCallbackInstanceGCHandle(IntPtr audioStreamBase);

        [DllImport("oboeunity")]
        public static extern IntPtr O_AudioStreamBuilder_new();
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_delete(IntPtr audioStreamBuilder);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setChannelCount(IntPtr audioStreamBuilder, int channelCount);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setDirection(IntPtr audioStreamBuilder, Direction direction);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setSampleRate(IntPtr audioStreamBuilder, int sampleRate);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setFramesPerCallback(IntPtr audioStreamBuilder, int framesPerCallback);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setFormat(IntPtr audioStreamBuilder, AudioFormat format);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setBufferCapacityInFrames(IntPtr audioStreamBuilder, int bufferCapacityInFrames);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setAudioApi(IntPtr audioStreamBuilder, AudioApi audioApi);
        [DllImport("oboeunity")]
        public static extern AudioApi O_AudioStreamBuilder_getAudioApi(IntPtr audioStreamBuilder);
        [DllImport("oboeunity")]
        public static extern int O_AudioStreamBuilder_isAAudioSupported();
        [DllImport("oboeunity")]
        public static extern int O_AudioStreamBuilder_isAAudioRecommended();
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setSharingMode(IntPtr audioStreamBuilder, SharingMode sharingMode);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setPerformanceMode(IntPtr audioStreamBuilder, PerformanceMode performanceMode);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setUsage(IntPtr audioStreamBuilder, Usage usage);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setContentType(IntPtr audioStreamBuilder, ContentType contentType);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setInputPreset(IntPtr audioStreamBuilder, InputPreset inputPreset);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setSessionId(IntPtr audioStreamBuilder, SessionId sessionId);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setDeviceId(IntPtr audioStreamBuilder, int deviceId);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setChannelConversionAllowed(IntPtr audioStreamBuilder, int allowed);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setFormatConversionAllowed(IntPtr audioStreamBuilder, int allowed);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setSampleRateConversionQuality(IntPtr audioStreamBuilder, SampleRateConversionQuality sampleRateConversionQuality);
        [DllImport("oboeunity")]
        public static extern int O_AudioStreamBuilder_willUseAAudio(IntPtr audioStreamBuilder);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setDataCallback(IntPtr audioStreamBuilder, IntPtr callback);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamBuilder_setErrorCallback(IntPtr audioStreamBuilder, IntPtr callback);
        [DllImport("oboeunity")]
        public static extern Result O_AudioStreamBuilder_openStream(IntPtr audioStreamBuilder, out IntPtr audioStream);

        [DllImport("oboeunity")]
        public static extern IntPtr O_AudioStreamDataCallbackBackend_new();
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamDataCallbackBackend_delete(IntPtr i);
        [DllImport("oboeunity")]
        public static extern IntPtr O_AudioStreamErrorCallbackBackend_new();
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamErrorCallbackBackend_delete(IntPtr i);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamDataCallbackBackend_setManagedCallbackInstanceGCHandle(IntPtr i, IntPtr managedInstanceGCHandle);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamErrorCallbackBackend_setManagedCallbackInstanceGCHandle(IntPtr i, IntPtr managedInstanceGCHandle);

        public delegate DataCallbackResult OnAudioDataDelegate(IntPtr managedGCHandle, IntPtr audioStreamGCH, IntPtr dataArray, int numFrames);
        public delegate void OnErrorCloseDelegate(IntPtr managedGCHandle, IntPtr audioStreamGCH, Result result);
        public delegate bool OnErrorDelegate(IntPtr managedGCHandle, IntPtr audioStreamGCH, Result result);
        [DllImport("oboeunity")]
        public static extern void O_AudioStreamCallbackBackend_initialize(ScriptBackend backend,
            OnAudioDataDelegate onAudioData,
            OnErrorCloseDelegate onErrorBeforeClose,
            OnErrorCloseDelegate onErrorAfterClose,
            OnErrorDelegate onError);

        [DllImport("oboeunity")]
        public static extern void O_AudioStream_delete(IntPtr audioStream);
        [DllImport("oboeunity")]
        public static extern void O_AudioStream_setManagedGCHandle(IntPtr audioStream, IntPtr gcHandle);
        [DllImport("oboeunity")]
        public static extern IntPtr O_AudioStream_getManagedGCHandle(IntPtr audioStream);
        [DllImport("oboeunity")]
        public static extern Result O_AudioStream_close(IntPtr audioStream);
        [DllImport("oboeunity")]
        public static extern Result O_AudioStream_start(IntPtr audioStream, long tons);
        [DllImport("oboeunity")]
        public static extern Result O_AudioStream_pause(IntPtr audioStream, long tons);
        [DllImport("oboeunity")]
        public static extern Result O_AudioStream_flush(IntPtr audioStream, long tons);
        [DllImport("oboeunity")]
        public static extern Result O_AudioStream_stop(IntPtr audioStream, long tons);
        [DllImport("oboeunity")]
        public static extern StreamState O_AudioStream_getState(IntPtr audioStream);
        [DllImport("oboeunity")]
        public static extern void O_AudioStream_setBufferSizeInFrames(IntPtr audioStream, int requestedFrames, out Result result, out int value);
        [DllImport("oboeunity")]
        public static extern void O_AudioStream_getXRunCount(IntPtr audioStream, out Result result, out int value);
        [DllImport("oboeunity")]
        public static extern int O_AudioStream_isXRunCountSupported(IntPtr audioStream);
        [DllImport("oboeunity")]
        public static extern int O_AudioStream_framesPerBurst(IntPtr audioStream);
        [DllImport("oboeunity")]
        public static extern int O_AudioStream_bytesPerFrame(IntPtr audioStream);
        [DllImport("oboeunity")]
        public static extern int O_AudioStream_bytesPerSample(IntPtr audioStream);
        [DllImport("oboeunity")]
        public static extern long O_AudioStream_framesWritten(IntPtr audioStream);
        [DllImport("oboeunity")]
        public static extern long O_AudioStream_framesRead(IntPtr audioStream);
        [DllImport("oboeunity")]
        public static extern void O_AudioStream_calculateLatencyMillis(IntPtr audioStream, out Result result, out double value);
        [DllImport("oboeunity")]
        public static extern void O_AudioStream_getTimeStamp(IntPtr audioStream, ClockId clockid, out Result result, out FrameTimestamp value);
        [DllImport("oboeunity")]
        public static extern void O_AudioStream_write(IntPtr audioStream, IntPtr data, int numFrames, long tons, out Result result, out int value);
        [DllImport("oboeunity")]
        public static extern void O_AudioStream_read(IntPtr audioStream, IntPtr data, int numFrames, long tons, out Result result, out int value);
        [DllImport("oboeunity")]
        public static extern AudioApi O_AudioStream_getAudioApi(IntPtr audioStream);
        [DllImport("oboeunity")]
        public static extern int O_AudioStream_usesAAudio(IntPtr audioStream);
        [DllImport("oboeunity")]
        public static extern void O_AudioStream_launchStopThread(IntPtr audioStream);
        [DllImport("oboeunity")]
        public static extern void O_AudioStream_getAvailableFrames(IntPtr audioStream, out Result result, out int value);
        [DllImport("oboeunity")]
        public static extern void O_AudioStream_waitForAvailableFrames(IntPtr audioStream, int numFrames, long tons, out Result result, out int value);
    }
}
