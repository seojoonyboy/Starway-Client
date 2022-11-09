using BestHTTP.Extensions;
using Coffee.UIEffects;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using DG.Tweening;
using UnityEngine;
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
            Rank = -600
        }
        public enum MOVETYPE
        {
            PROFILE,
            GOODS,
            Points,
            SHOP,
            GOLDDIA,
            MILEAGE
        }

        // SlideMoveEffect
        // 로딩시간이 너무 짧아서 이동 자연스럽게 하기위해 시간 추가
        private const float slideSurviveTime = 0.1f;
        // SceneChangeEffectNumReset
        // 상수지정
        private const float endValue = 0;
        private const float sceneSurviveTime = 0.5f;

        public delegate void MenuIconMoveComplete();
        public static MenuIconMoveComplete menuIconMoveCallback { private set; get; }

        public delegate void MoveYComplete();
        public static MoveYComplete moveYCallback { private set; get; }

        public delegate void IconMoveComplete();
        public static IconMoveComplete iconMoveCallback{ private set; get; }

        public delegate void SceneMoveComplete();
        public static SceneMoveComplete sceneMoveCallback { private set; get; }


        public delegate void CategoryComplete();
        public static CategoryComplete categoryCallback { private set; get; }

        public delegate void PopUpComplete();
        public static PopUpComplete popupCallback { private set; get; }


        public static Sequence menuSequence;
        public static Sequence[] moveYSequence = new Sequence[6];

        public static Sequence iconSequence;
        public static Sequence cardSequence;
        public static Sequence sceneChangeSequence;

        public static Sequence changeEffectSequence;
        public static Sequence shopParticleEffectSequence;

        public static Sequence popupSequence;
        public static Sequence popupFadeSequence;


        public static void MenuIconMoveEffect(GameObject icon,GameObject choseObj, MenuIconMoveComplete callback =null)
        {
            menuSequence.SetId("Menu");
            menuIconMoveCallback = callback;

            menuSequence = DOTween.Sequence()
                    .Append(icon.transform.DOMoveX(choseObj.transform.position.x, LoadingIndicator.instance.survivalTime + slideSurviveTime).SetEase(Ease.Linear))
                    .Join(icon.GetComponent<CanvasGroup>().DOFade(1, 2).From(0).OnComplete(() =>
                    {
                        DOTween.Kill("Menu");
                    }));
        }

        public static void MoveYEffect(MOVETYPE moveType, GameObject icon, float startPos = 0.0f, float returnPos = 0.0f, string index = "", int GoldDiaNum = 0, MoveYComplete callback = null)
        {
            if(SceneController.currentSceneSceneId == SceneController.Scene.InGame) return;

            moveYCallback = callback;

            switch (moveType)
            {
                case MOVETYPE.SHOP:
                    moveYSequence[0].SetId("Shop");
                    int i = index.ToInt32();
                    moveYSequence[0] = DOTween.Sequence()
                    .Append(icon.GetComponent<CanvasGroup>().DOFade(1, 1).From(0))
                    .Join(icon.transform.DOLocalMoveY(-500 * i, 1).From(false, true).SetEase(Ease.OutExpo)).OnComplete(() =>
                    {
                        //DOTween.Kill("Shop");
                    });
                    break;
                case MOVETYPE.GOLDDIA:
                    moveYSequence[1].SetId("GoldDia");
                    i = index.ToInt32();
                    moveYSequence[1] = DOTween.Sequence()
                    .Append(icon.GetComponent<CanvasGroup>().DOFade(1, 1).From(0))
                    .Join(icon.transform.DOLocalMoveY(-300 * i, 1).From(false, true).SetEase(Ease.OutExpo)).OnComplete(() =>
                    {
                        //DOTween.Kill("GoldDia");
                    });
                    break;
                case MOVETYPE.MILEAGE:
                    moveYSequence[2].SetId("Mileage");
                    i = index.ToInt32();
                    moveYSequence[2] = DOTween.Sequence()
                    .Append(icon.GetComponent<CanvasGroup>().DOFade(1, 1).From(0))
                    .Join(icon.transform.DOLocalMoveY(-300 * i, 1).From(false, true).SetEase(Ease.OutExpo)).OnComplete(() =>
                    {
                        //DOTween.Kill("Mileage");
                    });
                    break;
                case MOVETYPE.GOODS:
                    moveYSequence[3].SetId("Goods");
                    icon.SetActive(true);
                    moveYSequence[3] = DOTween.Sequence()
                    .Append(icon.transform.DOLocalMoveY(startPos, 0.1f).From(true))
                    .Join(icon.GetComponent<CanvasGroup>().DOFade(1, 1).From(0).OnComplete(() =>
                    {
                        DOTween.Kill("Goods");
                    }));
                    break;
                case MOVETYPE.Points:
                    moveYSequence[4].SetId("Points");
                    icon.SetActive(true);
                    moveYSequence[4] = DOTween.Sequence()
                    .Append(icon.transform.DOLocalMoveY(startPos, 0.1f).From(true))
                    .Join(icon.GetComponent<CanvasGroup>().DOFade(0, 2).From(1).OnComplete(() =>
                    {
                        DOTween.Kill("Points");
                        GameStorage.PlayerStorage.StageClearGoldCount = 0;
                    }));
                    break;
                default:
                    moveYSequence[5].SetId("default");
                    moveYSequence[5] = DOTween.Sequence()
                    .Append(icon.transform.DOLocalMoveY(returnPos, 0.5f).From(startPos, false))
                    .Join(icon.GetComponent<CanvasGroup>().DOFade(1, 1).From(0).OnComplete(() =>
                    {
                        DOTween.Kill("default");
                    }));
                    break;
            }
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
                loc = 500;
            }
            if (direction == IconDirection.Rank)
            {
                loc = -500;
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
        public static void PopupFadeEffect(GameObject image,float duration)
        {
            popupFadeSequence.SetId("popupFade");
            image.GetComponent<UITransitionEffect>().effectFactor = 1.0f;

            popupFadeSequence.Rewind();

            popupFadeSequence = DOTween.Sequence()
                .Append(DOTween.To(() => image.GetComponent<UITransitionEffect>().effectFactor,
            x => image.GetComponent<UITransitionEffect>().effectFactor = x,
            endValue, duration ).OnComplete(() =>
            { DOTween.Kill("popupFade"); }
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
            .SetDelay(.1f).OnComplete(() => { DOTween.Kill("popup"); });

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
            //.SetDelay(0.2f);        }
        }
    }
}
