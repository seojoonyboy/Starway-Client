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
    public enum MalfunctionCode
    {
        /// <summary>
        /// Everything is fine.
        /// </summary>
        Functional,
        /// <summary>
        /// Current platform is not Android.
        /// </summary>
        PlatformIsNotAndroid,
        /// <summary>
        /// Some error happens when creating the native source.
        /// </summary>
        ErrorOnCreating,
        /// <summary>
        /// This audio source is disposed.
        /// </summary>
        Disposed,
        /// <summary>
        /// The player's frequency != source's frequency (sample rate)
        /// </summary>
        FrequencyNotMatch
    }
    /// <summary>
    /// The source that plays players.
    /// </summary>
    public class OboeAudioSource : IDisposable
    {
        /// <summary>
        /// The native instance of the object.
        /// </summary> 
        public IntPtr Instance { get; private set; }
        /// <summary>
        /// Current player count that was added to this source.
        /// </summary>
        public int PlayerCount
        {
            get
            {
                if (!Functional) return 0;
                return Wrapper.OboeAudioSource_GetRendererCount(Instance);
            }
        }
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
        /// The frequency that this source accepts.
        /// </summary>
        public float Frequency { get; private set; }
        /// <summary>
        /// Instantiate an oboe audio source.
        /// </summary>
        /// <param name="sampleRate">Set the sample rate of the source. For example, if you set 48000, then every audio clip must be 48000. There's no resampling.</param>
        /// <param name="performanceMode">The performance mode of the source. Better to choose LowLatency.</param>
        /// <param name="sharingMode">Set to shared is promising working. Set to exclusive may encounter error like totally no sound.</param>
        /// <param name="audioApi">Set to OpenSLES if the sdk level is less or equal than 26. Set to AAudio if larger than 26.
        /// <param name="bufferSize">Lower buffer size to get lower latency, however on old devices may fail. Suggested not less than 384.</param>
        /// <param name="rendererLimit">Maximum stream count to play at the same time. Suggested 128.</param> 
        /// This will fallback to OpenSLES if AAudio is not available.</param>
        public OboeAudioSource(int sampleRate = 48000, PerformanceMode performanceMode = PerformanceMode.LowLatency, SharingMode sharingMode = SharingMode.Shared, AudioApi audioApi = AudioApi.Unspecified, int bufferSize = 384, int rendererLimit = 128)
        {
            if (Application.platform != RuntimePlatform.Android)
            {
                MalfunctionCode = MalfunctionCode.PlatformIsNotAndroid;
                return;
            }
            Frequency = sampleRate;
            Instance = Wrapper.OboeAudioSource_Ctor();
            IntPtr message = Marshal.AllocCoTaskMem(1024);
            int ret = Wrapper.OboeAudioSource_Create(Instance, sampleRate, performanceMode, sharingMode, audioApi, message, bufferSize, rendererLimit);
            Message = Marshal.PtrToStringAuto(message);
            Marshal.FreeCoTaskMem(message);
            if (ret != 0)
            {
                MalfunctionCode = MalfunctionCode.ErrorOnCreating;
                return;
            }
            Functional = true;
        }
        /// <summary>
        /// Add an audio player to the source.
        /// </summary>
        /// <param name="player">Player to add.</param>
        public MalfunctionCode AddAudioPlayer(OboeAudioClipPlayer player)
        {
            if (!Functional) return MalfunctionCode.ErrorOnCreating;
            if (player.Frequency != Frequency)
            {
                return MalfunctionCode.FrequencyNotMatch;
            }
            Wrapper.OboeAudioSource_AddRenderer(Instance, player.Instance);
            return MalfunctionCode.Functional;
        }
        /// <summary>
        /// Remove the player from the source.
        /// </summary>
        /// <param name="player">Player to remove.</param>
        public void RemoveAudioPlayer(OboeAudioClipPlayer player)
        {
            if (!Functional) return;
            Wrapper.OboeAudioSource_RemoveRenderer(Instance, player.Instance);
        }
        /// <summary>
        /// Play oneshot of an audio clip.
        /// </summary>
        /// <param name="clip"></param>
        private static List<OboeAudioClipPlayer> oneShotPlayers = new List<OboeAudioClipPlayer>();
        public void PlayOneShot(OboeAudioClip clip)
        {
            if (!Functional) return;
            //Dispose played one shots.
            oneShotPlayers.RemoveAll((p) =>
            {
                if (!p.Playing)
                {
                    p.Dispose();
                    return true;
                }
                return false;
            });

            OboeAudioClipPlayer player = new OboeAudioClipPlayer(clip, true, false, true);
            AddAudioPlayer(player);
            oneShotPlayers.Add(player);
        }
        /// <summary>
        /// Calculate the latency of a stream
        /// On AAudio Only
        /// </summary>
        /// <returns>Latency in millis</returns>
        public double CalculateLatencyMillis()
        {
            if (!Functional) return 0;
            return Wrapper.OboeAudioSource_CalculateLatencyMillis(Instance);
        }
        /// <summary>
        /// When use AAudio, you can attach a LatencyTuner to auto-dynamically adjust buffer size.
        /// </summary>
        /// <returns></returns>
        public bool EngageLatencyTuner()
        {
            if (!Functional) return false;
            return Wrapper.OboeAudioSource_EngageLatencyTuner(Instance);
        }
        /// <summary>
        /// Disengage LatencyTuner.
        /// </summary>
        public void DisengageLatencyTuner()
        {
            if (!Functional) return;
            Wrapper.OboeAudioSource_DisengageLatencyTuner(Instance);
        }
        /// <summary>
        /// Dispose the audio source and free the native side.
        /// </summary>
        public void Dispose()
        {
            if (!Functional) return;
            Wrapper.OboeAudioSource_Dtor(Instance);
            MalfunctionCode = MalfunctionCode.Disposed;
            Functional = false;
        }
    }
}