using com.snowballs.SWHJ.Foundation;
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
    public class SeasonRankingCellView : EnhancedScrollerCellView
    {
        [SerializeField] private Image background;

        [SerializeField] private RawImage profile;
        [SerializeField] private Texture baseProfile;

        [SerializeField] private Image rankTopImage;
        [SerializeField] private SpriteMulti rankTopSprites;

        [SerializeField] private TMP_Text rank;

        [SerializeField] private TMP_Text nickname;

        [SerializeField] private TMP_Text scoreTitle;
        [SerializeField] private TMP_Text score;

        [SerializeField] private GameObject meObj;

        [SerializeField] private Color normalBackgroundColor;
        [SerializeField] private Color meBackgroundColor;

        [SerializeField] private Color normalRankColor;
        [SerializeField] private Color meRankColor;

        public delegate Params OnGetParamDelegate(SeasonRankingCellView view, int dataIndex);
        OnGetParamDelegate onGetParamDelegate;

        public delegate void OnClickInfoDelegate(SeasonRankingCellView view, int dataIndex);
        OnClickInfoDelegate onClickInfoDelegate;


        public class Params
        {
            public WWWFile.DownloadPath profilePath;

            public int rank;
         
            public string nickname;

            public string scoreTitle;
            public string score;

            public bool isMe;
        }

        public enum EVENT
        {
            Info,
        }

        public void Refresh(Params param)
        {
            if (param.profilePath == null)
            {
                this.profile.texture = this.baseProfile;
            }
            else
            {
                this.profile.SetTexture(param.profilePath, true);
                this.profile.mainTexture.wrapMode = TextureWrapMode.Clamp;
            }

            if (param.rank == -1)
            {
                this.rankTopImage.gameObject.SetActive(false);

                this.rank.gameObject.SetActive(true);
                this.rank.text = "-";
            }
            else if (param.rank <= 3)
            {
                this.rankTopImage.gameObject.SetActive(true);
                this.rankTopImage.sprite = this.rankTopSprites.GetSprite(param.rank - 1);

                this.rank.gameObject.SetActive(false);
            }
            else
            {
                this.rankTopImage.gameObject.SetActive(false);

                this.rank.gameObject.SetActive(true);
                this.rank.text = param.rank.ConvertCommaString();
            }

            this.nickname.text = param.nickname;
            this.scoreTitle.text = param.scoreTitle;
            this.score.text = param.score;

            if(param.isMe)
            {
                this.meObj.SetActive(true);
                this.background.color = this.meBackgroundColor;
                this.rank.color = this.meRankColor;
            }
            else
            {
                this.meObj.SetActive(false);
                this.background.color = this.normalBackgroundColor;
                this.rank.color = this.normalRankColor;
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

        public void SetData(OnGetParamDelegate onGetParamDelegate, OnClickInfoDelegate onClickInfoDelegate)
        {
            if (this.isInstantiate)
            {
                this.RefreshCellView();
                return;
            }

            this.onGetParamDelegate = onGetParamDelegate;
            this.onClickInfoDelegate = onClickInfoDelegate;

            this.isInstantiate = true;
            this.RefreshCellView();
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
