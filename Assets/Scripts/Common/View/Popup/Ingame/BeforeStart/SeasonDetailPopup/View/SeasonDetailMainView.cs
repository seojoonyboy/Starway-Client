using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.Model;
using UnityEngine;
using UnityEngine.UI;

using TMPro;

using Snowballs.Client.View;
using Snowballs.Sheets.Data;
using Snowballs.Sheets;
using Snowballs.Network.Dto;
using Snowballs.Client.Type;
using System;
using Snowballs.Client.Scene;
using Snowballs.Util;

public class SeasonDetailMainView : View
{
    // [SerializeField] private SeasonDetailSeasonInfoView seasonInfoView;

    [SerializeField] private SeasonInfoCellView seasonInfoView;

    [SerializeField] private SeasonDetailBuffListScroller buffListScroller;
    [SerializeField] private SeasonDetailMyCardListScroller myCardListScroller;

    [SerializeField] private Button panelToggleButton;
    
    [SerializeField] private TextMeshProUGUI activatedHeaderText;
    [SerializeField] private TextMeshProUGUI deActivatedHeaderText;

    [SerializeField] private Transform toggleOnUI, toggleOffUI;

    [SerializeField] public GameObject forTutoMask_23605_obj;
    
    public class Param
    {
        public ScoreModeInfoSon data;
        public int scoreModeInfoCode;

        public WWWFile.DownloadPath seasonBackgroundTextureDownloadPath;
    }

    private void InitLocalizeTextSettings()
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO:      
                if (GameStorage.PlayerStorage.Locale == "jp")
                {
                    this.activatedHeaderText.enableAutoSizing = true;
                    this.deActivatedHeaderText.enableAutoSizing = true;
                }
                break;
            
            default:
                this.activatedHeaderText.enableAutoSizing = false;
                this.deActivatedHeaderText.enableAutoSizing = false;
                break;
        }
    }
    
    public void InitLocales()
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                this.InitLocalizeTextSettings();
                break;
        }
        
        this.activatedHeaderText.text = this.deActivatedHeaderText.text = LocaleController.GetSystemLocale(450);
    }

    public void InitSeasonInfo(ScoreModeInfoSon data, WWWFile.DownloadPath texturePath)
    {
        this.seasonInfoView.Refresh(GetSeasonInfoParam());
    }

    SeasonInfoCellView.Params GetSeasonInfoParam()
    {
        SeasonInfoCellView.Params param = new SeasonInfoCellView.Params();

        int code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
        var data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);

        if (SBTime.Instance.ServerTime > data.DT_StartAt && SBTime.Instance.ServerTime < data.DT_EndAt)
        {
            param.viewState = SeasonInfoCellView.ViewState.Playing;

            // 이전시즌 보상 받았는지 체크해서 Reward 상태로 추가 구현 필요.
        }
        else if (SBTime.Instance.ServerTime > data.DT_StartAt && SBTime.Instance.ServerTime < data.DT_AdjustEndAt)
        {
            param.viewState = SeasonInfoCellView.ViewState.Adjust;
        }


        param.background = TextureController.GetTexturePath(data.GetEventResourceByTitleImage());

        param.seasonTitle = LocaleController.GetLocale(data.GetEventLocaleByNameLocale());

        param.playPeriod = LocaleController.GetSystemLocale(401) + data.DT_StartAt.ToString("yyyy.MM.dd HH:mm") + " ~ " + data.DT_EndAt.ToString("yyyy.MM.dd HH:mm");
        param.adjustPeriod = LocaleController.GetSystemLocale(402) + data.DT_EndAt.ToString("yyyy.MM.dd HH:mm") + " ~ " + data.DT_AdjustEndAt.ToString("yyyy.MM.dd HH:mm");

        param.adjustText = LocaleController.GetSystemLocale(407);
        param.receiveText = LocaleController.GetSystemLocale(404);
        param.finishText = LocaleController.GetSystemLocale(406);
        param.infoText = LocaleController.GetSystemLocale(403);

        return param;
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

        /*this.buffListScroller.SetData(
            buffCardList.Count, 
            (cell, view, cellIndex, dataIndex) =>
            {
                int index = cell.Di + dataIndex;
                return this.GetAllCardParam(index);
            });*/

        var buffThemeList = p.data.GetBuffCard();


       /* for(int i = 0; i < buffThemeList.Count; i++)
        {
            GameStorage.ThemeStorage.ThemeInfoMap[buffThemeList[i].GetThemeInfoSonByBuffTheme().Code]
        }*/
       
        /*var enumerator = GameStorage.ThemeStorage.ThemeInfoMap.GetEnumerator();
        while (enumerator.MoveNext())
        {
            try
            {
                var data = enumerator.Current.Value;
                if (data.ThemeData.Code  0)
                {
                    datas.Add(data);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning(e);
            }
        }*/


        this.buffListScroller.SetData(buffThemeList.Count,  (view, cellIndex, dataIndex) =>
        {
            // 해당 리스트, 배열의 아이템 인덱스 값.
            //  int index = cell.Di + dataIndex;
            return this.GetMyCardThemeCellViewParam(dataIndex, buffThemeList);
        }, (dataIndex) =>
        {
            return GameStorage.ThemeStorage.ThemeInfoMap[buffThemeList[dataIndex].BuffTheme].CardItems.Count;
            //GameStorage.ThemeStorage.ThemeSortList[dataIndex].CardItems.Count;
        });


        this.myCardListScroller.SetMyCardItem(this.GetMyCardViewParam(p.data));


        this.InitSeasonInfo(p.data, p.seasonBackgroundTextureDownloadPath);

        var contentLinkComp = GameScene.Instance.TutorialManager.GetContentLinkComponent("Game");
        contentLinkComp.AddRuntimeTarget(23605, this.forTutoMask_23605_obj);
    }

    public void RefreshMyCardItem(ScoreModeInfoSon data)
    {
        this.myCardListScroller.SetMyCardItem(this.GetMyCardViewParam(data));
    }

    ScoreModeThemeCellView.Params GetMyCardThemeCellViewParam(int dataIndex, List<ScoreBuffCardSon> buffThemeList)
    {
        ScoreModeThemeCellView.Params param = new ScoreModeThemeCellView.Params();

        var themeData = GameStorage.ThemeStorage.ThemeInfoMap[buffThemeList[dataIndex].BuffTheme];

        param.themeTitle = LocaleController.GetLocale(themeData.ThemeData.GetThemeLocaleSonByNameLocle());
        param.items = new List<MyCardRowCellView.Params>();

        for (int i = 0; i < themeData.CardItems.Count; i++)
        {
            MyCardRowCellView.Params itemParam = GetCardBookThemeCardParam(i, themeData);
            param.items.Add(itemParam);
        }

        return param;
    }

    MyCardRowCellView.Params GetCardBookThemeCardParam(int cardIndex, ThemeStorage.ThemeInfoData theme)
    {
        MyCardRowCellView.Params param = new MyCardRowCellView.Params();

        var cards = theme.CardItems;

        if (cardIndex >= cards.Count)
        {
            param.cardParam = null;
        }
        else
        {
            SonCardDto dto = new SonCardDto(cards[cardIndex].CardData.Code, 0, 0, 0, null, null, "", "", "");
            var newCard = new MyCardStorage.CardItem(dto);

            CardSmallView.Params cardParam = ViewController.GetSmallCardView(newCard);

            param.cardParam = cardParam;
           // param.grade = newCard.grade;
            param.infoType = MyCardRowCellView.InfoType.None;
        }

        return param;
    }

    SeasonDetailMyCardListScroller.Params GetMyCardViewParam(ScoreModeInfoSon scoreModeData)
    {
        SeasonDetailMyCardListScroller.Params param = new SeasonDetailMyCardListScroller.Params();

        List<MyCardRowCellView.Params> cardParams = new List<MyCardRowCellView.Params>();

        var buffThemeList = scoreModeData.GetBuffCard();
        List<int> buffThemeCodeList = new List<int>();
        for (int i = 0; i < buffThemeList.Count; i++)
        {
            buffThemeCodeList.Add(buffThemeList[i].BuffTheme);
        }

        var cards = GameStorage.MyCardStorage.BattleLeaderCards;
        for (int i = 0; i < cards.Count; i++)
        {
            MyCardRowCellView.Params cardParam = new MyCardRowCellView.Params();

             var cardItem = GameStorage.MyCardStorage.BattleLeaderCards[i];

            if (cardItem != null)
            {
                cardParam.cardParam = ViewController.GetSmallCardView(cardItem);
                cardParam.grade = cardItem.grade;
                cardParam.infoType = MyCardRowCellView.InfoType.Name;
                cardParam.nameText = (buffThemeCodeList.Contains(cardItem.ThemeData.Code)) ? string.Format(LocaleController.GetSystemLocale(456), scoreModeData.SeasonBuff) : string.Empty;
            }
            cardParams.Add(cardParam);
        }

        param.items = cardParams;
        return param;
    }

    public double Truncate(double value)
    {
        double aw;
        aw = Math.Truncate(value * 100) / 100;

        return aw;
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
