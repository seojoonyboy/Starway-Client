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
    /// The clip that holds the audio data.
    /// </summary>
    public class OboeAudioClip : IDisposable
    {
        /// <summary>
        /// The native instance of the clip.
        /// </summary>
        public IntPtr Instance { get; private set; }
        /// <summary>
        /// The unity audioclip that this clip use.
        /// </summary>
        public AudioClip AudioClip { get; private set; }
        /// <summary>
        /// The total sample count of the audio clip.
        /// </summary>
        public float Frequency { get; private set; } = 48000;

        public int Samples
        {
            get
            {
                if (!Functional) return 0;
                return Wrapper.OboeAudioClip_GetFrames(Instance);
            }
        }
        /// <summary>
        /// The channel count of the audio clip.
        /// </summary>
        public int Channels
        {
            get
            {
                if (!Functional) return 0;
                return Wrapper.OboeAudioClip_GetChannels(Instance);
            }
        }
        /// <summary>
        /// The length of the audio clip in seconds.
        /// </summary>
        public float Length
        {
            get
            {
                if (!Functional) return 0;
                return Samples / Frequency;
            }
        }
        /// <summary>
        /// If everything works fine, returns true.
        /// Else, check the MalfunctionCode.
        /// </summary>
        public bool Functional { get; private set; }
        /// <summary>
        /// Malfunction Code
        /// </summary>
        public MalfunctionCode MalfunctionCode { get; private set; }
        /// <summary>
        /// Create a clip that holds data in the native side.
        /// </summary>
        /// <param name="audioClip">The unity audioclip that this clip use.</param>
        /// <param name="load">Load to native side now?</param>
        public OboeAudioClip(AudioClip audioClip, bool load = true)
        {
            if (Application.platform != RuntimePlatform.Android)
            {
                MalfunctionCode = MalfunctionCode.PlatformIsNotAndroid;
                return;
            }
            Instance = Wrapper.OboeAudioClip_Ctor();
            Functional = true;
            AudioClip = audioClip;
            if (load) Load();
        }

        /// <summary>
        /// Load the audioclip to the native side.
        /// </summary>
        public void Load()
        {
            if (!Functional) return;
            Frequency = AudioClip.frequency;
            Unload();
            Wrapper.OboeAudioClip_Alloc(Instance, AudioClip.samples, AudioClip.channels);
            IntPtr buffer = Wrapper.OboeAudioClip_GetBuffer(Instance);
            int bufferSize = 4096;
            int totalSize = AudioClip.samples * AudioClip.channels;
            int batchCount = totalSize / bufferSize;
            int remain = totalSize % bufferSize;

            float[] audioData = new float[bufferSize];
            for (int i = 0; i < batchCount; ++i)
            {
                AudioClip.GetData(audioData, i * bufferSize / AudioClip.channels);
                Marshal.Copy(audioData, 0, new IntPtr(buffer.ToInt64() + i * bufferSize * 4), bufferSize);
            }

            audioData = new float[remain];
            AudioClip.GetData(audioData, batchCount * bufferSize / AudioClip.channels);
            Marshal.Copy(audioData, 0, new IntPtr(buffer.ToInt64() + batchCount * bufferSize * 4), remain);
        }
        /// <summary>
        /// Free the audioclip data in the native side.
        /// </summary>
        public void Unload()
        {
            if (!Functional) return;
            Wrapper.OboeAudioClip_Free(Instance);
        }
        /// <summary>
        /// Dispose this clip.
        /// </summary>
        public void Dispose()
        {
            if (!Functional) return;
            Wrapper.OboeAudioClip_Dtor(Instance);
            MalfunctionCode = MalfunctionCode.Disposed;
            Functional = false;
        }
    }
}