using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DG.Tweening;

namespace com.snowballs.SWHJ.client.view
{
    public class MyCardDeckView : View
    {
        [SerializeField] private MyCardDeckNormalView myCardDeckNormalView;
        public MyCardDeckNormalView MyCardDeckNormalView { get { return this.myCardDeckNormalView; } }


        [SerializeField] private MyCardDeckBattleView myCardDeckBattleView;
        public MyCardDeckBattleView MyCardDeckBattleView { get { return this.myCardDeckBattleView; } }


        [SerializeField] private GameObject viewObj;

        [SerializeField] private GameObject lineBarObj;

        [SerializeField] private TMP_Text normalText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text deckText;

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

        public void Start()
        {
            this.normalText.text = LocaleController.GetSystemLocale(150);
            this.scoreText.text = LocaleController.GetSystemLocale(151);
            this.deckText.text = LocaleController.GetSystemLocale(141);
        }
        public void ChangeView(ViewState state)
        {
            this.state = state;

            var sequence = DOTween.Sequence();

            switch (state)
            {

                case ViewState.Normal:
                    this.viewObj.transform.DOLocalMove(new Vector3(0, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                    this.lineBarObj.transform.DOLocalMove(new Vector3(-245, 0, 0), 0.5f).SetEase(Ease.OutCubic);

                    sequence.AppendInterval(0.1f).AppendCallback(() =>
                       {
                           myCardDeckBattleView.initView();
                       });
                    break;

                case ViewState.Battle:
                    this.viewObj.transform.DOLocalMove(new Vector3(-3000, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                    this.lineBarObj.transform.DOLocalMove(new Vector3(245, 0, 0), 0.5f).SetEase(Ease.OutCubic);

                    sequence.AppendInterval(0.1f).AppendCallback(() =>
                      {
                          myCardDeckBattleView.initView();
                      });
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
