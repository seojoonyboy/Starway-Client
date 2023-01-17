using BestHTTP.Extensions;
using Coffee.UIEffects;
using com.snowballs.SWHJ.client.model;
using DG.Tweening;
using UnityEngine;
using Sequence = DG.Tweening.Sequence;

namespace Assets.Scripts.Particle
{
    public class MoveEffect : MonoBehaviour
    {
        public delegate void IconComplete();
        private static IconComplete iconComplete;

        public delegate void PopupFadeComplete();
        private static PopupFadeComplete popupFadeComplete;
        
        public delegate void PopupAppearComplete();
        private static PopupAppearComplete popupAppearComplete;

        public delegate void SceneEffectComplete();
        private static SceneEffectComplete sceneEffectComplete;
        
        public delegate void ShopEffectComplete();
        private static ShopEffectComplete shopEffectComplete;
        
        public delegate void GoodsAppearComplete();
        private static GoodsAppearComplete goodsAppearComplete;
        
        public enum MOVETYPE
        {
            Profile,
            Goods,
            Shop,
            GoldDia,
            Mileage,
        }
        
        public static void ShopEffect(MOVETYPE moveType,GameObject icon,string index,ShopEffectComplete callback = null)
        {
            if(SceneController.currentSceneSceneId == SceneController.Scene.InGame) return;
            
            shopEffectComplete = callback;
            
            var shopItemAppear= new Sequence[Constant.iThree];
            var endValue = moveType == MOVETYPE.Shop ? -500.0f : -300.0f;
            var dur = moveType == MOVETYPE.Shop ? 0.5f : 1.0f;
            var num = moveType == MOVETYPE.Shop ? Constant.iZero : Constant.iOne;
            
            string[] nameArr ={
                "Shop",
                "GoldDia",
                "Mileage"
            } ; 
            
            if (moveType == MOVETYPE.Mileage)
            {
                num = Constant.iTwo;
            }
            
            var i = index.ToInt32();
            shopItemAppear[num] = DOTween.Sequence()
                .SetAutoKill(false)
                .Append(icon.GetComponent<CanvasGroup>().DOFade(Constant.one, dur).From(Constant.zero))
                .Join(icon.transform.DOLocalMoveY(endValue * i, Constant.one).From(false, true).SetEase(Ease.OutExpo)).OnComplete(() =>
                {
                    DOTween.Kill(nameArr[num]);
                });
            shopItemAppear[num].SetId(nameArr[num]);
        }
        
        public static void GoodsViewEffect(MOVETYPE moveType,GameObject icon,float startPos,float returnPos,GoodsAppearComplete callback = null)
        {
            if(SceneController.currentSceneSceneId == SceneController.Scene.InGame) return;
            
            goodsAppearComplete = callback;
            
            const float downDuration = 0.1f;
            const float upDuration = 0.5f;
            
            var goodsViewAppear= new Sequence[Constant.iTwo];
            var num =moveType == MOVETYPE.Goods ? Constant.iZero : Constant.iOne;
            
            string[] nameArr ={
                "Goods",
                "Profile",
            }; 
            
            if (moveType == MOVETYPE.Goods)
            {
                goodsViewAppear[num] = DOTween.Sequence()
                    .Append(icon.transform.DOLocalMoveY(startPos, downDuration).From(true))
                    .Join(icon.GetComponent<CanvasGroup>().DOFade(Constant.one, Constant.one).From(Constant.zero).OnComplete(() =>
                    {
                    DOTween.Kill(nameArr[num]);
                    }));
                goodsViewAppear[num].SetId(nameArr[num]);
            }
            else
            {
                goodsViewAppear[num] = DOTween.Sequence()
                    .Append(icon.transform.DOLocalMoveY(returnPos, upDuration).From(startPos,false))
                    .Join(icon.GetComponent<CanvasGroup>().DOFade(Constant.one, Constant.one).From(Constant.zero).OnComplete(() => 
                    {
                        DOTween.Kill(nameArr[num]);
                    }));
                goodsViewAppear[num].SetId(nameArr[num]);
            }
        }
        
        public static void IconMoveEffect(GameObject icon, float startPos, float returnPos, IconComplete callback = null)
        {
            iconComplete = callback;
            
            const float speed = 0.5f;

            var iconSequence = DOTween.Sequence()
                .Append(icon.transform.DOLocalMoveX(returnPos, speed).From(startPos, false))
                .Join(icon.transform.DOScale(Constant.one, Constant.one).From(Constant.zero).SetEase(Ease.OutBounce))
                .Join(icon.GetComponent<CanvasGroup>().DOFade(Constant.one, Constant.one).From(Constant.zero).OnComplete(() =>
                {
                    DOTween.Kill("icon");
                }));
            iconSequence.SetId("icon");
        }

        public static void SceneChangeEffect(float duration,SceneEffectComplete callback=null)
        {
            sceneEffectComplete = callback;
            
            const float sTime = 0.5f;
            
            GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor = Constant.one;

            var sceneChange = DOTween.Sequence();
            
            sceneChange.Rewind();
            
            sceneChange = DOTween.Sequence()
                .Append(DOTween.To(() => GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor,
                    x => GameSceneResolutionController.instance.WideStretchCanvas.GetComponent<UITransitionEffect>().effectFactor = x,
                    Constant.zero, duration + sTime).OnComplete(() =>
                    {
                        DOTween.Kill("sceneChange");
                    }
                ));
            
            sceneChange.SetId("sceneChange");
        }

        public static void PopupFadeEffect(GameObject image,float duration,PopupFadeComplete callback =null)
        {
            popupFadeComplete = callback;
            
            image.GetComponent<UITransitionEffect>().effectFactor = Constant.one;
            
            var popupFade = DOTween.Sequence();

            popupFade.Rewind();

            popupFade = DOTween.Sequence()
                .Append(DOTween.To(() => image.GetComponent<UITransitionEffect>().effectFactor,
                    x => image.GetComponent<UITransitionEffect>().effectFactor = x,
                    Constant.zero, duration).OnComplete(() =>
                    {
                        DOTween.Kill("popupFade");
                    }
                ));
            popupFade.SetId("popupFade");
        }
        
        public static void PopupAppearEffect(GameObject image,PopupAppearComplete callback =null)
        {
            popupAppearComplete = callback;
            
            const float zDuration = 0.1f;
            const float yDuration = 0.3f;
            const float fadeSpeed = 0.5f;
            
            var popupAppear = DOTween.Sequence().OnStart(() =>
                {
                    image.GetComponent<CanvasGroup>().alpha = Constant.one;
                    image.transform.localScale = new Vector3(Constant.one, 0.4f, Constant.one);
                    image.transform.localPosition = Vector3.back * 3;
                })
                .Join(image.transform.DOMoveZ(Constant.zero, zDuration)).SetEase(Ease.InBack)
                .Join(image.GetComponent<CanvasGroup>().DOFade(Constant.zero, fadeSpeed))
                .Join(image.transform.DOScaleY(Constant.zero, yDuration).SetEase(Ease.InOutQuad))
                .SetDelay(zDuration).OnComplete(() => { DOTween.Kill("popupAppear"); });
            popupAppear.SetId("popupAppear");
        }
    }
}
