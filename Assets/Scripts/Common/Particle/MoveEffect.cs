using BestHTTP.Extensions;
using Coffee.UIEffects;
using Snowballs.Client.Model;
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
            
            var shopItemAppear= new Sequence[3];
            var shopItemFade= new Sequence[1];
            var endValue = moveType == MOVETYPE.Shop ? -500.0f : -300.0f;
            var dur = moveType == MOVETYPE.Shop ? 0.5f : 1.0f;
            var num = moveType switch
            {
                MOVETYPE.Shop => 0,
                MOVETYPE.Mileage => 2,
                _ => 1
            };
            
            string[] nameArr ={
                "Shop",
                "GoldDia",
                "Mileage",
                "Fade"
            } ; 
            
            var i = index.ToInt32();
            shopItemAppear[num] = DOTween.Sequence()
                .SetAutoKill(false)
                .Join(icon.transform.DOLocalMoveY(endValue * i, Constant.one).From(false, true).SetEase(Ease.OutExpo)).OnComplete(() =>
                {
                    DOTween.Kill(nameArr[num]);
                });

            if (icon.GetComponent<CanvasGroup>() != null)
            {
                shopItemFade[0] = DOTween.Sequence().Append(icon.GetComponent<CanvasGroup>().DOFade(1, dur).From(0));
            }

            shopItemAppear[num].SetId(nameArr[num]);
            shopItemFade[0].SetId(nameArr[3]);
            
            callback?.Invoke();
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

            Sequence sequence = DOTween.Sequence();
            
            sequence
                .Append(icon.transform.DOLocalMoveX(returnPos, speed).From(startPos, false))
                .Join(icon.transform.DOScale(Constant.one, Constant.one).From(Constant.zero).SetEase(Ease.OutBounce))
                .Join(icon.GetComponent<CanvasGroup>().DOFade(Constant.one, Constant.one).From(Constant.zero).OnComplete(() =>
                {
                    sequence.Kill();
                }));
            sequence.SetId("icon");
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
                    image.GetComponent<CanvasGroup>().alpha = Constant.zero;
                    image.transform.localScale = new Vector3(Constant.one, 0.4f, Constant.one);
                    image.transform.localPosition = Vector3.back * 3;
                })
                .Join(image.transform.DOMoveZ(Constant.one, zDuration)).SetEase(Ease.InBack)
                .Join(image.GetComponent<CanvasGroup>().DOFade(Constant.one, fadeSpeed))
                .Join(image.transform.DOScaleY(Constant.one, yDuration).SetEase(Ease.InOutQuad))
                .SetDelay(zDuration).OnComplete(() => { DOTween.Kill("popupAppear"); });
            popupAppear.SetId("popupAppear");
        }
    }
}
