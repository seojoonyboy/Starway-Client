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
        public enum MOVETYPE
        {
            PROFILE,
            GOODS,
            Points,
            SHOP,
            GOLDDIA,
            MILEAGE
        }
        public enum MOVEXTYPE
        {
            CATRGORY,
            ShopParticle,
            icon,
        }
        public enum SCENETYPE
        {
            SCENE,
            POPUPFADE,
            POPUPAPPEAR
        }

        // MoveY
        public delegate void MoveYComplete();
        public static MoveYComplete moveYCallback { private set; get; }

        public static Sequence[] moveYSequence = new Sequence[6];

        // MoveX
        public delegate void MoveXComplete();
        public static MoveXComplete moveXCallback { private set; get; }

        public static Sequence changeEffectSequence;
        public static Sequence shopParticleEffectSequence;
        public static Sequence iconSequence;

        // Fade
        public delegate void SceneMoveComplete();
        public static SceneMoveComplete sceneMoveCallback { private set; get; }

        public delegate void ScreenEffectComplete();
        public static ScreenEffectComplete screenEffectCallback { private set; get; }

        public delegate void PopUpComplete();
        public static PopUpComplete popupCallback { private set; get; }

        public static Sequence sceneChangeSequence;
        public static Sequence popupFadeSequence;

        //
        public static Sequence popupSequence;


        public static void MoveYEffect(MOVETYPE moveType, GameObject icon, float startPos = 0.0f, float returnPos = 0.0f, 
            string index = "", int GoldDiaNum = 0, MoveYComplete callback = null)
        {
            if(SceneController.currentSceneSceneId == SceneController.Scene.InGame) return;

            moveYCallback = callback;

            switch (moveType)
            {
                case MOVETYPE.SHOP:
                    moveYSequence[0].SetId("Shop");
                    int i = index.ToInt32();
                    moveYSequence[0] = DOTween.Sequence()
                    .Append(icon.GetComponent<CanvasGroup>().DOFade(1, 0.5f).From(0))
                    .Join(icon.transform.DOLocalMoveY(-500 * i, 0.5f).From(false, true).SetEase(Ease.OutExpo)).OnComplete(() =>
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

        public static void MoveXEffect(MOVEXTYPE movexType,GameObject icon, float startPos=0.0f, float returnPos=0.0f,
                float iconSpeed = 0.5f, float scaleSpeed = 1.0f, float fadeSpeed = 1.0f, MoveXComplete callback = null)
        {
            moveXCallback = callback;
            switch (movexType)
            {
                case MOVEXTYPE.CATRGORY:
                    changeEffectSequence.SetId("Category");

                    changeEffectSequence = DOTween.Sequence()
                            .Append(icon.transform.DOScaleX(1, 0.5f).From(0).SetEase(Ease.OutBounce).OnComplete(() =>
                            //.Join(icon.transform.DOShakeScale(0.5).OnComplete(()=>
                            {
                                DOTween.Kill("Category");
                            }));
                    break;
                case MOVEXTYPE.ShopParticle:
                    icon.SetActive(true);
                    shopParticleEffectSequence.SetId("ShopParticle");

                    shopParticleEffectSequence = DOTween.Sequence()
                            .Append(icon.transform.DOShakeScale(1f).SetEase(Ease.OutBounce))
                            .Join(icon.GetComponent<CanvasGroup>().DOFade(0, 1).From(1).OnComplete(() =>
                            //.Join(icon.transform.DOShakeScale(0.5).OnComplete(()=>
                            {
                                DOTween.Kill("ShopParticle");
                                icon.SetActive(false);
                            }));
                    break;
                case MOVEXTYPE.icon:
                    iconSequence.SetId("icon");

                    iconSequence = DOTween.Sequence()
                        .Append(icon.transform.DOLocalMoveX(returnPos, iconSpeed).From(startPos, false))
                        .Join(icon.transform.DOScale(1, scaleSpeed).From(0).SetEase(Ease.OutBounce))
                        .Join(icon.GetComponent<CanvasGroup>().DOFade(1, fadeSpeed).From(0).OnComplete(() =>
                        {
                            DOTween.Kill("icon");
                        }));
                    break;
            }
        }

        public static void ScreenChangeEffect(SCENETYPE sceneType,float duration=1.0f, GameObject image = null,float endValue=0.0f,float surviveTime=0.5f, ScreenEffectComplete callback=null)
        {
            screenEffectCallback = callback;
            switch (sceneType)
            {
                case SCENETYPE.SCENE:
                    sceneChangeSequence.SetId("sceneChange");
                    GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor = 1.0f;

                    sceneChangeSequence.Rewind();

                    sceneChangeSequence = DOTween.Sequence()
                        .Append(DOTween.To(() => GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor,
                    x => GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor = x,
                    endValue, duration + surviveTime).OnComplete(() =>
                    { sceneChangeSequence.Kill(); }
                    ));
                    break;
                case SCENETYPE.POPUPFADE:
                    popupFadeSequence.SetId("popupFade");
                    image.GetComponent<UITransitionEffect>().effectFactor = 1.0f;

                    popupFadeSequence.Rewind();

                    popupFadeSequence = DOTween.Sequence()
                        .Append(DOTween.To(() => image.GetComponent<UITransitionEffect>().effectFactor,
                    x => image.GetComponent<UITransitionEffect>().effectFactor = x,
                    endValue, duration).OnComplete(() =>
                    { DOTween.Kill("popupFade"); }
                    ));
                    break;
                case SCENETYPE.POPUPAPPEAR:
                    popupSequence.SetId("popupAppear");

                    popupSequence = DOTween.Sequence().OnStart(() =>
                    {
                        image.GetComponent<CanvasGroup>().alpha = 0;
                        image.transform.localScale = new Vector3(1, 0.4f, 1);
                        image.transform.localPosition = Vector3.back * 3;
                    })
                    .Join(image.transform.DOMoveZ(1, .1f)).SetEase(Ease.InBack)
                    .Join(image.GetComponent<CanvasGroup>().DOFade(1, .5f))
                    .Join(image.transform.DOScaleY(1, .3f).SetEase(Ease.InOutQuad))
                    .SetDelay(.1f).OnComplete(() => { DOTween.Kill("popupAppear"); });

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
                    break;
            }
        }

        public static void SceneMoveEffect(SceneController.Scene scene, float duration, SceneMoveComplete callback = null)
        {
            switch (scene)
            {
                case SceneController.Scene.ArtBook:
                    sceneMoveCallback = callback;
                    ScreenChangeEffect(SCENETYPE.SCENE,duration);
                    break;
                case SceneController.Scene.MyCard:
                    sceneMoveCallback = callback;
                    ScreenChangeEffect(SCENETYPE.SCENE, duration);
                    break;
                case SceneController.Scene.Lobby:
                    sceneMoveCallback = callback;
                    ScreenChangeEffect(SCENETYPE.SCENE, duration);
                    break;
                case SceneController.Scene.Shop:
                    sceneMoveCallback = callback;
                    ScreenChangeEffect(SCENETYPE.SCENE, duration);
                    break;
                case SceneController.Scene.SelectCard:
                    sceneMoveCallback = callback;
                    ScreenChangeEffect(SCENETYPE.SCENE, duration);
                    break;
            }
        }
    }
}
