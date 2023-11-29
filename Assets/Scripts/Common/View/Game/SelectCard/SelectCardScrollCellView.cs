using Snowballs.Client.Foundation;
using Snowballs.Client.Type;
using Snowballs.Client.View;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectCardScrollCellView : EnhancedScrollerCellView
{

    [SerializeField] private RawImage background;

    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text titleshadow;

    [SerializeField] private TMP_Text eventLargeTitle;
    [SerializeField] private TMP_Text eventLargeTitleShadow;
    
    [SerializeField] private TMP_Text eventMediumTitle;
    [SerializeField] private TMP_Text eventMediumTitleShadow;
    [SerializeField] private TMP_Text eventMediumTitle2;
    [SerializeField] private TMP_Text eventMediumTitle2Shadow;

    [SerializeField] private TMP_Text desc;
    [SerializeField] private TMP_Text descShadow;

    [SerializeField] private GameObject timeObj;

    [SerializeField] private TMP_Text remainingTime;

    [SerializeField] private GameObject eventObj;
    [SerializeField] private GameObject receiveIcon;
    [SerializeField] private TMP_Text maxValueText;
    [SerializeField] private TMP_Text valueText;

    [SerializeField] private TMP_Text eventCountTitle;
    [SerializeField] private TMP_Text eventRewardTitle;

    [SerializeField] private GameObject eventSubTitleBg;
    [SerializeField] private GameObject normalGachaEffectObj;
    public delegate Param OnGetParamDelegate(SelectCardScrollCellView view, int dataIndex);
    OnGetParamDelegate onGetParamDelegate;

    public delegate void OnClickRewardDelegate(SelectCardScrollCellView view, int dataIndex);
    OnClickRewardDelegate onClickRewardDelegate;

    public class Param
    {
        public string index;
        public WWWFile.DownloadPath background;

        public string title;
        
        public string eventLargeTitle;
        public string eventMediumTitle;
        public string eventMediumTitle2;
        public string oneGachaDescLeft;
        public string oneGachaDescRight;
        public string tenGachaDescLeft;
        public string tenGachaDescRight;
        
        public string desc;

        public bool isGachaEvent;
        public bool isReceiveAvaliable;
        public string maxValueText;
        public string valueText;

        public string eventCountTitle;
        public string eventRewardTitle;

        public Func<DateTime> timeFunc;
        public DateTime endTime;

        public RectTransform trans;


    }
    public override void RefreshCellView()
    {
        if (this.onGetParamDelegate != null)
        {
            var p = this.onGetParamDelegate(this, this.dataIndex);

            this.background.SetTexture(p.background, true);
            //  this.background.rectTransform.anchoredPosition = p.trans.anchoredPosition;
            //  this.background.rectTransform.sizeDelta = p.trans.rect.size ;

            this.title.text = p.title;
            this.desc.text = p.desc;

            this.eventLargeTitle.text = this.eventLargeTitleShadow.text = p.eventLargeTitle;
            
            this.eventMediumTitle.text = this.eventMediumTitleShadow.text = p.eventMediumTitle;
            this.eventMediumTitle2.text = this.eventMediumTitle2Shadow.text = p.eventMediumTitle2;

            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    this.titleshadow.text = p.title;
                    this.descShadow.text = p.desc;
                    break;
            }

            this.eventObj.gameObject.SetActive(p.isGachaEvent);
            this.normalGachaEffectObj.SetActive(!p.isGachaEvent);
            
            if(p.isGachaEvent)
            {
                this.receiveIcon.gameObject.SetActive(p.isReceiveAvaliable);
                this.maxValueText.text = p.maxValueText;
                this.valueText.text = p.valueText;
                this.eventCountTitle.text = p.eventCountTitle;
                this.eventRewardTitle.text = p.eventRewardTitle;
            }

            var now = p.timeFunc();
            var remainingTime = p.endTime - now;

            if (p.endTime == DateTime.MaxValue)
            {
                this.timeObj.SetActive(false);
                this.remainingTime.text = string.Empty;
            }
            else if (remainingTime.TotalDays >= 1)
            {
                this.timeObj.SetActive(true);
                this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.DayHour), remainingTime.Days, remainingTime.Hours);
            }
            else
            {
                var signal = new CancellableSignal(() =>
                {
                    return this == null;
                });

                this.timeObj.SetActive(true);

                CoroutineTaskManager.AddTask(this.RemainingTimeTask(signal, p));
            }
        }
    }

    IEnumerator RemainingTimeTask(CancellableSignal signal, Param param)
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
            this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.HourMinute), time.Hours, time.Minutes);
        }
        else
        {
            if (time.Minutes >= 1)
            {
                this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.Minute), time.Minutes);
            }
            else
            {
                this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.Second), time.Seconds);
            }
        }
    }

    bool isInstantiate;

    public void SetData(OnGetParamDelegate onGetParamDelegate, OnClickRewardDelegate onClickRewardDelegate)
    {
        if (this.isInstantiate)
        {
            this.RefreshCellView();
            return;
        }

        this.onGetParamDelegate = onGetParamDelegate;
        this.onClickRewardDelegate = onClickRewardDelegate;

        this.isInstantiate = true;
        this.RefreshCellView();

    }


    public void OnReward(GameObject go)
    {
        if (this.onClickRewardDelegate != null)
        {
            CommonProcessController.PlayButtonSound();
            this.onClickRewardDelegate(this, this.dataIndex);
        }
    }
}
