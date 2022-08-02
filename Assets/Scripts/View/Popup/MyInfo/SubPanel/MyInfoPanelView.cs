using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.view
{
    public class MyInfoPanelView : MyInfoSubPanelView
    {
        [SerializeField] private CardSmallView[] leaderCardViews;
        public override void Refresh()
        {
            base.Refresh();

            // //대표 카드
            // //대표 화보 사진
            // //보유한 카드 종류
            // MyCardStorage myCardStorage = GameStorage.Instance.GetStorage<MyCardStorage>();
            // var leaderCards = myCardStorage.LeaderCards;
            //
            // for (int i = 0; i < leaderCards.Count; i++)
            // {
            //     if(i > leaderCards.Count - 1) return;
            //     
            //     var leaderCard = leaderCards[i];
            //     if (leaderCard == null)
            //     {
            //         if (leaderCards[0] != null)
            //         {
            //             leaderCard = leaderCards[0];
            //         }
            //     }
            //     
            //     if(leaderCard == null) return;
            //     
            //     var cardSmallView = ViewController.GetSmallCardView(leaderCard);
            //     leaderCardViews[i].Refresh(cardSmallView);
            // }
        }
    }
}

