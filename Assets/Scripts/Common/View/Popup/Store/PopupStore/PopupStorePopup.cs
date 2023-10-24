using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Snowballs.Client.Controller.Etc;
using Snowballs.Client.View;
using Snowballs.Client.View.PopupStorePopup;
using Snowballs.Sheets;
using UnityEngine;

using Snowballs.Sheets.Data;
using Snowballs.Util;
using SuperScrollView;
using TMPro;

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

    private List<PopUpStore> availablePopupStoreList;

    [SerializeField]
    private GameObject leftArrowObj;
    
    [SerializeField] 
    private GameObject rightArrowObj;

    [SerializeField] 
    private PaginationDotController paginationDotController;
    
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

        int dataIndex = arg1.CurSnapNearestItemIndex;
        this.packageNameText.text = dataIndex + "번째 패키지 제목";
        
        this.paginationDotController.OnIndexChanged(dataIndex);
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
        itemParm.popUpStoreData = this.availablePopupStoreList[index];
        itemParm.onClickAction = OnClickPurchaseButton;
        itemData.OnRefresh(itemParm);
        
        return item;
    }

    private int[] dummyUnlockPopupStoreCodes = new int[] { 1, 4, 6 };
    private List<PopUpStore> GetAvailablePopupStoreList()
    {
        var result = SBDataSheet.Instance.PopUpStore.Values
            .Where(popupStoreItem => dummyUnlockPopupStoreCodes.Contains(popupStoreItem.Code))
            .ToList();

        return result;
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
    
    private void SetEndTime()
    {
        base.OnTriggerX();
    }

    private void OnClickPurchaseButton(PopupStorePackageView.OnClickParams arg)
    {
        
    }
    
    public void OnClickPackageDetailButton()
    {
            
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
