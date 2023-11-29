using UnityEngine;
using UnityEngine.UI;
using TMPro;

using Snowballs.Client.View;
using System.Collections.Generic;
using Snowballs.Client.Model;
using Snowballs.Sheets;
using Snowballs.Client.Foundation;
using Snowballs.Network.Dto;
using System;
using Snowballs.Network.API;
using Snowballs.Util;
using Snowballs.Client.Scene;

public class SeasonDetailRankingView : View
{
    [SerializeField] private SeasonDetailRankingScroller rankingScroller;

    [SerializeField] private Button panelToggleButton;

    [SerializeField] private SeasonRankingCellView myRank;
    
    [SerializeField] private TextMeshProUGUI activatedHeaderText;
    [SerializeField] private TextMeshProUGUI deActivatedHeaderText;

    [SerializeField] private Transform toggleOnUI, toggleOffUI;
    public class Param
    {
        public int scoreModeInfoCode;
        public Popup detailPopup;
       // public List<SeasonRankingCellView.Params>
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


        int rankingCount = GameStorage.ScoreModeStorage.SeasonRank100.players.Length;

        this.rankingScroller.SetData(rankingCount, 140, (cell, dataIndex) =>
        {
            return this.GetSeasonRankingCellViewParam(dataIndex);
        }, (cell, dataIndex) =>
        {
            this.OpenPlayerInfo(dataIndex, p);
        });

        this.myRank.Refresh(this.GetMySeasonRankingParam());
    }

    public void OpenPlayerInfo(int dataIndex, Param param)
    {
        LoadingIndicator.Show();

        var data = GameStorage.ScoreModeStorage.SeasonRank100.players[dataIndex];

        CodeDto codeDto = new CodeDto((int)data.no);
        RequestDto<CodeDto> requestDto =
            new RequestDto<CodeDto>(
                0,
                codeDto,
                Guid.NewGuid().ToString(),
                SBTime.Instance.ISOServerTime
            );

        GamePlayer.FindSonPlayerInfo(requestDto, (playerDto) =>
        {
            LoadingIndicator.Hide();

            if ((playerDto != null) && (playerDto.code == (int)ResponseCode.OK))
            {

                //PlayerInfoPopup.Params p = new PlayerInfoPopup.Params();
                ReNewPlayerInfoPopup.Params p = new ReNewPlayerInfoPopup.Params();
                p.Code = 3;

                p.nickNameHeaderLocaleCode = 10201;
                p.levelHeaderLocaleCode = 10202;
                p.starWayHeaderLocaleCode = 10203;

                p.leaderCardHeaderLocaleCode = 10204;
                p.magazineHeaderLocaleCode = 10205;
                p.cardInvenHeaderLocaleCode = 10206;

                p.haveCardNumberTextLocaleCode = 10208;
                p.inventoryStatusTextLocaleCode = 10207;
                p.uidHeaderLocaleCode = 10209;

                p.isCloseBtnNeed = true;
                p.playerDto = playerDto.data;

                int magazineDelegateCode = (int)p.playerDto.lobby;
                if (magazineDelegateCode != 0)
                {
                    if (playerDto.data.lobbyKind == EquipKind.LOBBY_STAGE)
                    {
                        var magazineResource = SBDataSheet.Instance
                            .StageMagazinePicture[magazineDelegateCode]
                            .GetMagazineResourceBySmallImage();

                        p.magazinePath = TextureController.GetTexturePath(magazineResource);
                    }
                    else
                    {
                        var magazineResource = SBDataSheet.Instance
                         .SpecialMagazinePicture[magazineDelegateCode]
                         .GetMagazineResourceBySmallImage();

                        p.magazinePath = TextureController.GetTexturePath(magazineResource);
                    }
                }
                else
                {
                    p.magazinePath = null;
                }

                int idCardDelegateCode = p.playerDto.idCard;
                if (idCardDelegateCode != 0)
                {
                    var idCardResource = SBDataSheet.Instance.IDCardInfoSon[idCardDelegateCode].GetIDCardResourceSonByImage();
                    p.idCard = TextureController.GetTexturePath(idCardResource);
                }
                else
                {
                    p.idCard = null;
                }

                param.detailPopup.Hide();
                GameScene.Instance.GoodsView.ForcedActive(false);
                Popup.Load("PlayerInfo/RenewPlayerInfoPopup", p, (popup, result) =>
                {
                    GameScene.Instance.GoodsView.ForcedActive(true);
                    param.detailPopup.Show();
                });
            }
        });
    }


    SeasonRankingCellView.Params GetSeasonRankingCellViewParam(int dataIndex)
    {
        SeasonRankingCellView.Params param = new SeasonRankingCellView.Params();

        var data = GameStorage.ScoreModeStorage.SeasonRank100.players[dataIndex];

        param.profilePath = (data.profile == 0 || SBDataSheet.Instance.ProfileSon[data.profile] == null) ? null : TextureController.GetTexturePath(SBDataSheet.Instance.ProfileSon[data.profile].GetProfileResourceByImage());

        param.rank = data.rank;
        param.nickname = data.name;

        param.scoreTitle = LocaleController.GetSystemLocale(405);
        param.score = data.score.ConvertCommaString();

        param.isMe = (data.no == GameStorage.PlayerStorage.PlayerDto.uid) ? true : false;

        return param;
    }

    SeasonRankingCellView.Params GetMySeasonRankingParam()
    {
        SeasonRankingCellView.Params param = new SeasonRankingCellView.Params();

        var data = GameStorage.ScoreModeStorage.SeasonRank100.player;

        param.profilePath = (data.profile == 0) ? null : TextureController.GetTexturePath(SBDataSheet.Instance.ProfileSon[data.profile].GetProfileResourceByImage());

        param.rank = data.rank;
        param.nickname = data.name;

        param.scoreTitle = LocaleController.GetSystemLocale(405);
        param.score = data.score.ConvertCommaString();

        param.isMe = true;

        return param;
    }
}
