using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace Oboe.Clip
{
    public enum PerformanceMode : int
    {
        None = 10,
        PowerSaving,
        LowLatency
    }

    public enum SharingMode : int
    {
        Exclusive,
        Shared
    }

    public enum AudioApi : int
    {
        Unspecified = 0,
        OpenSLES,
        AAudio
    }

    public static class Wrapper
    {
        [DllImport("oboeunity")]
        public static extern IntPtr OboeAudioSource_Ctor();
        [DllImport("oboeunity")]
        public static extern int OboeAudioSource_Create(IntPtr oboeAudioSource, int sampleRate, PerformanceMode performanceMode, SharingMode sharingMode, AudioApi audioApi, IntPtr message, int bufferSize, int rendererLimit);
        [DllImport("oboeunity")]
        public static extern void OboeAudioSource_Dtor(IntPtr oboeAudioSource);
        [DllImport("oboeunity")]
        public static extern void OboeAudioSource_AddRenderer(IntPtr oboeAudioSource, IntPtr oboeAudioClipRenderer);
        [DllImport("oboeunity")]
        public static extern void OboeAudioSource_RemoveRenderer(IntPtr oboeAudioSource, IntPtr oboeAudioClipRenderer);
        [DllImport("oboeunity")]
        public static extern int OboeAudioSource_GetRendererCount(IntPtr oboeAudioSource);
        [DllImport("oboeunity")]
        public static extern double OboeAudioSource_CalculateLatencyMillis(IntPtr oboeAudioSource);
        [DllImport("oboeunity")]
        public static extern bool OboeAudioSource_EngageLatencyTuner(IntPtr oboeAudioSource);
        [DllImport("oboeunity")]
        public static extern void OboeAudioSource_DisengageLatencyTuner(IntPtr oboeAudioSource);

        [DllImport("oboeunity")]
        public static extern IntPtr OboeAudioClip_Ctor();
        [DllImport("oboeunity")]
        public static extern void OboeAudioClip_Dtor(IntPtr oboeAudioClip);
        [DllImport("oboeunity")]
        public static extern void OboeAudioClip_Alloc(IntPtr oboeAudioClip, int frames, int channels);
        [DllImport("oboeunity")]
        public static extern int OboeAudioClip_GetFrames(IntPtr oboeAudioClip);
        [DllImport("oboeunity")]
        public static extern int OboeAudioClip_GetChannels(IntPtr oboeAudioClip);
        [DllImport("oboeunity")]
        public static extern IntPtr OboeAudioClip_GetBuffer(IntPtr oboeAudioClip);
        [DllImport("oboeunity")]
        public static extern void OboeAudioClip_Free(IntPtr oboeAudioClip);

        [DllImport("oboeunity")]
        public static extern IntPtr OboeAudioClipRenderer_Ctor(IntPtr oboeAudioClip, bool rendering = false, bool looping = false, bool oneShot = false);
        [DllImport("oboeunity")]
        public static extern void OboeAudioClipRenderer_Dtor(IntPtr oboeAudioClipRenderer);
        [DllImport("oboeunity")]
        public static extern void OboeAudioClipRenderer_SetLooping(IntPtr oboeAudioClipRenderer, bool looping);
        [DllImport("oboeunity")]
        public static extern bool OboeAudioClipRenderer_GetLooping(IntPtr oboeAudioClipRenderer);
        [DllImport("oboeunity")]
        public static extern void OboeAudioClipRenderer_SetRendering(IntPtr oboeAudioClipRenderer, bool rendering);
        [DllImport("oboeunity")]
        public static extern bool OboeAudioClipRenderer_GetRendering(IntPtr oboeAudioClipRenderer);
        [DllImport("oboeunity")]
        public static extern IntPtr OboeAudioClipRenderer_GetAudioClip(IntPtr oboeAudioClipRenderer);
        [DllImport("oboeunity")]
        public static extern void OboeAudioClipRenderer_SetCurrentFrame(IntPtr oboeAudioClipRenderer, int frame);
        [DllImport("oboeunity")]
        public static extern int OboeAudioClipRenderer_GetCurrentFrame(IntPtr oboeAudioClipRenderer);
        [DllImport("oboeunity")]
        public static extern void OboeAudioClipRenderer_SetVolume(IntPtr oboeAudioClipRenderer, float volume);
        [DllImport("oboeunity")]
        public static extern float OboeAudioClipRenderer_GetVolume(IntPtr oboeAudioClipRenderer);

        [DllImport("oboeunity")]
        public static extern IntPtr OboeAudioRecorder_Ctor();
        [DllImport("oboeunity")]
        public static extern int OboeAudioRecorder_Create(IntPtr recorder, int sampleRate, IntPtr message);
        [DllImport("oboeunity")]
        public static extern int OboeAudioRecorder_Read(IntPtr recorder, IntPtr buffer, int max, int timeoutNs);
        [DllImport("oboeunity")]
        public static extern void OboeAudioRecorder_Dtor(IntPtr recorder);
        [DllImport("oboeunity")]
        public static extern int OboeAudioRecorder_ChannelCount(IntPtr recorder);
    }
}