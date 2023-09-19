using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using Unity.Burst;
using UnityEngine;

namespace Oboe.Stream
{ 
    public sealed class AudioStreamBuilder : AudioStreamBase 
    {
        public AudioStreamBuilder(): base(PInvoke.O_AudioStreamBuilder_new, PInvoke.O_AudioStreamBuilder_delete)
        { 

        } 

        public static bool IsAAudioSupported()
        {
            return PInvoke.O_AudioStreamBuilder_isAAudioSupported() == 1;
        }
        public static bool IsAAudioRecommended()
        {
            return PInvoke.O_AudioStreamBuilder_isAAudioRecommended() == 1;
        }  

        public new int ChannelCount
        {
            get
            {
                return base.ChannelCount;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setChannelCount(NativePointer, value);
            }
        }
        public new Direction Direction
        {
            get
            {
                return base.Direction;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setDirection(NativePointer, value);
            }
        }
        public new int SampleRate
        {
            get
            {
                return base.SampleRate;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setSampleRate(NativePointer, value);
            }
        }
        public new int FramesPerCallback
        {
            get
            {
                return base.FramesPerCallback;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setFramesPerCallback(NativePointer, value);
            }
        }
        public new AudioFormat Format
        {
            get
            {
                return base.Format;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setFormat(NativePointer, value);
            }
        }
        public new int BufferCapacityInFrames
        {
            get
            {
                return base.BufferCapacityInFrames;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setBufferCapacityInFrames(NativePointer, value);
            }
        }
        public new SharingMode SharingMode
        {
            get
            {
                return base.SharingMode;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setSharingMode(NativePointer, value);
            }
        }
        public new PerformanceMode PerformanceMode
        {
            get
            {
                return base.PerformanceMode;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setPerformanceMode(NativePointer, value);
            }
        }
        public new Usage Usage
        {
            get
            {
                return base.Usage;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setUsage(NativePointer, value);
            }
        }
        public new ContentType ContentType
        {
            get
            {
                return base.ContentType;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setContentType(NativePointer, value);
            }
        }
        public new InputPreset InputPreset
        {
            get
            {
                return base.InputPreset;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setInputPreset(NativePointer, value);
            }
        }
        public new SessionId SessionId
        {
            get
            {
                return base.SessionId;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setSessionId(NativePointer, value);
            }
        }
        public new int DeviceId
        {
            get
            {
                return base.DeviceId;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setDeviceId(NativePointer, value);
            }
        }
        public new bool IsChannelConversionAllowed
        {
            get
            {
                return base.IsChannelConversionAllowed;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setChannelConversionAllowed(NativePointer, value ? 1 : 0);
            }
        }
        public new bool IsFormatConversionAllowed
        {
            get
            {
                return base.IsFormatConversionAllowed;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setFormatConversionAllowed(NativePointer, value ? 1 : 0);
            }
        }
        public new SampleRateConversionQuality SampleRateConversionQuality
        {
            get
            {
                return base.SampleRateConversionQuality;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setSampleRateConversionQuality(NativePointer, value);
            }
        }

        public AudioApi AudioApi
        {
            get
            {
                return PInvoke.O_AudioStreamBuilder_getAudioApi(NativePointer);
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setAudioApi(NativePointer, value);
            }
        }
        public bool WillUseAAudio
        {
            get
            {
                return PInvoke.O_AudioStreamBuilder_willUseAAudio(NativePointer) == 1;
            }
        }
        public new AudioStreamDataCallback DataCallback
        {
            get
            {
                return base.DataCallback;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setDataCallback(NativePointer, value.NativePointer);
            }
        }
        public new AudioStreamErrorCallback ErrorCallback
        {
            get
            {
                return base.ErrorCallback;
            }
            set
            {
                PInvoke.O_AudioStreamBuilder_setErrorCallback(NativePointer, value.NativePointer);
            }
        }

        public Result OpenStream(out AudioStream audioStream)
        {  
            Result res = PInvoke.O_AudioStreamBuilder_openStream(NativePointer, out IntPtr ptr);
            if (res == Result.OK && ptr != IntPtr.Zero)
                audioStream = new AudioStream(ptr); 
            else
                audioStream = null;
            return res;
        }
    } 
}