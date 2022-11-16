using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.view;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Util;

using DG.Tweening;
using TMPro;
using System.Collections.Generic;
using Snowballs.Sheets;
using Assets.Scripts.Particle;
using Snowballs.Sheets.Data;
using BestHTTP.Extensions;

public class RenewMyinfoPopup : Popup
{
    private DOTweenAnimation doTweenAnim;

    [SerializeField] private DOTweenAnimation closeBtnAnim;
    [SerializeField] private DOTweenAnimation configBtnAnim;

    [SerializeField] private TMPro.TMP_InputField nickNameInputField;
    [SerializeField] private TMPro.TMP_InputField uidInputField;

    //[SerializeField] private Button nicknameChangeBtn;
    
    //[SerializeField] private GameObject profileItem;
    //[SerializeField] private Transform profileScrollContent;

    [SerializeField] private MyInfoSubPanelView[] subPanelViews;
    [SerializeField] private TextMeshProUGUI userLevel;

    [Header("로컬라이즈 대상 텍스트들")]    
    [SerializeField] private TextMeshProUGUI nickNameHeaderText, uidHeaderText;    
    [SerializeField] private TextMeshProUGUI leaderCardHeaderText, magazineHeaderText;
    [SerializeField] private TextMeshProUGUI profileText, businesscardText;
    //[SerializeField] private TextMeshProUGUI gameConfigBtnText;

    [SerializeField] private RoundPortraitView portraitView;

    [SerializeField] private List<MyCardMainLeaderView> cards;

    [SerializeField] private GameObject magazineOn;
    [SerializeField] private GameObject magazineOff;
    [SerializeField] private RawImage magazineImage;

    [SerializeField] private GameObject profileImage;
    [SerializeField] private GameObject businessCardIDefalut, businessCardImage;
    [SerializeField] private TextMeshProUGUI totalHeader, totalValue;
    [SerializeField] private GameObject popup;


    MyCardStorage.CardItem selectedDecoCard;
    MyCardView myCardView;
    bool isBindEvent = false;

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
    }
     

    public enum ToggleType
    {
        None,
        MyInfo,
        Profile
    }

    private void Start()
    {
        this.doTweenAnim = GetComponent<DOTweenAnimation>();

        BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.ProfileChanged", this.OnProfileChanged);
        

        if (BusinessManagePopup.equipOn)
        {
            businessCardImage.transform.GetComponent<RawImage>().SetTexture(
                TextureController.GetTexturePath(SBDataSheet.Instance.IDCardInfoSon[GameStorage.PlayerStorage.idCard.Code].GetIDCardResourceSonByImage()));
            businessCardIDefalut.gameObject.SetActive(false);

        }
        MoveEffect.ScreenChangeEffect(MoveEffect.SCENETYPE.POPUPAPPEAR, 1f, popup);
    }

    public override void Close()
    {
        base.Close();

        BroadcastTunnel<string, int>.Remove("com.snowballs.SWHJ.ProfileChanged", this.OnProfileChanged);
    }

    private void OnProfileChanged(int profileCode)
    {
        RoundPortraitView.Params portraitViewParams = new RoundPortraitView.Params();

        ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();
        var profileImagePath = profileStorage.GetProfileImagePath(profileCode);

        WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
            WWWFile.TYPE.Bytes, String.Empty, profileImagePath);
        TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
        {
            portraitViewParams.mainImage = texture;
            portraitView.Refresh(portraitViewParams);
        });
    }

    public override void OnOpen()
    {
        Params pB = (Params)paramBuffer;

        base.OnOpen();

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        nickNameInputField.text = playerStorage.PlayerName;
        uidInputField.text = playerStorage.PlayerUID;

        userLevel.text = playerStorage.GetCurrentNormalStageLevel.ToString();
        

        this.SetLocales();        

        RoundPortraitView.Params portraitViewParams = new RoundPortraitView.Params();

        ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();
        int equipedProfile = playerStorage.EquipedProfile;
        
        if (equipedProfile != 0)
        {
            var profileImagePath = profileStorage.GetProfileImagePath(equipedProfile);

            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, profileImagePath);
            TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
            {
                if (boolRes)
                    portraitViewParams.mainImage = texture;

                portraitView.Refresh(portraitViewParams);
            });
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

        if (pB.magazinePath != null)
        {
            this.magazineImage.SetTexture(pB.magazinePath);
            this.magazineOn.gameObject.SetActive(true);
            this.magazineOff.gameObject.SetActive(false);
        }
        else
        {
            this.magazineOn.gameObject.SetActive(false);
            this.magazineOff.gameObject.SetActive(true);
        }

        int count = GameStorage.Instance.GetStorage<MyCardStorage>().MyCardCount;        

        //totalCards.text = "카드 " + count.ToString() + " / 999";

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

        Debug.Log("leaderCardHeaderText : " + this.GetSystemLocale(pB.leaderCardHeaderLocaleCode.Value));

        //if (pB.gameConfigButtonLocaleCode.HasValue)
        //{
        //    this.gameConfigBtnText.text = this.GetSystemLocale(pB.gameConfigButtonLocaleCode.Value);
        //}

        if (pB.magazineHeaderLocaleCode.HasValue)
        {
            this.magazineHeaderText.text = this.GetSystemLocale(pB.magazineHeaderLocaleCode.Value);
        }

        if(pB.profileChange.HasValue)
        {
            this.profileText.text = this.GetSystemLocale(pB.profileChange.Value);
        }

        if(pB.businessCardChange.HasValue)
        {
            this.businesscardText.text = this.GetSystemLocale(pB.businessCardChange.Value);
        }
        
        MyCardStorage myCardStorage = GameStorage.Instance.GetStorage<MyCardStorage>();
        if ((myCardStorage != null) && (pB.haveCardNumberTextLocaleCode.HasValue))
        {
            string localeText = this.GetSystemLocale(pB.haveCardNumberTextLocaleCode.Value);

            this.totalValue.text = localeText
                 .Replace("{0}", myCardStorage.MyCardCount.ToString())
                .Replace("{1}", myCardStorage.AllCardCount.ToString());
        }

        if ((myCardStorage != null) && (pB.inventoryStatusTextLocaleCode.HasValue))
        {
            string localeText = this.GetSystemLocale(pB.inventoryStatusTextLocaleCode.Value);
            Debug.Log(localeText.Replace("{0}", myCardStorage.MyCardCount.ToString()).Replace("{1}", myCardStorage.AllCardCount.ToString()));
            this.totalValue.text = localeText.Replace("{0}", myCardStorage.MyCardCount.ToString()).Replace("{1}", myCardStorage.AllCardCount.ToString());
        }

        
        //string _localeText = this.GetSystemLocale(pB.totalCardCode.Value);
        

        //this.totalValue.text = _localeText
        //       .Replace("{0}", myCardStorage.MyCardCount.ToString())
        //      .Replace("{1}", myCardStorage.AllCardCount.ToString());

        

        //if ((pB.totalCardCode.HasValue))
        //{
            
        //    this.totalValue.text = _localeText
        //         .Replace("{0}", myCardStorage.MyCardCount.ToString())
        //        .Replace("{1}", myCardStorage.AllCardCount.ToString());
        //}
        //this.totalValue.text = myCardStorage.MyCardCount + " / " + myCardStorage.AllCardCount;
        //Debug.Log("보유 수 : " + myCardStorage.MyCardCount);
        //Debug.Log("전체 수 : " + myCardStorage.AllCardCount);

        this.totalHeader.text = "카드";
        //this.totalValue.text = myCardStorage.MyCardCount + " / " + myCardStorage.AllCardCount;
    }

    private void ReOpen()
    {
        this.currentType = ToggleType.None;
        this.OnOpen();
    }

    public void OnGameSettingsBtn()
    {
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

        TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_setting", 1);

        Popup.Load("GameConfigPopup", p, (popup, result1) =>
        {
            this.Show();
        });
    }

    public void OnNicknameChangeBtn()
    {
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
        string localeText = string.Empty;
        if (playerStorage.Locale == "ko")
        {
            localeText = SBDataSheet.Instance.SystemLocale[12].KoKR;
        }
        else if (playerStorage.Locale == "en")
        {
            localeText = SBDataSheet.Instance.SystemLocale[12].EnUS;
        }
        else
        {
            localeText = SBDataSheet.Instance.SystemLocale[12].KoKR;
        }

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
        ProfilePopup.Params p = new ProfilePopup.Params();
        p.Code = 123;
        p.yesBtnLocaleCode = 10304;
        p.sideContextLocaleCode = 10308;
        
        TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_profile", 1);

        // 팝업 접근 
        Popup.Load("Profile/ProfileSetting/ProfilePopup", p, (popup, result) => {
            if (result.isOnOk)
            {
                ProfilePopup.profileSortCount = -1;

                var networkManager = GameScene.Instance.NetworkManager;

                CodeIndexDto[] codeValueDtos = new CodeIndexDto[1]
                {
                    new CodeIndexDto(GameStorage.PlayerStorage.PlayerDto.profile, 0)
                };
                SonPlayerEquipDto codeDto = new SonPlayerEquipDto(false, EquipType.PROFILE, EquipKind.SON_PROFILE, codeValueDtos);
                RequestDto<SonPlayerEquipDto> req = new RequestDto<SonPlayerEquipDto>(0, codeDto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                networkManager.Equip(req, dto =>
                {
                    TapjoyUnity.Tapjoy.TrackEvent("UserAction", "change_profile", 1);

                    CommonProcessController.PlayVoice(AudioController.VoiceBundle.ProfileEquip);
                    BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.ProfileChanged", GameStorage.PlayerStorage.PlayerDto.profile);
                });
            }
            else if (result.isOnX)
            {
                ProfilePopup.profileSortCount = -1;
            }
            
            GoodsView.Instance.Hide();
        });
    }

    public void businessCard()
    {
        BusinessPopup.Params p = new BusinessPopup.Params();
        p.Code = 122;
        p.yesBtnLocaleCode = 622;
        p.sideContextLocaleCode = 621;

        Popup.Load("Profile/BusinessCard/BusinessPopup", p, (popup, result) => {

            if (result.isOnOk)
            {
                BusinessPopup.sortCount = -1;

                //CodeDto codeDto = new CodeDto(BusinessPopup.afterEquip);
                //RequestDto<CodeDto> req = new RequestDto<CodeDto>(
                //    1,
                //    codeDto,
                //    Guid.NewGuid().ToString(),
                //    SBTime.Instance.ISOServerTime
                //);
                //GamePlayer.ChangeProfile(req, dto =>
                //{
                //    TapjoyUnity.Tapjoy.TrackEvent("UserAction", "change_profile", 1);

                var networkManager = GameScene.Instance.NetworkManager;
                GameStorage.PlayerStorage.idCard.Code = BusinessPopup.afterEquip;
                CodeIndexDto[] codeValueDtos = new CodeIndexDto[1]
                {
                                     new CodeIndexDto( GameStorage.PlayerStorage.idCard.Code, 0)
                };
                SonPlayerEquipDto codeDto = new SonPlayerEquipDto(false, EquipType.ID_CARD, EquipKind.NORMAL, codeValueDtos);
                RequestDto<SonPlayerEquipDto> req = new RequestDto<SonPlayerEquipDto>(0, codeDto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                networkManager.Equip(req, dto =>
                {
                    if (GameStorage.PlayerStorage.idCard.Code != -1)
                    {
                        businessCardImage.GetComponent<RawImage>().SetTexture(
                     TextureController.GetTexturePath(SBDataSheet.Instance.IDCardInfoSon[GameStorage.PlayerStorage.idCard.Code].GetIDCardResourceSonByImage()));
                        businessCardIDefalut.gameObject.SetActive(false);
                    }
                });

        
                //CommonProcessController.PlayVoice(AudioController.VoiceBundle.ProfileEquip);
                //BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.ProfileChanged", BusinessPopup.afterEquip);
                //    //});
            }
            else if (result.isOnX)
            {
                BusinessPopup.sortCount = -1;
            }
            
            GoodsView.Instance.Hide();
        });
    }

    public void OnNoticeButton()
    {
        Params param = (Params)this.paramBuffer;

        string noticeUrl = GameScene.Instance.NetworkManager.GetNoticeUrl + "?lang=" + GameStorage.PlayerStorage.Locale;

        GameScene.Instance.OpenWebView(noticeUrl);
    }

    public void onBestCard()
    {
        MyCardSelectPopup.Params param = new MyCardSelectPopup.Params();

        param.Code = 110;
        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

        param.type = MyCardSelectPopup.PopupType.BestCard;
        param.decoCard = this.selectedDecoCard;
        param.artistCount = 8;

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

                if (GameStorage.MyCardStorage.GetLeaderCardCount() == 0 && isAllNull)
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
                SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.BEST_CARD, EquipKind.SON_CARD, valueDtoList.ToArray());

                RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                LoadingIndicator.Show();
                networkManager.Equip(requestDto, (response) =>
                {
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        LoadingIndicator.Hide();

                        GameStorage.MyCardStorage.SetBestLeaderCard(leader);

                        Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);

                        RenewMyinfoPopup.Params P = new RenewMyinfoPopup.Params();

                        P.cardParams = this.GetLeaderCardParam();

                        for (int i = 0; i < GameStorage.MyCardStorage.BestLeaderCards.Count; i++)
                        {
                            this.cards[i].Refresh(P.cardParams[i]);
                        }

                        //this.myCardView.MyCardDeckView.MyCardDeckBattleView.Refresh(this.GetBattleLeaderCardParam());
                        //this.myCardView.MyCardDeckView.MyCardDeckBattleView.Refresh(this.GetLeaderCardParam());
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        // 예외 처리 필요. 
                        // 팝업을 띄우던가
                    }
                });


                //var selectPopup = (MyCardSelectPopup)popup;

                //List<MyCardStorage.CardItem> leader = new List<MyCardStorage.CardItem>();
                //for (int i = 0; i < param.artistCount; i++)
                //{
                //    leader.Add(null);
                //}

                //for (int i = 0; i < selectPopup.bestLeaderList.Count; i++)
                //{
                //    if (selectPopup.bestLeaderList[i] != null)
                //    {
                //        MyCardStorage.CardItem card = selectPopup.bestLeaderList[i];

                //        leader[i] = card;
                //    }
                //    else
                //    {
                //        leader[i] = null;
                //    }
                //}

                //// 서버 통신 추가 필요.                                   
                //GameStorage.MyCardStorage.SetBestLeaderCard(leader);   



                // 임시임.
                //string list = string.Empty;

                //for (int i = 0; i < GameStorage.MyCardStorage.BestLeaderCards.Count; i++)
                //{
                //    if (GameStorage.MyCardStorage.BestLeaderCards[i] != null)
                //    {
                //        if (string.IsNullOrEmpty(list))
                //        {
                //            list += string.Format("{0}", GameStorage.MyCardStorage.BestLeaderCards[i].cardID);
                //        }
                //        else
                //        {
                //            list += string.Format("&{0}", GameStorage.MyCardStorage.BestLeaderCards[i].cardID);
                //        }
                //    }
                //    else
                //    {
                //        if (string.IsNullOrEmpty(list))
                //        {
                //            list += string.Format("{0}", "0");
                //        }
                //        else
                //        {
                //            list += string.Format("&{0}", "0");
                //        }
                //    }
                //}
                //GameStorage.MyCardStorage.BestCardLeader = list;
                //// 임시 여기까지.

                //Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);

                //this.myCardView.MyCardDeckView.MyCardDeckBattleView.Refresh(this.GetBestCardParam());

                
                               
                this.Show();
            }  
            else
            {
                this.Show();
            }
            
            GoodsView.Instance.Hide();
        });
    }

    List<MyCardMainLeaderView.Param> GetLeaderCardParam()
    {
        List<MyCardMainLeaderView.Param> param = new List<MyCardMainLeaderView.Param>();

        for (int i = 0; i < 8; i++)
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
