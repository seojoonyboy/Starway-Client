using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DG.Tweening;

namespace com.snowballs.SWHJ.client.view
{
    public class MyCardCardBookView : View
    {
        [SerializeField] private MyCardCardBookMainView myCardCardBookMainView;
        public MyCardCardBookMainView MyCardCardBookMainView { get { return this.myCardCardBookMainView; } }




        /*
        [SerializeField] private MyCardMainDecorationView myCardMainDecorationView;
        public MyCardMainDecorationView MyCardMainDecorationView { get { return this.myCardMainDecorationView; } }

        */

        [SerializeField] private GameObject viewObj;

        ViewState state = ViewState.CardBook;

        public enum EVENT
        {
            Back,

            CardBook,
            Theme,
        }


        public enum ViewState
        {
            CardBook,
            Theme,
        }


        public void ChangeView(ViewState state)
        {
            this.state = state;
            
            switch(state)
            {
                case ViewState.CardBook:
                    this.viewObj.transform.DOLocalMove(new Vector3(0, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                    break;

                case ViewState.Theme:
                    this.viewObj.transform.DOLocalMove(new Vector3(-3000, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                    break;
            }
        }

        public void OnBack(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Back, go);
        }

        public void OnCardBook(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.CardBook, go);
        }

        public void OnTheme(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Theme, go);
        }
    }
}
