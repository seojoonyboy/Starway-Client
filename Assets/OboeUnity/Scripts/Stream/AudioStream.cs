using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Oboe.Stream
{
    public class AudioStream : AudioStreamBase
    {
        private GCHandle managedGCHandle;

        public AudioStream(IntPtr nativeInstance) : base(nativeInstance, PInvoke.O_AudioStream_delete)
        {
            managedGCHandle = GCHandle.Alloc(this);
            PInvoke.O_AudioStream_setManagedGCHandle(nativeInstance, GCHandle.ToIntPtr(managedGCHandle));
        }

        public override void Dispose()
        {
            Stop();
            Close();
            if (disposed)
                return;
            managedGCHandle.Free();
            DataCallback.Dispose();
            ErrorCallback.Dispose();
            base.Dispose();
        }

        public Result Close()
        {
            return PInvoke.O_AudioStream_close(NativePointer);
        }
        public Result Start(long timeoutNanoseconds = Constants.DefaultTimeoutNanos)
        {
            return PInvoke.O_AudioStream_start(NativePointer, timeoutNanoseconds);
        }
        public Result Pause(long timeoutNanoseconds = Constants.DefaultTimeoutNanos)
        {
            return PInvoke.O_AudioStream_pause(NativePointer, timeoutNanoseconds);
        }
        public Result Flush(long timeoutNanoseconds = Constants.DefaultTimeoutNanos)
        {
            return PInvoke.O_AudioStream_flush(NativePointer, timeoutNanoseconds);
        }
        public Result Stop(long timeoutNanoseconds = Constants.DefaultTimeoutNanos)
        {
            return PInvoke.O_AudioStream_stop(NativePointer, timeoutNanoseconds);
        }
        public Result RequestStart()
        {
            return Start(0);
        }
        public Result RequestPause()
        {
            return Pause(0);
        }
        public Result RequestFlush()
        {
            return Flush(0);
        }
        public Result RequestStop()
        {
            return Stop(0);
        }
        public StreamState State
        {
            get
            {
                return PInvoke.O_AudioStream_getState(NativePointer);
            }
        }
        public ResultWithValue<int> SetBufferSizeInFrames(int requestedFrames)
        {
            PInvoke.O_AudioStream_setBufferSizeInFrames(NativePointer, requestedFrames, out Result result, out int value);
            return new ResultWithValue<int>(value, result);
        }
        public ResultWithValue<int> GetXRunCount()
        {
            PInvoke.O_AudioStream_getXRunCount(NativePointer, out Result result, out int value);
            return new ResultWithValue<int>(value, result);
        }
        public bool IsXRunCountSupported
        {
            get
            {
                return PInvoke.O_AudioStream_isXRunCountSupported(NativePointer) == 1;
            }
        }
        public int FramesPerBurst
        {
            get
            {
                return PInvoke.O_AudioStream_framesPerBurst(NativePointer);
            }
        }
        public int BytesPerFrame
        {
            get
            {
                return PInvoke.O_AudioStream_bytesPerFrame(NativePointer);
            }
        }
        public int BytesPerSample
        {
            get
            {
                return PInvoke.O_AudioStream_bytesPerSample(NativePointer);
            }
        }
        public long FramesWritten
        {
            get
            {
                return PInvoke.O_AudioStream_framesWritten(NativePointer);
            }
        }
        public long FramesRead
        {
            get
            {
                return PInvoke.O_AudioStream_framesRead(NativePointer);
            }
        }
        public ResultWithValue<double> CalculateLatencyMillis()
        {
            PInvoke.O_AudioStream_calculateLatencyMillis(NativePointer, out Result result, out double latency);
            return new ResultWithValue<double>(latency, result);
        }
        public ResultWithValue<FrameTimestamp> GetTimeStamp(ClockId clockid)
        {
            PInvoke.O_AudioStream_getTimeStamp(NativePointer, clockid, out Result result, out FrameTimestamp ts);
            return new ResultWithValue<FrameTimestamp>(ts, result);
        }
        //Note: This will first try write buffer to the underlying stream, and if there're some bytes not written, 
        //it first check the timeout value, if we set it to 0, it just return and DOES NOT try to write the 
        //remaining bytes. If we set timeout to some value, it will try to write all the bytes even it cannot finish
        //in one single internal write operation.
        public ResultWithValue<int> Write(float[] data, int frames, long timeoutNanoseconds)
        {
            int channels = ChannelCount;
            IntPtr ptr = Marshal.AllocHGlobal(BytesPerSample * frames * channels);
            Marshal.Copy(data, 0, ptr, frames * channels);
            PInvoke.O_AudioStream_write(NativePointer, ptr, frames, timeoutNanoseconds, out Result result, out int value);
            Marshal.FreeHGlobal(ptr);
            return new ResultWithValue<int>(value, result);
        }
        public ResultWithValue<int> Read(float[] data, int frames, long timeoutNanoseconds)
        {
            int channels = ChannelCount;
            IntPtr ptr = Marshal.AllocHGlobal(BytesPerSample * frames * channels);
            PInvoke.O_AudioStream_read(NativePointer, ptr, frames, timeoutNanoseconds, out Result result, out int value);
            Marshal.Copy(ptr, data, 0, frames * channels);
            Marshal.FreeHGlobal(ptr);
            return new ResultWithValue<int>(value, result);
        }
        public AudioApi AudioApi
        {
            get
            {
                return PInvoke.O_AudioStream_getAudioApi(NativePointer);
            }
        }
        public bool UsesAAudio
        {
            get
            {
                return AudioApi == AudioApi.AAudio;
            }
        }
        public void LaunchStopThread()
        {
            PInvoke.O_AudioStream_launchStopThread(NativePointer);
        }
        public ResultWithValue<int> GetAvailableFrames()
        {
            PInvoke.O_AudioStream_getAvailableFrames(NativePointer, out Result result, out int value);
            return new ResultWithValue<int>(value, result);
        }
        public ResultWithValue<int> WaitForAvailableFrames(int numFrames, long timeoutNanoseconds)
        {
            PInvoke.O_AudioStream_waitForAvailableFrames(NativePointer, numFrames, timeoutNanoseconds, out Result result, out int value);
            return new ResultWithValue<int>(value, result);
        }
    }
}
