using System;
using System.Collections;
using System.Linq;
using Artistar.Puzzle.Core;
using Snowballs.Client.Model;
using UnityEngine;
using Snowballs.Client.View.ingame;
using NaughtyAttributes;
using Snowballs.Network.Dto;
using Snowballs.Sheets;

public class ResultSuccessPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("일반모드,스코어모드 클리어시 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("각 모드 마다 활성화되는 오브젝트가 다르게 되어 있습니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private IngameNormalModeResultView normalResultView;
    [SerializeField] private IngameNormalAndTimeModeResultView normalAndTimeResultView;
    [SerializeField] private IngameTimeAttackModeResultView timeAttackResultView;
    
    private IngameResultView selecteResultView;
    
    public new class Params : Popup.Params
    {
        public InGameController ingameController;
        public int scoreModeInfoCode;
        
        public Stage stage;
        
        public Artistar.Puzzle.Core.Mode stageMode;
        public StageScoreState resultKind;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();

        Params pB = this.paramBuffer as Params;
        if (pB.stageMode == Mode.Normal)
        {
            this.selecteResultView = this.normalResultView;
            IngameNormalModeResultView.Params viewParam = new IngameNormalModeResultView.Params();
            viewParam.onClickToExitCallback = this.OnClickExitButton;
            viewParam.normalBlockScore = pB.stage.score;

            var data = SBDataSheet.Instance.StagePurchaseInfo[12];
            int openCount = data.PriceValue;

            int needCount = openCount - ((GameStorage.PlayerStorage.Star + 3) % openCount);

            viewParam.achieveStarTitle = LocaleController.GetSystemLocale(16305);
            viewParam.achieveStarText = string.Format(LocaleController.GetSystemLocale(16304), needCount);

            this.selecteResultView.gameObject.SetActive(true);
            this.normalResultView.Refresh(viewParam);
        }
        else if (pB.stageMode == Mode.NormalAndTime)
        {
            this.selecteResultView = this.normalAndTimeResultView;
            IngameNormalAndTimeModeResultView.Params viewParam = new IngameNormalAndTimeModeResultView.Params();
            viewParam.scoreModeInfoCode = pB.scoreModeInfoCode;
            viewParam.onClickToExitCallback = this.OnClickExitButton;
            
            viewParam.normalBlockScore = pB.stage.score;
            viewParam.decoBonusScore = GameStorage.MyCardStorage.BattleLeaderCardTotalDecoScore;
            viewParam.themeBonusScore = GameStorage.MyCardStorage.BattleLeaderCardTotalThemeScore;
            viewParam.isBuffCardExist = GameStorage.MyCardStorage.IsBattleLeaderCardBuffCardApply(pB.scoreModeInfoCode);
            viewParam.finalScore = (int)viewParam.normalBlockScore + viewParam.decoBonusScore + viewParam.themeBonusScore;
            
            ///////////////////////////////////////////////////////////////////
            //배율을 곱해준다.
            
            Int64 playTime = 0;
            if (DateTime.MinValue == pB.stage.startDate)
            {
                playTime = 0;
            }
            else
            {
                playTime = (long)pB.stage.lastSeconds;
            }

            double ratio = 1.0f;
            if (SBDataSheet.Instance.ScorePtimeInfoSon != null)
            {
                var pTimeInfoSonList = SBDataSheet.Instance.ScorePtimeInfoSon.Values.ToList();
                
                int minimumTime = pTimeInfoSonList.First().Mintime;     //최소 시간
                int maximumTime = pTimeInfoSonList.Last().Mintime;      //최장 시간

                //test code
                //playTime = 400;
                //end test code
                
                if (playTime < 0)
                {
                    ratio = pTimeInfoSonList[0].BonusRatio;
                }
                else if ((playTime >= minimumTime) && (playTime <= maximumTime))
                {
                    ratio = pTimeInfoSonList.Find(x => (playTime >= x.Mintime) && (playTime <= x.Maxtime)).BonusRatio;
                }
                else
                {
                    ratio = pTimeInfoSonList.Last().BonusRatio;
                }
            }
            
            SBDebug.Log("플레이 시간 : " + playTime + "초");
            SBDebug.Log("배율 : " + ratio);
            int scoreWithRatio = (int)(viewParam.finalScore * ratio);
                
            SBDebug.Log("배율에 의한 보정 전 : " + viewParam.finalScore);
            viewParam.finalScore = scoreWithRatio;
            SBDebug.Log("배율에 의한 보정 점수 : " + viewParam.finalScore);
            
            //////////////////////////////////////////////////////////////////////
            
            TimeSpan timeSpan = TimeSpan.FromSeconds(playTime);
            viewParam.finishTime = timeSpan.ToString(@"hh\:mm\:ss");;
            
            viewParam.resultKind = pB.resultKind;
            viewParam.ingameController = pB.ingameController;
            viewParam.stage = pB.stage;
            
            this.selecteResultView.gameObject.SetActive(true);
            this.normalAndTimeResultView.Refresh(viewParam);
        }
        else if (pB.stageMode == Mode.TimeAttack)
        {
            this.selecteResultView = this.timeAttackResultView;
            IngameTimeAttackModeResultView.Params viewParam = new IngameTimeAttackModeResultView.Params();
            viewParam.scoreModeInfoCode = pB.scoreModeInfoCode;
            viewParam.onClickToExitCallback = this.OnClickExitButton;
            
            viewParam.normalBlockScore = pB.stage.score;
            viewParam.decoBonusScore = GameStorage.MyCardStorage.BattleLeaderCardTotalDecoScore;
            viewParam.themeBonusScore = GameStorage.MyCardStorage.BattleLeaderCardTotalThemeScore;
            viewParam.isBuffCardExist = GameStorage.MyCardStorage.IsBattleLeaderCardBuffCardApply(pB.scoreModeInfoCode);
            viewParam.finalScore = (int)viewParam.normalBlockScore + viewParam.decoBonusScore + viewParam.themeBonusScore;
            viewParam.resultKind = pB.resultKind;
            viewParam.ingameController = pB.ingameController;
            viewParam.stage = pB.stage;
            
            this.selecteResultView.gameObject.SetActive(true);
            this.timeAttackResultView.Refresh(viewParam);
        }
        else
        {
            this.selecteResultView.gameObject.SetActive(true);
            this.selecteResultView = this.normalResultView;
        }
        
        this.selecteResultView.PlayAnim();
    }

    public void OnClickExitButton()
    {
        this.OnTriggerOk();
    }
}
