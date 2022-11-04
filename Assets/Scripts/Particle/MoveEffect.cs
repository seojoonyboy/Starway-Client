using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;
using Coffee.UIEffects;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.presenter;
using DG.Tweening;
using StansAssets.Foundation.Extensions;
using Unity.VisualScripting;
using UnityEngine;
using static EffectsTest;
using Sequence = DG.Tweening.Sequence;

namespace Assets.Scripts.Particle
{
    public class MoveEffect : MonoBehaviour
    {
        public enum IconDirection
        {
            Right = 300,
            Left = -300,
            Low = 600,
        }

        // SlideMoveEffect
        // 로딩시간이 너무 짧아서 이동 자연스럽게 하기위해 시간 추가
        private const float slideSurviveTime = 0.1f;
        // SceneChangeEffectNumReset
        // 상수지정
        private const float endValue = 0;
        private const float sceneSurviveTime = 1.0f;

        public delegate void SlideMoveXComplete();
        public static SlideMoveXComplete slideMoveXCallback { private set; get; }

        public delegate void SlideMoveYComplete();
        public static SlideMoveYComplete slideMoveYCallback { private set; get; }

        public delegate void IconMoveComplete();
        public static IconMoveComplete iconMoveCallback{ private set; get; }

        public delegate void SceneMoveComplete();
        public static SceneMoveComplete sceneMoveCallback { private set; get; }


        public delegate void CategoryComplete();
        public static CategoryComplete categoryCallback { private set; get; }

        public delegate void PopUpComplete();
        public static PopUpComplete popupCallback { private set; get; }


        public static Sequence iconSequence;
        public static Sequence menuSequence;
        public static Sequence cardSequence;
        public static Sequence sceneChangeSequence;

        public static Sequence changeEffectSequence;
        public static Sequence shopParticleEffectSequence;

        public static Sequence popupSequence;


        public static void SlideMoveXFadeEffect(GameObject icon,GameObject choseObj, SlideMoveXComplete callback=null)
        {
            menuSequence.SetId("Menu");
            slideMoveXCallback = callback;

            menuSequence = DOTween.Sequence()
                    .Append(icon.transform.DOMoveX(choseObj.transform.position.x, LoadingIndicator.instance.survivalTime + slideSurviveTime).SetEase(Ease.Linear))
                    .Join(icon.GetComponent<CanvasGroup>().DOFade(1, 2).From(0).OnComplete(() =>
                    {
                        DOTween.Kill("Menu");
                    }));
        }
        public static void SlideMoveYFadeEffect(Sequence sequence, GameObject icon, float startPos, float returnPos = 0.0f, SlideMoveYComplete callback = null)
        {
            slideMoveYCallback = callback;

            sequence = DOTween.Sequence()
                    .Append(icon.transform.DOLocalMoveY(returnPos, 0.5f).From(startPos, false))
                    .Join(icon.GetComponent<CanvasGroup>().DOFade(1, 1).From(0).OnComplete(() =>
                    {
                        sequence.Kill();
                    }));
        }
        public static void CategotyEffect(GameObject icon, CategoryComplete callback = null)
        {
            changeEffectSequence.SetId("Category");
            categoryCallback = callback;

            changeEffectSequence = DOTween.Sequence()
                    .Append(icon.transform.DOScaleX(1,0.5f).From(0).SetEase(Ease.OutBounce).OnComplete(()=>
                    //.Join(icon.transform.DOShakeScale(0.5).OnComplete(()=>
                    {
                        DOTween.Kill("Category");
                    }));
        }
        // 수정 예정
        public static void ShopParticleEffect(GameObject icon, CategoryComplete callback = null)
        {
            icon.SetActive(true);
            shopParticleEffectSequence.SetId("ShopParticle");
            categoryCallback = callback;

            shopParticleEffectSequence = DOTween.Sequence()
                    .Append(icon.transform.DOShakeScale(1f).SetEase(Ease.OutBounce))
                    .Join(icon.GetComponent<CanvasGroup>().DOFade(0, 1).From(1).OnComplete(() =>
                    //.Join(icon.transform.DOShakeScale(0.5).OnComplete(()=>
                    {
                        DOTween.Kill("ShopParticle");
                        icon.SetActive(false);
                    }));
        }
        public static void GainPointEffect(Sequence sequence, GameObject icon, float startPos, float returnPos = 0.0f, SlideMoveYComplete callback = null)
        {
            // 호출 될때 재시작
            // 정적으로 호출된 변수들은 호출될때 DOTween으로 호출
            sequence.SetId("Point");
            DOTween.Restart("Point");

            icon.SetActive(true);
            slideMoveYCallback = callback;

            sequence = DOTween.Sequence()
                    .Append(icon.transform.DOLocalMoveY(startPos, 0.1f).From(true))
                    .Join(icon.GetComponent<CanvasGroup>().DOFade(1, 2).From(0).OnComplete(() =>
                    {
                        icon.SetActive(false);
                        sequence.Kill();
                    }));
        }
        public static void IconMoveEffect(GameObject icon, IconDirection direction,
            float iconSpeed = 0.5f, float scaleSpeed = 1.0f, float fadeSpeed = 1.0f,
            IconMoveComplete callback = null)
        {
            // Dotween.Kill로 접근할수 있게 id설정
            iconSequence.SetId("icon");
            iconMoveCallback = callback;
            var loc = 0;
            if(direction== IconDirection.Low)
            {
                loc = 300;
            }
            iconSequence = DOTween.Sequence()
                .Append(icon.transform.DOLocalMoveX(loc, iconSpeed).From((float)direction, false))
                .Join(icon.transform.DOScale(1, scaleSpeed).From(0).SetEase(Ease.OutBounce))
                .Join(icon.GetComponent<CanvasGroup>().DOFade(1, fadeSpeed).From(0).OnComplete(()=>
                {
                    DOTween.Kill("icon");
                }));
        }
        public static void SceneMoveEffect(SceneController.Scene scene, float duration, SceneMoveComplete callback = null)
        {
            switch (scene)
            {
                case SceneController.Scene.ArtBook:
                    sceneMoveCallback = callback;
                    SceneMoveEffectNumReset(duration);
                    break;
                case SceneController.Scene.MyCard:
                    sceneMoveCallback = callback;
                    SceneMoveEffectNumReset(duration);
                    break;
                case SceneController.Scene.Lobby:
                    sceneMoveCallback = callback;
                    SceneMoveEffectNumReset(duration);
                    break;
                case SceneController.Scene.Shop:
                    sceneMoveCallback = callback;
                    SceneMoveEffectNumReset(duration);
                    break;
                case SceneController.Scene.SelectCard:
                    sceneMoveCallback = callback;
                    SceneMoveEffectNumReset(duration);
                    break;
            }
        }

        public static void SceneMoveEffectNumReset(float duration)
        {
            sceneChangeSequence.SetId("sceneChange");
            GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor = 1.0f;

            sceneChangeSequence.Rewind();

            sceneChangeSequence = DOTween.Sequence()
                .Append(DOTween.To(() => GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor,
            x => GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor = x,
            endValue, duration+ sceneSurviveTime).OnComplete(() =>
            { sceneChangeSequence.Kill(); }
            ));
        }

        public static void Show(GameObject popupName, PopUpComplete callback = null)
        {
         
            popupSequence.SetId("popup");

            popupCallback = callback;

            popupSequence = DOTween.Sequence().OnStart(() => 
            {
                popupName.GetComponent<CanvasGroup>().alpha = 0;
                popupName.transform.localScale = new Vector3(1, 0.4f, 1);
                popupName.transform.localPosition = Vector3.back * 3;                
            })
            .Join(popupName.transform.DOMoveZ(1, .1f)).SetEase(Ease.InBack)
            .Join(popupName.GetComponent<CanvasGroup>().DOFade(1, .5f))
            .Join(popupName.transform.DOScaleY(1, .3f).SetEase(Ease.InOutQuad))
            .SetDelay(.1f).OnComplete(() =>
            {
                DOTween.Kill("popup");
            });

            //popupSequence = DOTween.Sequence().OnStart(() =>
            //{
            //    //transform.localScale = new Vector3(1, 0, 1);
            //    //transform.localPosition = Vector3.back * 3;
            //    //GetComponent<CanvasGroup>().alpha = 0;
            //    //GetComponent<Material>().SetAlpha(0);

            //})
            //.Append(transform.DOScale(1f, .2f).SetEase(curve))            
            //.Join(transform.DOScaleY(.5f, .2f).SetEase(curve))
            //.Join(transform.DOMoveZ(1, .1f)).SetEase(curve)
            //.Join(transform.DOScaleY(1, .2f).SetEase(curve))
            //.SetDelay(0.2f);
        }

    }
}
