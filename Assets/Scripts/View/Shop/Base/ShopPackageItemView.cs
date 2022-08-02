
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
    public class ShopPackageItemView : ShopGoodsItemView
    {

        [SerializeField] private Button detailbutton;

        [SerializeField] private Button buybutton;

        [SerializeField] private GameObject soldOutObj;
        [SerializeField] private TMP_Text soldOutText;

        [SerializeField] private TMP_Text remainingCount;

        [SerializeField] private TMP_Text remainingTime;

        public class Params : Param
        {
            public string remainingCount;
            public bool isSoldOut;
            public string soldOutText;
            public string remainingTime;
        }


        public void Refresh(Params param)
        {
            base.Refresh(param);

            this.remainingCount.text = param.remainingCount;

            this.remainingTime.text = param.remainingTime;

            if (param.isSoldOut)
            {
               this.detailbutton.interactable = this.buybutton.interactable = false;
                this.soldOutObj.SetActive(true);
                this.soldOutText.text = param.soldOutText;
            }
            else
            {
                this.detailbutton.interactable = this.buybutton.interactable = true;
                this.soldOutObj.SetActive(false);
            }



        }
    }
}
