using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using EnhancedUI.EnhancedScroller;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using com.snowballs.SWHJ.Ext.Event;
using UnityEngine;
using UnityEngine.UI;

public class EventMissionItemView : EnhancedScrollerCellView
{
    // Start is called before the first frame update
    private EventMissionInfoPopup.Info _data;    
    [SerializeField] private RawImage bannber;
    [SerializeField] private TextMeshProUGUI missionTime;
    [SerializeField] private GameObject newMark;
    [SerializeField] private EventMissionListPopup _eventMissionListPopup;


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
        _eventMissionInfoPopup.EventMissionListData(this._data.index);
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

        RefreshEventData();
        // this.SetEndTime();
    }

    void RefreshEventData()
    {
        if (PopupRoot.Instance.GetCount() < 2)
        {
            ViewController.OpenConfirmPopup(129, (isOk) =>
            {
                GameStorage.MissionStorage.UpdateEventMissionDataList();

                CoroutineTaskManager.AddTask(CommonProcessController.UpdateEventMissionInfo(() =>
                {
                    _eventMissionInfoPopup.EventRefresh();
                }, true));
            });            
        }        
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
        _eventMissionInfoPopup.OnEventDetail(this._data.index);
    }
    
}
