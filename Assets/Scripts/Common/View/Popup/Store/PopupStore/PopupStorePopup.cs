using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Snowballs.Client.Controller.Etc;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.View.PopupStorePopup;
using Snowballs.Sheets;
using UnityEngine;

using Snowballs.Sheets.Data;
using Snowballs.Util;
using SuperScrollView;
using TMPro;
using UnityEngine.UI;

public class PopupStorePopup : Popup
{
    [SerializeField] 
    private PopupStorePackageView packageItemView;

    [SerializeField] 
    private TextMeshProUGUI packageNameText;
    
    [SerializeField] 
    private TextMeshProUGUI remainTimeText;

    [SerializeField] 
    private LoopListView2 loopListView;

    private List<StoreStorage.PopupStoreData> availablePopupStoreList;

    [SerializeField]
    private GameObject leftArrowObj;
    
    [SerializeField] 
    private GameObject rightArrowObj;

    [SerializeField] 
    private PaginationDotController paginationDotController;

    [Space(10)] 
    [SerializeField] private GameObject purchaseButton;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI remainCountText;
    [SerializeField] private RawImage paymentIconImage;
    [SerializeField] private Texture2D emptyIconImage;
    
    private int selectedIndex = 0;
    
    public new class Params : Popup.Params
    {
        public WWWFile.DownloadPath bannerImageDownloadPath;
        public PopUpStore storeData;
    }
    
    public Func<DateTime> timeFunc = () =>
    {
        return SBTime.Instance.ServerTime;
    };

    public override void OnOpen()
    {
        base.OnOpen();

        Params pB = this.paramBuffer as Params;

        this.availablePopupStoreList = this.GetAvailablePopupStoreList();

        this.InitPagination();
        
        this.loopListView.InitListView(availablePopupStoreList.Count, OnGetItemByIndex);

        this.loopListView.mOnSnapNearestChanged = OnScrollChanged;
        
        this.InitArrowState();

        string[] redDotArgs = new string[] { "Game", "MainMenu:SelectLobby" };
        RedDotRecorder.Instance.RemoveRedDot(redDotArgs);
    }

    private void InitPagination()
    {
        PaginationDotController.Param paginationParm = new PaginationDotController.Param();
        paginationParm.itemCount = this.availablePopupStoreList.Count;
        this.paginationDotController.OnOpen(paginationParm);
    }

    private void InitArrowState()
    {
        if (this.availablePopupStoreList.Count <= 1)
        {
            this.leftArrowObj.SetActive(false);
            this.rightArrowObj.SetActive(false);
        }
        else
        {
            this.leftArrowObj.SetActive(true);
            this.rightArrowObj.SetActive(true);
        }
    }

    private void OnScrollChanged(LoopListView2 arg1, LoopListViewItem2 arg2)
    {
        SBDebug.Log("Scroll Changed : " + arg1.CurSnapNearestItemIndex);
        
        int dataIndex = this.selectedIndex = arg1.CurSnapNearestItemIndex;
        this.packageNameText.text = dataIndex + "번째 패키지 제목";
        
        this.paginationDotController.OnIndexChanged(dataIndex);
        
        this.UpdatePurchaseButtonCondition();
    }

    private LoopListViewItem2 OnGetItemByIndex(LoopListView2 listView, int index)
    {
        if (this.availablePopupStoreList == null) return null;
        if (this.availablePopupStoreList.Count == 0) return null;
        
        if (index < 0 || index >= this.availablePopupStoreList.Count)
        {
            return null;
        }
        
        LoopListViewItem2 item = null;
        item = listView.NewListViewItem("PopupPackage");
        
        PopupStorePackageView itemData = item.GetComponent<PopupStorePackageView>();
        PopupStorePackageView.Params itemParm = new PopupStorePackageView.Params();
        itemParm.popUpStoreData = this.availablePopupStoreList[index].StoreData;
        itemParm.onClickAction = OnBannerAreaClicked;
        itemData.OnRefresh(itemParm);
        
        return item;
    }

    private List<StoreStorage.PopupStoreData> GetAvailablePopupStoreList()
    {
        return GameStorage.StoreStorage.PopupStoreDisplayList;
    }

    IEnumerator RemainingTimeTask(CancellableSignal signal, DateTime endTime)
    {
        var wfef = new WaitForEndOfFrame();

        DateTime now;
        TimeSpan remainingTime;
        do
        {
            now = this.timeFunc();

            if (now <= endTime)
            {
                remainingTime = endTime - now;
                this.UpdateSeasonRemainingTime(remainingTime);
            }
            else
            {
                this.SetEndTime();
            }
            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (now <= endTime);

        // this.SetEndTime();
    }
    
    private void UpdateSeasonRemainingTime(TimeSpan time)
    {
        if (time.Days >= 1)
        {
            int targetLocaleCode = 301;
            string localeStr = string.Empty;
            
            localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
            
            localeStr = localeStr.Replace("{0}", time.Days.ToString());
            localeStr = localeStr.Replace("{1}", time.Hours.ToString());
            this.remainTimeText.text = localeStr;
        }
        else if (time.Hours >= 1)
        {
            int targetLocaleCode = 302;
            string localeStr = string.Empty;

            localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
            
            localeStr = localeStr.Replace("{0}", time.Hours.ToString());
            localeStr = localeStr.Replace("{1}", time.Minutes.ToString());
            this.remainTimeText.text = localeStr;
        }
        else
        {
            if (time.Minutes >= 1)
            {
                int targetLocaleCode = 304;
                string localeStr = string.Empty;
                
                localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
                
                localeStr = localeStr.Replace("{0}", time.Minutes.ToString());
                localeStr = localeStr.Replace("{1}", time.Seconds.ToString());
                this.remainTimeText.text = localeStr;
            }
            else
            {
                int targetLocaleCode = 305;
                string localeStr = string.Empty;
                
                localeStr = LocaleController.GetSystemLocale(targetLocaleCode);
                
                localeStr = localeStr.Replace("{0}", time.Seconds.ToString());
                this.remainTimeText.text = localeStr;
            }
        }
    }

    private void UpdatePurchaseButtonCondition()
    {
        var selectedStoreData = this.availablePopupStoreList[this.selectedIndex];
        var storeData = selectedStoreData.StoreData;
        
        if (selectedStoreData.IsInApp)
        {
            this.paymentIconImage.gameObject.SetActive(false);
            this.priceText.text = LocaleController.GetLocalePrice(storeData);
        }
        else
        {
            //파일 불러오는 동안 잠시 안보이게 투명 이미지로 세팅해준다.
            this.paymentIconImage.texture = this.emptyIconImage;
            this.paymentIconImage.gameObject.SetActive(true);
            
            this.priceText.text = storeData.BuyItemCnt.ToString();
            
            var itemResourcePath = TextureController
                .GetTexturePath(SBDataSheet.Instance.ItemResource[storeData.PopUpStoreUseItem]);
            this.paymentIconImage.SetTexture(itemResourcePath);
        }
        
        //TODO 실제 남은 구매 가능 횟수 및 로케일 적용
        StringBuilder remainCountTextSB = new StringBuilder();
        remainCountTextSB
            .Append("구매 횟수 ")
            .Append("0")
            .Append("/")
            .Append(storeData.LimitedPurchase);
        this.remainCountText.text = remainCountTextSB.ToString();
    }
    
    private void SetEndTime()
    {
        base.OnTriggerX();
    }

    private void OnBannerAreaClicked(PopupStorePackageView.OnClickParams arg)
    {
        var selectedStoreData = arg.selectedPopupStoreData;
        SBDebug.Log("!!!");
    }
    
    public void OnClickPurchaseButton()
    {
        if(this.availablePopupStoreList == null) return;
        if(this.availablePopupStoreList.Count == 0) return;

        var selectedStoreData = this.availablePopupStoreList[this.selectedIndex];
        SBDebug.Log(
            string.Format("PopupStore code {0} 상품 구매 시도", 
                selectedStoreData.Code)
        );
    }

    public void OnClickLeftArrowButton()
    {
        var itemIndex = this.loopListView.CurSnapNearestItemIndex;
        this.loopListView.MovePanelToItemIndex(itemIndex - 1, 0);
        this.loopListView.FinishSnapImmediately();
    }

    public void OnClickRightArrowButton()
    {
        var itemIndex = this.loopListView.CurSnapNearestItemIndex;
        this.loopListView.MovePanelToItemIndex(itemIndex + 1, 0);
        this.loopListView.FinishSnapImmediately();
    }
}
