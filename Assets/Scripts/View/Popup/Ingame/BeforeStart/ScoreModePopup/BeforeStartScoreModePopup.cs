using System.Collections.Generic;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

public class BeforeStartScoreModePopup : Popup
{
    [SerializeField] private HorizontalScrollSnap horizontalScrollSnap;
    [SerializeField] private BeforeStartScroeModeStageScroller stageViewScroller;
    
    [SerializeField] private GameObject seasonInfoView;
    [SerializeField] private Transform content;
    
    public new class Params : Popup.Params { }

    public override void OnOpen()
    {
        base.OnOpen();
        
        Params pB = this.paramBuffer as Params;
        this.SetDummyData();
        this.SetDummyStageData();
    }

    private void SetDummyData()
    {
        //item 0
        {
            GameObject infoViewObj = Instantiate(seasonInfoView, content);
            SeasonInfoView infoView = infoViewObj.GetComponent<SeasonInfoView>();
            SeasonInfoView.Param viewParam = new SeasonInfoView.Param();
            viewParam.itemIndex = 0;
            viewParam.headerText = "The World 시즌 1";
            viewParam.seasonTerm = "진행 기간 : 2022.10.01 ~ 2022.10.08";
            viewParam.seasonCalcTerm = "정산 기간 : 2022.10.09 ~ 2022.10.16";
            viewParam.state = SeasonInfoView.State.END;
            infoView.Refresh(viewParam);
            
            this.horizontalScrollSnap.AddChild(infoViewObj);
        }

        //item 1
        {
            GameObject infoViewObj = Instantiate(seasonInfoView, content);
            SeasonInfoView infoView = infoViewObj.GetComponent<SeasonInfoView>();
            SeasonInfoView.Param viewParam = new SeasonInfoView.Param();
            viewParam.itemIndex = 1;
            viewParam.headerText = "The World 시즌 2";
            viewParam.seasonTerm = "진행 기간 : 2022.10.17 ~ 2022.10.24";
            viewParam.seasonCalcTerm = "정산 기간 : 2022.10.24 ~ 2022.10.30";
            viewParam.state = SeasonInfoView.State.ACTIVE;
            infoView.Refresh(viewParam);
            
            this.horizontalScrollSnap.AddChild(infoViewObj);
        }

        this.horizontalScrollSnap.StartingScreen = 1;
    }

    private void SetDummyStageData()
    {
        List<BeforeStartScroeModeStageScroller.Data> data = new List<BeforeStartScroeModeStageScroller.Data>();
        for (int i = 0; i < 20; i++)
        {
            BeforeStartScroeModeStageScroller.Data newData = new BeforeStartScroeModeStageScroller.Data();
            newData.headerText = "레벨 " + i;
            newData.rank1ScoreText = "Score : 999,999,999";
            newData.myScoreText = "Score : 1,500";
            
            newData.tweenType = Ease.OutQuint;
            newData.collapsedSize = 100;
            newData.expandedSize = 400;

            newData.isExpanded = false;
            
            data.Add(newData);
        }
        this.stageViewScroller.Refresh(data);
    }

    public override void OnTriggerOk()
    {
        base.OnTriggerOk();
    }
}
