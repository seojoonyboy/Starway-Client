using Assets.Scripts.Particle;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.view
{
    public class ShopResourcePanelView : ShopSubView
    {

        [SerializeField] private List<ShopGoodsItemView> goldItems;

        [SerializeField] private List<ShopGoodsItemView> diamondItems;

        [SerializeField] private RawImage adImage;

        [SerializeField] private TMP_Text revokeText;

        [SerializeField] private TMP_Text adText;
        public class Param
        {
            public string revoke;
            public string ad;
            public bool isAdAvailable;
            public WWWFile.DownloadPath adImagePath;
            public List<ShopGoodsItemView.Param> goldItemParams;
            public List<ShopGoodsItemView.Param> diamondItemParams;
        }

        public enum EVENT
        {
            Ad,
            Gold,
            Diamond,
        }

        public override void Refresh()
        {
            
            base.Refresh();
      
        }


        public void Refresh(Param param)
        {
            this.revokeText.text = param.revoke;
            this.adText.text = param.ad;

            for (int i = 0; i < goldItems.Count; i++)
            {
                this.goldItems[i].Refresh(param.goldItemParams[i]);
                
            }

            for (int i = 0; i < diamondItems.Count; i++)
            {
                this.diamondItems[i].Refresh(param.diamondItemParams[i]);
            }

            if(param.isAdAvailable)
            {
                this.adImage.gameObject.SetActive(true);
                this.adImage.SetTexture(param.adImagePath, true);
            }
            else
            {
                this.adImage.gameObject.SetActive(false);
            }
        }
        
        public void OnClickAd(GameObject go)
        {
            this.DoEvent(EVENT.Ad, go);
        }

        public void OnClickGold(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Gold, go);
        }

        public void OnClickDiamond(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Diamond, go);
        }
    }
}
