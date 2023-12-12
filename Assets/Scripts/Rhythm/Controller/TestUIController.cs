using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Artistar.Rhythm.Core;
using System.Collections;
using TMPro;
using Snowballs.Client.View;
using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using Snowballs.Sheets;
using Snowballs.Client.Type;
using Snowballs.Network.Dto;
using Snowballs.Client.Foundation;
using DG.Tweening;
using Snowballs.Client.Controller;

namespace Artistar.Rhythm.Controller
{
    public class TestUIController : BaseController
    {
        // Play or Pause
        /*public Image imagePlayOrPause;
        public Sprite spritePlay;
        public Sprite spritePause;*/

        // StageMode : Straight, Pyramid, Popcorn
        /*public Image imageStageType;
        public Sprite spriteStraight;
        public Sprite spritePyramid;
        public Sprite spritePopcorn;*/

     //   public Text textDashboard;
     //   public Text textCompleted;
      //  public Button buttonRestart;

        public CanvasScaler[] scaler;

        public GameObject check;
        public TextMeshProUGUI textComboScore;
        public GameObject noteCombo;
        public Image imageContinue;
        public Image imageAutoType;
        public Color32 autoOnColor;
        public Color32 autoOffColor;
     //   private TextAnimator textComboAnimator;
     //   private TextAnimator textNoteAnimator;        
      //  private Color baseColor;

        public Image Gauge;
        public TextMeshProUGUI lifeCurrentValue;
        public TextMeshProUGUI lifeMaxValue;
        double health = 0f;
        double damage = 0f;
        double badDamage = 0f;

        [SerializeField]
        private Animation noteComboAnim;

        [SerializeField]
        private List<Image> images;

        [SerializeField]
        private List<Animation> anims;

        [SerializeField]
        private Animation missAnim;

        [Header("Pause Popup")]
        [SerializeField]
        private GameObject pausePopup;
        [SerializeField]
        private TMP_Text pauseTitle;
        [SerializeField]
        private TMP_Text pauseResume;
        [SerializeField]
        private TMP_Text pauseRetry;
        [SerializeField]
        private TMP_Text pauseQuit;


        [Header("Fail Popup")]
        [SerializeField]
        private GameObject failPopup;
        [SerializeField]
        private TMP_Text failTitle;
        [SerializeField]
        private TMP_Text failContents;
        [SerializeField]
        private TMP_Text failQuit;
        [SerializeField]
        private TMP_Text failRetry;
        [SerializeField]
        private TMP_Text failContinue;


        [Header("RetryConfirm Popup")]
        [SerializeField]
        private GameObject retryConfirmPopup;
        [SerializeField]
        private TMP_Text retryConfirmTitle;
        [SerializeField]
        private TMP_Text retryConfirmContents;
        [SerializeField]
        private TMP_Text retryConfirmNeed;
        [SerializeField]
        private TMP_Text retryConfirmNeedValue;
        [SerializeField]
        private TMP_Text retryConfirmHave;
        [SerializeField]
        private TMP_Text retryConfirmHaveValue;
        [SerializeField]
        private TMP_Text retryConfirmCancel;
        [SerializeField]
        private TMP_Text retryConfirmContinue;
        [SerializeField]
        private TMP_Text retryConfirmContinueValue;


        [Header("AskContinue Popup")]
        [SerializeField]
        private GameObject askContinuePopup;
        [SerializeField]
        private TMP_Text askContinueTitle;
        [SerializeField]
        private TMP_Text askContinueContents;
        [SerializeField]
        private TMP_Text askContinueNeed;
        [SerializeField]
        private TMP_Text askContinueNeedValue;
        [SerializeField]
        private TMP_Text askContinueHave;
        [SerializeField]
        private TMP_Text askContinueHaveValue;
        [SerializeField]
        private TMP_Text askContinueCancel;
        [SerializeField]
        private TMP_Text askContinueContinue;


        [Header("BuyTicket Popup")]
        [SerializeField]
        private GameObject buyTicketPopup;
        [SerializeField]
        private TMP_Text buyTicketTitle;
        [SerializeField]
        private TMP_Text buyTicketContents;
        [SerializeField]
        private TMP_Text buyTicketNeed;
        [SerializeField]
        private TMP_Text buyTicketNeedValue;
       // [SerializeField]
     //   private TMP_Text buyTicketProduct;
       // [SerializeField]
      //  private TMP_Text buyTicketProductValue;
        [SerializeField]
        private TMP_Text buyTicketCancel;
        [SerializeField]
        private TMP_Text buyTicketBuy;


        [Header("NotEnough Popup")]
        [SerializeField]
        private GameObject notEnoughPopup;
        [SerializeField]
        private TMP_Text notEnoughTitle;
        [SerializeField]
        private TMP_Text notEnoughContents;
        [SerializeField]
        private TMP_Text notEnoughCancel;
        [SerializeField]
        private TMP_Text notEnoughShop;

        [Header("Count Popup")]
        [SerializeField]
        private GameObject countPoup;

        [Header("Clear Popup")]
        [SerializeField]
        private GameObject clearPoup;

        [Header("AllPerfectClear Popup")]
        [SerializeField]
        private GameObject allPerfectClearPoup;


        [Header("ETC..")]

        [SerializeField]
        private TMP_Text score;

        [SerializeField]
        private Image lane;

        [SerializeField]
        private SpriteMulti laneSprites;

        [SerializeField]
        private GameObject feverImage;

        [SerializeField]
        private GameObject tweenFeverImage;

        [SerializeField]
        private DOTweenAnimation tweenFeverTween;

        [SerializeField]
        private Image currentGrade;

        [SerializeField]
        private SpriteMulti currentGradeSprites;


        [SerializeField]
        private Image nextGrade;

        [SerializeField]
        private SpriteMulti nextGradeSprites;

        [SerializeField]
        private Image scoreGradeGauge;


        [SerializeField]
        private Button noDieButton;


        [SerializeField]
        private Button autoButton;


        [SerializeField]
        private Button clearButton;


        // 실행할 스테이지 파일을 여기에 넣어주고 실행하면 됨
        static public string stageResourceName = "STAGEs/0003";
        public static TestUIController instance;

        private uint beforeMaxCombo = 0;

        private string noteCheck;
        public string NoteCheck
        {
            get => this.noteCheck;
            set => this.noteCheck = value;
        }

        private uint comboScore;
        public uint ComboScore
        {
            get => this.comboScore;
            set => this.comboScore = value;
        }

        private bool isFail = false;

        private bool isTutorialDamageStop = false;

        void Awake()
        {
            float aspectRatio = (float)Screen.width / (float)Screen.height;
            float basaeRatio = 2048f / 1440f;

            if(aspectRatio > basaeRatio)
            {
                for(int i = 0; i < scaler.Length; i++)
                {
                    scaler[i].matchWidthOrHeight = 0;
                }
            }       
        }
        void Start()
        {
        //    BaseController.stageController.delegateUpdateDashboard = this.UpdateDashboard;
            BaseController.stageController.delegatePlayOrPause = this.PlayOrPause;
            BaseController.stageController.delegateCompleted = this.Completed;
            BaseController.stageController.delegateNoteCheck = this.NoteComboCheck;
            
         //   this.textComboAnimator = this.textComboScore.GetComponent<TextAnimator>();
            //this.baseColor = this.check.color;
            this.check.gameObject.SetActive(true);
            this.noteCombo.gameObject.SetActive(false);
            this.feverImage.SetActive(false);
            health = BaseController.stageController.InitialHP;
            this.lifeCurrentValue.text = BaseController.stageController.InitialHP.ToString("0");
            this.lifeMaxValue.text = BaseController.stageController.InitialHP.ToString("0");

            this.RefreshScoreGrade(BaseController.stageController.currentScoreGrade);

            //for (int i = 0; i < 4; i++)
            //{
            //    this.images[i].gameObject.SetActive(false);
            //}

            //this.StartGame(stageResourceName);
      
            instance = this;

            this.InitAllPopup();

            this.StartGame(stageResourceName);

#if CHEAT
            this.CheatInit();
#endif

#if !RHYTHM_TEST
            StartCoroutine(StartGame());
#endif
        }

#if CHEAT
        private void CheatInit()
        {
            this.clearButton.gameObject.SetActive(true);

            this.noDieButton.interactable = true;
            this.autoButton.interactable = true;
        }
#endif

        IEnumerator StartGame()
        {
            BlackNormalFade.FadeIn(() => { });

            yield return new WaitForSeconds(1f);

            //TODO 리듬게임인 경우 N초 후에 게임을 일시정지 하면서 등장한다.
            //튜토리얼 중간에 일시정지도 필요하다.
            if (GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial())
            {
                GameScene.Instance.enabled = true;
                GameScene.Instance.sceneCam.enabled = true;
                GameScene.Instance.TutorialManager.PlayRhythmIngameTutorial(11, this, stageController);
            }
            else
            {
                GameScene.Instance.sceneCam.enabled = false;
            }
        }


        void InitAllPopup()
        {
#if RHYTHM_TEST
            return;
#endif
            // -------Pause Popup -------
            this.pauseTitle.text = LocaleController.GetSystemLocale(40650);
            this.pauseResume.text = LocaleController.GetSystemLocale(40653);
            this.pauseRetry.text = LocaleController.GetSystemLocale(40651);
            this.pauseQuit.text = LocaleController.GetSystemLocale(40652);


            // -------Fail Popup -------
            var data = SBDataSheet.Instance.RhythmHPInfo[1];

            this.failTitle.text = LocaleController.GetSystemLocale(40062);
            this.failContents.text = string.Format(LocaleController.GetSystemLocale(40063), data.RhythmContinueItemCnt);
            this.failQuit.text = LocaleController.GetSystemLocale(40064);
            this.failRetry.text = LocaleController.GetSystemLocale(40065);
            this.failContinue.text = LocaleController.GetSystemLocale(40066);


            // -------RetryConfirm Popup -------
            RefreshRetryConfirmPopup();


            PaymentItem item = (PaymentItem)SBDataSheet.Instance.ItemProduction[data.RhythmContinueItem].ConnectCode;

          
             // -------AskContinue Popup -------
            this.askContinueTitle.text = LocaleController.GetSystemLocale(40406);
            this.askContinueContents.text = string.Format(LocaleController.GetSystemLocale(40407), data.RhythmContinueItemCnt);
            this.askContinueNeed.text = LocaleController.GetSystemLocale(40408);
            this.askContinueNeedValue.text = data.RhythmContinueItemCnt.ConvertCommaString();
            this.askContinueHave.text = LocaleController.GetSystemLocale(40409);
            this.askContinueHaveValue.text = GameStorage.PlayerStorage.GetCurrencyItemValue(item).ConvertCommaString();
            this.askContinueCancel.text = LocaleController.GetSystemLocale(40410);
            this.askContinueContinue.text = LocaleController.GetSystemLocale(40406);


            // -------BuyTicket Popup -------
            var purchaseData = SBDataSheet.Instance.StagePurchaseInfo[11];

            this.buyTicketTitle.text = LocaleController.GetSystemLocale(40511);
            this.buyTicketContents.text = string.Format(LocaleController.GetSystemLocale(40512), purchaseData.PriceValue);
            this.buyTicketNeed.text = LocaleController.GetSystemLocale(40513);
            this.buyTicketNeedValue.text = purchaseData.PriceValue.ConvertCommaString();
            this.buyTicketCancel.text = LocaleController.GetSystemLocale(40516);
            this.buyTicketBuy.text = LocaleController.GetSystemLocale(40517);


            // -------NotEnough Popup -------
            this.notEnoughTitle.text = LocaleController.GetSystemLocale(40518);
            this.notEnoughContents.text = LocaleController.GetSystemLocale(40519);
            this.notEnoughCancel.text = LocaleController.GetSystemLocale(40520);
            this.notEnoughShop.text = LocaleController.GetSystemLocale(40521);
        }


        void RefreshRetryConfirmPopup()
        {
            // -------RetryConfirm Popup -------
            var data = SBDataSheet.Instance.RhythmHPInfo[1];
            this.retryConfirmTitle.text = LocaleController.GetSystemLocale(40522);
            this.retryConfirmContents.text = string.Format(LocaleController.GetSystemLocale(40523), data.RhythmRestartItemCnt);
            this.retryConfirmNeed.text = LocaleController.GetSystemLocale(40524);
            this.retryConfirmNeedValue.text = data.RhythmRestartItemCnt.ToString();
            this.retryConfirmHave.text = LocaleController.GetSystemLocale(40525);
            this.retryConfirmHaveValue.text = GameStorage.PlayerStorage.RhythmTicket.ToString();
            this.retryConfirmCancel.text = LocaleController.GetSystemLocale(40527);
            this.retryConfirmContinue.text = LocaleController.GetSystemLocale(40522);
            this.retryConfirmContinueValue.text = string.Format(LocaleController.GetSystemLocale(40526), data.RhythmRestartItemCnt);
        }

        public void StartGame(string stageResourceName)
        {            
            //this.textCompleted.gameObject.SetActive(false);
          //  this.buttonRestart.gameObject.SetActive(false);                        
            //this.check.text = null;            
            this.textComboScore.text = null;
            this.textComboScore.gameObject.SetActive(false);
            this.noteCheck = null;
            //this.check.gameObject.SetActive(true);
            this.comboScore = 0;
            for (int i = 0; i < 5; i++)
            {
                this.anims[i].Stop();
            }

            BaseController.stageController.LoadStage(stageResourceName, this.stage.mode);            
        }

        public void OnClickPlayOrPause()
        {
            if (StageState.Pause == BaseController.stageController.state) 
            {
                if (!GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial())
                {
                    GameScene.Instance.RhythmTicketAutoCharger.StopTimer();
                }
                BaseController.stageController.state = StageState.Play;

                if (BaseController.stageController.PlayState == StagePlayState.Fever)
                {
                    this.tweenFeverTween.DOPlayAllById("3");
                }
            } 
            else if (StageState.Play == BaseController.stageController.state)
            {
                if (!GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial())
                {
                    GameScene.Instance.RhythmTicketAutoCharger.CheckCondition();
                }
                BaseController.stageController.state = StageState.Pause;

                BaseController.stageController.StopLongTouchSound();

                if (BaseController.stageController.PlayState == StagePlayState.Fever)
                {
                    this.tweenFeverTween.DOPauseAllById("3");
                }
            }
        }

        public void OnClickRestart()
        {
            BaseController.stageController.IntiKnot();
            this.StartGame(stageResourceName);
        }

       public void OnClickAutoPlay()
       {
#if CHEAT
            bool isAuto = BaseController.stageController.SetAutoPlayToggle();
#endif
        }

        public void OnClickClear()
        {
#if CHEAT
            BaseController.stageController.CheatClear();
#endif
        }


        public void OnClickContinuePlay()
        {
#if CHEAT
            bool isFailPopup = InGameLoadingScene.LoadDatas.IsSceneStatus;

            if (isFailPopup)
            {
                //this.imageContinue.color = this.autoOnColor;
                InGameLoadingScene.LoadDatas.IsSceneStatus = false;
            }
            else
            {
                //this.imageContinue.color = this.autoOffColor;
                InGameLoadingScene.LoadDatas.IsSceneStatus = true;
            }
#endif
        }



       // StringBuilder scoreSB = new StringBuilder();

      /*  public void UpdateDashboard(UInt32 reserved)
        {
            //this.textDashboard.text = string.Format("{0}/{1}", this.stage.score, this.stage.maxScore);           
            //Debug.Log("sssssss");
        }*/

        public void RefreshScore()
        {
            this.score.text = string.Format("{0:#,###0}", (int)Math.Truncate(this.stage.score));
        }

        public void RefresGradeScoreGauge(float val, float max)
        {
            this.scoreGradeGauge.fillAmount = val / max;
        }

        public void PlayOrPause(UInt32 reserved)
        {
            //Debug.Log("Play or Pause");
        }

        public void NoteComboCheck(UInt32 reserved)
        {

            if (this.noteCheck != null)
            {
                this.GetNoteTextColor(noteCheck);
                this.noteComboAnim.Play();                
            }


            if (this.comboScore > 0)
            {
                this.noteCombo.gameObject.SetActive(true);                
                this.textComboScore.gameObject.SetActive(true);
                this.textComboScore.text = this.comboScore.ToString();// $"{this.comboScore}";                
                //this.SetAnimator(this.textComboAnimator, this.textComboScore.text, "{size}");
            }
            else
            {
                this.textComboScore.gameObject.SetActive(false);
                this.noteCombo.gameObject.SetActive(false);                
            }

            if(this.beforeMaxCombo < this.comboScore)
                Stage.singleton.maxCombo = this.comboScore;
            
        }

        public void CheckMiss(NoteController note)
        {
            if (this.isTutorialDamageStop)
                return;

            if (isFail)
            {
                return;
            }

            if (this.beforeMaxCombo < this.comboScore)
            {
                beforeMaxCombo = this.comboScore;
            }
            this.comboScore = 0;
            Stage.singleton.missCount++;
            //this.comboScore = 0;
            //this.lifeCount--;
            this.noteCheck = Constants.MISS;

            switch (note.Note.type)
            {
                case NoteType.A:
                    damage = BaseController.stageController.normalNoteMissScore;
                    break;

                case NoteType.B:
                    damage = BaseController.stageController.longNoteMissScore;
                    break;

                case NoteType.C:
                    damage = BaseController.stageController.flickNoteMissScore;
                    break;

                case NoteType.D:
                    damage = BaseController.stageController.boosterNoteMissScore;
                    break;
            }


            damage = damage - (damage * (BaseController.stageController.lifeDecreaseRatio * 0.01d));

            health -= damage;
            Gauge.fillAmount = (float)(health / BaseController.stageController.InitialHP);

            if (health <= 0d)
            {
                health = 0d;
                Gauge.fillAmount = 0f;
                if (InGameLoadingScene.LoadDatas.IsSceneStatus)
                {
                    //OnClickPlayOrPause();
                    //  StartCoroutine(loadScene());
                    if (StageState.Pause == BaseController.stageController.state)
                    {
                        return;
                    }

                    isFail = true;
                    this.OpenFailPopup();
                }
            }

            this.lifeCurrentValue.text = health.ToString("0");

            this.CheckTutorialHealth();

        }


        public void CheckTutorialHealth()
        {
#if RHYTHM_TEST
            return;
#endif

            if (GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial() &&  health <= BaseController.stageController.InitialHP * 0.5d)
            {
                isTutorialDamageStop = true;
                Gauge.fillAmount = 0.5f;
                this.lifeCurrentValue.text = (BaseController.stageController.InitialHP * 0.5d).ToString("0");
            }
        }

        public void JudgmentDamage(double judgmentRatio, NoteController note)
        {
            if (this.isTutorialDamageStop)
                return;

            if (judgmentRatio == 0)
            {
                return;
            }

            if(isFail)
            {
                return;
            }

            switch (note.Note.type)
            {
                case NoteType.A:
                    badDamage = BaseController.stageController.normalNoteMissScore * (judgmentRatio * 0.01d);
                    break;

                case NoteType.B:
                    badDamage = BaseController.stageController.longNoteMissScore * (judgmentRatio * 0.01d);
                    break;

                case NoteType.C:
                    badDamage = BaseController.stageController.flickNoteMissScore * (judgmentRatio * 0.01d);
                    break;

                case NoteType.D:
                    badDamage = BaseController.stageController.boosterNoteMissScore * (judgmentRatio * 0.01d);
                    break;
            }

            badDamage = badDamage - (badDamage * (BaseController.stageController.lifeDecreaseRatio * 0.01d));

            health -= badDamage;
            Gauge.fillAmount = (float)(health / BaseController.stageController.InitialHP);

            if (health <= 0d)
            {
                health = 0;
                Gauge.fillAmount = 0;
                if (InGameLoadingScene.LoadDatas.IsSceneStatus)
                {
                    if (StageState.Pause == BaseController.stageController.state)
                    {
                        return;
                    }
                    isFail = true;
                    this.OpenFailPopup();
                }
            }

            this.lifeCurrentValue.text = health.ToString("0");

            this.CheckTutorialHealth();

        }

        public void ComboReset()
        {
            if (this.beforeMaxCombo < this.comboScore)
            {
                beforeMaxCombo = this.comboScore;
            }

            this.comboScore = 0;

            this.textComboScore.gameObject.SetActive(false);
            this.noteCombo.gameObject.SetActive(false);
        }

        public void OpenFailPopup()
        {
            CommonProcessController.PlayVoice(AudioController.VoiceBundle.StageFail, false);
            OnClickPlayOrPause();
            failPopup.SetActive(true);
        }

        public void Completed(UInt32 reserved)
        {
            //this.textCompleted.gameObject.SetActive(true);
            //this.buttonRestart.gameObject.SetActive(true);
#if !RHYTHM_TEST
            this.check.gameObject.SetActive(false);
            this.noteCombo.gameObject.SetActive(false);
            this.textComboScore.gameObject.SetActive(false);

            for (int i = 0; i < 5; i++)
            {
                this.images[i].gameObject.SetActive(false);
            }


            RhythmGameResultData.Result result = new RhythmGameResultData.Result();
            result.perfectCount = (int)stage.perfectCount;
            result.greatCount = (int)stage.greatCount;
            result.goodCount = (int)stage.goodCount;
            result.badCount = (int)stage.badCount;
            result.missCount = (int)stage.missCount;

            result.normalNoteClearCount = (int)this.stage.normalNoteClearCount;
            result.longNoteClearCount = (int)this.stage.longNoteClearCount;
            result.flickNoteClearCount = (int)this.stage.flickNoteClearCount;
            result.boosterNoteClearCount = (int)this.stage.boosterNoteClearCount;

            result.maxComboCount = (int)stage.maxCombo;

            result.totalScore = (int)stage.score;

            var data = GameStorage.RhythmGameStorage.rhythmSong.GetRhythmData(GameStorage.RhythmGameStorage.StartStageInfo.musicCode, (int)GameStorage.RhythmGameStorage.StartStageInfo.difficulty);
          
            if (data == null)
            {
                result.isNewRecord = true;
            }
            else
            {
                if (stage.score > data.highRecord)
                {
                    result.isNewRecord = true;
                }
            }

            result.grade = (int)BaseController.stageController.currentScoreGrade;


            GameStorage.RhythmGameStorage.SetRhythmGameResultData(result);

            //this.textCompleted.text = string.Format("{0:0.00}%", (float)this.stage.score / (float)this.stage.maxScore * 100f);

            StartCoroutine(PlayCompleteEffect());
#else
            StartCoroutine(RhythmTestInGameLoading());
#endif
        }

#if RHYTHM_TEST
        IEnumerator RhythmTestInGameLoading()
        {
            InGameTestLoadingScene.perfectCount = 0;
            InGameTestLoadingScene.greatCount = 0;
            InGameTestLoadingScene.goodCount = 0;
            InGameTestLoadingScene.badCount = 0;
            InGameTestLoadingScene.missCount = 0;
            InGameTestLoadingScene.comboCount = 0;

            InGameTestLoadingScene.perfectCount = (int)this.stage.perfectCount;
            InGameTestLoadingScene.greatCount = (int)this.stage.greatCount;
            InGameTestLoadingScene.goodCount = (int)this.stage.goodCount;
            InGameTestLoadingScene.badCount = (int)this.stage.badCount;
            InGameTestLoadingScene.missCount = (int)this.stage.missCount;
            InGameTestLoadingScene.comboCount = (int)this.stage.maxCombo;

            Destroy(GameObject.Find("AudioListener"));

            yield return new WaitForSeconds(1f);

            UnityEngine.SceneManagement.SceneManager.LoadScene("RhythmTestInGameLoading");
        }
#endif

        IEnumerator PlayCompleteEffect()
        { 
            if (CheckAllPerfectClear())
            {
                this.allPerfectClearPoup.gameObject.SetActive(true);
            }
            else
            {
                this.clearPoup.gameObject.SetActive(true);
            }

            CommonProcessController.PlayOneShotEffectSound("Ingame", 27, 7);

            stage.Restart();

            yield return new WaitForSeconds(3.0f);

            if (GameStorage.RhythmGameStorage.StartStageInfo.IsTutorial())
            {
                GameScene.Instance.enabled = true;
                GameScene.Instance.sceneCam.enabled = true;

                LoadingIndicator.Show();
                BlackNormalFade.FadeOut(() =>
                {
                    SceneController.nextSceneSceneId = SceneController.Scene.RhythmLobby;
                    SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                    {
                        LoadingIndicator.Hide();
                    });
                });
            }
            else
            {
                BaseController.stageController.RhythmSubmit((isSuccess) =>
                {
                    if (isSuccess)
                    {
                        GameScene.Instance.enabled = true;
                        GameScene.Instance.sceneCam.enabled = true;

                        BlackNormalFade.FadeOut(() =>
                        {
                            SceneController.OpenScene(SceneController.Scene.RhythmResult);
                        });
                    }
                    else
                    {
                        GameScene.Instance.enabled = true;
                        GameScene.Instance.sceneCam.enabled = true;
                    // 에러 팝업 띄우거나 재실행.
                }
                });
            }
        }

        IEnumerator loadScene()
        {
            yield return new WaitForSeconds(2.0f);
            stage.Restart();
            // SceneManager.LoadScene("InGameLoading");

            GameScene.Instance.enabled = true;
            GameScene.Instance.sceneCam.enabled = true;

            BlackNormalFade.FadeOut(() =>
            {
                SceneController.OpenScene(SceneController.Scene.RhythmResult);
                //    SceneManager.LoadScene("RhythmResult");
            }); 
        }

        private bool CheckAllPerfectClear()
        {
            if (stage.greatCount == 0 && stage.goodCount == 0 && stage.badCount == 0 && stage.missCount == 0)
            {
                return true;
            }

            return false;
        }

        public void GetNoteTextColor(string noteCheck)
        {

            AllStopAnim();

            switch (noteCheck)
            {
                case Constants.PERFECT:
                
                    anims[0].Rewind();
                    anims[0].Play();
              
                    break;
                case Constants.GOOD:
                 
                    anims[2].Rewind();
                    anims[2].Play();
                    break;
                case Constants.Great:

                    anims[1].Rewind();
                    anims[1].Play();
                    break;
                case Constants.BAD:
               
                    anims[3].Rewind();
                    anims[3].Play();
                    break;

                case Constants.MISS:
                       
                    anims[4].Rewind();
                    anims[4].Play();

                    missAnim.Rewind();
                    missAnim.Play();

                    break;
            }
        }

        void AllStopAnim()
        {
            for(int i = 0; i < anims.Count; i++)
            {
               if(anims[i].isPlaying)
               {
                    anims[i].Stop();
                    images[i].enabled = false;
               }
            }
        }

        public void StopAnimator()
        {
            for(int i = 0; i < anims.Count; i++)
            {
                anims[i].wrapMode = WrapMode.Once;
                images[i].enabled = false;
            }
        }


        public void OnFeverUI()
        {
            this.lane.sprite = this.laneSprites.GetSprite(1);
            this.feverImage.SetActive(true);
            this.tweenFeverTween.DORestartAllById("3");
            this.tweenFeverImage.gameObject.SetActive(true);
        }

        public void OffFeverUI()
        {
            this.lane.sprite = this.laneSprites.GetSprite(0);
            this.feverImage.SetActive(false);
            this.tweenFeverImage.gameObject.SetActive(false);
        }



        public void RefreshScoreGrade(RhythmScoreGradeType grade)
        {
            switch(grade)
            {
                case RhythmScoreGradeType.S:

                    this.currentGrade.sprite = this.currentGradeSprites.GetSprite((int)grade - 1);

                    if (this.nextGrade.gameObject.activeInHierarchy)
                    {
                        this.nextGrade.gameObject.SetActive(false);
                    }

                    this.scoreGradeGauge.fillAmount = 1f;

                    break;

                default:

                    this.currentGrade.sprite = this.currentGradeSprites.GetSprite((int)grade - 1);
                    this.nextGrade.sprite = this.nextGradeSprites.GetSprite((int)grade);

                    if(!this.nextGrade.gameObject.activeInHierarchy)
                    {
                        this.nextGrade.gameObject.SetActive(true);
                    }
                    break;
            }

        }

        public void OnClickPause()
        {
            if (BaseController.stageController.state == StageState.Play)
            {
                CommonProcessController.PlayButtonSound();
                OnClickPlayOrPause();
                this.pausePopup.SetActive(true);
            }
        }

        Coroutine resumeCountCoroutine;

        public void OnClickPausePopupResume()
        {
            CommonProcessController.PlayButtonSound();
            this.pausePopup.SetActive(false);
            this.countPoup.SetActive(true);
            if (this.resumeCountCoroutine != null)
            {
                StopCoroutine(this.resumeCountCoroutine);
            }
            this.resumeCountCoroutine = StartCoroutine(ResumeCount());
        }

        IEnumerator ResumeCount()
        {
            CommonProcessController.PlayOneShotEffectSound("Ingame", 25, 8);
            yield return new WaitForSeconds(1.0f);

            CommonProcessController.PlayOneShotEffectSound("Ingame", 25, 8);
            yield return new WaitForSeconds(1.0f);
      
            CommonProcessController.PlayOneShotEffectSound("Ingame", 25, 8);
            yield return new WaitForSeconds(1.0f);

            this.countPoup.SetActive(false);
            OnClickPlayOrPause();

            BaseController.stageController.AddPauseTotalTime();
        }

        public void OnClickRetryConfirmPopupOK()
        {
            CommonProcessController.PlayButtonSound();
            var data = SBDataSheet.Instance.RhythmHPInfo[1];
           PaymentItem item = (PaymentItem)SBDataSheet.Instance.ItemProduction[data.RhythmRestartItem].ConnectCode;

           if (GameStorage.PlayerStorage.GetCurrencyItemValue(item) >= data.RhythmRestartItemCnt)
           {
               GameScene.Instance.enabled = true;
               GameScene.Instance.sceneCam.enabled = true;

               LoadingIndicator.Show();
               BaseController.stageController.RhythmCancel((isSuccess) =>
               {
                   if (isSuccess)
                   {
                       BaseController.stageController.OnRhythmReStart((isSuccess) =>
                       {
                           if (isSuccess)
                           {
                               stage.Restart();

                               LoadingIndicator.Show();

                               TextureController.ClearTextures();
                               Resources.UnloadUnusedAssets();
                               GC.Collect();

                               BlackNormalFade.FadeOut(() =>
                               {
                                   SceneController.nextSceneSceneId = SceneController.Scene.RhythmInGameLoading;
                                   SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                                   {
                                       LoadingIndicator.Hide();
                                   });
                               });
                           }
                           else
                           {
                               GameScene.Instance.enabled = true;
                               GameScene.Instance.sceneCam.enabled = true;
                               // 에러 팝업 띄우거나 재실행.
                           }
                       });
                   }
                   else
                   {

                       GameScene.Instance.enabled = true;
                       GameScene.Instance.sceneCam.enabled = true;
                       // 에러 팝업 띄우거나 재실행.
                   }
               });
           }
           else
           {
                if (isFail)
                {
                    this.failPopup.SetActive(false);
                }
                else
                {
                    this.pausePopup.SetActive(false);
                }

                this.retryConfirmPopup.SetActive(false);

               this.buyTicketPopup.SetActive(true);
           }
        }

        public void OnClickRetryConfirmPopupCancel()
        {
            CommonProcessController.PlayButtonSound();
            this.retryConfirmPopup.SetActive(false);
            if (isFail)
            {
                this.failPopup.SetActive(true);
            }
            else
            {
                this.pausePopup.SetActive(true);
            }
        }
        public void OnClickPausePopupRetry()
        {
            CommonProcessController.PlayButtonSound();
            this.pausePopup.SetActive(false);
            this.retryConfirmPopup.SetActive(true);
        }

        public void OnClickPausePopupQuit()
        {
            CommonProcessController.PlayButtonSound();

            LoadingIndicator.Show();
            BaseController.stageController.RhythmCancel((isSuccess) =>
            {
                if (isSuccess)
                {
                    stage.Restart();
                    GameScene.Instance.enabled = true;
                    GameScene.Instance.sceneCam.enabled = true;

                    LoadingIndicator.Show();
                    BlackNormalFade.FadeOut(() =>
                    {
                        SceneController.nextSceneSceneId = SceneController.Scene.RhythmLobby;
                        SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                        {
                            LoadingIndicator.Hide();
                        });
                    });
                }
                else
                {
                    LoadingIndicator.Hide();
                    GameScene.Instance.enabled = true;
                    GameScene.Instance.sceneCam.enabled = true;
                    // 에러 팝업 띄우거나 재실행.
                }
            });

            /*GameScene.Instance.enabled = true;
            GameScene.Instance.sceneCam.enabled = true;

            LoadingIndicator.Show();
            BlackNormalFade.FadeOut(() =>
            {
                SceneController.nextSceneSceneId = SceneController.Scene.RhythmLobby;
                SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                {
                    LoadingIndicator.Hide();
                });
            });*/
        }


        public void OnClickFailPopupRetry()
        {
            CommonProcessController.PlayButtonSound();
            this.failPopup.SetActive(false);
            this.retryConfirmPopup.SetActive(true);
            /*var data = SBDataSheet.Instance.RhythmHPInfo[1];
            PaymentItem item = (PaymentItem)SBDataSheet.Instance.ItemProduction[data.RhythmRestartItem].ConnectCode;

            if (GameStorage.PlayerStorage.GetCurrencyItemValue(item) >= data.RhythmRestartItemCnt)
            {
                GameScene.Instance.enabled = true;
                GameScene.Instance.sceneCam.enabled = true;

                LoadingIndicator.Show();
                BaseController.stageController.RhythmFail((isSuccess) =>
                {
                    if (isSuccess)
                    {
                        BaseController.stageController.OnRhythmReStart((isSuccess) =>
                        {
                            if (isSuccess)
                            {
                                stage.Restart();

                                LoadingIndicator.Show();
                                BlackNormalFade.FadeOut(() =>
                                {
                                    TextureController.ClearTextures();
                                    Resources.UnloadUnusedAssets();
                                    GC.Collect();

                                    SceneController.nextSceneSceneId = SceneController.Scene.RhythmInGameLoading;
                                    SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                                    {
                                        LoadingIndicator.Hide();
                                    });
                                });
                            }
                            else
                            {
                                GameScene.Instance.enabled = true;
                                GameScene.Instance.sceneCam.enabled = true;
                            // 에러 팝업 띄우거나 재실행.
                        }
                        });
                    }
                    else
                    {
                        GameScene.Instance.enabled = true;
                        GameScene.Instance.sceneCam.enabled = true;
                        // 에러 팝업 띄우거나 재실행.
                    }
                });
            }
            else
            {
                this.failPopup.SetActive(false);
                this.buyTicketPopup.SetActive(true);
            }*/
        }


        public void OnClickFailPopupQuit()
        {
            CommonProcessController.PlayButtonSound();
            BaseController.stageController.RhythmFail((isSuccess) =>
            {
                if (isSuccess)
                {
                    stage.Restart();
                    GameScene.Instance.enabled = true;
                    GameScene.Instance.sceneCam.enabled = true;

                    LoadingIndicator.Show();
                    BlackNormalFade.FadeOut(() =>
                    {
                        SceneController.nextSceneSceneId = SceneController.Scene.RhythmLobby;
                        SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                        {
                            LoadingIndicator.Hide();
                        });
                    });
                }
                else
                {
                    GameScene.Instance.enabled = true;
                    GameScene.Instance.sceneCam.enabled = true;
                    // 에러 팝업 띄우거나 재실행.
                }
            });
            /*stage.Restart();

            GameScene.Instance.enabled = true;
            GameScene.Instance.sceneCam.enabled = true;

            LoadingIndicator.Show();
            BlackNormalFade.FadeOut(() =>
            {
                SceneController.nextSceneSceneId = SceneController.Scene.RhythmLobby;
                SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                {
                    LoadingIndicator.Hide();
                });
            });*/
        }

        public void OnClickFailPopupContinue()
        {
            // 버튼이나 타이틀 셋팅해줘야함.
            CommonProcessController.PlayButtonSound();
            this.failPopup.SetActive(false);

            var data = SBDataSheet.Instance.RhythmHPInfo[1];
            PaymentItem item = (PaymentItem)SBDataSheet.Instance.ItemProduction[data.RhythmContinueItem].ConnectCode;

            this.askContinueHaveValue.text = GameStorage.PlayerStorage.GetCurrencyItemValue(item).ConvertCommaString();

            this.askContinuePopup.SetActive(true);
        }

        public void OnClickAskContinueOK()
        {
            CommonProcessController.PlayButtonSound();
            var data = SBDataSheet.Instance.RhythmHPInfo[1];
            PaymentItem item = (PaymentItem)SBDataSheet.Instance.ItemProduction[data.RhythmContinueItem].ConnectCode;

            GameScene.Instance.sceneCam.enabled = true;

  
            if (GameStorage.PlayerStorage.GetCurrencyItemValue(item) >= data.RhythmContinueItemCnt)
            {
                LoadingIndicator.Show();
                BaseController.stageController.OnRhythmContinue((isSuccess) =>
                {
                    LoadingIndicator.Hide();
                    GameScene.Instance.sceneCam.enabled = false;

                    if (isSuccess)
                    {
                  
                        BaseController.stageController.PlusContinueTryCount();

                        this.askContinuePopup.SetActive(false);

                        isFail = false;

                        health = InGameLoadingScene.LoadDatas.Variables.initialHP;
                        Gauge.fillAmount = 1f;

                        lifeCurrentValue.text = BaseController.stageController.InitialHP.ToString("0");

                        this.countPoup.SetActive(true);

                        StartCoroutine(ResumeCount());
                    }
                    else
                    {
                        GameScene.Instance.enabled = true;
                        GameScene.Instance.sceneCam.enabled = true;
                        // 에러 팝업 띄우거나 재실행.
                    }
                }, GameStorage.PlayerStorage.GetCurrencyItemValue(item));
            }
            else
            {
                this.askContinuePopup.SetActive(false);
                this.notEnoughPopup.SetActive(true);
            }
        }

        public void OnClickAskContinueCancel()
        {
            CommonProcessController.PlayButtonSound();
            this.failPopup.SetActive(true);
            this.askContinuePopup.SetActive(false);
        }

        public void OnClickNotEnoughOK()
        {
            CommonProcessController.PlayButtonSound();
            BaseController.stageController.RhythmFail((isSuccess) =>
            {
                if (isSuccess)
                {
                    stage.Restart();
                    GameScene.Instance.enabled = true;
                    GameScene.Instance.sceneCam.enabled = true;

                    LoadingIndicator.Show();
                    BlackNormalFade.FadeOut(() =>
                    {
                        SceneController.nextSceneSceneId = SceneController.Scene.Shop;
                        SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                        {
                            LoadingIndicator.Hide();
                        });
                    });
                }
                else
                {
                    GameScene.Instance.enabled = true;
                    GameScene.Instance.sceneCam.enabled = true;
                    // 에러 팝업 띄우거나 재실행.
                }
            });
        }

        public void OnClickNotEnoughCancel()
        {
            CommonProcessController.PlayButtonSound();
            this.notEnoughPopup.SetActive(false);
            this.buyTicketPopup.SetActive(true);

          /*  if (isFail)
            {
                this.failPopup.SetActive(true);
            }
            else
            {
                this.pausePopup.SetActive(true);
            }*/
        }

        public void OnClickBuyTicketBuy()
        {
            // 팝업 셋팅해야함?

            CommonProcessController.PlayButtonSound();

            var data = SBDataSheet.Instance.StagePurchaseInfo[11];

            PaymentItem item = (PaymentItem)SBDataSheet.Instance.ItemProduction[data.PriceItem].ConnectCode;

            if (GameStorage.PlayerStorage.GetCurrencyItemValue(item) >= data.PriceValue)
            {
                GameScene.Instance.enabled = true;
                GameScene.Instance.sceneCam.enabled = true;

                LoadingIndicator.Show();
                CommonProcessController.BuyChance(data, item, (response, buyNo, dataCode) =>
                {
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        CommonProcessController.Ack(CommonProcessController.AckType.StagePurchase, buyNo, dataCode, (ackResponse) =>
                        {
                            // Ack 성공.
                            if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                            {
                                LoadingIndicator.Hide();
                                GameStorage.ItemStorage.GetReward(response.data);

                                this.buyTicketPopup.SetActive(false);

                                this.RefreshRetryConfirmPopup();

                                if (isFail)
                                {
                                    OnClickFailPopupRetry();
                                }
                                else
                                {
                                    
                                    OnClickPausePopupRetry();
                                }
                            }
                            // Ack 실패.
                            else
                            {
                                LoadingIndicator.Hide();
                            }
                        });
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                    }
                });
            }
            else
            {
                /*   if (isFail)
                   {
                       this.failPopup.SetActive(false);
                   }
                   else
                   {
                       this.pausePopup.SetActive(false);
                   }*/
                this.buyTicketPopup.SetActive(false);

                this.notEnoughPopup.SetActive(true);
            }
        }

        public void OnClickBuyTicketCancel()
        {
            CommonProcessController.PlayButtonSound();

            if (isFail)
            {
                this.buyTicketPopup.SetActive(false);
               // this.retryConfirmPopup.SetActive(false);
                this.failPopup.SetActive(true);
            }
            else
            {
                this.buyTicketPopup.SetActive(false);
              //  this.retryConfirmPopup.SetActive(false);
                this.pausePopup.SetActive(true);
            }
        }
    }
}
