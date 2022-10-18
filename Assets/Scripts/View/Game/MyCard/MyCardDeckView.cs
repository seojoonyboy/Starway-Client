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

        ViewState state = ViewState.Normal;

        public enum EVENT
        {
            Back,

            Normal,
            Battle,
        }


        public enum ViewState
        {
            Normal,
            Battle,
        }


        public void ChangeView(ViewState state)
        {
            this.state = state;
            
            switch(state)
            {
                case ViewState.Normal:
                    this.viewObj.transform.DOLocalMove(new Vector3(0, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                    break;

                case ViewState.Battle:
                    this.viewObj.transform.DOLocalMove(new Vector3(-3000, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                    break;
            }
        }

        public void OnBack(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Back, go);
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
