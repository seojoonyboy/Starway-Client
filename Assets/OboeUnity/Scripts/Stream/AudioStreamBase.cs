using Oboe.Stream;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Oboe.Stream
{
    public abstract class AudioStreamBase : NativeInstance
    {
        protected AudioStreamBase(IntPtr instance, Action<IntPtr> nativeDelete) : base(instance, nativeDelete)
        {

        }
        protected AudioStreamBase(Func<IntPtr> nativeNew, Action<IntPtr> nativeDelete) : base(nativeNew, nativeDelete)
        {

        }

        public AudioStreamDataCallback DataCallback
        {
            get
            {
                IntPtr gch = PInvoke.O_AudioStreamBase_getDataManagedCallbackInstanceGCHandle(NativePointer);
                if (gch == null)
                    return null;
                GCHandle gcHandle = GCHandle.FromIntPtr(gch);
                if (!gcHandle.IsAllocated)
                    return null;
                return gcHandle.Target as AudioStreamDataCallback;
            }
        }
        public AudioStreamErrorCallback ErrorCallback
        {
            get
            {
                IntPtr gch = PInvoke.O_AudioStreamBase_getErrorManagedCallbackInstanceGCHandle(NativePointer);
                if (gch == null)
                    return null;
                GCHandle gcHandle = GCHandle.FromIntPtr(gch);
                if (!gcHandle.IsAllocated)
                    return null;
                return gcHandle.Target as AudioStreamErrorCallback;
            }
        }

        public int ChannelCount
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getChannelCount(NativePointer);
            }
        }
        public Direction Direction
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getDirection(NativePointer);
            }
        }
        public int SampleRate
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getSampleRate(NativePointer);
            }
        }
        public int FramesPerCallback
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getFramesPerCallback(NativePointer);
            }
        }
        public AudioFormat Format
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getFormat(NativePointer);
            }
        }
        public int BufferSizeInFrames
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getBufferSizeInFrames(NativePointer);
            }
        }
        public int BufferCapacityInFrames
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getBufferCapacityInFrames(NativePointer);
            }
        }
        public SharingMode SharingMode
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getSharingMode(NativePointer);
            }
        }
        public PerformanceMode PerformanceMode
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getPerformanceMode(NativePointer);
            }
        }
        public int DeviceId
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getDeviceId(NativePointer);
            }
        }
        public Usage Usage
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getUsage(NativePointer);
            }
        }
        public ContentType ContentType
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getContentType(NativePointer);
            }
        }
        public InputPreset InputPreset
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getInputPreset(NativePointer);
            }
        }
        public SessionId SessionId
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getSessionId(NativePointer);
            }
        }
        public bool IsChannelConversionAllowed
        {
            get
            {
                return PInvoke.O_AudioStreamBase_isChannelConversionAllowed(NativePointer) == 1;
            }
        }
        public bool IsFormatConversionAllowed
        {
            get
            {
                return PInvoke.O_AudioStreamBase_isFormatConversionAllowed(NativePointer) == 1;
            }
        }
        public SampleRateConversionQuality SampleRateConversionQuality
        {
            get
            {
                return PInvoke.O_AudioStreamBase_getSampleRateConversionQuality(NativePointer);
            }
        }
    }
}
