using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Oboe.Clip
{  
    /// <summary>
    /// The player that plays the clip.
    /// </summary>
    public class OboeAudioClipPlayer : IDisposable
    {
        /// <summary>
        /// The native instance of the player.
        /// </summary>
        public IntPtr Instance { get; private set; }
        /// <summary>
        /// The clip that is playing.
        /// </summary>
        public OboeAudioClip OboeAudioClip { get; private set; }
        /// <summary>
        /// If everything works fine, returns true.
        /// Else, check the MalfunctionCode and Message.
        /// </summary>
        public bool Functional { get; private set; }
        /// <summary>
        /// Malfunction code
        /// </summary>
        public MalfunctionCode MalfunctionCode { get; private set; }
        /// <summary>
        /// If the player should loop when reach the end.
        /// </summary>
        public bool Looping
        {
            get
            {
                if (!Functional) return false;
                return Wrapper.OboeAudioClipRenderer_GetLooping(Instance);
            }
            set
            {
                if (!Functional) return;
                Wrapper.OboeAudioClipRenderer_SetLooping(Instance, value);
            }
        }
        /// <summary>
        /// Is the player is playing.
        /// </summary>
        public bool Playing
        {
            get
            {
                if (!Functional) return false;
                return Wrapper.OboeAudioClipRenderer_GetRendering(Instance);
            }
            set
            {
                if (!Functional) return;
                Wrapper.OboeAudioClipRenderer_SetRendering(Instance, value);
            }
        }
        /// <summary>
        /// Current sample frame of the clip.
        /// </summary>
        public int CurrentSample
        {
            get
            {
                if (!Functional) return 0;
                return Wrapper.OboeAudioClipRenderer_GetCurrentFrame(Instance);
            }
            set
            {
                if (!Functional) return;
                Wrapper.OboeAudioClipRenderer_SetCurrentFrame(Instance, value);
            }
        }
        /// <summary>
        /// Underlying clip's frequency.
        /// </summary>
        public float Frequency
        {
            get
            {
                if (OboeAudioClip == null) return 0;
                return OboeAudioClip.Frequency;
            }
        }
        /// <summary>
        /// Current timing.
        /// </summary>
        public float Time
        {
            get
            {
                if (!Functional) return 0;
                return CurrentSample / OboeAudioClip.Frequency;
            }
            set
            {
                if (!Functional) return;
                CurrentSample = (int)(value * OboeAudioClip.Frequency);
            }
        } 
        /// <summary>
        /// The volume of this audioclip player.
        /// It will NOT affect other players using the same audioclip.
        /// </summary>
        public float Volume
        {
            get
            {
                if (!Functional) return 0;
                return Wrapper.OboeAudioClipRenderer_GetVolume(Instance);
            }
            set
            {
                if (!Functional) return;
                Wrapper.OboeAudioClipRenderer_SetVolume(Instance, value);
            }
        }
        /// <summary>
        /// Create a player that can play a clip.
        /// </summary>
        /// <param name="oboeAudioClip">The clip to play.</param>
        /// <param name="playing">Should the clip start playing automatically when added to a source?
        /// If oneShot is set to true, overrided to true.</param>
        /// <param name="looping">Should the player loop when reach the end?
        /// If oneShot is set to true, overrided to false.</param>
        /// <param name="oneShot">Should the player kill itself when finished playing?</param>
        public OboeAudioClipPlayer(OboeAudioClip oboeAudioClip, bool playing = false, bool looping = false, bool oneShot = false)
        {
            if (Application.platform != RuntimePlatform.Android)
            {
                MalfunctionCode = MalfunctionCode.PlatformIsNotAndroid;
                return;
            }
            OboeAudioClip = oboeAudioClip;
            Instance = Wrapper.OboeAudioClipRenderer_Ctor(oboeAudioClip.Instance, playing, looping, oneShot);
            Functional = true;
        }
        /// <summary>
        /// Start playing.
        /// </summary>
        public void Play()
        {
            if (!Functional) return;
            Playing = true;
        }
        /// <summary>
        /// Stop the playing.
        /// </summary>
        public void Pause()
        {
            if (!Functional) return;
            Playing = false;
        }
        /// <summary>
        /// Stop the playing and set the timing to 0.
        /// </summary>
        public void Stop()
        {
            if (!Functional) return;
            Playing = false;
            CurrentSample = 0;
        }
        /// <summary>
        /// Dispose the player.
        /// </summary>
        public void Dispose()
        {
            if (!Functional) return;
            Wrapper.OboeAudioClipRenderer_Dtor(Instance);
            OboeAudioClip = null;
            MalfunctionCode = MalfunctionCode.Disposed;
            Functional = false;
        }
    }
}