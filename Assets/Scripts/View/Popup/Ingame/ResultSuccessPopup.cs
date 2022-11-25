using System.Collections;
using Artistar.Puzzle.Core;
using com.snowballs.SWHJ.client.model;
using UnityEngine;
using com.snowballs.SWHJ.client.view.ingame;
using Snowballs.Network.Dto;

public class ResultSuccessPopup : Popup
{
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
            viewParam.isBuffCardExist = GameStorage.MyCardStorage.IsBattleLeaderCardBuffCardApply(pB.scoreModeInfoCode);
            viewParam.finalScore = (int)viewParam.normalBlockScore + viewParam.decoBonusScore;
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
