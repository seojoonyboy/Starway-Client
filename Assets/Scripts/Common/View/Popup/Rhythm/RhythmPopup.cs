using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

public class RhythmPopup : Popup
{

    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("리듬로비->곡 선택 버튼 클릭시 // 게임준비 팝업입니다.")]


    [SerializeField] private TextMeshProUGUI titleSong;
    [SerializeField] private TextMeshProUGUI songAlbum;
    [SerializeField] private TextMeshProUGUI difficultyName;
    [SerializeField] private TextMeshProUGUI songSpeed;
    [SerializeField] private TextMeshProUGUI claerRank;
    [SerializeField] private TextMeshProUGUI heighScore;
    [SerializeField] private TextMeshProUGUI shieldText;
    [SerializeField] private TextMeshProUGUI CritsText;
    [SerializeField] private TextMeshProUGUI averageText;

    [SerializeField] private Sprite[] album;
    [SerializeField] private Image albumBG;

    [SerializeField] private GameObject[] backgroundType;
    [SerializeField] private Sprite[] backgroundTypeImage;

    [SerializeField] private RhythmLeaderCard[] cardSmallWithSkillViews;

    [SerializeField] private TextMeshProUGUI cardRank;
    [SerializeField] private Image leaderCardsRank;


    private int songCode;

    public new class Params : Popup.Params
    {
        public string Title;
        public int code;
        public string albumName;
        public string difficultyLock;
        public string rank;
        public string score;
        public int albumCode;
        public int backgroundType;

    }

    // Start is called before the first frame update
    void Start()
    {
        Params pB = this.paramBuffer as RhythmPopup.Params;
        titleSong.text = pB.Title;
        songCode = pB.code;
        songAlbum.text = pB.albumName;
        difficultyName.text = pB.difficultyLock;
        songSpeed.text = GameStorage.RhythmNoteSpeed.ToString("F1");
        if(pB.rank != null) claerRank.text = pB.rank;
        else claerRank.text = "-";
        if (pB.score != null) heighScore.text = pB.score;
        else heighScore.text = "-";
        
        if(pB.albumCode == 1) albumBG.sprite = album[0];        
        else if(pB.albumCode == 2) albumBG.sprite = album[1];
        else albumBG.sprite = album[2];

        if(pB.backgroundType == 1)
        {
            backgroundType[0].SetActive(true);
            backgroundType[1].SetActive(false);
            backgroundType[2].SetActive(false);
            backgroundType[0].GetComponent<Image>().sprite = backgroundTypeImage[0];
        }
        else if(pB.backgroundType == 2)
        {
            backgroundType[0].SetActive(false);
            backgroundType[1].SetActive(true);
            backgroundType[2].SetActive(false);
        }
        else if (pB.backgroundType == 3)
        {
            backgroundType[0].SetActive(false);
            backgroundType[1].SetActive(false);
            backgroundType[2].SetActive(true);
        }
        else if (pB.backgroundType == 99)
        {
            backgroundType[0].SetActive(true);
            backgroundType[1].SetActive(true);
            backgroundType[2].SetActive(true);
            backgroundType[0].GetComponent<Image>().sprite = backgroundTypeImage[0];
            backgroundType[1].GetComponent<Image>().sprite = backgroundTypeImage[1];
            backgroundType[2].GetComponent<Image>().sprite = backgroundTypeImage[1];
        }

        InitLeaderCardsBuff();
        InitLeaderCards();
    }

    void InitLeaderCardsBuff()
    {
        cardRank.text = GameStorage.MyCardStorage.RhythmLeaderCardsGrade.ToString();
        //leaderCardsRank.fillAmount = GameStorage.MyCardStorage.RhythmLeaderCardsGradeValue;
        int vla = (int)GameStorage.MyCardStorage.RhythmLeaderCardsGrade;
        leaderCardsRank.fillAmount = (vla / 5f);
        shieldText.text = "+ " + GameStorage.MyCardStorage.RhythmLeaderCardsLifeDecreasePercent.ToString() + " %";
        CritsText.text = "+ " + GameStorage.MyCardStorage.RhythmLeaderCardsAllCriticalPercent.ToString() + " %";
        averageText.text = "+ " + GameStorage.MyCardStorage.RhythmLeaderCardsAllBonusScore.ToString();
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

        Debug.Log("곡 코드 : " + songCode);
        Debug.Log("곡 명 : " + titleSong.text);

        Params pB = this.paramBuffer as RhythmPopup.Params;


        DownloadCheckPopup.Params param = new DownloadCheckPopup.Params();
        
        param.rhythmPopup = this;
        Popup.Load("DownloadCheckPopup", param, (popup, result) => 
        {
            GameStorage.RhythmGameStorage.StartStageInfo = new RhythmGameStorage.StartStage();
            GameStorage.RhythmGameStorage.StartStageInfo.difficulty = (DifficultyType)Enum.Parse(typeof(DifficultyType), pB.difficultyLock);
            GameStorage.RhythmGameStorage.StartStageInfo.type = (BackgroundType)pB.backgroundType;
            GameStorage.RhythmGameStorage.StartStageInfo.musicCode = pB.code;
        });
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
}
