using Snowballs.Client.View;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Snowballs.Client.View
{
    public class SeasonInfoCellView : EnhancedScrollerCellView
    {
        [SerializeField] private RawImage background;

        [SerializeField] private TMP_Text seasonTitle;

        [SerializeField] private TMP_Text playPeriod;
        [SerializeField] private TMP_Text adjustPeriod;

        [SerializeField] private GameObject adjustObj;
        [SerializeField] private GameObject rewardObj;
        [SerializeField] private GameObject finishObj;
        [SerializeField] private GameObject infoObj;

        [SerializeField] private TMP_Text adjustText;
        [SerializeField] private TMP_Text receiveText;
        [SerializeField] private TMP_Text finishText;
        [SerializeField] private TMP_Text infoText;

        public delegate Params OnGetParamDelegate(SeasonInfoCellView view, int dataIndex);
        OnGetParamDelegate onGetParamDelegate;

        public delegate void OnClickRewardDelegate(SeasonInfoCellView view, int dataIndex);
        OnClickRewardDelegate onClickRewardDelegate;

        public delegate void OnClickInfoDelegate(SeasonInfoCellView view, int dataIndex);
        OnClickInfoDelegate onClickInfoDelegate;

        public enum ViewState
        {
            Playing,
            Adjust,
            Finish,
            Reward,
        }

        public class Params
        {
            public WWWFile.DownloadPath background;
            public Func<DateTime> timeFunc;
            public DateTime endTime;

            public ViewState viewState;

            public string seasonTitle;
            public string playPeriod;
            public string adjustPeriod;

            public string adjustText;
            public string receiveText;
            public string finishText;
            public string infoText;
        }

        public enum EVENT
        {
            Reward,
            Info,
        }

        public void Refresh(Params p)
        {
            if(p != null)
            {
                this.background.SetTexture(p.background, true);

                this.seasonTitle.text = p.seasonTitle;
                this.playPeriod.text = p.playPeriod;
                this.adjustPeriod.text = p.adjustPeriod;

                this.adjustText.text = p.adjustText;
                this.receiveText.text = p.receiveText;
                this.finishText.text = p.finishText;
                this.infoText.text = p.infoText;

                switch (p.viewState)
                {
                    case ViewState.Playing:

                        this.adjustObj.SetActive(false);
                        this.rewardObj.SetActive(false);
                        this.finishObj.SetActive(false);
                        this.infoObj.SetActive(true);

                        break;

                    case ViewState.Adjust:

                        this.adjustObj.SetActive(true);
                        this.rewardObj.SetActive(false);
                        this.finishObj.SetActive(false);
                        this.infoObj.SetActive(true);

                        break;

                    case ViewState.Finish:

                        this.adjustObj.SetActive(false);
                        this.rewardObj.SetActive(false);
                        this.finishObj.SetActive(true);
                        this.infoObj.SetActive(false);

                        break;

                    case ViewState.Reward:

                        this.adjustObj.SetActive(false);
                        this.rewardObj.SetActive(true);
                        this.finishObj.SetActive(false);
                        this.infoObj.SetActive(true);

                        break;
                }
            }
            
        }

        public override void RefreshCellView()
        {
            if (this.onGetParamDelegate != null)
            {
                var p = this.onGetParamDelegate(this, this.dataIndex);

                this.Refresh(p);
            }
        }

        bool isInstantiate;

        public void SetData(OnGetParamDelegate onGetParamDelegate, OnClickRewardDelegate onClickRewardDelegate, OnClickInfoDelegate onClickInfoDelegate)
        {
            if (this.isInstantiate)
            {
                this.RefreshCellView();
                return;
            }

            this.onGetParamDelegate = onGetParamDelegate;
            this.onClickRewardDelegate = onClickRewardDelegate;
            this.onClickInfoDelegate = onClickInfoDelegate;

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

        public void OnInfo(GameObject go)
        {

            if (this.onClickInfoDelegate != null)
            {
                CommonProcessController.PlayButtonSound();
                this.onClickInfoDelegate(this, this.dataIndex);
            }
        }
    }
}
