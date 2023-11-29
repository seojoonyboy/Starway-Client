using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

using Snowballs.Client.Foundation;
using Snowballs.Client.Type;
using Snowballs.Client.Model;

using TMPro;
using DG.Tweening;
using Snowballs.Client.Scene;

namespace Snowballs.Client.View
{
    public class MyCardSelectView : View
    {
        public enum CardState
        {
            Enable,
            Disable,
        }
        

        public enum ViewState
        {
            LevelUp,
            Skill,
            Reward,
            Decorate,
        }
        
        public enum TopInfoState
        {
            Puzzle,
            Rhythm,
        }

        [SerializeField] private MyCardSelectLevelView myCardSelectLevelView;

        public MyCardSelectLevelView MyCardSelectLevelView
        {
            get
            {
                return this.myCardSelectLevelView;
            }
        }


        [SerializeField] private MyCardSelectSkillView myCardSelectSkillView;

        public MyCardSelectSkillView MyCardSelectSkillView
        {
            get
            {
                return this.myCardSelectSkillView;
            }
        }

        [SerializeField] private MyCardSelectRewardView myCardSelectRewardView;

        public MyCardSelectRewardView MyCardSelectRewardView
        {
            get
            {
                return this.myCardSelectRewardView;
            }
        }


        [SerializeField] private MyCardSelectDecorationView myCardSelectDecorationView;

        public MyCardSelectDecorationView MyCardSelectDecorationView
        {
            get
            {
                return this.myCardSelectDecorationView;
            }
        }

        // 임시...
        [SerializeField] private TMP_Text level;
        [SerializeField] private TMP_Text exp;
        [SerializeField] private Image value;
        [SerializeField] private SpriteMulti valueSprites;




        [SerializeField] private Button enjoyButton;
        [SerializeField] private Button messageButton;
        [SerializeField] private Button voiceAreaButton;
        [SerializeField] private Button fullPartsDecoAreaButton;


        [SerializeField] private GameObject enableMenu;
        [SerializeField] private GameObject disableMenu;

        [SerializeField] private GameObject disableLineBarObj;

        public class Params
        {
            public CardState cardState;

            public WWWFile.DownloadPath artistNamePath;

            public string themeText;
            public string artistText;

            public string levelTitle;
            public string levelText;

            public string expText;

            public string levelSectionText;

            public int levelSection;
            public int levelUplevelSection;

            public string scoreModeTitle;
            public string levelScoreTitle;
            public string levelScore;

            public string gradeValueTitle;
            public string gradeValue;

            public string totalTitle;
            public string totalScore;

            public string scoreModeBonusTitle;
            public string decoBonusTitle;
            public string decoBonusScore;

            public bool isFullPartsCard;
            public bool isVoice;

            public bool isEquip;

            public CardGradeType grade;
            public string gradeText;

            public string name;

            public CardLargeView.Params cardParam;
            public ExpGaugeView.Params gaugeParam;

            public List<MyCardSkillView.Param> skillParams;

            public Func<bool> isAllEquip;

            public bool isGradeUpPlus;
            public bool isAvaliableGradeUp;

            public string upgradeText;
            public string upgradeRewardText;

            public string decoButtonText;
            public string equipButtonText;
            public string releaseButtonText;

            // 리듬 정보
            public string shieldText;
            public string shieldScoreText;
            
            public string criticalText;
            public string criticalScoreText;
            
            public string noteLevelText;
            public string noteLevelScoreText;

            public string puzzleTapText;
            public string rhythmTapText;
            
            
            /// <summary>
            /// 
            /// </summary>
        //    public string level;
            public string exp;
            public float gaugeValue;

            // public int gaugeColor;

            public bool isUesExp;
        }

        [SerializeField] private Image grade;
        [SerializeField] private SpriteMulti gradeSprites;
        [SerializeField] TMP_Text gradeText;
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text nameShadowText;

        [SerializeField] TMP_Text name;

        [SerializeField] private CardLargeView card;
        [SerializeField] private ExpGaugeView gauge;
        [SerializeField] private GameObject upgrade;

        [SerializeField] private GameObject max;

        [SerializeField] private List<MyCardSkillView> skills;

        public List<MyCardSkillView> Skills
        {
            get
            {
                return this.skills;
            }
        }
        [SerializeField] private ScrollRect scrollrect;

        [SerializeField] private Button releaseButton;
        [SerializeField] private Button equipButton;

        [SerializeField] private GameObject redDot;

        [SerializeField] TMP_Text decoButtonText;
        [SerializeField] TMP_Text equipButtonText;
        [SerializeField] TMP_Text releaseButtonText;

        [SerializeField] TMP_Text upgradeRewardText;
        [SerializeField] TMP_Text upgradeText;


        [SerializeField] private GameObject viewObj;
        [SerializeField] private GameObject lineBarObj;

        ViewState viewState = ViewState.LevelUp;

        CardState cardState = CardState.Enable;
        public CardState CardViewState
        {
            get
            {
                return this.cardState;
            }
        }

        [SerializeField] private GameObject detailButtons;

        [SerializeField] private Button levelUpButton;
        [SerializeField] private Button decoButton;


        [SerializeField] private GameObject blind;


        [Header("TopInfo")]
        [SerializeField] private Color normalColor;
        [SerializeField] private Color upColor;

        [SerializeField] private RawImage artistName;
        [SerializeField] private TMP_Text themeText;
        [SerializeField] private TMP_Text artistText;

        [SerializeField] private GameObject starObj;
        [SerializeField] private GameObject[] stars;

        [SerializeField] private GameObject gradeUpButton;
        [SerializeField] private GameObject gradeUpNew;

        [SerializeField] private TMP_Text levelTitle;
        [SerializeField] private TMP_Text levelText;

        [SerializeField] private TMP_Text expText;

        [SerializeField] private GameObject levelSectionObj;
        [SerializeField] private TMP_Text levelSection;
        [SerializeField] private Image[] levelIcons;
        [SerializeField] private SpriteMulti levelIconsSprites;
        [SerializeField] private GameObject levelHelpButton;

        [SerializeField] private GameObject blockScoreGroup;
        [SerializeField] private TMP_Text scoreModeTitle;



        [SerializeField] private TMP_Text scoreModeBonusTitle;
        [SerializeField] private TMP_Text decoBonusTitle;
        [SerializeField] private TMP_Text decoBonusScore;

        [SerializeField] private GameObject bonusScoreGroup;


        [SerializeField] private TMP_Text enjoyText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private TMP_Text decoText;

        [SerializeField] private TMP_Text bottomLevelUpText;
        [SerializeField] private TMP_Text bottomCardSkillText;
        [SerializeField] private TMP_Text bottomRewardText;
        //[SerializeField] private TMP_Text bottomDecoText;

        [SerializeField] private TMP_Text bottomLevelUpSubText;
        [SerializeField] private TMP_Text bottomCardSkillSubText;
        [SerializeField] private TMP_Text bottomRewardSubText;
        //[SerializeField] private TMP_Text bottomDecoSubText;

        [SerializeField] private GameObject bottomLevelUpOn;
        [SerializeField] private GameObject bottomCardSkillOn;
        [SerializeField] private GameObject bottomRewardOn;
        //[SerializeField] private GameObject bottomDecoOn;

        [SerializeField] private GameObject bottomLevelUpOff;
        [SerializeField] private GameObject bottomCardSkillOff;
        [SerializeField] private GameObject bottomRewardOff;
        //[SerializeField] private GameObject bottomDecoOff;

        [SerializeField] private TMP_Text bottomFullPartsText;

        [SerializeField] private TMP_Text autoText;
        [SerializeField] private TMP_Text levelUpTryText;

        [SerializeField] private TMP_Text bottom2CardSkillText;
        [SerializeField] private TMP_Text bottom2CardSkillSubText;
        [SerializeField] private TMP_Text bottom2RewardText;
        [SerializeField] private TMP_Text bottom2RewardSubText;

        [SerializeField] private GameObject bottom2CardSkillOn;
        [SerializeField] private GameObject bottom2RewardOn;

        [SerializeField] private GameObject bottom2CardSkillOff;
        [SerializeField] private GameObject bottom2RewardOff;

        [Header("TopInfoTap")] 
        [Space]
        [SerializeField] private Button puzzleOff;
        [SerializeField] private Button rhythmOff;
        [SerializeField] private GameObject puzzleOn;
        [SerializeField] private GameObject rhythmOn;
        
        [Header("TopInfoTap_Text")]
        [Space]
        [SerializeField] private TMP_Text puzzleOffText;
        [SerializeField] private TMP_Text rhythmOffText;
        [SerializeField] private TMP_Text puzzleOnText;
        [SerializeField] private TMP_Text rhythmOnText;
        
        [Header("TopInfo_Text")]
        [Space]
        [SerializeField] private TMP_Text levelScoreTitle;
        [SerializeField] private TMP_Text levelScore;
        [SerializeField] private TMP_Text gradeValueTitle;
        [SerializeField] private TMP_Text gradeValue;
        [SerializeField] private TMP_Text totalTitle;
        [SerializeField] private TMP_Text totalScore;
        
        [SerializeField] private TMP_Text shieldTitle;
        [SerializeField] private TMP_Text shieldScore;
        [SerializeField] private TMP_Text criticalTitle;
        [SerializeField] private TMP_Text criticalScore;
        [SerializeField] private TMP_Text noteScoreTitle;
        [SerializeField] private TMP_Text noteScore;
        
        [Header("TopInfoObj")]
        [Space]
        [SerializeField] private GameObject puzzleLevelObj;
        [SerializeField] private GameObject rhythmShieldObj;
        [SerializeField] private GameObject puzzleGradeObj;
        [SerializeField] private GameObject rhythmCriticalObj;
        [SerializeField] private GameObject puzzleTotalObj;
        [SerializeField] private GameObject rhythmNoteScoreObj;
        
        bool isSetScrollPosition;
        public enum EVENT
        {
            /*Back,
            Help,
            Enjoy,
            Message,
            Upgrade,
            Decorate,
            Equip,
            Release,*/

            Back,
            Help,
            Lobby,

            GradeUp,
            LevelHelp,

            Enjoy,
            Message,
            Voice,

            LevelUp,
            Skill,
            Reward,
            Decorate,
            
            PuzzleInfo,
            RhythmInfo,
        }

        /// <summary>
        /// 언어별 추가 텍스트 설정 변경
        /// </summary>
        private void InitLocalizeTextSettings()
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    if (GameStorage.PlayerStorage.Locale == "jp")
                    {
                        this.levelUpTryText.lineSpacing = -35.0f;
                        this.scoreModeTitle.lineSpacing = -35.0f;
                        this.bottomLevelUpText.enableAutoSizing = true;
                        this.bottomLevelUpSubText.lineSpacing = -35.0f;
                    }
                    else if (GameStorage.PlayerStorage.Locale == "th")
                    {
                        this.scoreModeTitle.enableAutoSizing = true;
                    }
                    break;
                
                default:
                    this.levelUpTryText.lineSpacing = 0.0f;
                    this.bottomLevelUpText.enableAutoSizing = false;
                    this.scoreModeTitle.enableAutoSizing = false;
                    this.scoreModeTitle.lineSpacing = 0.0f;
                    this.bottomLevelUpSubText.lineSpacing = 0.0f;
                    break;
            }
        }

        public void Start()
        {
            this.InitLocalizeTextSettings();
            
            this.enjoyText.text = LocaleController.GetSystemLocale(398);
            this.messageText.text = LocaleController.GetSystemLocale(358);
            //this.decoText.text = LocaleController.GetSystemLocale(359);

            this.bottomLevelUpText.text = this.bottomLevelUpSubText.text = LocaleController.GetSystemLocale(360);

            if (this.bottomCardSkillText != null)
            {
                this.bottomCardSkillText.text = LocaleController.GetSystemLocale(363);
            }

            if(this.bottomCardSkillSubText != null)
            {
                this.bottomCardSkillSubText.text = LocaleController.GetSystemLocale(363);
            }

            if (this.bottom2CardSkillText != null)
            {
                this.bottom2CardSkillText.text = LocaleController.GetSystemLocale(363);
            }

            if (this.bottom2CardSkillSubText != null)
            {
                this.bottom2CardSkillSubText.text = LocaleController.GetSystemLocale(363);
            }


            //this.bottomCardSkillText.text = this.bottomCardSkillSubText.text = this.bottom2CardSkillText.text = this.bottom2CardSkillSubText.text = LocaleController.GetSystemLocale(363);


            if (this.bottomRewardText != null)
            {
                this.bottomRewardText.text = LocaleController.GetSystemLocale(364);
            }

            if (this.bottomRewardSubText != null)
            {
                this.bottomRewardSubText.text = LocaleController.GetSystemLocale(364);
            }

            if (this.bottom2RewardText != null)
            {
                this.bottom2RewardText.text = LocaleController.GetSystemLocale(364);
            }

            if (this.bottom2RewardSubText != null)
            {
                this.bottom2RewardSubText.text = LocaleController.GetSystemLocale(364);
            }

            //this.bottomRewardText.text = this.bottomRewardSubText.text = this.bottom2RewardText.text = this.bottom2RewardSubText.text = LocaleController.GetSystemLocale(364);
            //this.bottomDecoText.text = this.bottomDecoSubText.text = LocaleController.GetSystemLocale(366);

            // if(this.bottomFullPartsText != null)
            //     this.bottomFullPartsText.text = LocaleController.GetSystemLocale(607);

            this.autoText.text = LocaleController.GetSystemLocale(361);
            this.levelUpTryText.text = LocaleController.GetSystemLocale(362);
            
        }

        public void ChangeView(ViewState state, bool isImmediate = false)
        {
            this.viewState = state;

            float time = (isImmediate) ? 0 : 0.5f;

            switch (state)
            {
                case ViewState.LevelUp:
                    this.viewObj.transform.DOLocalMove(new Vector3(0, GetTransformY, 0), time).SetEase(Ease.OutCubic);

                    if(this.lineBarObj != null)
                        this.lineBarObj.transform.DOLocalMove(new Vector3(-380, 0, 0), time).SetEase(Ease.OutCubic);

                    this.bottomLevelUpText.gameObject.SetActive(true);
                    this.bottomLevelUpSubText.gameObject.SetActive(false);

                    this.bottomCardSkillText.gameObject.SetActive(false);
                    this.bottomCardSkillSubText.gameObject.SetActive(true);

                    this.bottomRewardText.gameObject.SetActive(false);

                    if(this.bottomRewardSubText != null)
                        this.bottomRewardSubText.gameObject.SetActive(true);

                    //this.bottomDecoText.gameObject.SetActive(false);

                    // if (this.bottomDecoSubText != null)
                    //     this.bottomDecoSubText.gameObject.SetActive(true);

                    break;

                case ViewState.Skill:
                    this.viewObj.transform.DOLocalMove(new Vector3(-3000, GetTransformY, 0), time).SetEase(Ease.OutCubic);
                    if (this.cardState == CardState.Enable)
                    {
                        if (this.lineBarObj != null)
                            this.lineBarObj.transform.DOLocalMove(new Vector3(-164, 0, 0), time).SetEase(Ease.OutCubic);


                        this.bottomLevelUpText.gameObject.SetActive(false);
                        this.bottomLevelUpSubText.gameObject.SetActive(true);

                        this.bottomCardSkillText.gameObject.SetActive(true);
                        this.bottomCardSkillSubText.gameObject.SetActive(false);

                        this.bottomRewardText.gameObject.SetActive(false);

                        if (this.bottomRewardSubText != null)
                            this.bottomRewardSubText.gameObject.SetActive(true);

                        //this.bottomDecoText.gameObject.SetActive(false);

                        // if (this.bottomDecoSubText != null)
                        //     this.bottomDecoSubText.gameObject.SetActive(true);
                    }
                    else
                    {
                        if (this.disableLineBarObj != null)
                            this.disableLineBarObj.transform.DOLocalMove(new Vector3(-245, 0, 0), time).SetEase(Ease.OutCubic);

                        this.bottom2CardSkillText.gameObject.SetActive(true);

                        if (this.bottom2CardSkillSubText != null)
                            this.bottom2CardSkillSubText.gameObject.SetActive(false);

                        this.bottom2RewardText.gameObject.SetActive(false);

                        if (this.bottom2RewardSubText != null)
                            this.bottom2RewardSubText.gameObject.SetActive(true);
                    }
                    break;

                case ViewState.Reward:
                    this.viewObj.transform.DOLocalMove(new Vector3(-6000, GetTransformY, 0), time).SetEase(Ease.OutCubic);
                    if (this.cardState == CardState.Enable)
                    {
                        if (this.lineBarObj != null)
                            this.lineBarObj.transform.DOLocalMove(new Vector3(118, 0, 0), time).SetEase(Ease.OutCubic);

                        this.bottomLevelUpText.gameObject.SetActive(false);
                        this.bottomLevelUpSubText.gameObject.SetActive(true);

                        this.bottomCardSkillText.gameObject.SetActive(false);
                        this.bottomCardSkillSubText.gameObject.SetActive(true);

                        this.bottomRewardText.gameObject.SetActive(true);

                        if (this.bottomRewardSubText != null)
                            this.bottomRewardSubText.gameObject.SetActive(false);
                        
                    }
                    else
                    {
                        if (this.disableLineBarObj != null)
                            this.disableLineBarObj.transform.DOLocalMove(new Vector3(245, 0, 0), time).SetEase(Ease.OutCubic);

                        this.bottom2CardSkillText.gameObject.SetActive(false);

                        if (this.bottom2CardSkillSubText != null)
                            this.bottom2CardSkillSubText.gameObject.SetActive(true);

                        this.bottom2RewardText.gameObject.SetActive(true);

                        if (this.bottom2RewardSubText != null)
                            this.bottom2RewardSubText.gameObject.SetActive(false);
                    }
                    break;

                case ViewState.Decorate:
                    this.viewObj.transform.DOLocalMove(new Vector3(-9000, GetTransformY, 0), time).SetEase(Ease.OutCubic);

                    if (this.lineBarObj != null)
                        this.lineBarObj.transform.DOLocalMove(new Vector3(380, 0, 0), time).SetEase(Ease.OutCubic);

                    this.bottomLevelUpText.gameObject.SetActive(false);

                    if (this.bottomLevelUpSubText != null)
                        this.bottomLevelUpSubText.gameObject.SetActive(true);

                    this.bottomCardSkillText.gameObject.SetActive(false);

                    if (this.bottomCardSkillSubText != null)
                        this.bottomCardSkillSubText.gameObject.SetActive(true);

                    this.bottomRewardText.gameObject.SetActive(false);

                    if (this.bottomRewardSubText != null)
                        this.bottomRewardSubText.gameObject.SetActive(true);
                    

                    break;
            }

            this.ButtonCheck();
        }

        public void ButtonCheck()
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    switch (this.viewState)
                    {
                        case ViewState.LevelUp:

                            this.bottomLevelUpOn.SetActive(true);
                            this.bottomCardSkillOn.SetActive(false);
                            this.bottomRewardOn.SetActive(false);

                            this.bottomLevelUpOff.SetActive(false);
                            this.bottomCardSkillOff.SetActive(true);
                            this.bottomRewardOff.SetActive(true);

                            break;

                        case ViewState.Skill:
                            if (this.cardState == CardState.Enable)
                            {
                                this.bottomLevelUpOn.SetActive(false);
                                this.bottomCardSkillOn.SetActive(true);
                                this.bottomRewardOn.SetActive(false);

                                this.bottomLevelUpOff.SetActive(true);
                                this.bottomCardSkillOff.SetActive(false);
                                this.bottomRewardOff.SetActive(true);
                            }
                            else
                            {
                                this.bottom2CardSkillOn.SetActive(true);
                                this.bottom2RewardOn.SetActive(false);

                                this.bottom2CardSkillOff.SetActive(false);
                                this.bottom2RewardOff.SetActive(true);
                            }

                            break;

                        case ViewState.Reward:
                            if (this.cardState == CardState.Enable)
                            {
                                this.bottomLevelUpOn.SetActive(false);
                                this.bottomCardSkillOn.SetActive(false);
                                this.bottomRewardOn.SetActive(true);

                                this.bottomLevelUpOff.SetActive(true);
                                this.bottomCardSkillOff.SetActive(true);
                                this.bottomRewardOff.SetActive(false);
                            }
                            else
                            {
                                this.bottom2CardSkillOn.SetActive(false);
                                this.bottom2RewardOn.SetActive(true);

                                this.bottom2CardSkillOff.SetActive(true);
                                this.bottom2RewardOff.SetActive(false);
                            }

                            break;

                        case ViewState.Decorate:

                            this.bottomLevelUpOn.SetActive(false);
                            this.bottomCardSkillOn.SetActive(false);
                            this.bottomRewardOn.SetActive(false);

                            this.bottomLevelUpOff.SetActive(true);
                            this.bottomCardSkillOff.SetActive(true);
                            this.bottomRewardOff.SetActive(true);
                            break;
                    }
                    break;
                default:
                    
                    break;
            }
        
        }

        public void ChangeCardView(Params param)
        {
            this.cardState = param.cardState;

            switch (param.cardState)
            {
                case CardState.Enable:
                    if (this.detailButtons != null)
                        this.detailButtons.gameObject.SetActive(true);
                    
                    if(this.levelUpButton != null)
                        this.levelUpButton.gameObject.SetActive(true);
                    
                    this.voiceAreaButton.gameObject.SetActive(param.isVoice);
                    // if (param.isFullPartsCard)
                    // {
                    //     this.decoAreaButton.gameObject.SetActive(false);
                    //     this.fullPartsDecoAreaButton.gameObject.SetActive(true);
                    // }
                    // else
                    // {
                    //     //this.decoAreaButton.gameObject.SetActive(true);
                    //     this.fullPartsDecoAreaButton.gameObject.SetActive(false);
                    // }

                    this.blind.gameObject.SetActive(false);

                    this.enableMenu.gameObject.SetActive(true);
                    this.disableMenu.gameObject.SetActive(false);

                    this.viewObj.transform.localPosition = new Vector3(0, GetTransformY, 0);
                    
                    GameScene.Instance.TutorialManager.PlayTutorial(6);
                    
                    break;

                case CardState.Disable:
                    if (this.detailButtons != null)
                        this.detailButtons.gameObject.SetActive(false);

                    if(this.levelUpButton != null)
                        this.levelUpButton.gameObject.SetActive(false);

                    if (this.decoButton != null)
                        this.decoButton.gameObject.SetActive(false);
                    // this.fullPartsDecoAreaButton.gameObject.SetActive(false);
                    this.blind.gameObject.SetActive(true);

                    this.enableMenu.gameObject.SetActive(false);
                    this.disableMenu.gameObject.SetActive(true);

                    this.viewObj.transform.localPosition = new Vector3(-3000, GetTransformY, 0);
                    break;
            }
        }


        public void ChangeTopInfoView(TopInfoState state)
        {
            switch (state)
            {
                case TopInfoState.Puzzle:
                    this.RefreshTap(true);
                    break;
                case TopInfoState.Rhythm:
                    this.RefreshTap(false);
                    break;
            }
        }

        public void RefreshTap(bool isPuzzle)
        {
            this.puzzleOn.SetActive(isPuzzle);
            this.puzzleOff.gameObject.SetActive(!isPuzzle);
                    
            this.rhythmOn.SetActive(!isPuzzle);
            this.rhythmOff.gameObject.SetActive(isPuzzle);
            
            this.puzzleLevelObj.SetActive(isPuzzle);
            this.puzzleGradeObj.SetActive(isPuzzle);
            this.puzzleTotalObj.SetActive(isPuzzle);
            
            this.rhythmShieldObj.SetActive(!isPuzzle);
            this.rhythmCriticalObj.SetActive(!isPuzzle);
            this.rhythmNoteScoreObj.SetActive(!isPuzzle);
        }
        private float GetTransformY
        {
            get
            {
                switch (CommonProcessController.GetNameString())
                {
                    case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                        return -95f;
                    default:
                        return -133f;
                }
            }
        }

        public void RefreshSelectCard(Params param, bool isScroll = true, bool isCardRefresh = true)
        {
            this.RefreshGauge(param);

            this.artistName.SetTexture(param.artistNamePath, true);

            this.nameText.text = param.artistText;
            this.nameShadowText.text = param.artistText;
            
            this.themeText.text = param.themeText;
            this.artistText.text = param.artistText;

            this.levelTitle.text = param.levelTitle;
            this.levelText.text = param.levelText;
            
            for (int i = 0; i < this.stars.Length; i++)
            {
                if (i < (int)param.grade)
                {
                    this.stars[i].gameObject.SetActive(true);
                }
                else
                {
                    this.stars[i].gameObject.SetActive(false);
                }
            }

            switch (param.cardState)
            {
                case CardState.Disable:
                    this.gradeUpButton.gameObject.SetActive(false);
                    this.levelSectionObj.gameObject.SetActive(false);
                    this.levelHelpButton.gameObject.SetActive(false);
                    this.blockScoreGroup.gameObject.SetActive(false);
                    this.bonusScoreGroup.gameObject.SetActive(false);
                    this.expText.gameObject.SetActive(false);

                    break;

                case CardState.Enable:
                    this.ChangeTopInfoView(TopInfoState.Puzzle);
                    
                    this.gradeUpButton.gameObject.SetActive(true);
                    this.levelSectionObj.gameObject.SetActive(true);
                    this.levelHelpButton.gameObject.SetActive(true);
                    this.blockScoreGroup.gameObject.SetActive(true);

                    this.bonusScoreGroup.gameObject.SetActive(!param.isFullPartsCard);

                    this.expText.gameObject.SetActive(true);

                    this.scoreModeTitle.text = param.scoreModeTitle;
                    this.levelScoreTitle.text = param.levelScoreTitle;
                    this.levelScore.text = param.levelScore;

                    this.gradeValueTitle.text = param.gradeValueTitle;
                    this.gradeValue.text = param.gradeValue;

                    this.gradeUpButton.gameObject.SetActive(param.isGradeUpPlus);

                    this.totalTitle.text = param.totalTitle;
                    this.totalScore.text = param.totalScore;

                    this.scoreModeBonusTitle.text = param.scoreModeBonusTitle;
                    this.decoBonusTitle.text = param.decoBonusTitle;
                    this.decoBonusScore.text = param.decoBonusScore;

                    this.puzzleOffText.text = this.puzzleOnText.text = param.puzzleTapText;
                    this.rhythmOffText.text = this.rhythmOnText.text = param.rhythmTapText;
                    
                    this.levelSection.text = param.levelSectionText;
                    
                    this.shieldTitle.text = param.shieldText;
                    this.shieldScore.text = param.shieldScoreText;

                    this.criticalTitle.text = param.criticalText;
                    this.criticalScore.text = param.criticalScoreText;

                    this.noteScoreTitle.text = param.noteLevelText;
                    this.noteScore.text = param.noteLevelScoreText;

                    for (int i = 0; i < this.levelIcons.Length; i++)
                    {
                        if (i < (int)param.levelSection)
                        {
                            this.levelIcons[i].sprite = this.levelIconsSprites.GetSprite(1);
                        }
                        else if (i < (int)param.levelUplevelSection)
                        {
                            this.levelIcons[i].sprite = this.levelIconsSprites.GetSprite(2);
                        }
                        else
                        {
                            this.levelIcons[i].sprite = this.levelIconsSprites.GetSprite(0);
                        }
                    }

                    break;
            }

            /////////////////////////////////////


            /*    this.grade.sprite = this.gradeSprites.GetSprite((int)param.grade - 1);
                this.gradeText.text = param.gradeText;

                this.upgradeRewardText.text = param.upgradeRewardText;
                this.upgradeText.text = param.upgradeText;

                this.decoButtonText.text = param.decoButtonText;
                this.equipButtonText.text = param.equipButtonText;
                this.releaseButtonText.text = param.releaseButtonText;

                this.name.text = param.name;*/

            if (isCardRefresh)
            {
                this.card.Refresh(param.cardParam);
            }

            /*   if (param.gaugeParam.status == ExpGaugeView.ExpStatus.Max)
               {
                   this.gauge.gameObject.SetActive(false);
                   this.upgrade.gameObject.SetActive(false);
                   this.max.gameObject.SetActive(true);
               }
               else
               {
                   this.max.gameObject.SetActive(false);

                   if (param.gaugeParam.status == ExpGaugeView.ExpStatus.Over)
                   {
                       this.upgrade.gameObject.SetActive(true);
                       this.gauge.gameObject.SetActive(false);
                   }
                   else
                   {
                       this.upgrade.gameObject.SetActive(false);
                       this.gauge.gameObject.SetActive(true);
                       this.gauge.Refresh(param.gaugeParam);
                   }
               }
            */
            for (int i = 0; i < this.skills.Count; i++)
            {
                if (param.skillParams.Count > i && param.skillParams[i] != null)
                {
                    this.skills[i].gameObject.SetActive(true);
                    this.skills[i].Refresh(param.skillParams[i]);
                }
                else
                {
                    this.skills[i].gameObject.SetActive(false);
                }
            }
            this.redDot.gameObject.SetActive(param.isAvaliableGradeUp);
            /* if (param.isEquip)
             {
                 this.releaseButton.gameObject.SetActive(true);
                 this.equipButton.gameObject.SetActive(false);
             }
             else
             {
                 this.releaseButton.gameObject.SetActive(false);
                 this.equipButton.gameObject.SetActive(true);

                 if (param.isAllEquip())
                 {
                     this.equipButton.interactable = false;
                 }
                 else
                 {
                     this.equipButton.interactable = true;
                 }
             }*/

            //  this.redDot.gameObject.SetActive(param.isRedDot);

            /* if (isScroll)
             {
                 float value = ((float)((int)param.grade - 1)) / ((float)(param.skillParams.Count - 3));

                 //Debug.Log("value = " + value);

                 if (((float)((int)param.grade - 1) / (float)(param.skillParams.Count - 3)) > 1.0f)
                 {
                     value = 1.0f;
                 }

                 //Debug.Log("value 2 = " + value);

                 this.scrollrect.verticalNormalizedPosition = 1f - value;
             }*/

            this.ChangeCardView(param);
        }


        public void RefreshGauge(Params param)
        {
            this.exp.text = param.exp;
            this.value.DOFillAmount(param.gaugeValue, 0.5f).SetEase(Ease.OutQuint);

            this.value.sprite = this.valueSprites.GetSprite((param.isUesExp) ? 1 : 0);

            this.level.text = param.levelText;//string.Format("{0}/{1}", param.level, 20);
        }
        /*
        public void OnClickEquip(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Equip, go);
        }

        public void OnClickRelease(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Release, go);
        }

        public void OnClickUpgrade(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Upgrade, go);
        }

        public void OnClickHelp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Help, go);
        }

        public void OnClickEnjoy(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Enjoy, go);
        }

        public void OnClickBackMessage(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Message, go);
        }
        */

        public void OnClickPuzzleInfo(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.PuzzleInfo, go);
        }
        
        public void OnClickRhythmInfo(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.RhythmInfo, go);
        }
        
        public void OnClickBack(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Back, go);
        }

        public void OnClickHelp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Help, go);
        }

        public void OnClickLobby(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Lobby, go);
        }


        public void OnClickGradeUp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.GradeUp, go);
        }

        public void OnClickLevelHelp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.LevelHelp, go);
        }



        public void OnClickEnjoy(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Enjoy, go);
        }
        public void OnClickMessage(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Message, go);
        }

        public void OnClickVoice(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Voice, go);
        }


        public void OnClickLevelUp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.LevelUp, go);
        }
        public void OnClickSkill(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Skill, go);
        }
        public void OnClickReward(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Reward, go);
        }
        public void OnClickDecorate(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Decorate, go);
        }

    }
}
