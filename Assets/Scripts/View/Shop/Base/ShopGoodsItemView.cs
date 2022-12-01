
using System;
using Assets.Scripts.Particle;
using BestHTTP.Extensions;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.view
{
    public class ShopGoodsItemView : View
    {
        [SerializeField] protected RawImage background;
        [SerializeField] private RawImage bannerImage;

        [SerializeField] private Image payment;

        [SerializeField] private SpriteMulti paymentSprites;

        [SerializeField] private TMP_Text count;
        [SerializeField] private TMP_Text bonus;

        [SerializeField] private TMP_Text price;

        private Param param;
        
        public class Param
        {
            public WWWFile.DownloadPath background;
            public WWWFile.DownloadPath bannerImage;
            
            public PaymentItem payment;
            public string price;

            public string count;
            public string bouns;

            public Action<Param, GameObject> onClickToPurchase;
        }


        public void Refresh(Param param)
        {
            this.param = param;
            if(ShopView.shopCheck)
                StartCoroutine(WaitEffect(param));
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
                MoveEffect.MoveYEffect(MoveEffect.MOVETYPE.GOLDDIA, this.gameObject, 0, 0, i.ToString());
            }
            else if(p.payment==PaymentItem.Mileage)
            {
                MoveEffect.MoveYEffect(MoveEffect.MOVETYPE.MILEAGE, this.gameObject, 0, 0, this.gameObject.name);
            }
            else
                MoveEffect.MoveYEffect(MoveEffect.MOVETYPE.GOLDDIA, this.gameObject, 0, 0, this.gameObject.name);
        }
        public virtual void Refresh() { }
    }
}
