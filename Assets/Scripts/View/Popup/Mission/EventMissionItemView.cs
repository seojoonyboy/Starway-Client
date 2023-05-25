using com.snowballs.SWHJ.client.view;
using EnhancedUI.EnhancedScroller;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EventMissionItemView : EnhancedScrollerCellView
{
    // Start is called before the first frame update
    private EventMissionInfoPopup.Info _data;    
    [SerializeField] private RawImage bannber;
    [SerializeField] private TextMeshProUGUI missionTime;
    [SerializeField] private GameObject newMark;


    EventMissionInfoPopup _eventMissionInfoPopup;
    Coroutine co;

    public void SetData(EventMissionInfoPopup.Info info, EventMissionInfoPopup EventMissionInfoPopup)
    {
        _eventMissionInfoPopup = EventMissionInfoPopup;
        this._data = info;
        bannber.SetTexture(info.eventBannerImage);
        var now = info.timeFunc();
        var remainingTime = info.endTime - now;
        
        if (remainingTime.TotalDays >= 1)
        {
            this.missionTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.DayHour), remainingTime.Days, remainingTime.Hours);
        }
        else
        {
            var signal = new CancellableSignal(() =>
            {
                return this == null;
            });

            co = CoroutineTaskManager.AddTask(this.RemainingTimeTask(signal, info));
        }

        newMark.SetActive(info.isMark);
    }

    //이벤트 미션 상세 페이지 팝업 Open
    public void Onclick()
    {        
        CommonProcessController.PlayButtonSound();

        EventMissionListPopup.Params p = new EventMissionListPopup.Params();
        p.datas = this._data.datas;
        p._helpLocale = this._data.helpLocale;
        p.titleImage = this._data.titleImage;
        p._bottomLocale = this._data.bottomLocale;
        p._missionTitle = this._data.missionTitle;
        p._missionRewardTitleImage = this._data.missionRewardTitleImage;
        p._missionClear = this._data.clearCount.ToString();
        p._missionAllClear =  this._data.allClearCount.ToString();
        p._missionRewardImage = this._data.missionRewardImage;
        p._missionRewardTitle = this._data.missionRewardTitle;
        p._missionRewardQuantity = this._data.missionRewardQuantity;
        p.missionType = this._data.missionType;
        p.missionCode = this._data.missionCode;
        p.timeFunc = () =>
        {
            return SBTime.Instance.ServerTime;
        };
        p.endTime = this._data.endTime;
        p.eventMissionInfoPopup = _eventMissionInfoPopup;
        p.IsClearRewardBoxItem = this._data.IsClearRewardBoxItem;
        p.ClearRewardBoxItems = this._data.ClearRewardBoxItems;
        Popup.Load("Mission/EventMissionListPopup", p, (popup, result) => 
        {

            //PopupRoot.Instance.CloseNoneResultAllPopup();            
            if(result.args != null)
            {
                bool isOnX = (bool)result.args;
                if (isOnX)
                {                    
                    PopupRoot.Instance.CloseNoneResultAllPopup();
                }
            }
            
        });        
    }

    IEnumerator RemainingTimeTask(CancellableSignal signal, EventMissionInfoPopup.Info param)
    {
        var wfef = new WaitForEndOfFrame();

        DateTime now;
        TimeSpan remainingTime;
        do
        {
            now = param.timeFunc();

            if (now <= param.endTime)
            {
                remainingTime = param.endTime - now;
                this.UpdateSeasonRemainingTime(remainingTime);
            }
            else
            {
                //this.SetEndTime();
            }
            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (now <= param.endTime);

        // this.SetEndTime();
    }

    void UpdateSeasonRemainingTime(TimeSpan time)
    {
        if (time.Hours >= 1)
        {
            this.missionTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.HourMinute), time.Hours, time.Minutes);
        }
        else
        {
            if (time.Minutes >= 1)
            {
                this.missionTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.MinuteSecond), time.Minutes, time.Seconds);
            }
            else
            {
                this.missionTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.Second), time.Seconds);
            }
        }
    }

    //이벤트 미션 상세 정보 팝업 창
    public void OnEventDetail()
    {
        EventDetailPopup.Params p = new EventDetailPopup.Params();
        p._Help = _data.helpLocale;
        Popup.Load("Mission/EventDetailPopup", p, (popup, result) => { });
    }
}
