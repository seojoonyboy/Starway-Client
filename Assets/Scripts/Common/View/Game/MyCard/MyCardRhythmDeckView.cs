using UnityEngine;

using Snowballs.Client.Model;

using TMPro;
using DG.Tweening;

namespace Snowballs.Client.View
{
    public class MyCardRhythmDeckView : View
    {
        [SerializeField] private MyCardRhythmDeckNormalView myCardRhythmDeckNormalView;
        public MyCardRhythmDeckNormalView MyCardRhythmDeckNormalView { get { return this.myCardRhythmDeckNormalView; } }

        [SerializeField] private GameObject battleObj;
        
        [SerializeField] private GameObject viewObj;

        [SerializeField] private TMP_Text readyText;
        
        [SerializeField] private TMP_Text normalText;
        [SerializeField] private TMP_Text scoreText;

        [SerializeField] private TMP_Text normalSubText;
        [SerializeField] private TMP_Text scoreSubText;

        [SerializeField] private GameObject normalButtonOn;
        [SerializeField] private GameObject scoreButtonOn;

        [SerializeField] private GameObject normalButtonOff;
        [SerializeField] private GameObject scoreButtonOff;

        [Header("리듬 하단부 정보 관련 텍스트")] [Space(10)] 
        
        [SerializeField] private TMP_Text decrease;
        [SerializeField] private TMP_Text decreaseScore;
        
        [SerializeField] private TMP_Text plus;
        [SerializeField] private TMP_Text plusScore;
        
        [SerializeField] private TMP_Text totalLevel;
        [SerializeField] private TMP_Text totalLevelScore;
        
        ViewState state = ViewState.Normal;

        public enum EVENT
        {
            Back,
            Lobby,
            Help, 

            Normal,
            Battle,
        }


        public enum ViewState
        {
            Normal,
            Battle
        }

        private void InitLocalizeTextSettings()
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                    if (GameStorage.PlayerStorage.Locale == "jp")
                    {
                        this.normalText.enableAutoSizing = true;
                        this.normalSubText.enableAutoSizing = true;

                        this.scoreText.enableAutoSizing = true;
                        this.scoreSubText.enableAutoSizing = true;
                    }
                    break;
                
                default:
                    this.normalText.enableAutoSizing = false;
                    this.normalSubText.enableAutoSizing = false;

                    this.scoreText.enableAutoSizing = false;
                    this.scoreSubText.enableAutoSizing = false;
                    break;
            }
        }

        public void Start()
        {
            this.InitLocalizeTextSettings();
            this.viewObj.transform.localPosition = new Vector3(0, 0, 0);
            
            this.normalText.text = this.normalSubText.text = LocaleController.GetSystemLocale(150);
            this.scoreText.text = this.scoreSubText.text = LocaleController.GetSystemLocale(151);
            this.readyText.text = LocaleController.GetSystemLocale(40081);

        }
        public void ChangeView(ViewState state, bool isImmediate = false)
        {
            this.state = state;

            float time = (isImmediate) ? 0 : 0.5f;

            var sequence = DOTween.Sequence();

            switch (state)
            {
                case ViewState.Normal:
                    this.myCardRhythmDeckNormalView.gameObject.SetActive(true);
                    this.battleObj.SetActive(false);
                    
                    this.viewObj.transform.DOLocalMove(new Vector3(0, 0, 0), time).SetEase(Ease.OutCubic);
                    
                    this.normalText.gameObject.SetActive(true);
                    this.normalSubText.gameObject.SetActive(false);

                    this.scoreText.gameObject.SetActive(false);
                    this.scoreSubText.gameObject.SetActive(true);
                    
                    this.SetBottomInfo();
                    break;
                case ViewState.Battle:
                    this.normalText.gameObject.SetActive(false);
                    this.normalSubText.gameObject.SetActive(true);

                    this.scoreText.gameObject.SetActive(true);
                    this.scoreSubText.gameObject.SetActive(false);
                    
                    this.myCardRhythmDeckNormalView.gameObject.SetActive(false);
                    this.battleObj.SetActive(true);
                    break;
                
            }

            SetMainMenuButton(state);
        }

        public void SetMainMenuButton(ViewState state)
        {
            switch (CommonProcessController.GetNameString())
            {
                // ������ ���� ���ʹ� ����
                case CommonProcessController.KWONEUNBIINFO:
                    if (state == ViewState.Normal)
                    {
                        this.normalButtonOn.SetActive(true);
                        this.scoreButtonOn.SetActive(false);

                        this.normalButtonOff.SetActive(false);
                        this.scoreButtonOff.SetActive(true);
                    }
                    else
                    {
                        this.normalButtonOn.SetActive(false);
                        this.scoreButtonOn.SetActive(true);

                        this.normalButtonOff.SetActive(true);
                        this.scoreButtonOff.SetActive(false);
                    }
                    break;
                // ����Ƽ��
                default:
                   
                    break;
            }
        }
        
        private void SetBottomInfo()
        {
            this.decrease.text = LocaleController.GetSystemLocale(40103);
            this.plus.text = LocaleController.GetSystemLocale(40105);
            this.totalLevel.text = LocaleController.GetSystemLocale(40107);
            
            var lifeDecrease = GameStorage.MyCardStorage.RhythmLeaderCardsLifeDecreasePercent;
            var decreaseScoreLocale = LocaleController.GetSystemLocale(40104);
            decreaseScore.text = decreaseScoreLocale.Replace("{s}", lifeDecrease.ToString());

            var cardCritical = GameStorage.MyCardStorage.RhythmLeaderCardsAllCriticalPercent;
            var plusScoreLocale = LocaleController.GetSystemLocale(40106);
            plusScore.text = plusScoreLocale.Replace("{c}", cardCritical.ToString());

            var cardBonus = GameStorage.MyCardStorage.RhythmLeaderCardsAllBonusScore;
            var totalLevelLocale = LocaleController.GetSystemLocale(40108);
            totalLevelScore.text = totalLevelLocale.Replace("{v}", cardBonus.ToString());
        }

        public void OnBack(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Back, go);
        }

        public void OnLobby(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Lobby, go);
        }

        public void OnHelp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Help, go);
        }

        public void OnNormal(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Normal, go);
        }

        public void OnBattle(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Battle, go);
        }
    }
}
