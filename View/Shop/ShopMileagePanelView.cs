using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace com.snowballs.SWHJ.view
{
    public class ShopMileagePanelView : ShopSubView
    {
        [SerializeField] private List<ShopMileageItemView> mileageItems;

        [SerializeField] private TMP_Text remainingTime;

        [SerializeField] private GameObject timeObj;
        public class Params
        {
            public List<ShopMileageItemView.Params> mileageItemsParams;
            public Func<DateTime> timeFunc;
            public DateTime endTime;
            public Action RefreshStore;
        }

        public enum EVENT
        {
            Mileage,
            Help,
        }

        public void Refresh(Params param)
        {
            for (int i = 0; i < mileageItems.Count; i++)
            {
                if (i < param.mileageItemsParams.Count)
                {
                    this.mileageItems[i].gameObject.SetActive(true);
                    this.mileageItems[i].Refresh(param.mileageItemsParams[i]);
                }
                else
                {
                    this.mileageItems[i].gameObject.SetActive(false);
                }
            }

            var now = param.timeFunc();
            var remainingTime = param.endTime - now;

            if (param.endTime == DateTime.MaxValue)
            {
                this.remainingTime.gameObject.SetActive(false);
                this.timeObj.gameObject.SetActive(false);
            }
            else if (remainingTime.TotalDays >= 1)
            {
                this.remainingTime.gameObject.SetActive(true);
                this.timeObj.gameObject.SetActive(true);
                this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.DayHour), remainingTime.Days, remainingTime.Hours);
            }
            else
            {
                this.remainingTime.gameObject.SetActive(true);
                this.timeObj.gameObject.SetActive(true);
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
                    yield return new WaitForSeconds(1f);
                    param.RefreshStore();
                }
                yield return wfef;
                if (CancellableSignal.IsCanceled(signal)) { yield break; }
            }
            while (now <= param.endTime);

            yield return new WaitForSeconds(1f);
            param.RefreshStore();
        }

        void UpdateSeasonRemainingTime(TimeSpan time)
        {
            if (time.Hours >= 1)
            {
                this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.HourMinute), time.Hours, time.Minutes);
            }
            else
            {
                this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.MinuteSecond), time.Minutes, time.Seconds);
            }
        }

        public void OnClickMileage(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Mileage, go);
        }

        public void OnClickHelp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Help, go);
        }

        public override void Refresh()
        {
            base.Refresh();
        }
    }
}
