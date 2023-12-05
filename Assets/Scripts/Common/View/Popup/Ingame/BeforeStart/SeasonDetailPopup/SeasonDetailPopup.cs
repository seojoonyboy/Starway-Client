using System;
using Snowballs.Client.View;
using UnityEngine;
using UnityEngine.UI;

using DG.Tweening;
using Snowballs.Sheets.Data;
using Snowballs.Sheets;
using Snowballs.Client.Model;
using Snowballs.Network.Dto;
using System.Collections.Generic;
using Snowballs.Client.Scene;
using NaughtyAttributes;
using Snowballs.Util;

public class SeasonDetailPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("스코어 모드 창에서 시즌정보를 클릭했을때 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    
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
        public Popup parentPopup;
        public WWWFile.DownloadPath rewardBannerTextureDownloadPath;
        public WWWFile.DownloadPath seasonBackgroundTextureDownloadPath;
    }

    public override void OnOpen()
    {
        this.viewMode = GoodsView.ViewMode.CloverGoldDia;

        base.OnOpen();

        Params pB = this.paramBuffer as Params;

        SeasonDetailMainView.Param mainViewParam = new SeasonDetailMainView.Param();
        mainViewParam.scoreModeInfoCode = pB.scoreModeInfoCode;
        mainViewParam.data = pB.data;
        mainViewParam.seasonBackgroundTextureDownloadPath = pB.seasonBackgroundTextureDownloadPath;
        this.mainView.InitScroller(mainViewParam);

        var contentLinkContent = GameScene.Instance.TutorialManager.GetContentLinkComponent("Game");
        contentLinkContent.AddRuntimeTarget(23605, this.mainView.forTutoMask_23605_obj);
        GameScene.Instance.TutorialManager.PlayTutorial(14);

        //SeasonDetailRankingView.Param rankingViewParam = new SeasonDetailRankingView.Param();
        //rankingViewParam.scoreModeInfoCode = pB.scoreModeInfoCode;
        //rankingViewParam.detailPopup = this;
        //this.rankingView.InitScroller(rankingViewParam);



        SeasonDetailRewardView.Param rewardViewParam = new SeasonDetailRewardView.Param();
        rewardViewParam.scoreModeInfoCode = pB.scoreModeInfoCode;
        rewardViewParam.rewardBannerTexture = pB.rewardBannerTextureDownloadPath;
        this.rewardView.InitScroller(rewardViewParam);


        this.InitLocales();
        this.ToggleMenu(0);
        this.InitBg();
    }

    private void InitLocales()
    {
        this.mainView.InitLocales();
        //this.rankingView.InitLocales();
        this.rewardView.InitLocales();
    }

    public void ToggleMenu(int menuIndex)
    {
        CommonProcessController.PlayButtonSound();
        this.mainView.ToggleUI(menuIndex == 0);
        //this.rankingView.ToggleUI(menuIndex == 1);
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
        float screenHeight = GetComponent<RectTransform>().rect.height;
        float textureRatio = bgTextureHeight / bgTextureWidth;

        float targetWidth = screenHeight / textureRatio;
        this.bgRect.sizeDelta = new Vector2(targetWidth, screenHeight);
    }

    public void OnClickDeck()
    {
        CommonProcessController.PlayButtonSound();
        MyCardSelectPopup.Params param = new MyCardSelectPopup.Params();

        Params pB = this.paramBuffer as Params;

        param.Code = 110;
        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

        param.type = MyCardSelectPopup.PopupType.BattleMode;
        param.artistCount = 6; // �ӽ���.

        param.noneText = LocaleController.GetSystemLocale(511);
        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
        param.yesBtnLocaleCode = data[1].DesLocale;

        this.Hide();
        //pB.parentPopup.Hide();
        GameScene.Instance.GoodsView.ForcedActive(false);
        var popup = Popup.Load("MyCardSelectPopup", param, (popup, result) =>
        {
            this.Show();
            //pB.parentPopup.Show();
            GameScene.Instance.GoodsView.ForcedActive(true);
            if (result.isOnOk)
            {
                var selectPopup = (MyCardSelectPopup)popup;

                List<CardDelegateDto> delegateDto = new List<CardDelegateDto>();

                List<MyCardStorage.CardItem> leader = new List<MyCardStorage.CardItem>();
                for (int i = 0; i < param.artistCount; i++)
                {
                    leader.Add(null);
                }

                bool isAllNull = true;
                for (int i = 0; i < selectPopup.battleLeaderList.Count; i++)
                {
                    if (selectPopup.battleLeaderList[i] != null)
                    {
                        MyCardStorage.CardItem card = selectPopup.battleLeaderList[i];

                        CardDelegateDto dtd = new CardDelegateDto(card.cardID, i + 1);

                        delegateDto.Add(dtd);

                        leader[i] = card;

                        isAllNull = false;
                    }
                    else
                    {
                        leader[i] = null;
                    }
                }

                if (GameStorage.MyCardStorage.GetBattleLeaderCardCount() == 0 && isAllNull)
                {
                    return;
                }


                CardDelegateListDto listDto = new CardDelegateListDto(delegateDto.ToArray());

                var networkManager = GameScene.Instance.NetworkManager;

                CardDelegateListDto dtoList = listDto;

                List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
                for (int i = 0; i < dtoList.list.Length; i++)
                {
                    CodeIndexDto valueDto = new CodeIndexDto(dtoList.list[i].code, dtoList.list[i].index);
                    valueDtoList.Add(valueDto);
                }
                SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.SCORE_CARD_DECK, EquipKind.SON_CARD, valueDtoList.ToArray());

                RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                LoadingIndicator.Show();
                networkManager.Equip(requestDto, (response) =>
                {
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        LoadingIndicator.Hide();

                        GameStorage.MyCardStorage.SetBattleLeaderCard(leader);

                        Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);

                        this.mainView.RefreshMyCardItem(pB.data);
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        // ���� ó�� �ʿ�. 
                        // �˾��� ������
                    }
                });
            }
        });
    }


    public void OnClickHelp()
    {
        HelpPopup.Params param = new HelpPopup.Params();

        param.Code = 121;
        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
        param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());

        Params pB = this.paramBuffer as Params;
        //pB.parentPopup.Hide();
        this.Hide();
        var popup = Popup.Load("HelpPopup", param, (popup, result) =>
        {
            //pB.parentPopup.Show();
            this.Show();
        });
    }

    public void OnClickHome()
    {
        PopupRoot.Instance.CloseForcedAllPopup();        
    }
}
