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
        
        [SerializeField] private TextMeshProUGUI packageNameText;
        [SerializeField] private TextMeshProUGUI subPackageNameText;
        
        [SerializeField] private TextMeshProUGUI remainTimeText;
        [SerializeField] private GameObject timerObj;        

        private int dataIndex = 0;
        public class Params
        {
            public int dataIndex = 0;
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

        public void ToggleTimerObj(bool isVisible)
        {
            this.timerObj.transform.localScale = isVisible ? Vector3.one : Vector3.zero;
        }

        public void OnRefresh(PopupStorePackageView.Params p, AttendanceRewardDescriptionModal modal)
        {
            this.dataIndex = p.dataIndex;
            this.popUpStoreData = p.popupStoreData;
            
            var popupStoreType = p.popupStoreData.StoreData.GetPopUpStoreTypeByPopUpType();
            this.popUpStoreTypeData = popupStoreType;
            
            this.RefreshBannerImage(this.popUpStoreData.StoreData.BannerImage);

            this.onClickParams = new OnClickParams(this.popUpStoreData.StoreData);
            this.onClickAction = p.onClickAction;

            var storeBundles = this.popUpStoreData.StoreData.GetPopUpStoreBundle();
            
            var targetSubHeaderLocale =
                SBDataSheet.Instance.StoreLocale[this.popUpStoreData.StoreData.PopUpDescription];
            var targetSubHeaderLocale2 =
                SBDataSheet.Instance.StoreLocale[this.popUpStoreData.StoreData.PopUpName];
            this.packageNameText.text = LocaleController.GetStoreLocale(targetSubHeaderLocale);
            this.subPackageNameText.text = LocaleController.GetStoreLocale(targetSubHeaderLocale2);
            
            this.RefreshRewardItems(storeBundles, modal);
        }

        private void RefreshRewardItems(List<PackageBundle> storeBundles, AttendanceRewardDescriptionModal descriptionModal)
        {
            foreach (Transform reward in this.rewardItemsParent) { Destroy(reward.gameObject); }

            foreach (PackageBundle storeBundle in storeBundles)
            {
                ItemProduction itemProduction = storeBundle.GetItemProductionByItem();                
                if (itemProduction == null) continue;
                
                int itemResourceCode = itemProduction.IconImage;
                ItemResource itemResource = SBDataSheet.Instance.ItemResource[itemResourceCode];
                WWWFile.DownloadPath texturePath = TextureController.GetTexturePath(itemResource);

                GameObject rewardViewObj = Instantiate(this.rewardItemViewPoolObj, this.rewardItemsParent);
                rewardViewObj.SetActive(true);
                PopupStorePackageRewardView rewardView = rewardViewObj.GetComponent<PopupStorePackageRewardView>();

                var targetNameLocale = SBDataSheet.Instance.ItemLocale[itemProduction.NameLocale];
                var localeName = LocaleController.GetLocale(targetNameLocale);
                
                rewardView.OnRefresh(texturePath, localeName, storeBundle.Quantity, itemProduction, descriptionModal);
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

        public void UpdateRemainTimeUI(TimeSpan remainTime)
        {
            try
            {
                this.remainTimeText.text = remainTime.ToString(@"hh\:mm\:ss");
            }
            catch (ArgumentOutOfRangeException ex) { }
        }                
    }
}
