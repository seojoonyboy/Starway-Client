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
    public class PackageItemView : View
    {
        [SerializeField] private RawImage background;

        [SerializeField] private Image payment;

        [SerializeField] private SpriteMulti paymentSprites;

        [SerializeField] private TMP_Text count;
        [SerializeField] private TMP_Text bonus;

        [SerializeField] private TMP_Text price;

        [SerializeField] private Button buybutton;

        [SerializeField] private GameObject soldOutObj;
        [SerializeField] private TMP_Text soldOutText;

        [SerializeField] private TMP_Text remainingCount;

        [SerializeField] private TMP_Text remainingTime;

        [SerializeField] private GameObject remainingBackground;

        [SerializeField] private TMP_Text buttonText;

        [SerializeField] private Button button;

        [SerializeField] private Button detailButton;



        public class Params
        {
            public RecommendProductType productType;

            public bool isDetailPopup;

            public Func<bool> isSelected;
            public string index;
            public Func<DateTime> timeFunc;
            public DateTime endTime;

            public WWWFile.DownloadPath background;
            public PaymentItem payment;
            public string price;

            public string count;
            public string bouns;
            public string remainingCount;
            public bool isSoldOut;
            public string soldOutText;
       //     public string remainingTime;
        }

        public enum EVENT
        {
            OnPackage,
        }

        public void Refresh(Params param)
        {
            if(param == null) return;
            
            this.detailButton.enabled = param.isDetailPopup;

            this.background.SetTexture(param.background, true);

            if (param.payment == PaymentItem.None)
            {
                this.payment.gameObject.SetActive(false);
                this.price.transform.gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
            }
            else
            {
                this.payment.gameObject.SetActive(true);
                this.payment.sprite = this.paymentSprites.GetSprite((int)param.payment);
                this.price.transform.gameObject.transform.localPosition = new Vector3(20f, 0f, 0f);
            }

            this.price.text = param.price;

            if (this.count != null)
                this.count.text = param.count;

            if (this.bonus != null)
                this.bonus.text = param.bouns;

            if (string.IsNullOrEmpty(param.remainingCount))
            {
                this.remainingCount.gameObject.SetActive(false);
            }
            else
            {
                this.remainingCount.gameObject.SetActive(true);
                this.remainingCount.text = param.remainingCount;
            }

            if (param.isSoldOut)
            {
                this.buybutton.interactable = false;
                this.soldOutObj.SetActive(true);
                this.soldOutText.text = param.soldOutText;
            }
            else
            {
                this.buybutton.interactable = true;
                this.soldOutObj.SetActive(false);
            }


            var now = param.timeFunc();
            var remainingTime = param.endTime - now;

            if (param.endTime == DateTime.MaxValue)
            {
                this.remainingBackground.gameObject.SetActive(false);
                this.remainingTime.gameObject.SetActive(false);
            }
            else if (remainingTime.TotalDays >= 1)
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
