using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    private TextMeshProUGUI remainTimeText;

    [SerializeField] 
    private LoopListView2 loopListView;

    private List<PopUpStore> availablePopupStoreList;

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
        this.loopListView.InitListView(availablePopupStoreList.Count, OnGetItemByIndex);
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
}
