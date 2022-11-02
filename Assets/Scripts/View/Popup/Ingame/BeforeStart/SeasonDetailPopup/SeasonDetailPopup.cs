using System.Collections;
using System.Collections.Generic;
using Artistar.Puzzle.Core;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.type;
using UnityEngine;

public class SeasonDetailPopup : Popup
{
    [SerializeField] private SeasonDetailBuffListScroller buffListScroller;
    [SerializeField] private SeasonDetailMyCardListScroller myCardListScroller;
    
    public new class Params : Popup.Params
    {
        public int scoreModeInfoCode;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();

        Params pB = this.paramBuffer as Params;
        this.InitBuffListScroller(pB);
    }

    private void InitBuffListScroller(Params pB)
    {
        var buffCardList = GameStorage.SeasonBuffStorage.GetCurrentSeasonBuffList(pB.scoreModeInfoCode);
        
        this.buffListScroller.SetData(
            buffCardList.Count, 
            (cell, view, cellIndex, dataIndex) =>
            {
                int index = cell.Di + dataIndex;
                return this.GetAllCardParam(index);
            });
    }
    
    private MyCardRowCellView.Params GetAllCardParam(int dataIndex)
        {
            MyCardRowCellView.Params param = new MyCardRowCellView.Params();

            var cards = GameStorage.MyCardStorage.CardResources;

            if (dataIndex >= cards.Count)
            {
                param.cardParam = null;
            }
            else
            {
                // CardSmallView.Params card = ViewController.GetSmallCardView(cards[dataIndex]);
                //
                // param.grade = cards[dataIndex].grade;
                //
                // param.cardParam = card;
                //
                // param.nameText = "에이티즈 종호";
                // param.infoType = MyCardRowCellView.InfoType.Name;
                //
                // if (cards[dataIndex].grade == CardGradeType.None)
                // {
                //     // param.notText = LocaleController.GetSystemLocale(47);
                // }
            }

            return param;
        }
}
