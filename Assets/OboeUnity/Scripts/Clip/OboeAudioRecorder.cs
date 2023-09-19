using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Runtime.InteropServices;

namespace Oboe.Clip
{
    /// <summary>
    /// The recorder.
    /// </summary>
    public class OboeAudioRecorder : IDisposable
    {
        /// <summary>
        /// The native instance of the object.
        /// </summary> 
        public IntPtr Instance { get; private set; }
        /// <summary>
        /// True if everything works fine.
        /// False, check the MalfunctionCode and Message.
        /// </summary>
        public bool Functional { get; private set; }
        /// <summary>
        /// Malfunction Code
        /// </summary>
        public MalfunctionCode MalfunctionCode { get; private set; }
        /// <summary>
        /// When functional, returns the description of the stream property.
        /// </summary>
        public string Message { get; private set; }
        /// <summary>
        /// Recoding Frequency
        /// </summary>
        public float Frequency { get; private set; }
        /// <summary>
        /// Channel Count
        /// </summary>
        public int ChannelCount
        {
            get
            {
                return Wrapper.OboeAudioRecorder_ChannelCount(Instance);
            }
        }

        private int previousBufferSize = 0;
        private IntPtr nativeBuffer;

        /// <summary>
        /// Create a recoding instance
        /// </summary>
        /// <param name="sampleRate"></param>
        public OboeAudioRecorder(int sampleRate = 48000)
        {
            if (Application.platform != RuntimePlatform.Android)
            {
                MalfunctionCode = MalfunctionCode.PlatformIsNotAndroid;
                return;
            }
            Frequency = sampleRate;
            Instance = Wrapper.OboeAudioRecorder_Ctor();
            IntPtr message = Marshal.AllocCoTaskMem(3000);
            int ret = Wrapper.OboeAudioRecorder_Create(Instance, sampleRate, message);
            Message = Marshal.PtrToStringAuto(message);
            Marshal.FreeCoTaskMem(message);
            if (ret != 0)
            {
                Message += $" {ret}";
                MalfunctionCode = MalfunctionCode.ErrorOnCreating;
                return;
            }
            Functional = true;
        }
        /// <summary>
        /// Read samples into buffer. It returns length that acturally updated.
        /// If it is a 2 channel recording, it arranges like L0 R0 L1 R1 L2 R2...
        /// If you send a 1024 length buffer, and it returns 600, it means we have
        /// 300 * 2 channel samples.
        /// If it returns 0, it means the input buffer is drained.
        /// </summary>
        /// <param name="buffer">Array to write</param>
        /// <param name="timeoutNanoSecond">Timeout in nanosecond, 8333333 is 1/120s.</param>
        /// <returns>Lengths acturally written</returns>
        public int Read(float[] buffer, int timeoutNanoSecond = 8333333)
        {
            if (!Functional) return 0;
            if (buffer.Length != previousBufferSize)
            {
                if (nativeBuffer != IntPtr.Zero)
                {
                    Marshal.FreeCoTaskMem(nativeBuffer);
                }
                previousBufferSize = buffer.Length;
                nativeBuffer = Marshal.AllocCoTaskMem(previousBufferSize * 4);
            }
            int ret = Wrapper.OboeAudioRecorder_Read(Instance, nativeBuffer, previousBufferSize * 4, timeoutNanoSecond);
            Marshal.Copy(nativeBuffer, buffer, 0, previousBufferSize);
            return ret / 4;
        }
        /// <summary>
        /// Dispose the audio source and free the native side.
        /// </summary>
        public void Dispose()
        {
            if (!Functional) return;
            Wrapper.OboeAudioRecorder_Dtor(Instance);
            MalfunctionCode = MalfunctionCode.Disposed;
            Functional = false;
        }
    }
}