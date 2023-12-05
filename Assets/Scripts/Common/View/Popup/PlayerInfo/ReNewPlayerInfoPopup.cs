using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Assets.Scripts.Particle;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Client.View;
using DG.Tweening;
using NaughtyAttributes;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReNewPlayerInfoPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("로비 -> 랭킹클릭 -> 내 랭킹 or 다른 유저 클릭시 // 공통 유저에 대한 정보(내정보x) 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("Rect관련 주의해야 합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private TextMeshProUGUI nickNameHeaderText, nickNameValueText;
    [SerializeField] private TextMeshProUGUI levelHeaderText, levelValueText;
    [SerializeField] private TextMeshProUGUI starWayHeaderText, starWayValueText;
    [SerializeField] private TextMeshProUGUI UIDHeaderText, UIDValueText;
        
    [SerializeField] private TextMeshProUGUI leaderCardHeaderText, magazineHeaderText;
    [SerializeField] private TextMeshProUGUI haveCardNumberText;

    [SerializeField] private GameObject businessCardIDefalut;               //SWAT
    [SerializeField] private GameObject businessCardImage;

    [SerializeField] private RoundPortraitView portraitView;
    [SerializeField] private MyCardMainLeaderView[] smallCardViews;

    //[SerializeField] private GameObject magazineOn;
    //[SerializeField] private GameObject magazineOff;
    [SerializeField] private RawImage magazineImage;
    
    [SerializeField] private GameObject SceneAppearEffectImage;             //SWAT
    [SerializeField] private Sprite nameCardBasicSprite;

    [SerializeField] private RawImage rhythmAlbum;
    [SerializeField] private Texture defult;
    [SerializeField] private TextMeshProUGUI noAlbum;
    [SerializeField] private TextMeshProUGUI Info_RhythmText;
    [SerializeField] private TextMeshProUGUI infoPuzzleTitleText;
    [SerializeField] private TextMeshProUGUI infoRhythmTitleText;

    public new class Params : Popup.Params
    {
        public Int32? nickNameHeaderLocaleCode;
        public Int32? uidHeaderLocaleCode;
        public Int32? levelHeaderLocaleCode;
        public Int32? starWayHeaderLocaleCode;

        public Int32? leaderCardHeaderLocaleCode;
        public Int32? magazineHeaderLocaleCode;
        public Int32? cardInvenHeaderLocaleCode;

        public Int32? haveCardNumberTextLocaleCode;
        public Int32? inventoryStatusTextLocaleCode;

        public SonPlayerShortDto playerDto;

        public List<MyCardMainLeaderView.Param> cardParams;
        public WWWFile.DownloadPath magazinePath;
        public WWWFile.DownloadPath idCard;
        public WWWFile.DownloadPath albumPath;

    }
    
    public override void OnOpen()
    {
        base.OnOpen();

        Params pB = this.paramBuffer as Params;
        string playerName = pB.playerDto.name;
        Int32 playerLevel = pB.playerDto.stageLevel;
        Int32 profileCode = pB.playerDto.profile;
        Int32 starWayLevel = pB.playerDto.challengeLevel;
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

        this.SetLocales(
            pB.playerDto.stageLevel,
            pB.playerDto.lobby,
            pB.playerDto.bestSonCards,
            pB.playerDto.collectCount
        );

        this.nickNameValueText.text = playerName;
        this.levelValueText.text = playerLevel.ToString();
        this.starWayValueText.text = starWayLevel.ToString();
        this.UIDValueText.text = pB.playerDto.uid.ToString();

        if(pB.idCard != null)
        {
            this.businessCardImage.GetComponent<RawImage>().SetTexture(pB.idCard);

            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    break;
                
                default:
                    this.businessCardIDefalut.gameObject.SetActive(false);
                    break;
            }
        }
        else
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    businessCardImage.transform.GetComponent<RawImage>().texture = this.nameCardBasicSprite.texture;
                    break;
                
                default:
                    this.businessCardImage.gameObject.SetActive(false);
                    this.businessCardIDefalut.gameObject.SetActive(true);
                    break;
            }
            //this.businessCardImage.gameObject.SetActive(false);
        }

        var delegateCards = pB.playerDto.bestSonCards;
        

        //장착한 카드가 없을 때...
        if ((delegateCards == null) || (delegateCards.Length == 0))
        {
            foreach (var cardView in smallCardViews)
            {
                MyCardMainLeaderView.Param leaderViewParam = new MyCardMainLeaderView.Param();
                cardView.Refresh(leaderViewParam);
            }
        }
        //하나라도 있을 때...
        else
        {            
            for (int i = 0; i < this.smallCardViews.Length; i++)
            {
                if (i < delegateCards.Length && SBDataSheet.Instance.CardInfoSon[delegateCards[i].code] != null)
                {                    
                    MyCardStorage.CardItem cardItem = new MyCardStorage.CardItem(delegateCards[i]);
                    CardSmallView.Params smallCardViewParams = ViewController.GetSmallCardView(cardItem);
                    MyCardMainLeaderView.Param viewParams = new MyCardMainLeaderView.Param();
                    viewParams.isEquip = true;
                    viewParams.grade = cardItem.grade;
                    viewParams.cardParam = smallCardViewParams;
                    this.smallCardViews[i].Refresh(viewParams);
                }
                else
                {
                    MyCardMainLeaderView.Param viewParams = new MyCardMainLeaderView.Param();
                    viewParams.isEquip = false;
                    this.smallCardViews[i].Refresh(viewParams);
                }
            }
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

        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                break;
            
            default:
                MoveEffect.PopupFadeEffect(SceneAppearEffectImage,1f);
                break;
        }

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

        Info_RhythmText.text = LocaleController.GetSystemLocale(10115);
    }

    public override void Close()
    {
        base.Close();

        DOTween.Kill("popupFade");
    }

    private void SetLocales(Int32 playerLevel, Int32 magazineCode, SonCardDto[] delegateCards, UInt32 collectCount)
    {
        Params pB = (Params)paramBuffer;

        if (pB.levelHeaderLocaleCode.HasValue)
        {
            this.levelHeaderText.text = this.GetSystemLocale(pB.levelHeaderLocaleCode.Value);
        }

        if (pB.nickNameHeaderLocaleCode.HasValue)
        {
            this.nickNameHeaderText.text = this.GetSystemLocale(pB.nickNameHeaderLocaleCode.Value);
        }
        
        if(pB.leaderCardHeaderLocaleCode.HasValue)
        {
            this.leaderCardHeaderText.text = this.GetSystemLocale(pB.leaderCardHeaderLocaleCode.Value);
        }

        //if (pB.magazineHeaderLocaleCode.HasValue)
        //{
        //    this.magazineHeaderText.text = this.GetSystemLocale(pB.magazineHeaderLocaleCode.Value);
        //}


        MyCardStorage myCardStorage = GameStorage.Instance.GetStorage<MyCardStorage>(); 
        
        if (pB.haveCardNumberTextLocaleCode.HasValue)
        {
            string localeText = this.GetSystemLocale(pB.haveCardNumberTextLocaleCode.Value);
            this.haveCardNumberText.text = localeText.Replace("{0}", pB.playerDto.bestSonCards.Length.ToString()).Replace("{1}", myCardStorage.BestLeaderCards.Count.ToString());
        }

        if (pB.uidHeaderLocaleCode.HasValue)
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

            this.UIDHeaderText.text = LocaleController.GetSystemLocale(pB.uidHeaderLocaleCode.Value);
        }

        if (pB.starWayHeaderLocaleCode.HasValue)
        {
            this.starWayHeaderText.text = GetSystemLocale(pB.starWayHeaderLocaleCode.Value);
        }

        if(pB.playerDto.bestAlbum != 0)
        {

        }
        else
        {
            rhythmAlbum.gameObject.SetActive(false);
            noAlbum.gameObject.SetActive(true);
        }

        infoPuzzleTitleText.text = LocaleController.GetSystemLocale(40705);
        infoRhythmTitleText.text = LocaleController.GetSystemLocale(40704);

    }



    public void OnSelectCardEnjoy(GameObject go)
    {
        CommonProcessController.PlayButtonSound();
        LoadingIndicator.Show();

        Params pB = (Params)paramBuffer;
        var card = pB.playerDto.bestSonCards[int.Parse(go.gameObject.name)];
        ViewController.SetEnjoyCard(card);
        GameStorage.EnjoyCardType = EnjoyCardType.Yours;

        UnityEngine.SceneManagement.SceneManager.sceneUnloaded += OnSceneUnloaded;

        GameScene.Instance.LockBackButton();

        StartCoroutine(LoadScene());
    }

    public void OnSceneUnloaded(UnityEngine.SceneManagement.Scene current)
    {
        UnityEngine.SceneManagement.SceneManager.sceneUnloaded -= OnSceneUnloaded;

        this.gameObject.SetActive(true);
        GameScene.Instance.UnLockBackButton();
    }

    public IEnumerator LoadScene()
    {
        yield return null;

        AsyncOperation asyncLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(12, UnityEngine.SceneManagement.LoadSceneMode.Additive);

        do
        {
            yield return null;
        }
        while (!asyncLoad.isDone);

        LoadingIndicator.Hide();
        this.gameObject.SetActive(false);
    }
}
