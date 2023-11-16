using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Artistar.Rhythm.Core;
using System.Collections;
using TMPro;
using Febucci.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using System.Text;
using Snowballs.Client.View;
using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using Snowballs.Sheets;
using Snowballs.Client.Type;
using Snowballs.Network.Dto;
using Snowballs.Client.Foundation;

namespace Artistar.Rhythm.Controller
{
    public class TestUIController : BaseController
    {
        // Play or Pause
        public Image imagePlayOrPause;
        public Sprite spritePlay;
        public Sprite spritePause;

        // StageMode : Straight, Pyramid, Popcorn
        public Image imageStageType;
        public Sprite spriteStraight;
        public Sprite spritePyramid;
        public Sprite spritePopcorn;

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
        private TextAnimator textComboAnimator;
        private TextAnimator textNoteAnimator;        
        private Color baseColor;

        public Image Gauge;
        public TextMeshProUGUI LifeGauge;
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


        [SerializeField]
        private GameObject pausePopup;

        [SerializeField]
        private GameObject failPopup;

        [SerializeField]
        private GameObject askContinuePopup;

        [SerializeField]
        private GameObject buyTicketPopup;

        [SerializeField]
        private GameObject notEnoughPopup;

        [SerializeField]
        private GameObject countPoup;

        [SerializeField]
        private GameObject clearPoup;

        [SerializeField]
        private GameObject allPerfectClearPoup;

        [SerializeField]
        private TMP_Text countText;

        [SerializeField]
        private Animation countAnim;


        [SerializeField]
        private TMP_Text score;


        [SerializeField]
        private Image lane;

        [SerializeField]
        private SpriteMulti laneSprites;

        [SerializeField]
        private GameObject ferverImage;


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
            BaseController.stageController.delegateUpdateDashboard = this.UpdateDashboard;
            BaseController.stageController.delegatePlayOrPause = this.PlayOrPause;
            BaseController.stageController.delegateCompleted = this.Completed;
            BaseController.stageController.delegateNoteCheck = this.NoteComboCheck;
            
            this.textComboAnimator = this.textComboScore.GetComponent<TextAnimator>();
            //this.baseColor = this.check.color;
            this.check.gameObject.SetActive(true);
            this.noteCombo.gameObject.SetActive(false);
            this.ferverImage.SetActive(false);
            health = BaseController.stageController.InitialHP;
            LifeGauge.text = string.Format("{0} / {1}", BaseController.stageController.InitialHP, BaseController.stageController.InitialHP);

            this.RefreshScoreGrade(BaseController.stageController.currentScoreGrade);

            //for (int i = 0; i < 4; i++)
            //{
            //    this.images[i].gameObject.SetActive(false);
            //}

            this.StartGame(stageResourceName);
            // StartCoroutine(ABC());
            instance = this;

            BlackNormalFade.FadeIn(() => { });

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

        IEnumerator ABC()
        {
            yield return new WaitForSeconds(0.1f);
            this.StartGame(stageResourceName);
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
                GameScene.Instance.RhythmTicketAutoCharger.enabled = false;
                BaseController.stageController.state = StageState.Play;
                this.imagePlayOrPause.sprite = this.spritePause;
            } else if (StageState.Play == BaseController.stageController.state) 
            {
                GameScene.Instance.RhythmTicketAutoCharger.enabled = true;
                BaseController.stageController.state = StageState.Pause;
                this.imagePlayOrPause.sprite = this.spritePlay;
            }
        }

        public void OnClickStageType()
        {
          /*  switch (this.stage.mode) {
                case StageMode.Straight:
                    this.stage.ResetByType(StageMode.Pyramid);
                    this.imageStageType.sprite = this.spritePyramid;
                    break;
                case StageMode.Pyramid:
                    this.stage.ResetByType(StageMode.Popcorn);
                    this.imageStageType.sprite = this.spritePopcorn;
                    break;
                default: // StageType.Popcorn:
                    this.stage.ResetByType(StageMode.Straight);
                    this.imageStageType.sprite = this.spriteStraight;
                    break;
            }*/
        }

        public void OnClickRestart()
        {
            BaseController.stageController.IntiKnot();
            this.StartGame(stageResourceName);
        }

       public void OnClickAutoPlay()
       {
           bool isAuto = BaseController.stageController.SetAutoPlayToggle();

           if(isAuto)
           {
               this.imageAutoType.color = this.autoOnColor;
           }
           else
           {
               this.imageAutoType.color = this.autoOffColor;
           }
        }

        public void OnClickContinuePlay()
        {
            bool isFailPopup = InGameLoadingScene.LoadDatas.IsSceneStatus;

            if (isFailPopup)
            {
                this.imageContinue.color = this.autoOnColor;
                InGameLoadingScene.LoadDatas.IsSceneStatus = false;
            }
            else
            {
                this.imageContinue.color = this.autoOffColor;
                InGameLoadingScene.LoadDatas.IsSceneStatus = true;
            }
        }



        StringBuilder scoreSB = new StringBuilder();

        public void UpdateDashboard(UInt32 reserved)
        {
            //this.textDashboard.text = string.Format("{0}/{1}", this.stage.score, this.stage.maxScore);           
            //Debug.Log("sssssss");
        }

        public void RefreshScore()
        {
            this.score.text = string.Format("{0:#,###0}", this.stage.score);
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
            if(this.beforeMaxCombo < this.comboScore)
            {
                beforeMaxCombo = this.comboScore;
            }
            this.comboScore = 0;
            Stage.singleton.missCount++;
            //this.comboScore = 0;
            //this.lifeCount--;
            this.noteCheck = Constants.MISS;

            switch(note.Note.type)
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

            if (health <= 0)
            {
                health = 0;
                Gauge.fillAmount = 0;
                if (InGameLoadingScene.LoadDatas.IsSceneStatus)
                {
                    //OnClickPlayOrPause();
                    //  StartCoroutine(loadScene());
                    isFail = true;
                    this.OpenFailPopup();
                }                
            }
            LifeGauge.text = string.Format("{0} / {1}", health, BaseController.stageController.InitialHP);
        }

        public void BadDamage(NoteController note)
        {
            switch (note.Note.type)
            {
                case NoteType.A:
                    badDamage = BaseController.stageController.normalNoteMissScore * (BaseController.stageController.badDerceaseHPRatio * 0.01d);
                    break;

                case NoteType.B:
                    badDamage = BaseController.stageController.longNoteMissScore * (BaseController.stageController.badDerceaseHPRatio * 0.01d);
                    break;

                case NoteType.C:
                    badDamage = BaseController.stageController.flickNoteMissScore * (BaseController.stageController.badDerceaseHPRatio * 0.01d);
                    break;

                case NoteType.D:
                    badDamage = BaseController.stageController.boosterNoteMissScore * (BaseController.stageController.badDerceaseHPRatio * 0.01d);
                    break;
            }

            badDamage = badDamage - (badDamage * (BaseController.stageController.lifeDecreaseRatio * 0.01d));

            health -= badDamage;
            Gauge.fillAmount = (float)(health / BaseController.stageController.InitialHP);

            if (health <= 0)
            {
                health = 0;
                Gauge.fillAmount = 0;
                if (InGameLoadingScene.LoadDatas.IsSceneStatus)
                {
                    isFail = true;
                    this.OpenFailPopup();
                }
            }

            LifeGauge.text = string.Format("{0} / {1}", health, BaseController.stageController.InitialHP);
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
            OnClickPlayOrPause();
            failPopup.SetActive(true);
        }

        public void Completed(UInt32 reserved)
        {
            //this.textCompleted.gameObject.SetActive(true);
            //this.buttonRestart.gameObject.SetActive(true);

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
        }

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

            CommonProcessController.PlayOneShotEffectSound("Ingame", 27);

            stage.Restart();

            yield return new WaitForSeconds(5.0f);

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

        private void SetAnimator(TextAnimator targetAnimator, string changeText, string Effect)
        {
            targetAnimator.SetText(Effect + changeText, false);
        }

        /*public void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {

                anims[0].Stop();
                anims[0].Play();

            }
        }*/
        public void GetNoteTextColor(string noteCheck)
        {

            AllStopAnim();

            switch (noteCheck)
            {
                case Constants.PERFECT:
                    //this.SetAnimator(this.textNoteAnimator, this.check.text, "<rainb>");                    
                    //images[0].gameObject.SetActive(true);
                    //images[1].gameObject.SetActive(false);
                    //images[2].gameObject.SetActive(false);
                    //images[3].gameObject.SetActive(false);
                    //if (images[1].GetComponent<Animation>().isPlaying)
                    //{
                    //    images[1].GetComponent<Animation>().Stop();
                    //    images[1].enabled = false;                            
                    //}
                    if (anims[0].wrapMode != WrapMode.Loop)
                    {
                    //    anims[0].wrapMode = WrapMode.Loop;
                    }

                   // Debug.Log("AAAAAAAAAA");

                    anims[0].Stop();
                    anims[0].Play();
                    //images[0].GetComponent<Animation>().PlayQueued("Perfect"); //재싱중인 애니메이션이 끝나면 재생
                    //images[0].GetComponent<Animation>().playAutomatically = true; //재싱중인 애니메이션이 끝나서 재생
                    break;
                case Constants.GOOD:
                    //this.check.color = baseColor;
                    //images[0].gameObject.SetActive(false);
                    //images[1].gameObject.SetActive(false);
                    //images[2].gameObject.SetActive(true);
                    //images[3].gameObject.SetActive(false);
                    //images[2].GetComponent<Animation>().CrossFadeQueued("Good");                    
                    //images[2].GetComponent<Animation>().playAutomatically = true;                    
                    if (anims[2].wrapMode != WrapMode.Loop)
                    {
                     //   anims[2].wrapMode = WrapMode.Loop;
                    }
                    anims[2].Stop();
                    anims[2].Play();
                    break;
                case Constants.Great:
                    //this.check.color = Color.green;
                    //images[0].gameObject.SetActive(false);
                    //images[1].gameObject.SetActive(true);
                    //images[2].gameObject.SetActive(false);
                    //images[3].gameObject.SetActive(false);
                    //images[1].GetComponent<Animation>().CrossFadeQueued("Great");
                    //images[1].GetComponent<Animation>().playAutomatically = true;                    
                    if (anims[1].wrapMode != WrapMode.Loop)
                    {
                     //   anims[1].wrapMode = WrapMode.Loop;
                    }
                    anims[1].Stop();
                    anims[1].Play();
                    break;
                case Constants.BAD:
                    //this.check.color = Color.gray;
                    //images[0].gameObject.SetActive(false);
                    //images[1].gameObject.SetActive(false);
                    //images[2].gameObject.SetActive(false);
                    //images[3].gameObject.SetActive(true);
                    //images[3].GetComponent<Animation>().CrossFadeQueued("Miss");
                    //images[3].GetComponent<Animation>().playAutomatically = true;                    
                    if (anims[3].wrapMode != WrapMode.Loop)
                    {
                        //   anims[3].wrapMode = WrapMode.Loop;
                    }
                    anims[3].Rewind();
                    anims[3].Play();
                    break;

                case Constants.MISS:
                    //this.check.color = Color.gray;
                    //images[0].gameObject.SetActive(false);
                    //images[1].gameObject.SetActive(false);
                    //images[2].gameObject.SetActive(false);
                    //images[3].gameObject.SetActive(true);
                    //images[3].GetComponent<Animation>().CrossFadeQueued("Miss");
                    //images[3].GetComponent<Animation>().playAutomatically = true;                    
                    if (anims[4].wrapMode != WrapMode.Loop)
                    {
                     //   anims[3].wrapMode = WrapMode.Loop;
                    }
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
                //if(anims[i].isPlaying)
              //  {
                    anims[i].Stop();
                    images[i].enabled = false;
             //   }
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
            this.ferverImage.SetActive(true);
        }

        public void OffFeverUI()
        {
            this.lane.sprite = this.laneSprites.GetSprite(0);
            this.ferverImage.SetActive(false);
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
                OnClickPlayOrPause();
                this.pausePopup.SetActive(true);
            }

          //  GameScene.Instance.RhythmTicketAutoCharger.enabled = true;
        }

        public void OnClickPausePopupResume()
        {
           // GameScene.Instance.RhythmTicketAutoCharger.enabled = false;

            this.pausePopup.SetActive(false);
            this.countPoup.SetActive(true);

            StartCoroutine(ResumeCount());
        }

        IEnumerator ResumeCount()
        {
            countText.text = "3";
            CommonProcessController.PlayOneShotEffectSound("Ingame", 25);
            countAnim.Rewind();
            countAnim.Play();
            yield return new WaitForSeconds(1.0f);


            countText.text = "2";
            CommonProcessController.PlayOneShotEffectSound("Ingame", 25);
            countAnim.Rewind();
            countAnim.Play();
            yield return new WaitForSeconds(1.0f);


            countText.text = "1";
            CommonProcessController.PlayOneShotEffectSound("Ingame", 25);
            countAnim.Rewind();
            countAnim.Play();
            yield return new WaitForSeconds(1.0f);

            this.countPoup.SetActive(false);
            OnClickPlayOrPause();
        }

        public void OnClickPausePopupRetry()
        {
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
                this.pausePopup.SetActive(false);
                this.buyTicketPopup.SetActive(true);
            }
            /*stage.Restart();

            GameScene.Instance.enabled = true;
            GameScene.Instance.sceneCam.enabled = true;

            LoadingIndicator.Show();
            BlackNormalFade.FadeOut(() =>
            {
                SceneController.OpenScene(SceneController.Scene.RhythmInGameLoading, () =>
                {
                    LoadingIndicator.Hide();
                });
            });*/
        }


        public void OnClickPausePopupQuit()
        {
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
            var data = SBDataSheet.Instance.RhythmHPInfo[1];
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
            }
            /*stage.Restart();

            GameScene.Instance.enabled = true;
            GameScene.Instance.sceneCam.enabled = true;

            LoadingIndicator.Show();
            BlackNormalFade.FadeOut(() =>
            {
                SceneController.OpenScene(SceneController.Scene.RhythmInGameLoading, () =>
                {
                    LoadingIndicator.Hide();
                });
            });*/
        }


        public void OnClickFailPopupQuit()
        {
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

            this.failPopup.SetActive(false);
            this.askContinuePopup.SetActive(true);
           // this.countPoup.SetActive(true);



         /*   health = InGameLoadingScene.LoadDatas.Variables.initialHP;
            Gauge.fillAmount = 1f;

            LifeGauge.text = string.Format("{0} / {1}", BaseController.stageController.InitialHP, BaseController.stageController.InitialHP);

            StartCoroutine(ResumeCount());*/
        }

        public void OnClickAskContinueOK()
        {
            var data = SBDataSheet.Instance.RhythmHPInfo[1];
            PaymentItem item = (PaymentItem)SBDataSheet.Instance.ItemProduction[data.RhythmContinueItem].ConnectCode;
       
            if (GameStorage.PlayerStorage.GetCurrencyItemValue(item) >= data.RhythmContinueItemCnt)
            {
                BaseController.stageController.OnRhythmContinue((isSuccess) =>
                {
                    if (isSuccess)
                    {
                        BaseController.stageController.PlusContinueTryCount();

                        this.askContinuePopup.SetActive(false);

                        isFail = false;

                        health = InGameLoadingScene.LoadDatas.Variables.initialHP;
                        Gauge.fillAmount = 1f;

                        LifeGauge.text = string.Format("{0} / {1}", BaseController.stageController.InitialHP, BaseController.stageController.InitialHP);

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
            this.failPopup.SetActive(true);
            this.askContinuePopup.SetActive(false);
        }

        public void OnClickNotEnoughOK()
        {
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

                                if(isFail)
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
            if (isFail)
            {
                this.buyTicketPopup.SetActive(false);
                this.failPopup.SetActive(true);
            }
            else
            {
                this.buyTicketPopup.SetActive(false);
                this.pausePopup.SetActive(true);
            }
        }
    }
}
