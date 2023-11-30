using System;
using Assets.Scripts.Particle;
using BestHTTP.Extensions;
using Snowballs.Client.Foundation;
using Snowballs.Client.Type;
using DG.Tweening;
using System.Collections;
using Snowballs.Client.Scene;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class ShopGoodsItemView : View
    {
        [SerializeField] private RawImage background;
        [SerializeField] private RawImage bannerImage;

        [SerializeField] private Image payment;

        [SerializeField] private SpriteMulti paymentSprites;

        [SerializeField] private TMP_Text count;
        [SerializeField] private TMP_Text bonus;

        [SerializeField] private TMP_Text price;
        [SerializeField] private TMP_Text doubleText;

        private Param param;
        
        public class Param
        {
            public WWWFile.DownloadPath background;
            public WWWFile.DownloadPath bannerImage;
            
            public PaymentItem payment;
            public string price;

            public string count;
            public string bouns;
            
            public string doubleLocale;

            public Action<Param, GameObject> onClickToPurchase;
        }


        public void Refresh(Param param)
        {
            this.param = param;
            
            if(ShopScene.shopCheck)
                StartCoroutine(WaitEffect(param));

            if (param.doubleLocale != null && this.doubleText!=null)
            {
                this.doubleText.text = param.doubleLocale;
            }
            
            if (this.background != null)
            {
                this.background.SetTexture(param.background, true);
            }

            if (this.bannerImage != null)
            {
                this.bannerImage.SetTexture(param.bannerImage, true);
            }

            if (param.payment == PaymentItem.None)
            {
                this.payment.gameObject.SetActive(false);
            }
            else
            {
                this.payment.gameObject.SetActive(true);
                this.payment.sprite = this.paymentSprites.GetSprite((int)param.payment);
            }

            this.price.text = param.price;

            if(this.count != null)
                this.count.text = param.count;

            if (this.bonus != null)
                this.bonus.text = param.bouns;


            if(string.IsNullOrEmpty(param.bouns))
            {
                if (this.bonus != null)
                    this.bonus.gameObject.SetActive(false);
            }
            else
            {
                if (this.bonus != null)
                    this.bonus.gameObject.SetActive(true);
            }
        }

        public void OnClickToBuy()
        {
            this.param.onClickToPurchase?.Invoke(param, gameObject);
        }
        
        IEnumerator WaitEffect(Param p)
        {
            DOTween.Init();
            DOTween.Rewind("GoldDia");
            DOTween.Rewind("Mileage");
            yield return null;
            
            if(p.payment==PaymentItem.None)
            {
                int i = this.gameObject.name.ToInt32();
                i = i + 6;
                MoveEffect.ShopEffect(MoveEffect.MOVETYPE.GoldDia, this.gameObject, i.ToString());
            }
            else if (p.payment == PaymentItem.Mileage)
            {
                var obj = this.gameObject;
                MoveEffect.ShopEffect(MoveEffect.MOVETYPE.Mileage, obj, obj.name);
            }
            else
            {
                var obj = this.gameObject;
                MoveEffect.ShopEffect(MoveEffect.MOVETYPE.GoldDia, obj, obj.name);
            }
        }
        public virtual void Refresh() { }
    }
}
