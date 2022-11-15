using com.snowballs.SWHJ.view;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace com.snowballs.SWHJ.client.view
{
    public class PackageScrollCellView : EnhancedScrollerCellView
    {
        [SerializeField] private GameObject group;

        [SerializeField] private RawImage background;

        [SerializeField] private TMP_Text remainingTime;

        [SerializeField] private GameObject remainingTimeObj;

        [SerializeField] private GameObject redDot;

        [SerializeField] private TMP_Text probabilityText;
        [SerializeField] private TMP_Text detailText;

        public delegate Params OnGetParamDelegate(PackageScrollCellView view, int dataIndex);
        OnGetParamDelegate onGetParamDelegate;


        public delegate void OnClickProbablityDelegate(PackageScrollCellView view, int dataIndex);
        OnClickProbablityDelegate onClickProbablityDelegate;

        public delegate void OnClickInfoDelegate(PackageScrollCellView view, int dataIndex);
        OnClickInfoDelegate onClickInfoDelegate;

        public class Params
        {
            public Func<bool> isSelected;
            public string index;
            public WWWFile.DownloadPath background;
            public Func<DateTime> timeFunc;
            public DateTime endTime;
            //  public RectTransform trans;
            public bool isRedDot;

            public string probabilityText;
            public string detailText;
        }

        public enum EVENT
        {
            OnPackage,
        }

        public override void RefreshCellView()
        {
            if (this.onGetParamDelegate != null)
            {
                var p = this.onGetParamDelegate(this, this.dataIndex);

                this.background.SetTexture(p.background, true);

                this.redDot.gameObject.SetActive(p.isRedDot);

                this.probabilityText.text = p.probabilityText;
                this.detailText.text = p.detailText;

                // this.group.transform.localScale = Vector3.one;

                /*if (!this.group.tween.IsPlaying())
                {
                    if (p.isSelected())
                    {
                        this.group.transform.localScale = new Vector3(1.125f, 1.125f, 1.125f);
                    }
                    else
                    {
                        this.group.transform.localScale = Vector3.one;
                    }
                }*/

                /*if (p.isSelected())
                {
                    this.group.transform.localScale = new Vector3(1.125f, 1.125f, 1.125f);
                }
                else
                {
                    this.group.transform.localScale = Vector3.one;
                }*/
                var now = p.timeFunc();
                var remainingTime = p.endTime - now;

                if(p.endTime == DateTime.MaxValue)
                {
                    this.remainingTimeObj.gameObject.SetActive(false);
                    this.remainingTime.text = string.Empty;
                }
                else if (remainingTime.TotalDays >= 1)
                {
                    this.remainingTimeObj.gameObject.SetActive(true);
                    this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.Day), remainingTime.Days);  
                }  
                else
                {
                    this.remainingTimeObj.gameObject.SetActive(true);
                    var signal = new CancellableSignal(() =>
                    {
                        return this == null;
                    });

                    CoroutineTaskManager.AddTask(this.RemainingTimeTask(signal, p));
                }
      
            }
        }

        bool isInstantiate;

        public void SetData(OnGetParamDelegate onGetParamDelegate, OnClickProbablityDelegate onClickProbablityDelegate, OnClickInfoDelegate onClickInfoDelegate)
        {
            if (this.isInstantiate)
            {
                this.RefreshCellView();
                return;
            }

            this.onGetParamDelegate = onGetParamDelegate;
            this.onClickProbablityDelegate = onClickProbablityDelegate;
            this.onClickInfoDelegate = onClickInfoDelegate;

            this.isInstantiate = true;
            this.RefreshCellView();
        }

       /* public void SetGroupScale()
        {
            this.group.transform.localScale = Vector3.one;
        }*/

        public void OnProbablity(GameObject go)
        {

            if (this.onClickProbablityDelegate != null)
            {
                CommonProcessController.PlayButtonSound();
                this.onClickProbablityDelegate(this, this.dataIndex);
            }
        }

        public void OnInfo(GameObject go)
        {

            if (this.onClickInfoDelegate != null)
            {
                CommonProcessController.PlayButtonSound();
                this.onClickInfoDelegate(this, this.dataIndex);
            }
        }

        public void OnClickItem(GameObject go)
        {

            if (this.onClickProbablityDelegate != null)
            {
                CommonProcessController.PlayButtonSound();
                this.onClickProbablityDelegate(this, this.dataIndex);
            }
        }

        IEnumerator RemainingTimeTask(CancellableSignal signal, Params param)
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
            if (time.Days >= 1)
            {
                this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.DayHour), time.Days, time.Hours);
            }
            else if (time.Hours >= 1)
            {
                this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.HourMinute), time.Hours, time.Minutes);
            }
            else
            {
                if (time.Minutes >= 1)
                {
                    this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.MinuteSecond), time.Minutes, time.Seconds);
                }
                else
                {
                    this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.Second), time.Seconds);
                }
            }
        }

    }
}
