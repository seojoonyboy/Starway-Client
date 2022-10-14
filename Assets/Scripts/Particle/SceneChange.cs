using Coffee.UIEffects;
using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;

namespace Assets.Scripts.Controller.Scene.SceneChange
{
    public class SceneChange
    {
        private const float endValue = 0;

        public delegate void SceneChangeComplete();
        public static SceneChangeComplete sceneChangeCallback { private set; get; }


        public static void SceneChangeEffect(SceneController.Scene scene,float duration, SceneChangeComplete callback = null)
        {
            sceneChangeCallback = callback;

            DOTween.To(() => GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor,
                x => GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor = x,
                endValue, duration);
        }
        public static void SceneChangeEffectNumReset()
        {
            DOTween.RewindAll();
            GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor = 1.0f;
        }
    }
}
