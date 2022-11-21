using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using UnityEngine;
using UnityEngine.UI;

using TMPro;

using com.snowballs.SWHJ.client.view;
using Snowballs.Sheets.Data;

public class SeasonDetailMainView : View
{
    [SerializeField] private SeasonDetailSeasonInfoView seasonInfoView;
    
    [SerializeField] private SeasonDetailBuffListScroller buffListScroller;
    [SerializeField] private SeasonDetailMyCardListScroller myCardListScroller;

    [SerializeField] private Button panelToggleButton;
    
    [SerializeField] private TextMeshProUGUI activatedHeaderText;
    [SerializeField] private TextMeshProUGUI deActivatedHeaderText;

    [SerializeField] private Transform toggleOnUI, toggleOffUI;
    
    public class Param
    {
        public ScoreModeInfoSon data;
        public int scoreModeInfoCode;

        public WWWFile.DownloadPath seasonBackgroundTextureDownloadPath;
    }
    
    public void InitLocales()
    {
        this.activatedHeaderText.text = this.deActivatedHeaderText.text = LocaleController.GetSystemLocale(450);
    }

    public void InitSeasonInfo(ScoreModeInfoSon data, WWWFile.DownloadPath texturePath)
    {
        SeasonDetailSeasonInfoView.Param seasonInfoViewParam = new SeasonDetailSeasonInfoView.Param();
        seasonInfoViewParam.data = data;
        seasonInfoViewParam.backgroundTexture = texturePath;
        
        this.seasonInfoView.Refresh(seasonInfoViewParam);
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
        var buffCardList = GameStorage.SeasonBuffStorage.GetCurrentSeasonBuffList(p.scoreModeInfoCode);
        
        this.buffListScroller.SetData(
            buffCardList.Count, 
            (cell, view, cellIndex, dataIndex) =>
            {
                int index = cell.Di + dataIndex;
                return this.GetAllCardParam(index);
            });
        
        this.InitSeasonInfo(p.data, p.seasonBackgroundTextureDownloadPath);
    }
    
    private MyCardRowCellView.Params GetAllCardParam(int dataIndex)
    {
        MyCardRowCellView.Params param = new MyCardRowCellView.Params();

        var cards = GameStorage.MyCardStorage.CardResources;

        if (dataIndex >= cards.Count)
        {
            param.cardParam = null;
        }
        else
        {
            // CardSmallView.Params card = ViewController.GetSmallCardView(cards[dataIndex]);
            //
            // param.grade = cards[dataIndex].grade;
            //
            // param.cardParam = card;
            //
            // param.nameText = "에이티즈 종호";
            // param.infoType = MyCardRowCellView.InfoType.Name;
            //
            // if (cards[dataIndex].grade == CardGradeType.None)
            // {
            //     // param.notText = LocaleController.GetSystemLocale(47);
            // }
        }

        return param;
    }
}
