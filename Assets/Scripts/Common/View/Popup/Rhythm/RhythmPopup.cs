using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DG.Tweening;
using UnityEngine;
using EnhancedUI;

using Snowballs.Util;

using Snowballs.Sheets;
using Snowballs.Network.Dto;
using Snowballs.Sheets.Data;

using Snowballs.Client.Type;
using Snowballs.Client.View;
using Snowballs.Client.Foundation;
using Snowballs.Client.Model;
using Snowballs.Client.Controller;
using Snowballs.Client.View.MyCard;
using TMPro;
using UnityEngine.UI;
using NaughtyAttributes;
using Snowballs.Client.Scene;
using static Artistar.Rhythm.Core.InGameLoadingData;
using Cysharp.Threading.Tasks;
using UnityEngine.Networking;

public class RhythmPopup : Popup
{

    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("리듬로비->곡 선택 버튼 클릭시 // 게임준비 팝업입니다.")]


    [SerializeField] private TextMeshProUGUI titleSong;
    [SerializeField] private TextMeshProUGUI headerTitleSong;
    [SerializeField] private TextMeshProUGUI songAlbum;
    [SerializeField] private TextMeshProUGUI difficultyName;
    [SerializeField] private TextMeshProUGUI songSpeed;
    [SerializeField] private TextMeshProUGUI claerRank;
    [SerializeField] private TextMeshProUGUI heighScore;
    [SerializeField] private TextMeshProUGUI shieldText;
    [SerializeField] private TextMeshProUGUI CritsText;
    [SerializeField] private TextMeshProUGUI averageText;

    [SerializeField] private TextMeshProUGUI headerShieldText;
    [SerializeField] private TextMeshProUGUI headerCritsText;
    [SerializeField] private TextMeshProUGUI headerAverageText;

    [SerializeField] private TextMeshProUGUI headerMVText;
    [SerializeField] private TextMeshProUGUI headerNormalText;
    [SerializeField] private TextMeshProUGUI headerStageText;
        
    [SerializeField] private TextMeshProUGUI headerDifficultyText;
    [SerializeField] private TextMeshProUGUI headerSpeedText;
    [SerializeField] private TextMeshProUGUI headerHeighScroeText;    

    [SerializeField] private TextMeshProUGUI headerBackGroundTypeText;    
    
    [SerializeField] private TextMeshProUGUI autoText;    

    [SerializeField] private Sprite[] album;
    [SerializeField] private RawImage albumBG;

    [SerializeField] private GameObject[] backgroundType;
    [SerializeField] private Sprite[] backgroundTypeImage;

    [SerializeField] private RhythmLeaderCard[] cardSmallWithSkillViews;

    [SerializeField] private TextMeshProUGUI cardRank;
    [SerializeField] private TextMeshProUGUI flipcard;
    [SerializeField] private Image leaderCardsRank;

    [SerializeField] private GameObject startBtn;

    [SerializeField] private FlowTitle flowTitle;

    [SerializeField] private Image rankImage;
    [SerializeField] private Sprite[] rankImages;



    private int songCode;

    private int backgroundTypeNumber = 0;

    public new class Params : Popup.Params
    {
        public string Title;
        public int code;
        public string albumName;        
        public string difficultyLock;
        public int rank;
        public string score;
        public int albumCode;        
        public bool isMV;
        public bool isNormal;
        public bool isStage;
        public WWWFile.DownloadPath texture;

    }

    // Start is called before the first frame update
    void Start()
    {
        Params pB = this.paramBuffer as RhythmPopup.Params;
        //titleSong.text = pB.Title;
        songCode = pB.code;
        songAlbum.text = pB.albumName;
        difficultyName.text = pB.difficultyLock;
        songSpeed.text = GameStorage.RhythmNoteSpeed.ToString("F1");
        //if(pB.rank != null) claerRank.text = pB.rank;
        //else claerRank.text = "-";
        if(pB.rank != 0)
        {
            rankImage.gameObject.SetActive(true);
            rankImage.sprite = rankImages[pB.rank - 1];
        }
        else
        {
            rankImage.gameObject.SetActive(false);
        }
        if (pB.score != null) heighScore.text = pB.score;
        else heighScore.text = "-";
        
        albumBG.SetTexture(pB.texture, true);


        backgroundType[0].SetActive(pB.isMV);
        backgroundType[1].SetActive(pB.isNormal);
        backgroundType[2].SetActive(pB.isStage);

        if(pB.isMV)
        {
            backgroundType[0].GetComponent<Image>().sprite = backgroundTypeImage[0];
            backgroundType[1].GetComponent<Image>().sprite = backgroundTypeImage[1];
            backgroundType[2].GetComponent<Image>().sprite = backgroundTypeImage[1];
        }
        else if(!pB.isMV && pB.isNormal)
        {
            backgroundType[0].GetComponent<Image>().sprite = backgroundTypeImage[1];
            backgroundType[1].GetComponent<Image>().sprite = backgroundTypeImage[0];
            backgroundType[2].GetComponent<Image>().sprite = backgroundTypeImage[1];
        }
        else if (!pB.isMV && !pB.isNormal && pB.isStage)
        {
            backgroundType[0].GetComponent<Image>().sprite = backgroundTypeImage[1];
            backgroundType[1].GetComponent<Image>().sprite = backgroundTypeImage[1];
            backgroundType[2].GetComponent<Image>().sprite = backgroundTypeImage[0];
        }
        initLocale();
        InitLeaderCardsBuff();
        InitLeaderCards();
        InitText(pB);
        var contentLink = GameScene.Instance.TutorialManager.GetContentLinkComponent("Game");
        contentLink.AddRuntimeTarget(23706, this.startBtn);
        
        GameScene.Instance.TutorialManager.PlayTutorial(13);
    }


    void InitText(Params pb)
    {
        this.flowTitle.SetText(pb.Title);
    }

    void InitLeaderCardsBuff()
    {
        cardRank.text = GameStorage.MyCardStorage.RhythmLeaderCardsGrade.ToString();
        //leaderCardsRank.fillAmount = GameStorage.MyCardStorage.RhythmLeaderCardsGradeValue;
        int vla = (int)GameStorage.MyCardStorage.RhythmLeaderCardsGrade;
        //leaderCardsRank.fillAmount = (vla / 5f) + 0.1f;
        if(vla == 1)
        {
            leaderCardsRank.fillAmount = (vla / 5f + 0.05f);
        }
        else leaderCardsRank.fillAmount = (vla / 5f);


        var lifeDecrease = GameStorage.MyCardStorage.RhythmLeaderCardsLifeDecreasePercent;
        var shield = LocaleController.GetSystemLocale(40104);
        shieldText.text = shield.Replace("{s}", lifeDecrease.ToString());

        var cardCritical = GameStorage.MyCardStorage.RhythmLeaderCardsAllCriticalPercent;
        var crits = LocaleController.GetSystemLocale(40106);
        CritsText.text = crits.Replace("{c}", cardCritical.ToString());

        var cardBonus = GameStorage.MyCardStorage.RhythmLeaderCardsAllBonusScore;
        var average = LocaleController.GetSystemLocale(40108);
        averageText.text = average.Replace("{v}", cardBonus.ToString());
    }

    void initLocale()
    {
        headerShieldText.text = LocaleController.GetSystemLocale(40103);
        headerCritsText.text = LocaleController.GetSystemLocale(40105);
        headerAverageText.text = LocaleController.GetSystemLocale(40107);
        headerMVText.text = LocaleController.GetSystemLocale(40109);
        headerNormalText.text = LocaleController.GetSystemLocale(40110);
        headerStageText.text = LocaleController.GetSystemLocale(40111);
        flipcard.text = LocaleController.GetSystemLocale(40102);
        headerTitleSong.text = LocaleController.GetSystemLocale(40113);
        headerDifficultyText.text = LocaleController.GetSystemLocale(40114);
        headerSpeedText.text = LocaleController.GetSystemLocale(40115);        
        headerHeighScroeText.text = LocaleController.GetSystemLocale(40117);
        autoText.text = LocaleController.GetSystemLocale(40051);
        headerBackGroundTypeText.text = LocaleController.GetSystemLocale(40116);

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnRhythmStart()
    {
        /*LoadingIndicator.Show();

        // 이거때문에 안됨. 공용으로 호출하게 수정필요.
        GoodsView.Instance.canChangeView = true;

        SceneController.OpenScene(SceneController.Scene.RhythmInGameLoading, () =>
        {
            this.Close();
            LoadingIndicator.Hide();
        });*/


        var data = SBDataSheet.Instance.RhythmHPInfo[1];
        PaymentItem item = (PaymentItem)SBDataSheet.Instance.ItemProduction[data.RhythmRestartItem].ConnectCode;

        if (GameStorage.PlayerStorage.GetCurrencyItemValue(item) >= data.RhythmRestartItemCnt)
        {
            Debug.Log("곡 코드 : " + songCode);
            Debug.Log("곡 명 : " + titleSong.text);

            // 일단 묶어둠 필요에 따라 추가 구현 필요
            void GoodEffect()
            {
                GoodsView.Instance.canChangeView = false;

                GoodsEffects goodsEffects = GameScene.Instance.GoodsEffects;
                goodsEffects.GoodsAnimate(
                    1,
                    TailEffectType.RhythmTicket,
                    2.0f,
                    GoodsView.Instance.HeartIconPos,
                    startBtn.transform,
                    () =>
                    {
                    //첫플레이시 튜토리얼 진행여부를 묻는 팝업을 먼저 띄운다.
                    //수락하면 시작 직전 팝업은 따로 띄우지 않고 튜토리얼 노트로 인게임을 진입한다.
                    //거부하면 기존에 선택한 팝업을 띄운다.
                    //TODO : 실제 Locale 적용

                });
            }


            Params pB = this.paramBuffer as RhythmPopup.Params;

            GameStorage.RhythmGameStorage.StartStageInfo = new RhythmGameStorage.StartStage();
            GameStorage.RhythmGameStorage.StartStageInfo.difficulty = (DifficultyType)Enum.Parse(typeof(DifficultyType), pB.difficultyLock);
            if (backgroundTypeNumber == 0)
            {
                for (int i = 0; i < backgroundType.Length; i++)
                {
                    if (backgroundType[i].activeSelf)
                    {
                        backgroundTypeNumber = i + 1;
                        break;
                    }
                }
            }
            GameStorage.RhythmGameStorage.StartStageInfo.type = (BackgroundType)backgroundTypeNumber;
            GameStorage.RhythmGameStorage.StartStageInfo.musicCode = pB.code;


            DownloadCheckPopup.Params param = new DownloadCheckPopup.Params();

            param.dummyHeaderText = LocaleController.GetBuiltInLocale(1); // 로케일 추가 필요.
            param.dummyYesBtnContext = LocaleController.GetSystemLocale(40503);
            param.dummyNoBtnContext = LocaleController.GetSystemLocale(40504);
            param.downloadingText = LocaleController.GetSystemLocale(40500);
            param.rhythmPopup = this;
            param.musicCode = pB.code;
            param.musicFilePath = SBDataSheet.Instance.RhythmSongList[pB.code].RhythmSongLink;

            if (!GameStorage.RhythmGameStorage.StartStageInfo.IsCheckMusicVersion)
            {
                LoadingIndicator.Show();
                this.CheckFileSize((isSuccess, text) =>
                {
                    param.isNeedDownload = true;
                    param.dummyContext = text;

                    Popup.Load("DownloadCheckPopup", param, (popup, result) =>
                    {
                        if (result.isOnOk) this.OnTriggerOk();
                        else this.OnTriggerX();
                    }, (popup) =>
                    {
                        LoadingIndicator.Hide();
                    });
                });
            }
            else
            {
                this.OnTriggerOk();
            }
        }
        else
        {
            this.Hide();
            ViewController.OpenRhythmTicketBuyPopup((isOk) =>
            {
                this.Show();
            });
        }
    }

    private void CheckFileSize(Action<bool, string> callback)
    {
        string[] musicUrl = SBDataSheet.Instance.RhythmSongList[GameStorage.RhythmGameStorage.StartStageInfo.musicCode].RhythmSongLink.Split("?v=");

        StartCoroutine(GetFileSize(musicUrl[0], (size) =>
        {
            var mbSize = this.ToMegaByte(size);

            if (mbSize < 1.0d)
            {
                mbSize = 1.0d;
            }

            string text  = string.Format(LocaleController.GetSystemLocale(40501), mbSize) + "\n\n" + LocaleController.GetSystemLocale(40502);

            callback(true, text);
     
        }));
    }
    IEnumerator GetFileSize(string url, Action<uint> resut)
    {
        UnityWebRequest uwr = UnityWebRequest.Head(url);
        yield return uwr.SendWebRequest();
        string size = uwr.GetResponseHeader("Content-Length");

        if (uwr.result != UnityWebRequest.Result.Success)
        {
            SBDebug.Log("Download title image error : " + uwr.result);
            if (resut != null)
                resut(0);
        }
        else
        {
            if (resut != null)
                resut(Convert.ToUInt32(size));
        }
    }

    private double ToMegaByte(uint byteSize)
    {
        const int scale = 1024;
        float mbSize = (float)byteSize / scale / scale;
        return Math.Round(mbSize, 2);
    }

    public void OnRhythmDeckAutoEquip(GameObject go)
    {
        if (GameStorage.MyCardStorage.GetRhythmLeaderCardEmptyIndex() == -1 || GameStorage.MyCardStorage.MyCardCount == 0)
        {
            Toast.Active(LocaleController.GetSystemLocale(20), 0.5f);
            return;
        }

        GameStorage.MyCardStorage.PreAutoRhythmEquip();

        var networkManager = GameScene.Instance.NetworkManager;

        var delegateList = GameStorage.MyCardStorage.GetRhythmCurrentDelegateListDto();
        List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
        for (int i = 0; i < delegateList.list.Length; i++)
        {
            CodeIndexDto valueDto = new CodeIndexDto(delegateList.list[i].code, delegateList.list[i].index);
            valueDtoList.Add(valueDto);
        }
        SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.RHYTHM_CARD_DECK, EquipKind.SON_CARD, valueDtoList.ToArray());

        RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

        LoadingIndicator.Show();

        networkManager.Equip(requestDto, (response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                LoadingIndicator.Hide();

                GameStorage.MyCardStorage.AutoRhythmEquip();

                Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);
                
                InitLeaderCards();
                InitLeaderCardsBuff();
            }
            else
            {
                LoadingIndicator.Hide();
                // 예외 처리 필요. 
                // 팝업을 띄우던가
            }
        });

    }


    public void InitLeaderCards()
    {
        MyCardStorage myCardStorage = GameStorage.Instance.GetStorage<MyCardStorage>();
        var leaderCards = myCardStorage.RhythmLeaderCards;
        if (leaderCards == null) leaderCards = new List<MyCardStorage.CardItem>();        
        for (int i = 0; i < leaderCards.Count; i++)
        {
            RhythmLeaderCard.Param leader = new RhythmLeaderCard.Param();
            if (leaderCards[i] != null)
            {
                leader.isEquip = true;
                leader.cardParam = this.GetSmallCardParam(leaderCards[i]);
            }
            else
            {
                leader.isEquip = false;
            }

            
            //TODO 로케일 적용
            var criticalPercentage = GameStorage.MyCardStorage.RhythmLeaderCardCriticalPercent(i);
            var shieldPercentage = GameStorage.MyCardStorage.RhythmLeaderCardLifeDecreasePercent(i);
            var maxCardBonusScore = GameStorage.MyCardStorage.GetMaxCardLeveBonusScore();
            var currentCardBonusScore = GameStorage.MyCardStorage.RhythmLeaderCardLevelBonusScore(i);
            
            StringBuilder message = new StringBuilder();

            var shieldLocaleText = LocaleController.GetSystemLocale(40073);
            shieldLocaleText = shieldLocaleText.Replace("{s}", shieldPercentage.ToString());

            // var criticalLocaleText = LocaleController.GetSystemLocale(40074);
            // criticalLocaleText = criticalLocaleText.Replace("{c}", criticalPercentage.ToString());

            var levelScoreLocaleText = LocaleController.GetSystemLocale(40075);
            levelScoreLocaleText = levelScoreLocaleText
                .Replace("{v}", currentCardBonusScore.ToString())
                .Replace("{vv}", maxCardBonusScore.ToString());
            
            message
                .Append(shieldLocaleText)
                .Append("\n \n")
                .Append(levelScoreLocaleText);
            
            leader.rearCardMessage = message.ToString();
            cardSmallWithSkillViews[i].Refresh(leader);
        }
    }

    CardSmallView.Params GetSmallCardParam(MyCardStorage.CardItem card)
    {
        CardSmallView.Params param = new CardSmallView.Params();

        if (card != null)
            param = ViewController.GetSmallCardView(card);

        return param;
    }
    
    public void OnClickCard()
    {
        MyCardScene.myCardForcedState = MyCardScene.ViewState.ClickRhythm;

        SceneController.OpenScene(SceneController.Scene.MyCard, (() =>
        {
            this.OnTriggerX();
        }));
    }

    public void backgroundTypeOnOff(int number)
    {
        for(int i = 0; i < backgroundType.Length; i++)
        {
            if(number == i)
            {
                backgroundType[i].GetComponent<Image>().sprite = backgroundTypeImage[0];
            }
            else
            {
                backgroundType[i].GetComponent<Image>().sprite = backgroundTypeImage[1];
            }
        }

        backgroundTypeNumber = (number + 1);
    }

    public void OnClickCardRearViewButton()
    {
        MyCardStorage myCardStorage = GameStorage.Instance.GetStorage<MyCardStorage>();
        var leaderCards = myCardStorage.RhythmLeaderCards;
        if (leaderCards == null) leaderCards = new List<MyCardStorage.CardItem>();        
        for (int i = 0; i < leaderCards.Count; i++)
        {
            cardSmallWithSkillViews[i].OnActivateRearCard();
        }
    }
}
