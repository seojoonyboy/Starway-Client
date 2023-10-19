using Snowballs.Client.Scene;
using EnhancedScrollerDemos.GridSelection;
using EnhancedUI;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.Foundation.Tutorial;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class MyCardView : View
    {

        [SerializeField] private MyCardMainView myCardMainView;

        public MyCardMainView MyCardMainView { get { return this.myCardMainView; } }


        [SerializeField] private MyCardSelectView myCardSelectView;

        public MyCardSelectView MyCardSelectView { get { return this.myCardSelectView; } }


        [SerializeField] private MyCardCardBookView myCardCardBookView;

        public MyCardCardBookView MyCardCardBookView { get { return this.myCardCardBookView; } }


        [SerializeField] private MyCardDeckView myCardDeckView;

        public MyCardDeckView MyCardDeckView { get { return this.myCardDeckView; } }

        [SerializeField] private TutorialContentLink tutorialContentLink;
        public TutorialContentLink TutorialContentLink => this.tutorialContentLink;

        /// /////////////////////

        /*[SerializeField] private MyCardDecorateView myCardDecorateView;

        public MyCardDecorateView MyCardDecorateView { get { return this.myCardDecorateView; } }*/


        [SerializeField] private GameObject mainTop;
        public GameObject MainTop { get { return this.mainTop; } }

        [SerializeField] private TMP_Text mainTopText;

        [SerializeField] private GameObject selectLeaderTop;
        public GameObject SelectLeaderTop { get { return this.selectLeaderTop; } }

        [SerializeField] private TMP_Text selectLeaderTopText;


        [SerializeField] private GameObject selectCardTop;
        public GameObject SelectCardTop { get { return this.selectCardTop; } }

        [SerializeField] private GameObject decorationTop;
        public GameObject DecorationTop { get { return this.decorationTop; } }

        [SerializeField] private GameObject cardbookTop;
        public GameObject CardbookTop { get { return this.cardbookTop; } }

        [SerializeField] private GameObject deckTop;
        public GameObject DeckTop { get { return this.deckTop; } }
        public void RefreshTop(MyCardScene.STATE state)
        {
            switch(state)
            {
                case MyCardScene.STATE.Main:
                    this.mainTop.gameObject.SetActive(true);
                    this.selectCardTop.gameObject.SetActive(false);
                    this.cardbookTop.gameObject.SetActive(false);
                    this.deckTop.gameObject.SetActive(false);
                    break;

                case MyCardScene.STATE.SelectCard:
                    this.mainTop.gameObject.SetActive(false);
                    this.selectCardTop.gameObject.SetActive(true);
                    this.cardbookTop.gameObject.SetActive(false);
                    this.deckTop.gameObject.SetActive(false);
                    break;

                case MyCardScene.STATE.CardBook:
                    this.mainTop.gameObject.SetActive(false);
                    this.selectCardTop.gameObject.SetActive(false);
                    this.cardbookTop.gameObject.SetActive(true);
                    this.deckTop.gameObject.SetActive(false);
                    break;

                case MyCardScene.STATE.Deck:
                    this.mainTop.gameObject.SetActive(false);
                    this.selectCardTop.gameObject.SetActive(false);
                    this.cardbookTop.gameObject.SetActive(false);
                    this.deckTop.gameObject.SetActive(true);
                    break;
            }
        }

        public void SetTopText(string mainText, string leaderText)
        {
            this.mainTopText.text = mainText;
            this.selectLeaderTopText.text = leaderText;
        }
    }
}
