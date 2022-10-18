using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class MyCardSelectLevelView : View
    {
        public enum EVENT
        {
            Item,
        }

       [SerializeField] private List<MyCardLevelItemView> items;

        public class Params
        {
            public List<MyCardLevelItemView.Params> itemParams;
        }


        public void Refresh(Params param)
        {
            for(int i = 0; i < param.itemParams.Count; i++)
            {
                this.items[i].Refresh(param.itemParams[i]);

                this.items[i].RemoveEvent(MyCardLevelItemView.EVENT.Item);
                this.items[i].BindEvent(MyCardLevelItemView.EVENT.Item, (evt, arg) =>
                {
                    this.DoEvent(EVENT.Item, arg);
                });
            }
        }
    }
}
