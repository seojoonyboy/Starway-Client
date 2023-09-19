using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Oboe.Stream
{
    public static class OboeManager
    {
        public static void Initialize()
        {
            PInvoke.O_AudioStreamCallbackBackend_initialize(
#if ENABLE_MONO
                ScriptBackend.Mono,
#elif ENABLE_IL2CPP
                ScriptBackend.IL2CPP,
#endif
                PInvoke.OnAudioDataCallback,
                 PInvoke.OnErrorBeforeCloseCallback,
                 PInvoke.OnErrorAfterCloseCallback,
                 PInvoke.OnErrorCallback);
        }
    }
}
