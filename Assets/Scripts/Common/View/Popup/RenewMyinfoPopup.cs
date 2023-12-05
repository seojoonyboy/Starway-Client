using System;
using UnityEngine;
using UnityEngine.UI;

using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Client.View;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Util;

using DG.Tweening;
using TMPro;
using System.Collections.Generic;
using Snowballs.Sheets;
using Assets.Scripts.Particle;
using NaughtyAttributes;
using Snowballs.Client.Controller.IdCard;
using Snowballs.Client.Controller.Profile;

public class RenewMyinfoPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("로비 -> 프로필 클릭 // 내정보 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("Rect관련 주의해야 합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private DOTweenAnimation closeBtnAnim;
    [SerializeField] private DOTweenAnimation configBtnAnim;

    [SerializeField] private TMPro.TMP_InputField nickNameInputField;
    [SerializeField] private TMPro.TMP_InputField uidInputField;
    
    [SerializeField] private TextMeshProUGUI userLevel;
    [SerializeField] private TextMeshProUGUI starwayLevel;

    [Header("로컬라이즈 대상 텍스트들")]
    [SerializeField] private TextMeshProUGUI nickNameHeaderText, uidHeaderText;
    [SerializeField] private TextMeshProUGUI leaderCardHeaderText, magazineHeaderText;
    [SerializeField] private TextMeshProUGUI profileText, businessCardText;

    [SerializeField] private RoundPortraitView portraitView;

    [SerializeField] private List<MyCardMainLeaderView> cards;

    //[SerializeField] private GameObject magazineOn;
    //[SerializeField] private GameObject magazineOff;
    [SerializeField] private RawImage magazineImage;
    [SerializeField] private Sprite nameCardBasicSprite;            //SWEB
    
    [SerializeField] private GameObject profileImage;
    [SerializeField] private GameObject businessCardIDefalut;       //SWAT
    [SerializeField] private GameObject businessCardImage;          //SWEB
    
    [SerializeField] private TextMeshProUGUI totalHeader, totalValue;

    [SerializeField] private GameObject popup;                      //SWAT
    
    MyCardStorage.CardItem selectedDecoCard;
    MyCardView myCardView;
    bool isBindEvent = false;
    
    [SerializeField] private RawImage rhythmAlbum;
    [SerializeField] private Texture defult;
    [SerializeField] private TextMeshProUGUI noAlbum;
    [SerializeField] private TextMeshProUGUI Info_Rhythm;
    [SerializeField] private TextMeshProUGUI noticeText;
    [SerializeField] private TextMeshProUGUI infoPuzzleTitleText;
    [SerializeField] private TextMeshProUGUI infoRhythmTitleText;

    private ToggleType currentType;
    public new class Params : Popup.Params
    {
        public Int32? nickNameHeaderLocaleCode;
        public Int32? uidHeaderLocaleCode;

        public Int32? subPanelHeader1LocaleCode;
        public Int32? subPanelHeader2LocaleCode;

        public Int32? gameConfigButtonLocaleCode;

        public Int32? leaderCardHeaderLocaleCode;
        public Int32? magazineHeaderLocaleCode;
        public Int32? cardInvenHeaderLocaleCode;

        public Int32? haveCardNumberTextLocaleCode;
        public Int32? inventoryStatusTextLocaleCode;
        public Int32? totalCardCode;
        public Int32? profileChange;
        public Int32? businessCardChange;


        public List<MyCardMainLeaderView.Param> cardParams;
        public List<CardGradeType> cardGrade;
        public WWWFile.DownloadPath magazinePath;
        public WWWFile.DownloadPath albumPath;
    }


    public enum ToggleType
    {
        None,
        MyInfo,
        Profile
    }

    private void Start()
    {
        BroadcastTunnel<string, int>.Add("com.snowballs.SWAT.ProfileChanged", this.OnProfileChanged);
        BroadcastTunnel<string, int>.Add("com.snowballs.SWAT.IdCardChanged", this.OnIdCardChanged);

        if (GameStorage.PlayerStorage.PlayerDto.idCard != 0)
        {
            businessCardImage.transform.GetComponent<RawImage>().SetTexture(
                TextureController.GetTexturePath(SBDataSheet.Instance.IDCardInfoSon[GameStorage.PlayerStorage.PlayerDto.idCard].GetIDCardResourceSonByImage()));

            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    break;
                
                default:
                    businessCardIDefalut.gameObject.SetActive(false);
                    break;
            }
        }
        //default 장착 상태
        else
        {
            businessCardImage.transform.GetComponent<RawImage>().texture = this.nameCardBasicSprite.texture;
            
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    businessCardImage.transform.GetComponent<RawImage>().texture = this.nameCardBasicSprite.texture;
                    businessCardImage.gameObject.SetActive(true);
                    break;
                
                default:
                    businessCardIDefalut.gameObject.SetActive(true);
                    
                    MoveEffect.PopupFadeEffect(popup,1f);
                    break;
            }
        }       
    }

    public override void Close()
    {
        base.Close();

        BroadcastTunnel<string, int>.Remove("com.snowballs.SWAT.ProfileChanged", this.OnProfileChanged);
        BroadcastTunnel<string, int>.Remove("com.snowballs.SWAT.IdCardChanged", this.OnIdCardChanged);

        DOTween.Kill("popupFade");
    }

    private void OnProfileChanged(int profileCode)
    {
        RoundPortraitView.Params portraitViewParams = new RoundPortraitView.Params();

        ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();
        var profileImagePath = profileStorage.GetProfileImagePath(profileCode);

        WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
            WWWFile.TYPE.Bytes, String.Empty, profileImagePath);

        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                TextureController.GetTexture(downloadPath, true, (boolRes, texture) =>
                {
                    portraitViewParams.mainImage = texture;
                    portraitView.Refresh(portraitViewParams);
                });
                break;
            
            default:
                TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
                {
                    portraitViewParams.mainImage = texture;
                    businessCardIDefalut.gameObject.SetActive(false);
                    portraitView.Refresh(portraitViewParams);
                });
                break;
        }
    }
    private void OnIdCardChanged(int idCode)
    {
        var profileStorage = GameStorage.Instance.GetStorage<IDCardInfoStorage>();
        var profileImagePath = profileStorage.GetIDCardImagePath(idCode);

        var downloadPath = new WWWFile.DownloadPath(
            WWWFile.TYPE.Bytes, String.Empty, profileImagePath);

        if (idCode != 0)
        {
            TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
            {
                switch (CommonProcessController.GetNameString())
                {
                    case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                        break;
                    
                    default:
                        businessCardIDefalut.gameObject.SetActive(false);
                        break;
                }
                
                businessCardImage.gameObject.SetActive(true);
                businessCardImage.GetComponent<RawImage>().texture = texture;
            });
        }
    }

    public override void OnOpen()
    {
        Params pB = (Params)paramBuffer;

        base.OnOpen();

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        nickNameInputField.text = playerStorage.PlayerName;
        uidInputField.text = playerStorage.PlayerUID;

        userLevel.text = playerStorage.GetCurrentNormalStageLevel.ToString();
        if(playerStorage.GetCurrentChallengeStageLevel > 0)
        {
            starwayLevel.text = playerStorage.GetCurrentChallengeStageLevel.ToString();
        }
        else
        {
            starwayLevel.text = "0";
        }
        

        this.SetLocales();

        RoundPortraitView.Params portraitViewParams = new RoundPortraitView.Params();

        ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();
        int equipedProfile = playerStorage.EquipedProfile;

        if (equipedProfile != 0)
        {
            var profileImagePath = profileStorage.GetProfileImagePath(equipedProfile);

            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, profileImagePath);

            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    TextureController.GetTexture(downloadPath, true, (boolRes, texture) =>
                    {
                        if (boolRes)
                            portraitViewParams.mainImage = texture;

                        portraitView.Refresh(portraitViewParams);
                    });
                    break;
                
                default:
                    TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
                    {
                        if (boolRes)
                            portraitViewParams.mainImage = texture;

                        portraitView.Refresh(portraitViewParams);
                    });
                    break;
            }
        }
        else
        {
            portraitViewParams.mainImage = null;
            portraitView.Refresh(portraitViewParams);
        }

        for (int i = 0; i < cards.Count; i++)
        {
            cards[i].Refresh(pB.cardParams[i]);
        }

        //if (pB.magazinePath != null)
        //{
        //    this.magazineImage.SetTexture(pB.magazinePath);
        //    this.magazineOn.gameObject.SetActive(true);
        //    this.magazineOff.gameObject.SetActive(false);
        //}
        //else
        //{
        //    this.magazineOn.gameObject.SetActive(false);
        //    this.magazineOff.gameObject.SetActive(true);
        //}

        if (pB.albumPath != null)
        {
            noAlbum.gameObject.SetActive(false);
            rhythmAlbum.gameObject.SetActive(true);
            TextureController.GetTexture(pB.albumPath, true, (boolRes, texture) =>
            {
                if (boolRes)
                    rhythmAlbum.texture = texture;                
            });
        }
        else
        {
            noAlbum.gameObject.SetActive(true);
            rhythmAlbum.gameObject.SetActive(false);
            noAlbum.text = LocaleController.GetSystemLocale(10116);
        }

        Info_Rhythm.text = LocaleController.GetSystemLocale(10115);

        int count = GameStorage.Instance.GetStorage<MyCardStorage>().MyCardCount;

    }

    private void SetLocales()
    {
        Params pB = (Params)paramBuffer;

        if (pB.uidHeaderLocaleCode.HasValue)
        {
            this.uidHeaderText.text = this.GetSystemLocale(pB.uidHeaderLocaleCode.Value);
        }

        if (pB.nickNameHeaderLocaleCode.HasValue)
        {
            this.nickNameHeaderText.text = this.GetSystemLocale(pB.nickNameHeaderLocaleCode.Value);
        }

        if (pB.leaderCardHeaderLocaleCode.HasValue)
        {
            this.leaderCardHeaderText.text = this.GetSystemLocale(pB.leaderCardHeaderLocaleCode.Value);
        }


        if (pB.magazineHeaderLocaleCode.HasValue)
        {
            this.magazineHeaderText.text = this.GetSystemLocale(pB.magazineHeaderLocaleCode.Value);
        }

        if(pB.profileChange.HasValue)
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    break;
                
                default:
                    this.profileText.text = this.GetSystemLocale(pB.profileChange.Value);
                    break;
            }
        }

        if(pB.businessCardChange.HasValue)
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    break;
                
                default:
                    this.businessCardText.text = this.GetSystemLocale(pB.businessCardChange.Value);
                    break;
            }
        }

        MyCardStorage myCardStorage = GameStorage.Instance.GetStorage<MyCardStorage>();
        if ((myCardStorage != null) && (pB.haveCardNumberTextLocaleCode.HasValue))
        {
            string localeText = this.GetSystemLocale(pB.haveCardNumberTextLocaleCode.Value);

            this.totalValue.text = localeText
                 .Replace("{0}", myCardStorage.GetBestLeaderCardCount().ToString())
                .Replace("{1}", myCardStorage.BestLeaderCards.Count.ToString());
        }

        if ((myCardStorage != null) && (pB.inventoryStatusTextLocaleCode.HasValue))
        {
            string localeText = this.GetSystemLocale(pB.inventoryStatusTextLocaleCode.Value);            
            this.totalValue.text = localeText.Replace("{0}", myCardStorage.GetBestLeaderCardCount().ToString()).Replace("{1}", myCardStorage.BestLeaderCards.Count.ToString());
        }

        noticeText.text = LocaleController.GetSystemLocale(10505);
        infoPuzzleTitleText.text = LocaleController.GetSystemLocale(40705);
        infoRhythmTitleText.text = LocaleController.GetSystemLocale(40704);
    }

    private void ReOpen()
    {
        this.currentType = ToggleType.None;
        this.OnOpen();
    }

    public void OnGameSettingsBtn()
    {
        CommonProcessController.PlayButtonSound();
        
        GameConfigPopup.Params p = new GameConfigPopup.Params();
        p.Code = 12;
        p.gameConfigBtnLocaleCode = 10500;

        p.languageBtnTextLocaleCode = 10501;
        p.notifyBtnTextLocaleCode = 10505;
        p.ruleBtnTextLocaleCode = 10514;

        p.PolicyBtnTextLocaleCode = 10515;

        p.serviceBtnTextLocaleCode = 10507;
        p.couponBtnTextLocaleCode = 10508;

        p.accountConnectBtnTextLocaleCode = 10510;
        p.logoutBtnTextLocaleCode = 10511;
        p.leaveBtnTextLocaleCode = 10512;

        p.noticeUrl = GameScene.Instance.NetworkManager.GetNoticeUrl + "?lang=" + GameStorage.PlayerStorage.Locale;
        p.policyUrl = LocaleController.GetExtraLocale(2);
        p.termsUrl = LocaleController.GetExtraLocale(1);
        p.serviceUrl = GameScene.Instance.NetworkManager.GetCSUrl + "?lang=" + GameStorage.PlayerStorage.Locale;
        p.accountUrl = LocaleController.GetExtraLocale(1);


        p.currentVersionTitle = LocaleController.GetSystemLocale(10513);
        p.currentVersionValue = Application.version;
        p.neeedUpdateText = LocaleController.GetSystemLocale(10522);// "업그레이드 필요";
        p.isNeedUpdate = false;


        p.currentAccountText = LocaleController.GetSystemLocale(10509);
        p.guestText = LocaleController.GetSystemLocale(10516);
        p.snowballText = LocaleController.GetSystemLocale(10521);

        p.isSnowballAccount = string.IsNullOrEmpty(PlayerPrefs.GetString("GUEST"));
        p.accountCenterText = LocaleController.GetSystemLocale(10510);


        p.isCloseBtnNeed = true;

        this.Hide();

        Popup.Load("GameConfigPopup", p, (popup, result1) =>
        {
            this.Show();
        });
    }

    public void OnNicknameChangeBtn()
    {
        CommonProcessController.PlayButtonSound();
        TextInpupPopup.Params p = new TextInpupPopup.Params();
        p.Code = 7;
        p.context1LocaleCode = 10401;
        p.context3LocaleCode = 10402;
        p.confirmBtnTextLocaleCode = 10403;
        p.isCloseBtnNeed = true;
        p.needCostIcon = true;
        p.defaultInputVal = GameStorage.Instance.GetStorage<PlayerStorage>().PlayerName;
        //p.defaultButtonInteractable = false;
        p.defaultButtonInteractable = true;
        p.placeholderLocaleCode = 15202;

        p.isChangeNickname = true;
        p.nickname = GameStorage.PlayerStorage.PlayerName;

        this.Hide();
        Popup.Load("NickName/TextInputPopup", p, (popup, res) =>
        {
            if (res.isOnOk)
            {
                YesNoPopup.Params ynP = new YesNoPopup.Params();
                ynP.Code = 8;
                ynP.contextLocaleCode = 10404;
                ynP.sideContextLocaleCode = 10405;
                ynP.yesBtnLocaleCode = 10407;
                ynP.noBtnLocaleCode = 10406;

                popup.Hide();
                Popup.Load("System/YesNoPopup", ynP, (popup1, result1) =>
                {
                    if (result1.isOnOk)
                    {
                        //로딩 show
                        LoadingIndicator.Show();

                        // 닉네임 설정
                        TextInpupPopup textInpupPopup = (TextInpupPopup)popup;
                        var inputStr = textInpupPopup.InputString();

                        string nickname = inputStr;
                        RequestDto<String> changeReq = new RequestDto<String>(0, nickname, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                        GamePlayer.ChangeNickname(changeReq, (_res) =>
                        {
                            //로딩 Hide
                            LoadingIndicator.Hide();

                            if ((ResponseCode)_res.code == ResponseCode.OK)
                            {
                                PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                                playerStorage.ConsumeGoods(PaymentItem.FreeDiamond, SBDataSheet.Instance.GameConfig[5].integerValue);
                                playerStorage.PlayerDto.name = nickname;
                                this.nickNameInputField.text = nickname;

                                ConfirmPopup.Params cfP = new ConfirmPopup.Params();
                                cfP.Code = 9;
                                cfP.contextLocaleCode = 10408;
                                cfP.yesBtnLocaleCode = 10409;
                                cfP.isCloseBtnNeed = true;

                                Popup.Load("System/ConfirmPopup", cfP, (popup2, result2) => { this.Show(); });
                            }
                            else
                            {
                                if ((ResponseCode)_res.code == ResponseCode.GameCurrencyNotEnough)
                                {
                                    ConfirmWithIconPopup.Params cfP = new ConfirmWithIconPopup.Params();
                                    cfP.Code = 41;
                                    cfP.iconImage = GameScene.Instance.DiaIcon();
                                    cfP.isCloseBtnNeed = false;

                                    Popup.Load("System/ConfirmWithIconPopup", cfP, (popup2, result2) =>
                                    {
                                        SceneController.OpenScene(SceneController.Scene.Shop);
                                        OnTriggerX();
                                    });
                                }
                                if ((ResponseCode)_res.code == ResponseCode.GamePlayerNicknameNotAvailableWord)
                                {
                                    this.Hide();
                                    ViewController.OpenConfirmPopup(10, (isOk) =>
                                    {
                                        this.Show();
                                    });
                                }
                                else if((ResponseCode)_res.code == ResponseCode.GamePlayerNicknameIsTooShortOrTooLong)
                                {
                                    ViewController.OpenConfirmPopup(10, (isOk) =>
                                    {
                                        this.Show();
                                    });
                                }
                                else if ((ResponseCode)_res.code == ResponseCode.GamePlayerDuplicateNickname)
                                {
                                    this.Hide();
                                    ViewController.OpenConfirmPopup(11, (isOk) =>
                                    {
                                        this.Show();
                                    });
                                }
                            }
                        });
                    }
                    else
                    {
                        this.Show();
                    }
                });
            }
            else
            {
                this.Show();
            }
        });
    }

    public void CopyUserID()
    {
        GUIUtility.systemCopyBuffer = this.uidInputField.text;

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        var localeText = LocaleController.GetSystemLocale(12);
        
#if SBDebug
        SBDebug.Log("G = " + PlayerPrefs.GetString("GUEST"));
        SBDebug.Log("R = " + PlayerPrefs.GetString("REFRESH_TOKEN"));
        SBDebug.Log("E = " + PlayerPrefs.GetString("REFRESH_TOKEN_EXPIRES_IN"));
#endif

        Toast.Active(localeText, 0.8f);
    }

    public void OnConfigBtn()
    {
        configBtnAnim.DOPlay();
        configBtnAnim.onComplete.AddListener(() =>
        {
            this.OnTriggerOk();
        });
    }

    public void Profile()
    {
        CommonProcessController.PlayButtonSound();

        ProfileController.Open();
    }

    public void IdCard()
    {
        CommonProcessController.PlayButtonSound();
        IdCardController.Open();
    }

    public void OnNoticeButton()
    {
        CommonProcessController.PlayButtonSound();
        
        Params param = (Params)this.paramBuffer;

        string noticeUrl = GameScene.Instance.NetworkManager.GetNoticeUrl + "?lang=" + GameStorage.PlayerStorage.Locale;

        GameScene.Instance.OpenWebView(noticeUrl);
    }

    public void onBestCard()
    {
        CommonProcessController.PlayButtonSound();
        MyCardSelectPopup.Params param = new MyCardSelectPopup.Params();

        param.Code = 110;
        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

        param.type = MyCardSelectPopup.PopupType.BestCard;
        param.decoCard = this.selectedDecoCard;

        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                param.artistCount = 6;
                break;
            
            default:
                param.artistCount = 9;
                break;
        }
        param.noneText = LocaleController.GetSystemLocale(511);

        this.Hide();

        var popup = Popup.Load("MyCardSelectPopup", param, (popup, result) =>
        {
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
                for (int i = 0; i < selectPopup.bestLeaderList.Count; i++)
                {
                    if (selectPopup.bestLeaderList[i] != null)
                    {
                        MyCardStorage.CardItem card = selectPopup.bestLeaderList[i];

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




                CardDelegateListDto listDto = new CardDelegateListDto(delegateDto.ToArray());

                var networkManager = GameScene.Instance.NetworkManager;

                CardDelegateListDto dtoList = listDto;

                List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
                for (int i = 0; i < dtoList.list.Length; i++)
                {
                    CodeIndexDto valueDto = new CodeIndexDto(dtoList.list[i].code, dtoList.list[i].index);
                    valueDtoList.Add(valueDto);
                }
                SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.BEST_CARD, EquipKind.SON_CARD, valueDtoList.ToArray());

                RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                LoadingIndicator.Show();
                networkManager.Equip(requestDto, (response) =>
                {
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        LoadingIndicator.Hide();

                        GameStorage.MyCardStorage.SetBestLeaderCard(leader);

                        RenewMyinfoPopup.Params P = new RenewMyinfoPopup.Params();

                        P.cardParams = this.GetLeaderCardParam();

                        for (int i = 0; i < GameStorage.MyCardStorage.BestLeaderCards.Count; i++)
                        {
                            this.cards[i].Refresh(P.cardParams[i]);
                        }
                        this.OnRefresh();
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        // 예외 처리 필요.
                        // 팝업을 띄우던가
                    }
                });

                if (GameStorage.MyCardStorage.GetBestLeaderCardCount() == 0 && isAllNull)
                {
                    this.Show();
                    return;
                }
                else
                {
                    Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);
                }

                this.Show();                
            }
            else
            {
                this.Show();
            }
        });
    }

    void OnRefresh()
    {
        Params pB = (Params)paramBuffer;
        MyCardStorage myCardStorage = GameStorage.Instance.GetStorage<MyCardStorage>();

        if ((myCardStorage != null) && (pB.haveCardNumberTextLocaleCode.HasValue))
        {
            string localeText = this.GetSystemLocale(pB.haveCardNumberTextLocaleCode.Value);

            this.totalValue.text = localeText
                 .Replace("{0}", myCardStorage.GetBestLeaderCardCount().ToString())
                .Replace("{1}", myCardStorage.BestLeaderCards.Count.ToString());
        }

        if ((myCardStorage != null) && (pB.inventoryStatusTextLocaleCode.HasValue))
        {
            string localeText = this.GetSystemLocale(pB.inventoryStatusTextLocaleCode.Value);
            this.totalValue.text = localeText.Replace("{0}", myCardStorage.GetBestLeaderCardCount().ToString()).Replace("{1}", myCardStorage.BestLeaderCards.Count.ToString());
        }
    }

    List<MyCardMainLeaderView.Param> GetLeaderCardParam()
    {
        List<MyCardMainLeaderView.Param> param = new List<MyCardMainLeaderView.Param>();

        int slotNumber = CommonProcessController.GetNameString() == CommonProcessController.KWONEUNBIINFO ? 9 : 8;
        for (int i = 0; i < slotNumber; i++)
        {
            MyCardMainLeaderView.Param leader = new MyCardMainLeaderView.Param();

            var cards = GameStorage.MyCardStorage.BestLeaderCards;

            if (i < cards.Count)
            {
                if (cards[i] != null)
                {
                    leader.isEquip = true;
                    leader.grade = cards[i].grade;
                    leader.cardParam = ViewController.GetSmallCardView(cards[i]);
                    leader.skillIcon = cards[i].GetSkillIconPath(cards[i].grade);
                }
                else
                {
                    leader.isEquip = false;
                }
            }
            else
            {
                leader.isEquip = false;
            }

            param.Add(leader);
        }

        return param;
    }
}
