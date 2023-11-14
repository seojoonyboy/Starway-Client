using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

using Snowballs.Client.Scene;
using Snowballs.Client.Foundation.Tutorial;

using TMPro;

namespace Snowballs.Client.View
{
    public class MyCardView : View
    {
        public enum EVENT
        {
            Puzzle,
            Rhythm,
        }
        

        [SerializeField] private MyCardMainView myCardMainView;

        public MyCardMainView MyCardMainView { get { return this.myCardMainView; } }


        [SerializeField] private MyCardSelectView myCardSelectView;

        public MyCardSelectView MyCardSelectView { get { return this.myCardSelectView; } }


        [SerializeField] private MyCardCardBookView myCardCardBookView;

        public MyCardCardBookView MyCardCardBookView { get { return this.myCardCardBookView; } }


        [SerializeField] private MyCardDeckView myCardDeckView;

        public MyCardDeckView MyCardDeckView { get { return this.myCardDeckView; } }
        
        [SerializeField] private MyCardRhythmDeckView myCardRhythmDeckView;

        public MyCardRhythmDeckView MyCardRhythmDeckView { get { return this.myCardRhythmDeckView; } }
        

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

        [SerializeField] private GameObject puzzleOn;
        [SerializeField] private GameObject puzzleOff;
        [SerializeField] private GameObject rhythmOn;
        [SerializeField] private GameObject rhythmOff;

        [SerializeField] private List<Button> topButtonList;
        
        [SerializeField] private List<TMP_Text> topButtonTexts;
        
        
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
                    
                    this.puzzleOn.SetActive(true);
                    this.puzzleOff.SetActive(false);
                    
                    this.rhythmOff.SetActive(true);
                    this.rhythmOn.SetActive(false);

                    SetTopText();
                    break;
                
                case MyCardScene.STATE.RhythmDeck:
                    this.mainTop.gameObject.SetActive(false);
                    this.selectCardTop.gameObject.SetActive(false);
                    this.cardbookTop.gameObject.SetActive(false);
                    this.deckTop.gameObject.SetActive(true);
                    
                    this.puzzleOn.SetActive(false);
                    this.puzzleOff.SetActive(true);
                    
                    this.rhythmOff.SetActive(false);
                    this.rhythmOn.SetActive(true);

                    SetTopText();
                    break;
            }
        }
        
        public void SetTopText()
        {
            topButtonTexts[0].text = LocaleController.GetSystemLocale(40058);
            topButtonTexts[1].text = LocaleController.GetSystemLocale(40058);
                    
            topButtonTexts[2].text = LocaleController.GetSystemLocale(40059);
            topButtonTexts[3].text = LocaleController.GetSystemLocale(40059);
        }

        public void SetTopButton(bool isClick)
        {
            foreach (var button in this.topButtonList)
            {
                button.enabled = isClick;
            }
        }

        public void OnPuzzle(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Puzzle, go);
        }
        
        public void OnRhythm(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Rhythm, go);
        }
    }
}
