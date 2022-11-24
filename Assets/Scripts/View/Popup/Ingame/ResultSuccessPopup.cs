using System.Collections;
using Artistar.Puzzle.Core;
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
            
            this.normalResultView.Refresh(viewParam);
        }
        else if (pB.stageMode == Mode.NormalAndTime)
        {
            this.selecteResultView = this.normalAndTimeResultView;
            IngameNormalAndTimeModeResultView.Params viewParam = new IngameNormalAndTimeModeResultView.Params();
            viewParam.scoreModeInfoCode = pB.scoreModeInfoCode;
            viewParam.onClickToExitCallback = this.OnClickExitButton;
            viewParam.normalBlockScore = pB.stage.score;
            viewParam.resultKind = pB.resultKind;
            viewParam.ingameController = pB.ingameController;
            viewParam.stage = pB.stage;
            
            this.normalAndTimeResultView.Refresh(viewParam);
        }
        else if (pB.stageMode == Mode.TimeAttack)
        {
            this.selecteResultView = this.timeAttackResultView;
            IngameTimeAttackModeResultView.Params viewParam = new IngameTimeAttackModeResultView.Params();
            viewParam.scoreModeInfoCode = pB.scoreModeInfoCode;
            viewParam.onClickToExitCallback = this.OnClickExitButton;
            viewParam.normalBlockScore = pB.stage.score;
            viewParam.resultKind = pB.resultKind;
            viewParam.ingameController = pB.ingameController;
            viewParam.stage = pB.stage;
            
            this.timeAttackResultView.Refresh(viewParam);
        }
        else this.selecteResultView = this.normalResultView;
        
        this.selecteResultView.gameObject.SetActive(true);
        this.selecteResultView.PlayAnim();
    }

    public void OnClickExitButton()
    {
        this.OnTriggerOk();
    }
}
