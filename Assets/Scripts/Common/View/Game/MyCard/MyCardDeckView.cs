using UnityEngine;

using Snowballs.Client.Model;

using TMPro;
using DG.Tweening;

namespace Snowballs.Client.View
{
    public class MyCardDeckView : View
    {
        [SerializeField] private MyCardDeckNormalView myCardDeckNormalView;
        public MyCardDeckNormalView MyCardDeckNormalView { get { return this.myCardDeckNormalView; } }


        [SerializeField] private MyCardDeckBattleView myCardDeckBattleView;
        public MyCardDeckBattleView MyCardDeckBattleView { get { return this.myCardDeckBattleView; } }
        
        
        [SerializeField] private MyCardRhythmDeckNormalView myCardRhythmDeckNormalView;
        public MyCardRhythmDeckNormalView MyCardRhythmDeckNormalView { get { return this.myCardRhythmDeckNormalView; } }


        [SerializeField] private GameObject viewObj;

        [SerializeField] private GameObject lineBarObj;

        [SerializeField] private TMP_Text normalText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text deckText;

        [SerializeField] private TMP_Text normalSubText;
        [SerializeField] private TMP_Text scoreSubText;

        [SerializeField] private GameObject normalButtonOn;
        [SerializeField] private GameObject scoreButtonOn;

        [SerializeField] private GameObject normalButtonOff;
        [SerializeField] private GameObject scoreButtonOff;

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
            Battle,
        }

        private void InitLocalizeTextSettings()
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO:                    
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

            if(this.deckText != null)
                this.deckText.text = LocaleController.GetSystemLocale(141);
        }
        public void ChangeView(ViewState state, bool isImmediate = false)
        {
            this.state = state;

            float time = (isImmediate) ? 0 : 0.5f;

            var sequence = DOTween.Sequence();

            switch (state)
            {

                case ViewState.Normal:
                    this.viewObj.transform.DOLocalMove(new Vector3(0, 0, 0), time).SetEase(Ease.OutCubic);

                    if(this.lineBarObj != null)
                        this.lineBarObj.transform.DOLocalMove(new Vector3(-245, 0, 0), time).SetEase(Ease.OutCubic);

                    sequence.AppendInterval(0.1f).AppendCallback(() =>
                       {
                           myCardDeckBattleView.initView();
                       });

                    this.normalText.gameObject.SetActive(true);
                    this.normalSubText.gameObject.SetActive(false);

                    this.scoreText.gameObject.SetActive(false);
                    this.scoreSubText.gameObject.SetActive(true);

                    break;

                case ViewState.Battle:
                    this.viewObj.transform.DOLocalMove(new Vector3(-3000, 0, 0), time).SetEase(Ease.OutCubic);
                    
                    if (this.lineBarObj != null)
                        this.lineBarObj.transform.DOLocalMove(new Vector3(245, 0, 0), time).SetEase(Ease.OutCubic);

                    sequence.AppendInterval(0.1f).AppendCallback(() =>
                      {
                          myCardDeckBattleView.initView();
                      });

                    this.normalText.gameObject.SetActive(false);
                    this.normalSubText.gameObject.SetActive(true);

                    this.scoreText.gameObject.SetActive(true);
                    this.scoreSubText.gameObject.SetActive(false);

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
                case CommonProcessController.IKONINFO: 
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
