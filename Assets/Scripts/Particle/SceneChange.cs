using Assets.Scripts.Particle;
using Coffee.UIEffects;
using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Unity.VisualScripting;
using Sequence = DG.Tweening.Sequence;

namespace Assets.Scripts.Controller.Scene.SceneChange
{
    public class SceneChange
    {
        private const float endValue = 0;

        public delegate void SceneChangeComplete();
        public static SceneChangeComplete sceneChangeCallback { private set; get; }

        public static DG.Tweening.Sequence scencChangeSequence;
        // 씬이 넘어갈때 UITransitionEffect의 0~1로 변하는 시간 값을 설정
        // 씬 마다 특이사항이 없다면 하나로 통일
        public static void SceneChangeEffect(SceneController.Scene scene, float duration, SceneChangeComplete callback = null)
        {
            switch (scene)
            {
                case SceneController.Scene.ArtBook:
                    sceneChangeCallback = callback;
                    SceneChangeEffectNumReset(duration);
                    break;
                case SceneController.Scene.MyCard:
                    sceneChangeCallback = callback;
                    SceneChangeEffectNumReset(duration);
                    break;
                case SceneController.Scene.Lobby:
                    sceneChangeCallback = callback;
                    SceneChangeEffectNumReset(duration);
                    break;
                case SceneController.Scene.Shop:
                    sceneChangeCallback = callback;
                    SceneChangeEffectNumReset(duration);
                    break;
                case SceneController.Scene.SelectCard:
                    sceneChangeCallback = callback;
                    SceneChangeEffectNumReset(duration);
                    break;
            }
        }
        // 씬이 넘어갈때마다 초기화
        // 빠르게 씬을 넘어갈때 끊김없이 하기위해
        public static void SceneChangeEffectNumReset(float duration)
        {
            scencChangeSequence.SetId("sceneChange");
            GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor = 1.0f;

            scencChangeSequence.Rewind();

            scencChangeSequence = DOTween.Sequence()
                .Append(DOTween.To(() => GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor,
            x => GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor = x,
            endValue, duration).OnComplete(() =>
            { scencChangeSequence.Kill(); }
            ));
        }
    }
}
