using Coffee.UIEffects;
using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.Controller.Scene.SceneChange
{
    public class SceneChange
    {
        private const float endValue = 0;

        public static void SceneChangeEffect(SceneController.Scene scene,float duration)
        {
            DOTween.To(() => GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor,
                x => GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor = x,
                endValue, duration);
        }
        public static void SceneChangeEffectNumReset()
        {
            GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor = 1.0f;
        }
    }
}
