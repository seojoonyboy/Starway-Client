using System;
using com.snowballs.SWHJ.client.view;
using UnityEngine;
using UnityEngine.UI;

using DG.Tweening;
using Snowballs.Sheets.Data;

public class SeasonDetailPopup : Popup
{
    [SerializeField] private Transform subMenuLineObj;

    [SerializeField] private SeasonDetailMainView mainView;
    [SerializeField] private SeasonDetailRankingView rankingView;
    [SerializeField] private SeasonDetailRewardView rewardView;

    [SerializeField] private RectTransform bgRect;
    private const float bgTextureWidth = 1661.0f;
    private const float bgTextureHeight = 1920.0f;
    
    public new class Params : Popup.Params
    {
        public int scoreModeInfoCode;
        public ScoreModeInfoSon data;
        public WWWFile.DownloadPath rewardBannerTextureDownloadPath;
        public WWWFile.DownloadPath seasonBackgroundTextureDownloadPath;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();

        Params pB = this.paramBuffer as Params;

        {
            SeasonDetailMainView.Param mainViewParam = new SeasonDetailMainView.Param();
            mainViewParam.scoreModeInfoCode = pB.scoreModeInfoCode;
            mainViewParam.data = pB.data;
            mainViewParam.seasonBackgroundTextureDownloadPath = pB.seasonBackgroundTextureDownloadPath;
            this.mainView.InitScroller(mainViewParam);
        }

        {
            SeasonDetailRankingView.Param rankingViewParam = new SeasonDetailRankingView.Param();
            rankingViewParam.scoreModeInfoCode = pB.scoreModeInfoCode;
            this.rankingView.InitScroller(rankingViewParam);
        }

        {
            SeasonDetailRewardView.Param rewardViewParam = new SeasonDetailRewardView.Param();
            rewardViewParam.scoreModeInfoCode = pB.scoreModeInfoCode;
            rewardViewParam.rewardBannerTexture = pB.rewardBannerTextureDownloadPath;
            this.rewardView.InitScroller(rewardViewParam);
        }
        
        this.InitLocales();
        this.ToggleMenu(0);
        this.InitBg();
    }

    private void InitLocales()
    {
        this.mainView.InitLocales();
        this.rankingView.InitLocales();
        this.rewardView.InitLocales();
    }

    public void ToggleMenu(int menuIndex)
    {
        this.mainView.ToggleUI(menuIndex == 0);
        this.rankingView.ToggleUI(menuIndex == 1);
        this.rewardView.ToggleUI(menuIndex == 2);
        
        if (menuIndex == 0)
        {
            this.subMenuLineObj.DOLocalMoveX(-360, 0.5f, false).SetEase(Ease.OutCubic);
        }
        else if (menuIndex == 1)
        {
            this.subMenuLineObj.DOLocalMoveX(0, 0.5f, false).SetEase(Ease.OutCubic);
        }
        else if (menuIndex == 2)
        {
            this.subMenuLineObj.DOLocalMoveX(360, 0.5f, false).SetEase(Ease.OutCubic);
        }
    }

    private void OnDestroy()
    {
        this.subMenuLineObj.DOKill();
    }

    private void InitBg()
    {
        float screenHeight = PopupRoot.Instance.GetHeight();
        float textureRatio = bgTextureHeight / bgTextureWidth;

        float targetWidth = screenHeight / textureRatio;
        this.bgRect.sizeDelta = new Vector2(targetWidth, screenHeight);
    }
}
