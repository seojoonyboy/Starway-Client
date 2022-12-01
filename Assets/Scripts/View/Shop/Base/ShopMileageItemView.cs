
using Assets.Scripts.Particle;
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
    public class ShopMileageItemView : ShopGoodsItemView
    {

        [SerializeField] private Button button;

        [SerializeField] private GameObject soldOutObj;
        [SerializeField] private TMP_Text soldOutText;

        [SerializeField] private TMP_Text remainingCount;

        [SerializeField] private TMP_Text title;
        [SerializeField] private RawImage itemIcon;
        public class Params : Param
        {
            public string remainingCount;
            public bool isSoldOut;
            public string soldOutText;
            public string title;
            public WWWFile.DownloadPath itemIconPath;
        }


        public void Refresh(Params param)
        {
            base.Refresh(param);
            
            this.remainingCount.text = param.remainingCount;

            if (param.isSoldOut)
            {
                this.button.interactable = false;
                this.soldOutObj.SetActive(true);
                this.soldOutText.text = param.soldOutText;
            }
            else
            {
                this.button.interactable = true;
                this.soldOutObj.SetActive(false);
            }

            this.title.text = param.title;

            this.itemIcon.SetTexture(param.itemIconPath);
        }
    }
}
