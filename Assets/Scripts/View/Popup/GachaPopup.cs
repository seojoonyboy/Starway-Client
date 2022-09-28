using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class GachaPopup : Popup
{

    #region OLD
    /*
    [Header("BASIC")]
    [SerializeField] GameObject basicView;
    [SerializeField] GameObject confirmButton;
    [SerializeField] Animation bookAnim;
    [SerializeField] Animation oneAnim;
    [SerializeField] GameObject backButton;
    [SerializeField] GameObject retryButton;
    [SerializeField] GameObject oneCard;
    [SerializeField] CanvasGroup oneInfo;
    [SerializeField] Image gaugeValue;

    [SerializeField] Text count;

    [SerializeField] Image gaugeBackground;
    [SerializeField] SpriteMulti gaugeBackgroundSprite;

    [SerializeField] Image gauge;
    [SerializeField] SpriteMulti gaugeSprite;

    [SerializeField] Image gaugeArrow;
    [SerializeField] SpriteMulti gaugeArrowSprite;



    [Header("PREMIUM")]
    [SerializeField] GameObject premiumView;
    [SerializeField] GameObject confirmButtonPremium;
    [SerializeField] Text confirmButtonPremiumText;
    [SerializeField] Animation bookAnimPremium;
    [SerializeField] Animation oneAnimPremium;
    [SerializeField] GameObject backButtonPremium;
    [SerializeField] GameObject retryButtonPremium;
    [SerializeField] GameObject oneCardPremium;
    [SerializeField] CanvasGroup oneInfoPremium;
    [SerializeField] Image gaugeValuePremium;

    [SerializeField] Text countPremium;

    [SerializeField] Image gaugeBackgroundPremium;
    [SerializeField] SpriteMulti gaugeBackgroundSpritePremium;

    [SerializeField] Image gaugePremium;
    [SerializeField] SpriteMulti gaugeSpritePremium;

    [SerializeField] Image gaugeArrowPremium;
    [SerializeField] SpriteMulti gaugeArrowSpritePremium;

    [SerializeField] Text countOpenPremium;

    [SerializeField] GameObject premiumGachaView;
    [SerializeField] GameObject premiumResultView;

    public new class Params : Popup.Params
    {
        public OpenType opentype;
    }


    protected OpenType openType = OpenType.Basic;

     public enum OpenType
    {
        Basic,
        Premium,
    }

    private void Start()
    {
        var p = (Params)this.paramBuffer;

        this.openType = p.opentype;

        switch (openType)
        {
            case OpenType.Basic:
                this.basicView.SetActive(true);
                this.premiumView.SetActive(false);
                break;

            case OpenType.Premium:
                this.basicView.SetActive(false);
                this.premiumView.SetActive(true);
                break;
        }
    }

    public void OnConfirm()
    {
        this.openType = OpenType.Basic;

        this.confirmButton.SetActive(false);

        this.SetGauge();

        this.bookAnim.Play();
        CoroutineTaskManager.AddTask(CheckAnim());
    }

    IEnumerator CheckAnim()
    {
        var wfef = new WaitForEndOfFrame();
        do
        {
            yield return wfef;
        } while (this.bookAnim.isPlaying);

        this.oneAnim.Play();

        CoroutineTaskManager.AddTask(OneOpenCheckAnim());
    }

    IEnumerator OneOpenCheckAnim()
    {
        var wfef = new WaitForEndOfFrame();
        do
        {
            yield return wfef;
        } while (this.oneAnim.isPlaying);

        CoroutineTaskManager.AddTask(RefreshGauge());
    }

    float startTime;
    float animTime = 0.5f;

    int maxCount = 100;
    int firstCount = 59;
    int finalCount = 119;

    float firstValue = 0f;
    public void SetGauge()
    {
        this.count.text = string.Format("{0}/{1}", firstCount, maxCount);
        this.gaugeValue.fillAmount = firstValue = (float)((float)firstCount / (float)maxCount);
        this.SetGaugeColor();
    }

    IEnumerator RefreshGauge()
    {
        startTime = Time.time;
        float time = 0;
        while (animTime >= time)
        {
            time = Time.time - startTime;
            this.gaugeValue.fillAmount = firstValue + ((float)(Mathf.Clamp01(time / animTime) * ((float)(finalCount - firstCount) / (float)maxCount)));

            int valueCount = firstCount + (int)((finalCount - firstCount) * (Mathf.Clamp01(time / animTime)));

            this.count.text = string.Format("{0}/{1}", valueCount, maxCount);

            this.SetGaugeColor();

            yield return null;
        }
        this.backButton.SetActive(true);
        this.retryButton.SetActive(true);
    }

    public void OnBack()
    {
        OnTriggerX();
    }

    public void OnRetry()
    {
        this.backButton.SetActive(false);
        this.retryButton.SetActive(false);

        this.bookAnim.Rewind();
        this.oneAnim.Rewind();

        this.oneCard.transform.localScale = Vector3.zero;
        this.oneInfo.alpha = 0;

        OnConfirm();
    }

    public void SetGaugeColor()
    {
        if(this.gaugeValue.fillAmount >= 1.0f)
        {
            this.gaugeBackground.sprite = this.gaugeBackgroundSprite.GetSprite(1);
            this.gauge.sprite = this.gaugeSprite.GetSprite(1);
            this.gaugeArrow.sprite = this.gaugeArrowSprite.GetSprite(1);
        }
        else
        {
            this.gaugeBackground.sprite = this.gaugeBackgroundSprite.GetSprite(0);
            this.gauge.sprite = this.gaugeSprite.GetSprite(0);
            this.gaugeArrow.sprite = this.gaugeArrowSprite.GetSprite(0);
        }
    }



    ///////////// 프리미엄.
    ///




























    int openCount = 0;

    public void OnConfirmPremium()
    {
        if (openCount == 11)
        {
            this.premiumGachaView.SetActive(false);
            this.premiumResultView.SetActive(true);

            this.confirmButtonPremium.SetActive(false);

            this.backButtonPremium.SetActive(true);
            this.retryButtonPremium.SetActive(true);

            return;
        }

        //   this.openType = OpenType.Premium;
        this.bookAnimPremium.Rewind();
        this.oneAnimPremium.Rewind();

        this.oneCardPremium.transform.localScale = Vector3.zero;
        this.oneInfoPremium.alpha = 0;

        this.confirmButtonPremium.SetActive(false);

        this.SetGaugePremium();

        this.openCount++;

        this.countOpenPremium.text = (openCount).ToString();

        this.bookAnimPremium.Play();

        CoroutineTaskManager.AddTask(CheckAnimPremium());
    }

    bool isSkip = false;

    IEnumerator CheckAnimPremium()
    {
        var wfef = new WaitForEndOfFrame();
        do
        {
            if(isSkip) { yield break; }
            yield return wfef;
        } while (this.bookAnimPremium.isPlaying);

        this.oneAnimPremium.Play();

        CoroutineTaskManager.AddTask(OneOpenCheckAnimPremium());
    }

    IEnumerator OneOpenCheckAnimPremium()
    {
        var wfef = new WaitForEndOfFrame();
        do
        {
            if (isSkip) { yield break; }
            yield return wfef;
        } while (this.oneAnimPremium.isPlaying);

        CoroutineTaskManager.AddTask(RefreshGaugePremium());
    }

    float startTimePremium;
    float animTimePremium = 0.5f;

    int maxCountPremium = 100;
    int firstCountPremium = 59;
    int finalCountPremium = 119;

    float firstValuePremium = 0f;
    public void SetGaugePremium()
    {
        this.countPremium.text = string.Format("{0}/{1}", firstCountPremium, maxCountPremium);
        this.gaugeValuePremium.fillAmount = firstValuePremium = (float)((float)firstCountPremium / (float)maxCountPremium);
        this.SetGaugeColorPremium();
    }

    IEnumerator RefreshGaugePremium()
    {
        startTimePremium = Time.time;
        float time = 0;
        while (animTimePremium >= time)
        {
            if (isSkip) { yield break; }

            time = Time.time - startTimePremium;
            this.gaugeValuePremium.fillAmount = firstValuePremium + ((float)(Mathf.Clamp01(time / animTimePremium) * ((float)(finalCountPremium - firstCountPremium) / (float)maxCountPremium)));

            int valueCount = firstCountPremium + (int)((finalCountPremium - firstCountPremium) * (Mathf.Clamp01(time / animTimePremium)));

            this.countPremium.text = string.Format("{0}/{1}", valueCount, maxCountPremium);

            this.SetGaugeColorPremium();

            yield return null;
        }

        if (openCount <= 10)
        {
            this.confirmButtonPremium.SetActive(true);
        }
        else if (openCount == 11)
        {
            this.confirmButtonPremiumText.text = "결과보기";
            this.confirmButtonPremium.SetActive(true);
        }
    }

    public void OnBackPremium()
    {
        this.openCount = 0;
        OnTriggerX();
    }

    public void OnRetryPremium()
    {
        this.premiumGachaView.SetActive(true);
        this.premiumResultView.SetActive(false);

         this.backButtonPremium.SetActive(false);
         this.retryButtonPremium.SetActive(false);

         this.bookAnimPremium.Rewind();
         this.oneAnimPremium.Rewind();

         this.oneCardPremium.transform.localScale = Vector3.zero;
         this.oneInfoPremium.alpha = 0;

        this.isSkip = false;
        this.openCount = 0;

        OnConfirmPremium();
    }

    public void SetGaugeColorPremium()
    {
        if (this.gaugeValuePremium.fillAmount >= 1.0f)
        {
            this.gaugeBackgroundPremium.sprite = this.gaugeBackgroundSpritePremium.GetSprite(1);
            this.gaugePremium.sprite = this.gaugeSpritePremium.GetSprite(1);
            this.gaugeArrowPremium.sprite = this.gaugeArrowSpritePremium.GetSprite(1);
        }
        else
        {
            this.gaugeBackgroundPremium.sprite = this.gaugeBackgroundSpritePremium.GetSprite(0);
            this.gaugePremium.sprite = this.gaugeSpritePremium.GetSprite(0);
            this.gaugeArrowPremium.sprite = this.gaugeArrowSpritePremium.GetSprite(0);
        }
    }

    public void OnPremiumNext()
    {
        this.premiumGachaView.SetActive(false);
        this.isSkip = true;
        this.confirmButtonPremium.SetActive(false);

        this.premiumResultView.SetActive(true);
        this.backButtonPremium.SetActive(true);
        this.retryButtonPremium.SetActive(true);
    }
*/
    #endregion
    [SerializeField] private RawImage mScreen = null;
    [SerializeField] private Texture lastTexture;

    [SerializeField] private GameObject baseView;
    [SerializeField] private GameObject resultView;


    [SerializeField] private RawImage artist;
    [SerializeField] private RawImage artistBlur;

    [SerializeField] private GameObject newIcon;
    [SerializeField] private GameObject bonusIcon;

    [SerializeField] private GameObject confirmButton;

    [SerializeField] private GameObject videoSkip;

    [SerializeField] private GameObject gachaSkip;

    //[SerializeField] private TMP_Text count;

    [SerializeField] private TMP_Text xcount;
    [SerializeField] private TMP_Text xMileageCount;

    [SerializeField] private GameObject mileageObj;
    [SerializeField] private TMP_Text mileageCount;

    [SerializeField] private TMP_Text title;

    [SerializeField] private Image grade;
    [SerializeField] private SpriteMulti gradeSprites;

    [SerializeField] private Image border;
    [SerializeField] private SpriteMulti borderSprites;

    [SerializeField] Image gauge;
    [SerializeField] SpriteMulti gaugeSprite;

    [SerializeField] private TMP_Text gaugeText;


    [SerializeField] Image gaugeArrow;
    [SerializeField] SpriteMulti gaugeArrowSprite;

    [SerializeField] private TMP_Text maxText;

    [SerializeField] private TMP_Text skipVideoText;
    [SerializeField] private TMP_Text skipGachaText;

    [SerializeField] private TMP_Text confirmButtonText;
    [SerializeField] private TMP_Text resultConfirmButtonText;
    [SerializeField] private TMP_Text bonusText;

    [SerializeField] DOTweenAnimation moveAnim;
    [SerializeField] ParticleSystem moveParticle;

    [SerializeField] Animation openAnim;
    [SerializeField] ParticleSystem openParticle;

    [SerializeField] Animation changeAnim;
    [SerializeField] ParticleSystem countParticle;

    [SerializeField] Canvas artistCanvas;
    [SerializeField] Canvas infoCanvas;
    [SerializeField] Canvas topCanvas;
    [SerializeField] Canvas gaugeCanvas;

    [SerializeField] CanvasGroup infoCanvasGroup;
    [SerializeField] CanvasGroup topCanvasGroup;
    [SerializeField] CanvasGroup gaugeCanvasGroup;

    [SerializeField] private RectTransform buttonsParent;
    [SerializeField] private RectTransform contents;

    [SerializeField] private Material materialBlur;

    [SerializeField] DOTweenAnimation cardBackLight;
    [SerializeField] private GameObject lightEffect;

    [Serializable]
    public class CardResult
    {
        public GameObject obj;
        public RawImage artist;

        public GameObject newIcon;
        public GameObject bonusIcon;
        public TMP_Text count;

        public GameObject mileageObj;
        public TMP_Text mileageCount;

        public Image border;
        public SpriteMulti borderSprites;

        public TMP_Text gaugeText;

        public Image gauge;
        public SpriteMulti gaugeSprite;

        public Image gaugeArrow;
        public SpriteMulti gaugeArrowSprite;

        public TMP_Text maxText;
    }

    [SerializeField] private List<CardResult> resultCrads;

    public class GachaParam
    {
        public WWWFile.DownloadPath artistPath;
        public bool isNew;
        public CardGradeType grade;
        public string title;
        public bool isBonus;
        public bool isMaxGrade;

        // 최대 카운트.
        public int maxCount;

        // 얻기전 카운트.
        public int firstCount;

        // 얻은 카운트.
        public int getCount;

        // 얻고난 후 카운트.
        public int finalCount;

        // 모두 얻기 전 카운트.
        public int resultFirstCount;

        // 모두 얻고 난 후 카운트.
        public int resultFinalCount;

        // MAX등급이라 마일리지인지.
        public bool isMileage;

        // 경험치와 마일리지를 같이 받았을떄.
        public bool isMileageUp;

        // 마일리지 개수.
        public int mileageCount;
    }

    public new class Params : Popup.Params
    {
        public VideoPlayer videoPlayer;
        public VideoPlayer videoPlayerBg;
        public List<GachaParam> gachaParams;

        public string skipVideoText;
        public string skipGachaText;
        public string confirmText;
        public string maxText;

        public string bonusText;
    }

    public override void OnOpen()
    {
        Params param = this.paramBuffer as GachaPopup.Params;

        this.skipVideoText.text = param.skipVideoText;
        this.skipGachaText.text = param.skipGachaText;
        this.resultConfirmButtonText.text = this.confirmButtonText.text = param.confirmText;
        this.bonusText.text = param.bonusText;



        var width = PopupRoot.Instance.GetWidth();
        var height = PopupRoot.Instance.GetHeight();

        buttonsParent.sizeDelta = new Vector2(width, height);
        contents.sizeDelta = new Vector2(width, height);

        mScreen.GetComponent<RectTransform>().sizeDelta = new Vector2(mScreen.GetComponent<RectTransform>().sizeDelta.x, height);

       // moveAnim.endValueV3 = new Vector3(0, -(height / 2f), 0);
        //moveAnim.GetComponent<RectTransform>().anchoredPosition = new Vector2(3000, -(height / 2f));

        this.baseView.SetActive(true);
        this.resultView.SetActive(false);

        this.confirmButton.SetActive(false);
        this.gachaSkip.SetActive(false);

        param.videoPlayer.loopPointReached += EndReached;

        StartCoroutine(PrepareVideo(param));

        //OpenCard();
    }

    void EndReached(UnityEngine.Video.VideoPlayer vp)
    {
        Params param = this.paramBuffer as GachaPopup.Params;

        
        param.videoPlayerBg.Play();
        mScreen.texture = param.videoPlayerBg.texture;

        OpenCard();
    }

    IEnumerator PrepareVideo(Params param)
    {
        yield return new WaitForEndOfFrame();

        GameScene.Instance.AllStopCourutine();
        GameScene.Instance.SetBGMVolume(0f);

        mScreen.texture = param.videoPlayer.texture;

        param.videoPlayer.Play();

        yield return new WaitForSeconds(1);

        this.videoSkip.SetActive(true);
        //  CommonProcessController.PlayEffectSound(AudioController.SoundEffect.GachaVideo);
    }

    float startTime;
    float animTime = 1f;

    int maxCount = 0;
    int firstCount = 0;
    int finalCount = 0;

    int mileageFinalCount = 0;

    float firstValue = 0f;

   // Coroutine Co;

    public void OpenCard()
    {
        CommonProcessController.PlayEffectSound(AudioController.SoundEffect.CardLight);

        GameScene.Instance.ShowGlitch();

        SetCard();

        if (this.videoSkip.activeInHierarchy)
        {
            this.videoSkip.SetActive(false);
        }




     //   this.moveAnim.gameObject.transform.localPosition = new Vector3(3000f, -209f, 0);
      //  this.artist.color = new Color(0, 0, 0, 255);

        this.infoCanvasGroup.alpha = 0;
        this.topCanvasGroup.alpha = 0;
        this.gaugeCanvasGroup.alpha = 0;

   //     this.artistCanvas.overrideSorting = true;
      /*  this.topCanvas.overrideSorting = true;
        this.infoCanvas.overrideSorting = true;
        this.gaugeCanvas.overrideSorting = true;*/

        this.confirmButton.SetActive(false);

        this.SetGauge();

       //  this.moveAnim.DORewind();
       //  this.moveAnim.DOPlay();

          this.OpenAnim();



        //   StartCoroutine(DelayMoveParticle(0.3f));
    }

    IEnumerator DelayMoveParticle(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);

        // this.moveParticle.Play();


        yield return new WaitForSeconds(0.25f);

     

        //    CommonProcessController.PlayEffectSound(AudioController.SoundEffect.Gacha_1);
    }

    public void OpenAnim()
    {

        lightEffect.gameObject.SetActive(false);
        lightEffect.gameObject.SetActive(true);

    
       //  cardBackLight.DOPause();
        this.openAnim.Play();

        cardBackLight.DORewind();
    

        CoroutineTaskManager.AddTask(CheckAnim());
        t = 0;
    //    this.artist.material = materialBlur;

        this.artistBlur.material.SetFloat("_Radius", 3f );
        this.artistBlur.gameObject.SetActive(true);
        StartCoroutine(DelayAction(1f));
    }

    private float speed = 2f;

    private float t;
    IEnumerator DelayAction(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);

  

        do
        {
         //   Debug.Log("t = " + t);

            t += Time.deltaTime * speed;

            if (t >= 3f)
                this.artistBlur.material.SetFloat("_Radius", 1f);
            else
                this.artistBlur.material.SetFloat("_Radius", 3f - t);

            yield return null;
            //   if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (t < 3f);

        //this.artist.material = null;
        cardBackLight.DOPlay();

        this.artistBlur.material.SetFloat("_Radius", 1f);
        this.artistBlur.gameObject.SetActive(false);
        yield return null;
    

        /*
        this.topCanvas.overrideSorting = false;
        this.infoCanvas.overrideSorting = false;
        this.gaugeCanvas.overrideSorting = false;*/


      //  GameScene.Instance.HideGlitch();
     //   this.openParticle.Play();
    }

    int openCount = 0;

    void SetCard()
    {
        Params param = this.paramBuffer as GachaPopup.Params;

        var gachaParam = param.gachaParams[openCount];

        this.confirmButton.gameObject.SetActive(false);

        this.artist.SetTexture(gachaParam.artistPath, true);
        this.artistBlur.SetTexture(gachaParam.artistPath, true);

        this.title.text = gachaParam.title;

        this.bonusIcon.gameObject.SetActive(gachaParam.isBonus);
        this.newIcon.gameObject.SetActive(gachaParam.isNew);

        this.grade.sprite = this.gradeSprites.GetSprite((int)gachaParam.grade - 1);
      //  this.border.sprite = this.borderSprites.GetSprite((int)gachaParam.grade - 1);

        isMileage = false;
        isMileageUp = false;

        if (gachaParam.isMileage)
        {
            if (gachaParam.isMileageUp)
            {
                this.xcount.gameObject.SetActive(true);
                this.xMileageCount.gameObject.SetActive(false);
                isMileage = true;
                isMileageUp = true;
                mileageFinalCount = gachaParam.mileageCount;
            }
            else
            {
                //  this.count.gameObject.SetActive(false);
                this.xcount.gameObject.SetActive(false);
                this.xMileageCount.gameObject.SetActive(true);
                isMileage = true;
                mileageFinalCount = gachaParam.mileageCount;
                // this.mileageObj.gameObject.SetActive(true);
                //  this.mileageCount.text = string.Format("X {0}", gachaParam.mileageCount);
            }
        }
        else
        {
            this.xcount.gameObject.SetActive(true);
            this.xMileageCount.gameObject.SetActive(false);
            isMileage = false;
            // this.count.gameObject.SetActive(true);
            //   this.count.text = string.Format("X {0}", gachaParam.getCount);

            //     this.mileageObj.gameObject.SetActive(false);
        }

        maxCount = gachaParam.maxCount;
        firstCount = gachaParam.firstCount;
        finalCount = gachaParam.finalCount;
    }

    public override void Close()
    {
        Params param = this.paramBuffer as GachaPopup.Params;

        GameScene.Instance.SetBGMVolume(0.4f);

        param.videoPlayer.time = 0;
        param.videoPlayer.Pause();
        param.videoPlayer.loopPointReached -= EndReached;

        param.videoPlayerBg.time = 0;
        param.videoPlayerBg.Pause();

       // param.videoPlayer.Stop();
      //  param.videoPlayerBg.Stop();

       // param.videoPlayer = null;
      //  param.videoPlayerBg = null;

     //   CoroutineTaskManager.RemoveTask(Co);
        base.Close();
    }

    public void SetGauge()
    {
        Params param = this.paramBuffer as GachaPopup.Params;

        var gachaParam = param.gachaParams[openCount];

        if (gachaParam.isMaxGrade)
        {
            this.gaugeText.gameObject.SetActive(false);
            this.gauge.gameObject.SetActive(false);
            this.gaugeArrow.gameObject.SetActive(false);
            this.maxText.gameObject.SetActive(true);
        }
        else
        {
            this.gaugeText.gameObject.SetActive(true);
            this.gauge.gameObject.SetActive(true);
            this.gaugeArrow.gameObject.SetActive(true);
            this.maxText.gameObject.SetActive(false);

            this.gaugeText.text = string.Format("{0}/{1}", firstCount, maxCount);
            this.gauge.fillAmount = firstValue = (float)((float)firstCount / (float)maxCount);
            this.SetGaugeColor();
        }
       
    }

    IEnumerator CheckAnim()
    {
        //yield return new WaitForSeconds(0.5f);



        this.xcount.text = string.Format("x{0}", 0);
        this.xMileageCount.text = string.Format("x{0}", 0);

        var wfef = new WaitForEndOfFrame();
        do
        {
            yield return null;
        } while (this.openAnim.isPlaying);

        CoroutineTaskManager.AddTask(RefreshGauge());
    }

    bool isMileage = false;
    bool isMileageUp = false;
    bool isDone = false;
    bool isChangeAnim = false;
    IEnumerator RefreshGauge()
    {
        float timer = 0.0f;



        while (timer < animTime)
        {
            if (isMileageUp && !isChangeAnim)
            {
                if (isDone)
                {
                    yield return new WaitForSeconds(0.1f);

                    this.changeAnim.Play();
                    this.isChangeAnim = true;
                    //var wfef = new WaitForEndOfFrame();
                    do
                    {
                        yield return null;
                    } while (this.changeAnim.isPlaying);

                    //isMileageUp = false;
                    yield return null;
                }
            }

            timer += (Time.deltaTime * 3.5f * (5f / (finalCount + mileageFinalCount- firstCount)));

            int valueCount = 0;

            if (isMileageUp)
            {
                if (!isDone)
                {
                    this.gauge.fillAmount = Mathf.Lerp((float)firstCount / (float)maxCount, (float)(finalCount + mileageFinalCount) / (float)maxCount, timer);
                    valueCount = (int)Mathf.Lerp(firstCount, (finalCount + mileageFinalCount), timer);
                    this.gaugeText.text = string.Format("{0}/{1}", valueCount, maxCount);
                }
            }
            else
            {
                this.gauge.fillAmount = Mathf.Lerp((float)firstCount / (float)maxCount, (float)(finalCount) / (float)maxCount, timer);
                valueCount = (int)Mathf.Lerp(firstCount, (finalCount), timer);
                this.gaugeText.text = string.Format("{0}/{1}", valueCount, maxCount);
            }

            this.SetGaugeColor();

            if (isMileage)
            {
                if (isMileageUp)
                {
                    if (isDone)
                    {
                        int mileageCount = (int)Mathf.Lerp(0f, (float)mileageFinalCount, timer);
                        this.xMileageCount.text = string.Format("x{0}", mileageCount);
                    }
                    else
                    {
                        this.xcount.text = string.Format("x{0}", (valueCount - firstCount));

                        if (valueCount == maxCount)
                        {
                            isDone = true;
                        }
                    }
                }
                else
                {
                    int mileageCount = (int)Mathf.Lerp(0f, (float)mileageFinalCount, timer);
                    this.xMileageCount.text = string.Format("x{0}", mileageCount);
                }
            }
            else 
            {   
                this.xcount.text = string.Format("x{0}", (valueCount - firstCount));
            }

            yield return null;
        }

        this.countParticle.Play();

        
        //StartCoroutine(DelayCountParticleAction(0.2f));

        openCount++;
     //   this.artistCanvas.overrideSorting = false;
        this.confirmButton.SetActive(true);

        Params param = this.paramBuffer as GachaPopup.Params;

        if (param.gachaParams.Count > 1)
        {
            this.gachaSkip.SetActive(true);
        }

        yield return new WaitForSeconds(0.05f);

        CommonProcessController.PlayEffectSound(AudioController.SoundEffect.Gacha_2);
    }

    public void SetGaugeColor()
    {
        if (this.gauge.fillAmount >= 1.0f)
        {
            this.gauge.sprite = this.gaugeSprite.GetSprite(1);

          //  if (this.gaugeArrow.gameObject.activeInHierarchy)
                this.gaugeArrow.gameObject.SetActive(true);

            this.gaugeArrow.sprite = this.gaugeArrowSprite.GetSprite(1);
        }
        else
        {
            this.gauge.sprite = this.gaugeSprite.GetSprite(0);

            this.gaugeArrow.gameObject.SetActive(false);

            this.gaugeArrow.sprite = this.gaugeArrowSprite.GetSprite(0);
        }
    }

    public void OnSkip()
    {
        Params param = this.paramBuffer as GachaPopup.Params;

      //  mScreen.texture = lastTexture;
        param.videoPlayer.time = 0;
        param.videoPlayer.Stop();

        param.videoPlayerBg.Play();
        mScreen.texture = param.videoPlayerBg.texture;

        CommonProcessController.PlayButtonSound();

        this.OpenCard();
    }

    public void OnConfirm()
    {
        Params param = this.paramBuffer as GachaPopup.Params;

        if (param.gachaParams.Count > openCount)
        {
            CommonProcessController.PlayButtonSound();
            this.OpenCard();
        }
        else
        {
            if (param.gachaParams.Count > 1)
            {
                OnGachaSkip();
            }
            else
            {
                OnTriggerOk();
            }
        }
    }

    public void OnGachaSkip()
    {
        SetResult();

        CommonProcessController.PlayButtonSound();

        this.baseView.gameObject.SetActive(false);
        this.resultView.gameObject.SetActive(true);
        // 결과창 보여주기.
    }

    void SetResult()
    {
        GameScene.Instance.SetBGMVolume(0.4f);

        Params param = this.paramBuffer as GachaPopup.Params;

        for (int i = 0; i < this.resultCrads.Count; i++)
        {
            if (i < param.gachaParams.Count)
            {
                this.resultCrads[i].obj.SetActive(true);
                this.resultCrads[i].artist.SetTexture(param.gachaParams[i].artistPath, true);

                if (this.resultCrads[i].bonusIcon != null)
                {
                    this.resultCrads[i].bonusIcon.gameObject.SetActive(param.gachaParams[i].isBonus);
                }
                this.resultCrads[i].newIcon.gameObject.SetActive(param.gachaParams[i].isNew);

                this.resultCrads[i].border.sprite = this.borderSprites.GetSprite((int)param.gachaParams[i].grade - 1);


                if (param.gachaParams[i].isMileage)
                {
                    this.resultCrads[i].count.gameObject.SetActive(false);
                    this.resultCrads[i].mileageObj.gameObject.SetActive(true);

                    this.resultCrads[i].mileageCount.text = string.Format("x{0}", param.gachaParams[i].mileageCount);
                }
                else
                {
                    this.resultCrads[i].count.gameObject.SetActive(true);
                    this.resultCrads[i].count.text = string.Format("x{0}", param.gachaParams[i].getCount);

                    this.resultCrads[i].mileageObj.gameObject.SetActive(false);
                }

                if (param.gachaParams[i].isMaxGrade)
                {
                    this.resultCrads[i].gaugeText.gameObject.SetActive(false);
                    this.resultCrads[i].gauge.gameObject.SetActive(false);
                    this.resultCrads[i].gaugeArrow.gameObject.SetActive(false);
                    this.resultCrads[i].maxText.gameObject.SetActive(true);
                }
                else
                {
                    this.resultCrads[i].gaugeText.gameObject.SetActive(true);
                    this.resultCrads[i].gauge.gameObject.SetActive(true);
                    this.resultCrads[i].gaugeArrow.gameObject.SetActive(true);
                    this.resultCrads[i].maxText.gameObject.SetActive(false);

                    this.resultCrads[i].gaugeText.text = string.Format("{0}/{1}", param.gachaParams[i].resultFinalCount, param.gachaParams[i].maxCount);

                    if (param.gachaParams[i].resultFinalCount >= param.gachaParams[i].maxCount)
                    {
                        this.resultCrads[i].gauge.sprite = this.resultCrads[i].gaugeSprite.GetSprite(1);
                        this.resultCrads[i].gaugeArrow.sprite = this.resultCrads[i].gaugeArrowSprite.GetSprite(1);
                        this.resultCrads[i].gaugeText.transform.localPosition = new Vector3(12f, -140f, 0f);
                    }
                    else
                    {
                        this.resultCrads[i].gauge.sprite = this.resultCrads[i].gaugeSprite.GetSprite(0);
                        this.resultCrads[i].gaugeArrow.sprite = this.resultCrads[i].gaugeArrowSprite.GetSprite(0);
                        this.resultCrads[i].gaugeArrow.gameObject.SetActive(false);
                        this.resultCrads[i].gaugeText.transform.localPosition = new Vector3(0f, -140f, 0f);
                    }

                    this.resultCrads[i].gauge.fillAmount = (float)((float)param.gachaParams[i].resultFinalCount / (float)param.gachaParams[i].maxCount);
                }
            }
            else
            {
                this.resultCrads[i].obj.SetActive(false);
            }
        }
    }

    private void OnDestroy()
    {
        mScreen.texture = null;
    }
}
