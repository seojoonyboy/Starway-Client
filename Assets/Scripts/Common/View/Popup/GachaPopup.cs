using Snowballs.Client.View;
using Snowballs.Client.Foundation;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class GachaPopup : Popup
{
    [SerializeField] private RawImage mScreen = null;

    [SerializeField] private RectTransform buttonsParent;
    [SerializeField] private RectTransform contents;

    [SerializeField] private GameObject lightObj;
    
    [SerializeField] private List<GachaResultItemView> resultItems;
    
    [Header("Effects")]
    [SerializeField] private List<GameObject> cardEffect;
    [SerializeField] private List<GameObject> resultCardEffect;
    [SerializeField] private List<GameObject> resultEventCardEffect;
    
    [Header("Buttons")]
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button videoSkipButton;
    [SerializeField] private Button gachaSkipButton;

    [SerializeField] private TMP_Text confirmButtonText;
    [SerializeField] private TMP_Text videoSkipButtonText;
    [SerializeField] private TMP_Text gachaSkipButtonText;

    [Header("Common")]
    [SerializeField] private GameObject openView;
    [SerializeField] private CanvasGroup backgroundCanvas;
    [SerializeField] private GameObject resultView;
    [SerializeField] private RectTransform openInfo;
    [SerializeField] private RawImage artistNameImage;
    [SerializeField] private TMP_Text itemName;
    [SerializeField] private TMP_Text themeTitle;
    
    [SerializeField] private Texture popupBackGround;

    [Header("LevelItem")]
    [SerializeField] private CanvasGroup openLevelUpItemCanvas;
    [SerializeField] private GameObject levelItemNew;
    [SerializeField] private RawImage levelItemImage;
    [SerializeField] private TMP_Text levelItemCount;


    [Header("Card")]
    [SerializeField] private TMP_Text topTheme;
    [SerializeField] private TMP_Text topName;
    [SerializeField] private TMP_Text topNameShadow;
    
    [SerializeField] private CanvasGroup openCardItemCanvas;
    [SerializeField] private CardLargeView cardLarge;

    [SerializeField] private GameObject cardItemNew;

    [SerializeField] private GameObject cardDuplication;
    [SerializeField] private RawImage duplicationItemImage;
    [SerializeField] private TMP_Text duplicationItemCount;
    [SerializeField] private TMP_Text duplicationItemTitle;

    [SerializeField] private GameObject cardMileage;
    [SerializeField] private TMP_Text cardMileageCount;

    [SerializeField] private Texture firstFrame;

    [SerializeField] private Image cardBG;
    [SerializeField] private GameObject titleImage;
    [SerializeField] private GameObject blur;

    [SerializeField] private GameObject gachaEffect;


    int openCount = 0;

    bool isGachaResult = false;

    public new class Params : Popup.Params
    {
        public VideoPlayer videoPlayer;
        public VideoPlayer videoPlayerBg;

        public List<GachaItemParam> itemParams;

        public bool isErrorSkipVideo;

        public void Dispose()
        {
            this.videoPlayer = null;
            this.videoPlayerBg = null;
            this.itemParams = null;
        }
    }

    public enum CardEffectType
    {
        None,
        Normal, // 카드
        Event,  // 이벤트카드
        Etc,    // 이외 나머지
    }

    public enum CardGachaOpenType
    {
        None,
        Normal, // 처음 획득.
        Duplication, // 중복 획득.
        Max,  // 최대 획득.
    }

    public class GachaItemParam
    {
        public CardLargeView.Params cardLargeParam;
        public CardSmallView.Params cardSmallParam;

        public WWWFile.DownloadPath itemPath;
        public WWWFile.DownloadPath artistNamePath;

        public string itemName;
        public string themeName;

        public bool isNew;

        public ItemDataItemType itemType;
        public CardGachaOpenType openType;
        public CardEffectType cardEffectType;

        public string count;
    }

    public void Start()
    {
        //Application.targetFrameRate = 30;
        //cardEffectList = new List<GameObject>();

        this.confirmButtonText.text = LocaleController.GetSystemLocale(105);
        this.videoSkipButtonText.text = LocaleController.GetSystemLocale(103);
        this.gachaSkipButtonText.text = LocaleController.GetSystemLocale(104);
        
        InitSortingName();
    }

    public override void OnOpen()
    {
        Params param = this.paramBuffer as GachaPopup.Params;

        this.openView.gameObject.SetActive(false);
        this.resultView.gameObject.SetActive(false);

        var width = PopupRoot.Instance.GetWidth();
        var height = PopupRoot.Instance.GetHeight();


        // this.buttonsParent.sizeDelta = new Vector2(width, height);
        // this.contents.sizeDelta = new Vector2(width, height);

        this.mScreen.GetComponent<RectTransform>().sizeDelta = new Vector2(mScreen.GetComponent<RectTransform>().sizeDelta.x, height);

        param.videoPlayer.loopPointReached += EndReached;

        this.confirmButton.gameObject.SetActive(false);
        this.videoSkipButton.gameObject.SetActive(false);
        this.gachaSkipButton.gameObject.SetActive(false);

        if (param.isErrorSkipVideo)
        {
            mScreen.texture = firstFrame;
            this.OpenCard();
        }
        else
        {
            StartCoroutine(PrepareVideo(param));
        }

#if UNITY_EDITOR
        GameScene.Instance.UnLockBackButton();
#endif

    }

#if UNITY_EDITOR
    public override void OnTriggerX()
    {
        this.result.isOnOk = true;
        this.result.isOnX = true;

        StopCoroutine("PrepareVideo");

        this.Close();
    }
#endif

    void EndReached(UnityEngine.Video.VideoPlayer vp)
    {
        Params param = this.paramBuffer as GachaPopup.Params;

        param.videoPlayer.Stop();
        if (param.videoPlayerBg != null)
        {
            param.videoPlayerBg.Play();
        }
        else
        {
            this.mScreen.texture = this.popupBackGround;
            this.gachaEffect.SetActive(true);
        }

        this.OpenCard();
    }

    IEnumerator PrepareVideo(Params param)
    {
        yield return new WaitForEndOfFrame();

        GameScene.Instance.AllStopCourutine();
        GameScene.Instance.SetBGMVolume(0f);

        mScreen.texture = param.videoPlayer.texture;

        param.videoPlayer.Play();

      //  param.videoPlayerBg.Prepare();

        yield return new WaitForSeconds(1);

        this.videoSkipButton.gameObject.SetActive(true);
    }
    private void OpenCard()
    {
        TurnOffEffect();

        // GameScene.Instance.ShowGlitch();

        this.confirmButton.gameObject.SetActive(false);
        // 받은 아이템들 셋팅.
        this.SetGachaItem();

        this.OpenTween();
    }

    private void OpenTween()
    {
        Params param = this.paramBuffer as GachaPopup.Params;
        var itemParam = param.itemParams[openCount];
        
        switch (itemParam.itemType)
        {
            case ItemDataItemType.LevelUpItem:
                Sequence openSeq;
                openSeq = DOTween.Sequence().OnStart(() =>
                {
                    this.backgroundCanvas.alpha = 0;
                    this.openLevelUpItemCanvas.gameObject.SetActive(true);
                    this.openCardItemCanvas.gameObject.SetActive(false);

                    openLevelUpItemCanvas.alpha = 0;
                    openInfo.transform.GetComponent<CanvasGroup>().alpha = 0;

                    this.openView.gameObject.SetActive(true);
                })
                    .SetDelay(0.1f)
                    .AppendCallback(() => GameScene.Instance.ShowGlitch())
                    .Join(backgroundCanvas.DOFade(0, 0.2f).From().SetEase(Ease.OutSine))
                    .AppendInterval(0.25f)
                    .AppendCallback(() => LightEffect(itemParam))
                    .AppendInterval(0.5f).Append(openLevelUpItemCanvas.DOFade(0, 1f).From().SetEase(Ease.InQuad))
                    .Join(openInfo.transform.GetComponent<CanvasGroup>().DOFade(0, 0.6f).From().SetEase(Ease.OutSine))
                    .Join(openInfo.transform.DOLocalMoveY(-150f, 0.6f).From(true).SetEase(Ease.OutExpo)).OnComplete(() =>
                    {
                        this.confirmButton.gameObject.SetActive(true);
                        
                        if (param.itemParams.Count > 1) 
                        { 
                            if (!this.isGachaResult) 
                                this.gachaSkipButton.gameObject.SetActive(true); 
                        }
                        SBDebug.Log("OnComplete");
                    });
                break;

            case ItemDataItemType.CardSon:

                Sequence cardOpenSeq;
                cardOpenSeq = DOTween.Sequence().OnStart(() =>
                {
                    this.backgroundCanvas.alpha = 0;
                    this.openLevelUpItemCanvas.gameObject.SetActive(false);
                    this.openCardItemCanvas.gameObject.SetActive(true);
                  
                    this.openCardItemCanvas.alpha = 0;
                    this.openInfo.transform.GetComponent<CanvasGroup>().alpha = 0;
                    this.openView.gameObject.SetActive(true);
                })
                    .SetDelay(0.1f)
                    .AppendCallback(() => GameScene.Instance.ShowGlitch())
                    .Join(backgroundCanvas.DOFade(0, 0.2f).From().SetEase(Ease.OutSine))
                    .AppendCallback(() =>
                    {
                        if (itemParam.cardEffectType == CardEffectType.Event)
                            CommonProcessController.PlayOneShotEffectSound("Card", 4);
                        else if (itemParam.openType == CardGachaOpenType.Duplication || itemParam.openType == CardGachaOpenType.Max)
                            CommonProcessController.PlayOneShotEffectSound("Card", 5);
                        else
                            CommonProcessController.PlayOneShotEffectSound("Card", 6);
                    }).AppendInterval(0.25f).AppendCallback((() =>
                    {
                        LightEffect(itemParam);
                    }))
                    .AppendInterval(0.5f)
                    .Append(openCardItemCanvas.DOFade(0, 1f).From().SetEase(Ease.InQuad))
                    .Join(openInfo.transform.GetComponent<CanvasGroup>().DOFade(0, 1f).From().SetEase(Ease.OutSine))
                    .Join(openInfo.transform.DOLocalMoveY(-150f, 1f).From(true).SetEase(Ease.OutExpo)).OnComplete(() =>
                    {
                        this.confirmButton.gameObject.SetActive(true);
                        
                        if (param.itemParams.Count > 1) 
                        { 
                            if(!this.isGachaResult) 
                                this.gachaSkipButton.gameObject.SetActive(true); 
                        } 
                        SBDebug.Log("OnComplete");
                   });
                break;
        }


        if (this.videoSkipButton.gameObject.activeInHierarchy)
        {
            this.videoSkipButton.gameObject.SetActive(false);
        }

    }

    public void LightEffect(GachaItemParam param)
    {
        if (!param.isNew) return;
        lightObj.gameObject.SetActive(false);
        lightObj.gameObject.SetActive(true);
        
        switch (param.cardEffectType)
        {
            case CardEffectType.Normal:
                cardEffect[0].gameObject.SetActive(false);
                cardEffect[2].gameObject.SetActive(false);
                cardEffect[1].gameObject.SetActive(true);
                break;
            case CardEffectType.Event:
                cardEffect[0].gameObject.SetActive(false);
                cardEffect[1].gameObject.SetActive(false);
                cardEffect[2].gameObject.SetActive(true);
                break;
            case CardEffectType.Etc:
                cardEffect[1].gameObject.SetActive(false);
                cardEffect[2].gameObject.SetActive(false);
                cardEffect[0].gameObject.SetActive(true);
                break;
        }
    }

    private void TurnOffEffect()
    {
        foreach (var cardEffect in cardEffect)
        {
            cardEffect.SetActive(false);
        }
    }
    
    private void InitSortingName()
    {
        var buttonCanvas = this.transform.Find("Buttons")?.GetComponent<Canvas>();
        if (buttonCanvas != null) buttonCanvas.sortingLayerName = "IngameModal";
        
        var uiCanvas = this.transform.Find("UI")?.GetComponent<Canvas>();
        if (uiCanvas != null) uiCanvas.sortingLayerName = "IngameModal";
    }

    private void SetGachaItem()
    {
        Params param = this.paramBuffer as GachaPopup.Params;
        
        var itemParam = param.itemParams[openCount];

        this.artistNameImage.SetTexture(itemParam.artistNamePath, true);
        this.itemName.text = itemParam.itemName;
       
        if(this.themeTitle != null)
        {
            this.themeTitle.text = itemParam.itemName;
        }

        switch (itemParam.itemType)
        {
            case ItemDataItemType.CardSon:

                this.cardLarge.Refresh(itemParam.cardLargeParam);
                this.topName.text = itemParam.itemName;
                this.topNameShadow.text =itemParam.itemName;
                this.topTheme.text = itemParam.themeName;
                
                if (this.cardBG != null)
                {
                    this.titleImage.gameObject.SetActive(true);
                    this.cardBG.gameObject.SetActive(false);
                    this.itemName.gameObject.SetActive(false);
                }
                switch (itemParam.openType)
                {
                    case CardGachaOpenType.Normal:
                        this.cardDuplication.gameObject.SetActive(false);
                        this.cardMileage.gameObject.SetActive(false);
                        
                        this.blur.gameObject.SetActive(false);
                        break;

                    case CardGachaOpenType.Duplication:
                        this.cardDuplication.gameObject.SetActive(true);
                        this.cardMileage.gameObject.SetActive(false);
                        
                        this.blur.gameObject.SetActive(true);

                        this.duplicationItemImage.SetTexture(itemParam.itemPath);
                        this.duplicationItemCount.text = itemParam.count;
                        this.duplicationItemTitle.text = LocaleController.GetSystemLocale(40101);
                        break;

                    case CardGachaOpenType.Max:
                        this.cardDuplication.gameObject.SetActive(false);
                        this.cardMileage.gameObject.SetActive(true);
                        
                        this.blur.gameObject.SetActive(true);

                        this.cardMileageCount.text = itemParam.count;
                        break;
                }

                this.cardItemNew.gameObject.SetActive(itemParam.isNew);

                break;

            case ItemDataItemType.LevelUpItem:

                if(this.cardBG != null)
                {
                    this.titleImage.gameObject.SetActive(false);
                    this.cardBG.gameObject.SetActive(true);
                    this.itemName.gameObject.SetActive(true);
                }                
                this.cardDuplication.gameObject.SetActive(false);
                this.cardMileage.gameObject.SetActive(false);

                this.levelItemImage.SetTexture(itemParam.itemPath, true);
                this.levelItemCount.text = itemParam.count;

                this.levelItemNew.gameObject.SetActive(itemParam.isNew);

                break;
        }
    }

    void SetResultItem()
    {
        this.gachaSkipButton.gameObject.SetActive(false);
        TurnOffEffect();
        
        this.isGachaResult = true;

        GameScene.Instance.SetBGMVolume(0.4f);

        Params param = this.paramBuffer as GachaPopup.Params;

        for (int i = 0; i < this.resultItems.Count; i++)
        {
            if (i < param.itemParams.Count)
            {
                switch (param.itemParams[i].cardEffectType)
                {
                    case CardEffectType.Normal:
                        this.resultCardEffect[i].gameObject.SetActive(true);
                        break;
                    case CardEffectType.Event:
                        this.resultEventCardEffect[i].gameObject.SetActive(true);
                        break;
                }
                this.resultItems[i].gameObject.SetActive(true);
                this.resultItems[i].Refresh(param.itemParams[i]);
            }
            else
            {
                this.resultItems[i].gameObject.SetActive(false);
            }
        }
    }

    public void OnConfirm()
    {
        Params param = this.paramBuffer as GachaPopup.Params;

        openCount++;

        if (param.itemParams.Count > openCount)
        { 
            CommonProcessController.PlayButtonSound();
            this.OpenCard();
        }
        else
        {
             if (param.itemParams.Count > 1)
             {
                if (this.isGachaResult)
                {
                    OnTriggerOk();
                }
                else
                {
                    OnGachaSkip();
                }
             
             }
             else
             {
                 OnTriggerOk();
             }
        }
    }

    public void OnGachaSkip()
    {
        // 결과창 보여주기.

        openCount = 11;
        this.SetResultItem();

        CommonProcessController.PlayButtonSound();

        this.openView.gameObject.SetActive(false);
        this.resultView.gameObject.SetActive(true);
    }

    public void OnVideoSkip()
    {
        Params param = this.paramBuffer as GachaPopup.Params;

        CommonProcessController.PlayButtonSound();

        //param.videoPlayer.time = 0;
        param.videoPlayer.Stop();

        if (param.videoPlayerBg != null)
        {
            param.videoPlayerBg.Play();
        }
        else
        {
            this.mScreen.texture = this.popupBackGround;
            this.gachaEffect.SetActive(true);
        }

        this.OpenCard();
    }

    public override void Close()
    {
        Params param = this.paramBuffer as GachaPopup.Params;

        GameScene.Instance.SetBGMVolume(0.4f);

        param.videoPlayer.loopPointReached -= EndReached;

      //  param.videoPlayerBg.time = 0;
        if (param.videoPlayerBg != null)
        { 
            param.videoPlayerBg.Play();
        }
        else
        {
            this.gachaEffect.SetActive(false);
        }

       // Application.targetFrameRate = 60;

        param.Dispose();

        base.Close();
    }

    private void OnDestroy()
    {
        mScreen.texture = null;
    }
}
