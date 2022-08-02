
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.view
{
    public class ShopGoodsItemView : View
    {
        [SerializeField] private RawImage background;

        [SerializeField] private Image payment;

        [SerializeField] private SpriteMulti paymentSprites;

        [SerializeField] private TMP_Text count;
        [SerializeField] private TMP_Text bonus;

        [SerializeField] private TMP_Text price;
        public class Param
        {
            public WWWFile.DownloadPath background;
            public PaymentItem payment;
            public string price;

            public string count;
            public string bouns;
        }


        public void Refresh(Param param)
        {
            if (this.background != null)
            {
                this.background.SetTexture(param.background, true);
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
        public virtual void Refresh() { }
    }
}
