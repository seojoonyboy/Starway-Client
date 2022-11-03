using System;
using UnityEngine;
using UnityEngine.UI;

using DG.Tweening;
using TMPro;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;

public class SeasonDetailPopup : Popup
{
    [SerializeField] private Transform subMenuLineObj;
    [SerializeField] private Transform seasonInfoPanel, rankingPanel, rewardPanel;
    [SerializeField] private TextMeshProUGUI on_seasonInfoHeaderText, on_rankingHeaderText, on_rewardHeaderText;
    [SerializeField] private TextMeshProUGUI off_seasonInfoHeaderText, off_rankingHeaderText, off_rewardHeaderText;
    [SerializeField] private Button seasonInfoToggleButton, rankingToggleButton, rewardToggleButton;

    [SerializeField] private SeasonDetailBuffListScroller buffListScroller;
    [SerializeField] private SeasonDetailMyCardListScroller myCardListScroller;

    [SerializeField] private Image rewardBannerImage;
    
    public new class Params : Popup.Params
    {
        public int scoreModeInfoCode;
        public Texture2D rewardBannerTexture;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();

        Params pB = this.paramBuffer as Params;
        this.InitBuffListScroller(pB);
        
        this.InitLocales();
        this.ToggleMenu(0);
        
        this.rewardBannerImage.sprite = Sprite.Create(
            pB.rewardBannerTexture,
            new Rect(0.0f, 0.0f, pB.rewardBannerTexture.width, pB.rewardBannerTexture.height), 
            new Vector2(0.5f, 0.5f), 
            100.0f
        );
    }

    private void InitLocales()
    {
        this.on_seasonInfoHeaderText.text = LocaleController.GetSystemLocale(450);
        this.off_seasonInfoHeaderText.text = LocaleController.GetSystemLocale(450);
        
        this.on_rankingHeaderText.text = LocaleController.GetSystemLocale(451);
        this.off_rankingHeaderText.text = LocaleController.GetSystemLocale(451);
        
        this.on_rewardHeaderText.text = LocaleController.GetSystemLocale(452);
        this.off_rewardHeaderText.text = LocaleController.GetSystemLocale(452);
    }

    private void InitBuffListScroller(Params pB)
    {
        var buffCardList = GameStorage.SeasonBuffStorage.GetCurrentSeasonBuffList(pB.scoreModeInfoCode);
        
        this.buffListScroller.SetData(
            buffCardList.Count, 
            (cell, view, cellIndex, dataIndex) =>
            {
                int index = cell.Di + dataIndex;
                return this.GetAllCardParam(index);
            });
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

    public void ToggleMenu(int menuIndex)
    {
        this.seasonInfoToggleButton.transform.Find("Active").gameObject.SetActive(menuIndex == 0);
        this.seasonInfoToggleButton.transform.Find("Deactive").gameObject.SetActive(menuIndex != 0);
        this.rankingToggleButton.transform.Find("Active").gameObject.SetActive(menuIndex == 1);
        this.rankingToggleButton.transform.Find("Deactive").gameObject.SetActive(menuIndex != 1);
        this.rewardToggleButton.transform.Find("Active").gameObject.SetActive(menuIndex == 2);
        this.rewardToggleButton.transform.Find("Deactive").gameObject.SetActive(menuIndex != 2);
        
        this.seasonInfoPanel.gameObject.SetActive(menuIndex == 0);
        this.rankingPanel.gameObject.SetActive(menuIndex == 1);
        this.rewardPanel.gameObject.SetActive(menuIndex == 2);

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
