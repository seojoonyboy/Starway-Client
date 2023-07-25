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




        
        [SerializeField] private MyCardCardBookThemeView myCardCardBookThemeView;
        public MyCardCardBookThemeView MyCardCardBookThemeView { get { return this.myCardCardBookThemeView; } }

        

        [SerializeField] private GameObject viewObj;

        [SerializeField] private GameObject lineBarObj;

        ViewState state = ViewState.CardBook;

        [SerializeField] private TMP_Text cardbookText;
        [SerializeField] private TMP_Text themeText;
        [SerializeField] private TMP_Text cardbookSubText;
        [SerializeField] private TMP_Text themeSubText;

        public enum EVENT
        {
            Back,
            Lobby,
            Help,

            CardBook,
            Theme,
        }


        public enum ViewState
        {
            CardBook,
            Theme,
        }

        public void Start()
        {
            // this.cardbookText.text = this.cardbookSubText.text = LocaleController.GetSystemLocale(180);
            // this.themeText.text = this.themeSubText.text = LocaleController.GetSystemLocale(181);
        }
        public void ChangeView(ViewState state, bool isImmediate = false)
        {
            this.state = state;

            float time = (isImmediate) ? 0 : 0.5f;

            switch (state)
            {
                case ViewState.CardBook:
                    this.viewObj.transform.DOLocalMove(new Vector3(0, 0, 0), time).SetEase(Ease.OutCubic);
                    this.lineBarObj.transform.DOLocalMove(new Vector3(-245, 0, 0), time).SetEase(Ease.OutCubic);

                    this.cardbookText.gameObject.SetActive(true);
                    this.cardbookSubText.gameObject.SetActive(false);

                    this.themeText.gameObject.SetActive(false);
                    this.themeSubText.gameObject.SetActive(true);

                    break;

                case ViewState.Theme:
                    this.viewObj.transform.DOLocalMove(new Vector3(-3000, 0, 0), time).SetEase(Ease.OutCubic);
                    this.lineBarObj.transform.DOLocalMove(new Vector3(245, 0, 0), time).SetEase(Ease.OutCubic);

                    this.cardbookText.gameObject.SetActive(false);
                    this.cardbookSubText.gameObject.SetActive(true);

                    this.themeText.gameObject.SetActive(true);
                    this.themeSubText.gameObject.SetActive(false);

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
