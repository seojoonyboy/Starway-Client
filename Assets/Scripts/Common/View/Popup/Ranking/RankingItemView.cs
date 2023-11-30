using System;
using System.Collections.Generic;
using System.IO;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.View;
using UnityEngine;
using EnhancedUI.EnhancedScroller;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Util;
using TMPro;
using UnityEngine.UI;
using Assets.Scripts.Particle;

public class RankingItemView : EnhancedScrollerCellView
{
    [SerializeField] private TextMeshProUGUI nickNameText;
    
    [SerializeField] private RoundPortraitView portraitView;
    [SerializeField] private RawImage top1Icon, top2Icon, top3Icon;
    //[SerializeField] private Image normalRankIcon;


    [SerializeField] private TextMeshProUGUI normalRankNumText;
    [SerializeField] private TextMeshProUGUI starWayRankText, starwayHeader;
    [SerializeField] private TextMeshProUGUI levelText, levelHeader;
    [SerializeField] private Image BG;    
    [SerializeField] private Image BG2;    

    private RankingPopup.Item _data;
    public RankingPopup.Item Data => this._data;

    RankingPopup ranking;

    Color color;
    public void SetData(RankingPopup.Item data, RankingPopup rankingPopup)
    {
        this._data = data;
        this.ranking = rankingPopup;
        this.nickNameText.text = this.Data.nickName;
        this.starWayRankText.text = this.Data.starWayScore.HasValue ? this.Data.starWayScore.Value.ToString() : "-";
        this.levelText.text = this.Data.level.ToString();
        this.OnProfileChanged(data.profileCode);
        this.ToggleRankIcon();
    }
    
    private void OnProfileChanged(int profileCode)
    {
        RoundPortraitView.Params portraitViewParams = new RoundPortraitView.Params();

        ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();
        var profileImagePath = profileStorage.GetProfileImagePath(profileCode);
        if (File.Exists(profileImagePath))
        {
            var bytes = File.ReadAllBytes(profileImagePath);

            Texture2D texture = new Texture2D(1, 1);
            texture.LoadImage(bytes);
            portraitViewParams.mainImage = texture;
        }
        
        portraitView.Refresh(portraitViewParams);
    }

    private void ToggleRankIcon()
    {
        var rankNum = this.Data.rankNum;
        
        this.top1Icon.gameObject.SetActive(rankNum == 1);
        this.top2Icon.gameObject.SetActive(rankNum == 2);
        this.top3Icon.gameObject.SetActive(rankNum == 3);
        //if(this.Data.myRankNum && this.Data.rankNum >= 4)
        //{
        //    this.normalRankIcon.gameObject.SetActive(true);
        //}        
        //else
        //{
        //    this.normalRankIcon.gameObject.SetActive(false);
        //}
        this.normalRankNumText.gameObject.SetActive(rankNum >= 4);
        this.normalRankNumText.text = rankNum.ToString();
        MyRank();

        //if(this.normalRankNumText.gameObject.activeSelf)
        //{
        //    this.normalRankNumText.text = rankNum.ToString();
        //    if (this.Data.myRankNum)
        //    {
        //        this.normalRankNumText.color = Color.white;
        //    }
        //    else
        //    {
        //        this.normalRankNumText.color = Color.black;
        //    }
        //}             
    }

    public void MyRank()
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                break;

            default:
                if (this.Data.myRankNum)
                {
                    ColorUtility.TryParseHtmlString("#E89B15", out color);
                    starwayHeader.color = color;
                    levelHeader.color = color;
                }
                else
                {
                    ColorUtility.TryParseHtmlString("#EAC955", out color);
                    starwayHeader.color = color;
                    levelHeader.color = color;
                }
                break;
        }

        if(this.Data.myRankBG)
        {
            this.BG.gameObject.SetActive(true);
            this.BG2.gameObject.SetActive(false);
        }
        else
        {
            this.BG.gameObject.SetActive(false);
            this.BG2.gameObject.SetActive(true);
        }
    }

    public void Onclick()
    {
        LoadingIndicator.Show();
        CommonProcessController.PlayButtonSound();

        CodeDto codeDto = new CodeDto((int)this.Data.no);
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
                if(idCardDelegateCode != 0)
                {
                    var idCardResource = SBDataSheet.Instance.IDCardInfoSon[idCardDelegateCode].GetIDCardResourceSonByImage();
                    p.idCard = TextureController.GetTexturePath(idCardResource);
                }
                else
                {
                    p.idCard = null;
                }

                this.ranking.Hide();

                List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                var albumImagePath = GameStorage.RhythmGameStorage.rhythmSong.PlayerAlbumCover(p.playerDto.bestAlbum);

                if (albumImagePath != null)
                {
                    p.albumPath = TextureController.GetTexturePath(albumImagePath);
                }
                else
                {
                    p.albumPath = null;
                }

                if (albumImagePath != null)
                {
                    pathList.Add(p.albumPath);
                }

                TextureController.PreloadTexture(pathList, (result) =>
                {                    
                    Popup.Load("PlayerInfo/RenewPlayerInfoPopup", p, (popup, result) =>
                    {
                        this.ranking.Show();
                        if (result.isOnX)
                        {
                            // kill을 따로 해주고있어서 ..
                            //MoveEffect.PopupFadeEffect(ranking.sceneAppear,0f);
                        }
                    });
                });

            }
        });
    }
}
