using System;
using System.Collections.Generic;
using System.IO;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.view;
using UnityEngine;
using EnhancedUI.EnhancedScroller;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Util;
using TMPro;
using UnityEngine.UI;

public class RankingItemView : EnhancedScrollerCellView
{
    [SerializeField] private TextMeshProUGUI nickNameText;
    
    [SerializeField] private RoundPortraitView portraitView;
    [SerializeField] private RawImage top1Icon, top2Icon, top3Icon;
    [SerializeField] private Image normalRankIcon;


    [SerializeField] private TextMeshProUGUI normalRankNumText;
    [SerializeField] private TextMeshProUGUI starWayRankText, starwayHeader;
    [SerializeField] private TextMeshProUGUI levelText, levelHeader;
    [SerializeField] private Image BG;    
    [SerializeField] private Image BG2;    

    private RankingPopup.Item _data;
    public RankingPopup.Item Data => this._data;

    Color color;
    public void SetData(RankingPopup.Item data)
    {
        this._data = data;
        
        this.nickNameText.text = this.Data.nickName;
        this.starWayRankText.text = this.Data.starWayScore.HasValue ? this.Data.starWayScore.Value.ToString() : "-";
        this.levelText.text = this.Data.level.ToString();
        this.OnProfileChanged(data.profileCode);
        this.ToggleRankIcon();
    }
    
    private void OnProfileChanged(int profileCode)
    {
        RoundPortraitView.Params portraitViewParams = new RoundPortraitView.Params();
        
        ProfileStorage profileStorage = GameStorage.Instance.GetStorage<ProfileStorage>();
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
        //this.normalRankIcon.gameObject.SetActive(rankNum >= 4);
        
        if (rankNum < 4)
        {
            this.normalRankNumText.gameObject.SetActive(false);
            MyRank();
        }
        else
        {
            MyRank();
            this.normalRankNumText.gameObject.SetActive(true);
            this.normalRankNumText.text = rankNum.ToString();
            if(this.Data.myRankNum)
            {
                this.normalRankNumText.color = Color.white;
                this.normalRankIcon.gameObject.SetActive(true);
            }
            else
            {
                this.normalRankNumText.color = Color.black;
                this.normalRankIcon.gameObject.SetActive(false);                
            }            
        }

      
    }

    public void MyRank()
    {
        if (this.Data.myRankNum)
        {
            this.BG.gameObject.SetActive(true);
            this.BG2.gameObject.SetActive(false);
           
            ColorUtility.TryParseHtmlString("#E89B15", out color);
            starwayHeader.color = color;
            levelHeader.color = color;
        }
        else
        {
            this.BG.gameObject.SetActive(false);
            this.BG2.gameObject.SetActive(true);
            ColorUtility.TryParseHtmlString("#EAC955", out color);
            starwayHeader.color = color;
            levelHeader.color = color;

        }
    }

    public void Onclick()
    {
        LoadingIndicator.Show();
        
        CodeDto codeDto = new CodeDto((int)this.Data.no);
        RequestDto<CodeDto> requestDto =
            new RequestDto<CodeDto>(
                0, 
                codeDto, 
                Guid.NewGuid().ToString(), 
                SBTime.Instance.ISOServerTime
            );
        
        GamePlayer.FindPlayerInfo(requestDto, (playerDto) =>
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
                
                p.haveCardNumberTextLocaleCode = 10207;
                p.inventoryStatusTextLocaleCode = 10208;
                p.uidHeaderLocaleCode = 10209;
                
                p.isCloseBtnNeed = true;
                p.playerDto = playerDto.data;
                
                int magazineDelegateCode = (int)p.playerDto.delegatePhoto;
                if (magazineDelegateCode != 0)
                {
                    if (playerDto.data.delegatePhotoKind == MagazineKind.STAGE)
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
                
                //Popup.Load("PlayerInfo/PlayerInfoPopup", p, (popup, result) => { });
                Popup.Load("PlayerInfo/RenewPlayerInfoPopup", p, (popup, result) => { });
            }
        });
    }
}
