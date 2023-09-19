using AOT;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Oboe.Stream
{
    public static partial class PInvoke
    {
        [MonoPInvokeCallback(typeof(OnAudioDataDelegate))]
        public unsafe static DataCallbackResult OnAudioDataCallback(IntPtr callbackInstanceGCH, IntPtr audioStreamGCH, IntPtr dataArray, int numFrames)
        {
            GCHandle gcHandle = GCHandle.FromIntPtr(callbackInstanceGCH);
            AudioStreamDataCallback audioStreamCallback = gcHandle.Target as AudioStreamDataCallback;

            if (audioStreamCallback == null)
            {
                Console.WriteLine("AudioStreamDataCallback is NULL.");
                return DataCallbackResult.Stop;
            }

            AudioStream s = GCHandle.FromIntPtr(audioStreamGCH).Target as AudioStream;

            return audioStreamCallback.OnAudioData(s, (void*)dataArray, numFrames);
        }

        [MonoPInvokeCallback(typeof(OnErrorCloseDelegate))]
        public static void OnErrorBeforeCloseCallback(IntPtr callbackInstanceGCH, IntPtr audioStreamGCH, Result result)
        {
            GCHandle gcHandle = GCHandle.FromIntPtr(callbackInstanceGCH);
            AudioStreamErrorCallback audioStreamCallback = gcHandle.Target as AudioStreamErrorCallback;

            if (audioStreamCallback == null)
            {
                Debug.LogError($"[Before Close] AudioStreamErrorCallback is NULL. Error = {result}");
                return;
            }

            AudioStream s = GCHandle.FromIntPtr(audioStreamGCH).Target as AudioStream;
            audioStreamCallback.OnErrorBeforeClose(s, result);
        }

        [MonoPInvokeCallback(typeof(OnErrorCloseDelegate))]
        public static void OnErrorAfterCloseCallback(IntPtr callbackInstanceGCH, IntPtr audioStreamGCH, Result result)
        {
            GCHandle gcHandle = GCHandle.FromIntPtr(callbackInstanceGCH);
            AudioStreamErrorCallback audioStreamCallback = gcHandle.Target as AudioStreamErrorCallback;

            if (audioStreamCallback == null)
            {
                Debug.LogError($"[After Close] AudioStreamErrorCallback is NULL. Error = {result}");
                return;
            }

            AudioStream s = GCHandle.FromIntPtr(audioStreamGCH).Target as AudioStream;
            audioStreamCallback.OnErrorAfterClose(s, result);
        }

        [MonoPInvokeCallback(typeof(OnErrorCloseDelegate))]
        public static bool OnErrorCallback(IntPtr callbackInstanceGCH, IntPtr audioStreamGCH, Result result)
        {
            GCHandle gcHandle = GCHandle.FromIntPtr(callbackInstanceGCH);
            AudioStreamErrorCallback audioStreamCallback = gcHandle.Target as AudioStreamErrorCallback;

            if (audioStreamCallback == null)
            {
                Debug.LogError($"[Error] AudioStreamErrorCallback is NULL. Error = {result}");
                return false;
            }

            AudioStream s = GCHandle.FromIntPtr(audioStreamGCH).Target as AudioStream;
            return audioStreamCallback.OnError(s, result);
        }
    }

    public abstract class AudioStreamDataCallback : NativeInstance
    {
        private GCHandle gcHandle = default;

        public AudioStreamDataCallback()
            : base(PInvoke.O_AudioStreamDataCallbackBackend_new, PInvoke.O_AudioStreamDataCallbackBackend_delete)
        {
            gcHandle = GCHandle.Alloc(this);
            PInvoke.O_AudioStreamDataCallbackBackend_setManagedCallbackInstanceGCHandle(NativePointer, GCHandle.ToIntPtr(gcHandle));
        }

        public override void Dispose()
        {
            if (disposed)
                return;
            gcHandle.Free();
            base.Dispose();
        }

        public unsafe virtual DataCallbackResult OnAudioData(AudioStream audioStream, void* dataArray, int numFrames)
        {
            return DataCallbackResult.Continue;
        }
    }

    public abstract class AudioStreamErrorCallback : NativeInstance
    {
        private GCHandle gcHandle = default;

        public AudioStreamErrorCallback()
            : base(PInvoke.O_AudioStreamErrorCallbackBackend_new, PInvoke.O_AudioStreamErrorCallbackBackend_delete)
        {
            gcHandle = GCHandle.Alloc(this);
            PInvoke.O_AudioStreamErrorCallbackBackend_setManagedCallbackInstanceGCHandle(NativePointer, GCHandle.ToIntPtr(gcHandle));
        }

        public override void Dispose()
        {
            if (disposed)
                return;
            gcHandle.Free();
            base.Dispose();
        }
        
        //Return true if the stream has been stopped and closed, false if not
        public virtual bool OnError(AudioStream audioStream, Result result)
        {
            return false;
        }
        public virtual void OnErrorBeforeClose(AudioStream audioStream, Result result)
        {

        }
        public virtual void OnErrorAfterClose(AudioStream audioStream, Result result)
        {

        }
    }
}
