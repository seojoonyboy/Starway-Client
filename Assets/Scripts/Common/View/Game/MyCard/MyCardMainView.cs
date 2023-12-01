using System.Collections.Generic;
using UnityEngine;

using TMPro;
using DG.Tweening;

using Snowballs.Client.Controller;
using Snowballs.Client.Model;
using Snowballs.Client.Scene;


namespace Snowballs.Client.View
{
    public class MyCardMainView : View
    {
        [SerializeField] private MyCardMainCardView myCardMainCardView;
        public MyCardMainCardView MyCardMainCardView { get { return this.myCardMainCardView; } }
        
        [SerializeField] private MyCardMainDecorationView myCardMainDecorationView;
        public MyCardMainDecorationView MyCardMainDecorationView { get { return this.myCardMainDecorationView; } }


        [SerializeField] private GameObject lineBarObj;
        [SerializeField] private GameObject viewObj;

        [SerializeField] private GameObject[] topButtons;

        [SerializeField] private TMP_Text mycardText;
        [SerializeField] private TMP_Text decoText;

        [SerializeField] private TMP_Text mycardSubText;
        [SerializeField] private TMP_Text decoSubText;


        [SerializeField] private GameObject mycardButton;
        [SerializeField] private GameObject decoButton;

        [SerializeField] private GameObject mycardSubButton;
        [SerializeField] private GameObject decoSubButton;
        
        [SerializeField] private List<GameObject> redDot;
        public ViewState State
        {
            get
            {
                return state;
            }
        }
        ViewState state = ViewState.MyCard;

        public enum EVENT
        {
            Back,
            Help, 

            MyCard,
            Decoration,

            Cardbook,
            Deck,
        }


        public enum ViewState
        {
            MyCard,
            Decoration,
            Deck
        }

        public void Start()
        {
            this.mycardText.text = this.mycardSubText.text = LocaleController.GetSystemLocale(142);
            this.decoText.text = this.decoSubText.text = LocaleController.GetSystemLocale(143);
        }
        public void ChangeView(ViewState state, bool isImmediate = false)
        {
            this.state = state;

            float time = (isImmediate) ? 0 : 0.5f;

            switch(state)
            {
                case ViewState.MyCard:
                    if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(54))
                    {
                        Debug.Log("53 Video Finished");
                        CommonProcessController.PlayVoice(AudioController.VoiceBundle.EntryMyCard);
                    }
                    else
                    {
                        CommonProcessController.PlayVoice(AudioController.VoiceBundle.EntryMyCard);
                    }
                    
                    // 탭 쪽 레드닷
                    this.RefreshDot(GameStorage.PlayerStorage.IsRedDot);
                    this.viewObj.transform.DOLocalMove(new Vector3(0, 0, 0), time).SetEase(Ease.OutCubic);

                    if(lineBarObj != null)
                        this.lineBarObj.transform.DOLocalMove(new Vector3(-245, 0, 0), time).SetEase(Ease.OutCubic);

                    for(int i = 0; i < this.topButtons.Length; i++)
                    {
                        this.topButtons[i].gameObject.SetActive(true);
                    }

                    SetMainMeneButton(state);

                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);
                    break;

                case ViewState.Decoration:
                    this.viewObj.transform.DOLocalMove(new Vector3(-3000, 0, 0), time).SetEase(Ease.OutCubic);

                    if (lineBarObj != null)
                        this.lineBarObj.transform.DOLocalMove(new Vector3(245, 0, 0), time).SetEase(Ease.OutCubic);

                    for (int i = 0; i < this.topButtons.Length; i++)
                    {
                        this.topButtons[i].gameObject.SetActive(false);
                    }

                    SetMainMeneButton(state);

                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);

                    break;
            }
        }

        public void SetMainMeneButton(ViewState state)
        {
            switch (CommonProcessController.GetNameString())
            {
                // ������ ���� ���ʹ� ����
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    if (state == ViewState.MyCard)
                    {
                        this.mycardButton.SetActive(true);
                        this.mycardSubButton.SetActive(false);

                        this.decoButton.SetActive(false);
                        this.decoSubButton.SetActive(true);
                    }
                    else
                    {
                        this.mycardButton.SetActive(false);
                        this.mycardSubButton.SetActive(true);

                        this.decoButton.SetActive(true);
                        this.decoSubButton.SetActive(false);
                    }
                    break;
                // ����Ƽ��
                default:
                    if (state == ViewState.MyCard)
                    {
                        this.mycardText.gameObject.SetActive(true);
                        this.mycardSubText.gameObject.SetActive(false);

                        this.decoText.gameObject.SetActive(false);
                        this.decoSubText.gameObject.SetActive(true);
                    }
                    else
                    {
                        this.mycardText.gameObject.SetActive(false);
                        this.mycardSubText.gameObject.SetActive(true);

                        this.decoText.gameObject.SetActive(true);
                        this.decoSubText.gameObject.SetActive(false);
                    }
                    break;
            }
        }

        public void RefreshDot(bool isRedDot)
        {
            foreach (var dot in this.redDot)
            {
                dot.gameObject.SetActive(isRedDot);
            }
        }

        public void OnBack(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Back, go);
        }

        public void OnMyCard(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.MyCard, go);
        }

        public void OnDecoration(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Decoration, go);
        }

        public void OnCardbook(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Cardbook, go);
        }

        public void OnDeck(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Deck, go);
        }

        public void OnHelp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Help, go);
        }
    }
}
