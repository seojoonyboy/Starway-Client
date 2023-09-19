using Oboe.Stream;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Oboe.Stream
{
    class DefaultErrorHandler : AudioStreamErrorCallback
    {
        public override bool OnError(AudioStream audioStream, Result result)
        {
            Debug.LogError($"OboeUnity AudioStreamErrorCallback OnError {result}");
            return false;
        }
        public override void OnErrorBeforeClose(AudioStream audioStream, Result result)
        {
            Debug.LogError($"OboeUnity AudioStreamErrorCallback OnErrorBeforeClose {result}");
        }
        public override void OnErrorAfterClose(AudioStream audioStream, Result result)
        {
            Debug.LogError($"OboeUnity AudioStreamErrorCallback OnErrorAfterClose {result}");
        }
    }
}
