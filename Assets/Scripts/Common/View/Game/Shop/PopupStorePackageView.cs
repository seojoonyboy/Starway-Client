using System;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.Foundation;
using Snowballs.Client.Model;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View.PopupStorePopup
{
    public class PopupStorePackageView : MonoBehaviour
    {
        [SerializeField] private RawImage background;
        [SerializeField] private Transform rewardItemsParent;           //보상 이미지 표시 영역 (부모)
        [SerializeField] private GameObject rewardItemViewPoolObj;      //보상 영역 Pool Object
        
        public PopupStoreStorage.PopupStoreData popUpStoreData;
        public PopUpStoreType popUpStoreTypeData;

        private OnClickParams onClickParams;
        private Action<OnClickParams> onClickAction;

        [SerializeField] private RectTransform rewardsViewRect;
        [SerializeField] private HorizontalLayoutGroup rewardsViewHorizontalLayoutGroup;
        
        public class Params
        {
            public PopupStoreStorage.PopupStoreData popupStoreData;
            public Action<OnClickParams> onClickAction;
        }

        public class OnClickParams
        {
            public PopUpStore selectedPopupStoreData;

            public OnClickParams(PopUpStore popUpStore)
            {
                this.selectedPopupStoreData = popUpStore;
            }
        }

        public void OnRefresh(PopupStorePackageView.Params p)
        {
            this.popUpStoreData = p.popupStoreData;
            
            var popupStoreType = p.popupStoreData.StoreData.GetPopUpStoreTypeByPopUpType();
            this.popUpStoreTypeData = popupStoreType;
            
            this.RefreshBannerImage(this.popUpStoreData.StoreData.BannerImage);

            this.onClickParams = new OnClickParams(this.popUpStoreData.StoreData);
            this.onClickAction = p.onClickAction;

            var storeBundles = this.popUpStoreData.StoreData.GetPopUpStoreBundle();
            this.RefreshRewardItems(storeBundles);
        }

        private void RefreshRewardItems(List<PackageBundle> storeBundles)
        {
            foreach (Transform reward in this.rewardItemsParent) { Destroy(reward.gameObject); }

            if (storeBundles.Count > 5)
            {
                this.rewardsViewRect.pivot = new Vector2(0, 0.5f);
                this.rewardsViewHorizontalLayoutGroup.childAlignment = TextAnchor.MiddleLeft;
                this.rewardsViewHorizontalLayoutGroup.padding.left = 80;
            }
            else
            {
                this.rewardsViewRect.pivot = new Vector2(0.5f, 0.5f);
                this.rewardsViewHorizontalLayoutGroup.childAlignment = TextAnchor.MiddleCenter;
                this.rewardsViewHorizontalLayoutGroup.padding.left = 15;
            }
            
            foreach (PackageBundle storeBundle in storeBundles)
            {
                ItemProduction itemProduction = storeBundle.GetItemProductionByItem();
                if(itemProduction == null) continue;
                
                int itemResourceCode = itemProduction.IconImage;
                ItemResource itemResource = SBDataSheet.Instance.ItemResource[itemResourceCode];
                WWWFile.DownloadPath texturePath = TextureController.GetTexturePath(itemResource);

                GameObject rewardViewObj = Instantiate(this.rewardItemViewPoolObj, this.rewardItemsParent);
                rewardViewObj.SetActive(true);
                PopupStorePackageRewardView rewardView = rewardViewObj.GetComponent<PopupStorePackageRewardView>();
                rewardView.OnRefresh(texturePath, storeBundle.Quantity);
            }
        }

        private void RefreshBannerImage(Int32 storeResourceCode)
        {
            var storeResource = SBDataSheet.Instance.StoreResource[storeResourceCode];
            var storeResourcePath = LocaleController.GetStoreResourceLocalePath(storeResource);
            WWWFile.DownloadPath storeResourceDownloadPath =
                new WWWFile.DownloadPath(
                    WWWFile.TYPE.Bytes, 
                    String.Empty, 
                    storeResourcePath
                );

            this.background.SetTexture(storeResourceDownloadPath);
            
            PackageItemView packageItemView = GetComponent<PackageItemView>();
        }

        public void OnClickPackageDetailButton()
        {
            this.onClickAction?.Invoke(this.onClickParams);
        }

        IEnumerator RemainTimeTask(CancellableSignal signal, DateTime endAt)
        {
            var wfef = new WaitForEndOfFrame();

            DateTime now;
            TimeSpan remainingTime;
            
            bool isPassEndTaskCalled = false;
            do
            {
                now = SBTime.Instance.ServerTime;

                if (now <= endAt)
                {
                    remainingTime = endAt - now;
                    this.UpdateRemainTimeUI(remainingTime);
                }
                else
                {
                    var lastTerm = now - endAt;
                    
                    //하루 유예기간
                    if (lastTerm.TotalSeconds <= 0)
                    {
                        this.OnEndTime();
                    }
                }
                yield return wfef;
                if (CancellableSignal.IsCanceled(signal)) { yield break; }
            }
            while (now <= endAt);
        }

        private void UpdateRemainTimeUI(TimeSpan timeSpan)
        {
            //DateTime dt = new DateTime() + timeSpan;
            //this.remainTimeText.text = dt.ToString("HH:mm:ss");
        }
        
        private void OnEndTime()
        {
            
        }
    }
}
