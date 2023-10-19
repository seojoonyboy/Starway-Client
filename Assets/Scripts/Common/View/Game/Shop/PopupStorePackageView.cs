using System;
using Snowballs.Client.Foundation;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View.PopupStorePopup
{
    public class PopupStorePackageView : MonoBehaviour
    {
        [SerializeField] private RawImage background;
        
        [SerializeField] private Image payment;

        [SerializeField] private SpriteMulti paymentSprites;

        [SerializeField] private TMP_Text count;

        [SerializeField] private TMP_Text price;

        [SerializeField] private TMP_Text remainingTime;

        [SerializeField] private Button detailButton;
        
        public PopUpStore popUpStoreData;
        public PopUpStoreType popUpStoreTypeData;

        private OnClickParams onClickParams;
        private Action<OnClickParams> onClickAction;
        public class Params
        {
            public PopUpStore popUpStoreData;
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
            this.popUpStoreData = p.popUpStoreData;
            
            var popupStoreType = p.popUpStoreData.GetPopUpStoreTypeByPopUpType();
            this.popUpStoreTypeData = popupStoreType;

            //TODO BannerImage Code에 해당하는 시트 문제 없으면, 변경해야함
            this.RefreshBannerImage(102);
            // this.RefreshBannerImage(this.popUpStoreData.BannerImage);

            this.onClickParams = new OnClickParams(this.popUpStoreData);
            this.onClickAction = p.onClickAction;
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
    }
}
