using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DG.Tweening;

namespace com.snowballs.SWHJ.client.view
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
                    this.viewObj.transform.DOLocalMove(new Vector3(0, 0, 0), time).SetEase(Ease.OutCubic);
                    this.lineBarObj.transform.DOLocalMove(new Vector3(-245, 0, 0), time).SetEase(Ease.OutCubic);

                    for(int i = 0; i < this.topButtons.Length; i++)
                    {
                        this.topButtons[i].gameObject.SetActive(true);
                    }

                    this.mycardText.gameObject.SetActive(true);
                    this.mycardSubText.gameObject.SetActive(false);

                    this.decoText.gameObject.SetActive(false);
                    this.decoSubText.gameObject.SetActive(true);

                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);

                    break;

                case ViewState.Decoration:
                    this.viewObj.transform.DOLocalMove(new Vector3(-3000, 0, 0), time).SetEase(Ease.OutCubic);
                    this.lineBarObj.transform.DOLocalMove(new Vector3(245, 0, 0), time).SetEase(Ease.OutCubic);

                    for (int i = 0; i < this.topButtons.Length; i++)
                    {
                        this.topButtons[i].gameObject.SetActive(false);
                    }

                    this.mycardText.gameObject.SetActive(false);
                    this.mycardSubText.gameObject.SetActive(true);

                    this.decoText.gameObject.SetActive(true);
                    this.decoSubText.gameObject.SetActive(false);

                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.DecoTicketGoldDia);

                    break;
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
