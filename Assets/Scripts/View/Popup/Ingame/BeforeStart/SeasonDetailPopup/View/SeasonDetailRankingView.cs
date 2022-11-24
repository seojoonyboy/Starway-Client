using UnityEngine;
using UnityEngine.UI;
using TMPro;

using com.snowballs.SWHJ.client.view;
using System.Collections.Generic;

public class SeasonDetailRankingView : View
{
    [SerializeField] private SeasonDetailRankingScroller rankingScroller;

    [SerializeField] private Button panelToggleButton;
    
    [SerializeField] private TextMeshProUGUI activatedHeaderText;
    [SerializeField] private TextMeshProUGUI deActivatedHeaderText;

    [SerializeField] private Transform toggleOnUI, toggleOffUI;
    public class Param
    {
        public int scoreModeInfoCode;
       // public List<SeasonRankingCellView.Params>
    }
    
    public void InitLocales()
    {
        this.deActivatedHeaderText.text = this.activatedHeaderText.text = LocaleController.GetSystemLocale(451);
    }
    
    public void ToggleUI(bool isOn)
    {
        this.gameObject.SetActive(isOn);
        
        if (isOn)
        {
            toggleOnUI.gameObject.SetActive(true);
            toggleOffUI.gameObject.SetActive(false);
        }
        else
        {
            toggleOnUI.gameObject.SetActive(false);
            toggleOffUI.gameObject.SetActive(true);
        }
    }

    public void InitScroller(Param p)
    {
        int rankingCount = 10;

        this.rankingScroller.SetData(rankingCount, 130, (cell, dataIndex) =>
        {
            return this.GetSeasonRankingCellViewParam(dataIndex);
        }, (cell, dataIndex) =>
        {
            
        });

    }


    SeasonRankingCellView.Params GetSeasonRankingCellViewParam(int dataIndex)
    {
        SeasonRankingCellView.Params param = new SeasonRankingCellView.Params();

        return param;
    }
}
