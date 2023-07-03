using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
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
    public class PassPackageItemView : View
    {
        [SerializeField] private RawImage background;

        [SerializeField] private TMP_Text buttonText;

        [SerializeField] private Button buybutton;

        [SerializeField] private TMP_Text remainingTime;

        [SerializeField] private GameObject remainingBackground;

        public class Params
        {
            public Func<DateTime> timeFunc;
            public DateTime endTime;

            public WWWFile.DownloadPath background;

            public bool isBuy;
            public string buttonText;
        }

        public enum EVENT
        {
            OnPass,
        }
        public void Refresh(Params param)
        {
            this.background.SetTexture(param.background, true);
            this.buttonText.text = param.buttonText;

         //   this.buybutton.interactable = param.isBuy;

            var now = param.timeFunc();
            var remainingTime = param.endTime - now;

            if (param.endTime == DateTime.MaxValue)
            {
                this.remainingBackground.gameObject.SetActive(false);
                this.remainingTime.gameObject.SetActive(false);
            }
            else if (remainingTime.Days > 0)
            {
                this.remainingBackground.gameObject.SetActive(true);
                this.remainingTime.gameObject.SetActive(true);
                this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.DayHour), remainingTime.Days, remainingTime.Hours);
            }
            else
            {
                this.remainingBackground.gameObject.SetActive(true);
                this.remainingTime.gameObject.SetActive(true);
                var signal = new CancellableSignal(() =>
                {
                    return this == null;
                });

                CoroutineTaskManager.AddTask(this.RemainingTimeTask(signal, param));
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
