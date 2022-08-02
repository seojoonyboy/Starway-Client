using com.snowballs.SWHJ.presenter;
using EnhancedScrollerDemos.GridSelection;
using EnhancedUI;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class MyCardView : View
    {

        [SerializeField] private MyCardMainView myCardMainView;

        public MyCardMainView MyCardMainView { get { return this.myCardMainView; } }


        [SerializeField] private MyCardSelectView myCardSelectView;

        public MyCardSelectView MyCardSelectView { get { return this.myCardSelectView; } }


        [SerializeField] private MyCardDecorateView myCardDecorateView;

        public MyCardDecorateView MyCardDecorateView { get { return this.myCardDecorateView; } }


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


        public void RefreshTop(MyCardScene.STATE state)
        {
            switch(state)
            {
                case MyCardScene.STATE.Main:
                    this.mainTop.gameObject.SetActive(true);
                    this.selectLeaderTop.gameObject.SetActive(false);
                    this.selectCardTop.gameObject.SetActive(false);
                    this.decorationTop.gameObject.SetActive(false);
                    break;

                case MyCardScene.STATE.SelectLeader:
                    this.mainTop.gameObject.SetActive(false);
                    this.selectLeaderTop.gameObject.SetActive(true);
                    this.selectCardTop.gameObject.SetActive(false);
                    this.decorationTop.gameObject.SetActive(false);
                    break;

                case MyCardScene.STATE.SelectCard:
                    this.mainTop.gameObject.SetActive(false);
                    this.selectLeaderTop.gameObject.SetActive(false);
                    this.selectCardTop.gameObject.SetActive(true);
                    this.decorationTop.gameObject.SetActive(false);
                    break;

                case MyCardScene.STATE.Decoration:
                    this.mainTop.gameObject.SetActive(false);
                    this.selectLeaderTop.gameObject.SetActive(false);
                    this.selectCardTop.gameObject.SetActive(false);
                    this.decorationTop.gameObject.SetActive(true);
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
