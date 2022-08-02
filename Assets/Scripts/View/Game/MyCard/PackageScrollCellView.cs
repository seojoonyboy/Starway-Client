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

        [SerializeField] private GameObject redDot;

        public delegate Params OnGetParamDelegate(PackageScrollCellView view, int dataIndex);
        OnGetParamDelegate onGetParamDelegate;


        public delegate void OnClickDelegate(PackageScrollCellView view, int dataIndex);
        OnClickDelegate onClickDelegate;

        public class Params
        {
            public Func<bool> isSelected;
            public string index;
            public WWWFile.DownloadPath background;
            public Func<DateTime> timeFunc;
            public DateTime endTime;
            //  public RectTransform trans;
            public bool isRedDot;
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

                if (p.isSelected())
                {
                    this.group.transform.localScale = new Vector3(1.125f, 1.125f, 1.125f);
                }
                else
                {
                    this.group.transform.localScale = Vector3.one;
                }
                var now = p.timeFunc();
                var remainingTime = p.endTime - now;

                if(p.endTime == DateTime.MaxValue)
                {
                    this.remainingTime.text = string.Empty;
                }
                else if (remainingTime.Hours > 0)
                {
                    this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.Day), remainingTime.Days);  
                }  
                else
                {
                    var signal = new CancellableSignal(() =>
                    {
                        return this == null;
                    });

                    CoroutineTaskManager.AddTask(this.RemainingTimeTask(signal, p));
                }
      
            }
        }

        bool isInstantiate;

        public void SetData(OnGetParamDelegate onGetParamDelegate, OnClickDelegate onClickDelegate)
        {
            if (this.isInstantiate)
            {
                this.RefreshCellView();
                return;
            }

            this.onGetParamDelegate = onGetParamDelegate;
            this.onClickDelegate = onClickDelegate;

            this.isInstantiate = true;
            this.RefreshCellView();
        }

       /* public void SetGroupScale()
        {
            this.group.transform.localScale = Vector3.one;
        }*/

        public void OnClickItem(GameObject go)
        {

            if (this.onClickDelegate != null)
            {
                CommonProcessController.PlayButtonSound();
                this.onClickDelegate(this, this.dataIndex);
            }

            //   this.group.DORewind();
            //   this.group.DOPlay();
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
            this.remainingTime.text = string.Format("{0:D2}:{1:D2}:{2:D2}", time.Hours, time.Minutes, time.Seconds);
        }

    }
}
