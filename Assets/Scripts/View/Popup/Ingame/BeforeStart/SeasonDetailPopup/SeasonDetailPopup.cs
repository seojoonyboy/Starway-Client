using System;
using UnityEngine;
using UnityEngine.UI;

using DG.Tweening;

public class SeasonDetailPopup : Popup
{
    [SerializeField] private Transform subMenuLineObj;

    [SerializeField] private SeasonDetailMainView mainView;
    [SerializeField] private SeasonDetailRankingView rankingView;
    [SerializeField] private SeasonDetailRewardView rewardView;
    
    public new class Params : Popup.Params
    {
        public int scoreModeInfoCode;
        public Texture2D rewardBannerTexture;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();

        Params pB = this.paramBuffer as Params;

        {
            SeasonDetailMainView.Param mainViewParam = new SeasonDetailMainView.Param();
            mainViewParam.scoreModeInfoCode = pB.scoreModeInfoCode;
            this.mainView.InitScroller(mainViewParam);
        }

        {
            SeasonDetailRankingView.Param rankingViewParam = new SeasonDetailRankingView.Param();
            rankingViewParam.scoreModeInfoCode = pB.scoreModeInfoCode;
            rankingViewParam.rewardBannerTexture = pB.rewardBannerTexture;
            this.rankingView.InitScroller(rankingViewParam);
        }

        {
            SeasonDetailRewardView.Param rewardViewParam = new SeasonDetailRewardView.Param();
            rewardViewParam.scoreModeInfoCode = pB.scoreModeInfoCode;
            this.rewardView.InitScroller(rewardViewParam);
        }
        
        this.InitLocales();
        this.ToggleMenu(0);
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
            this.subMenuLineObj.DOLocalMoveX(-360, 0.2f, false);
        }
        else if (menuIndex == 1)
        {
            this.subMenuLineObj.DOLocalMoveX(0, 0.2f, false);
        }
        else if (menuIndex == 2)
        {
            this.subMenuLineObj.DOLocalMoveX(360, 0.2f, false);
        }
    }

    private void OnDestroy()
    {
        this.subMenuLineObj.DOKill();
    }
}
