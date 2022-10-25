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
            Plus,
            Minus,
        }

        private List<MyCardLevelItemView> items;

        [SerializeField] private MyCardLevelItemView tempItem;

        [SerializeField] private GameObject parent;

        public class Params
        {
            public List<MyCardLevelItemView.Params> itemParams;
        }


        public void Refresh(Params param)
        {
            if (items == null)
            {
                items = new List<MyCardLevelItemView>();

                for (int i = 0; i < param.itemParams.Count; i++)
                {
                    var go = Instantiate(tempItem.gameObject);
                    go.name = i.ToString();
                    go.transform.gameObject.SetActive(true);
                    go.transform.SetParent(parent.transform);
                    go.transform.localPosition = Vector3.zero;
                    go.transform.localRotation = Quaternion.identity;
                    go.transform.localScale = Vector3.one;

                    items.Add(go.GetComponent<MyCardLevelItemView>());

                    this.items[i].BindEvent(MyCardLevelItemView.EVENT.Plus, (evt, arg) =>
                    {
                        this.DoEvent(EVENT.Plus, arg);
                    });

                    this.items[i].MyCardLevelItemMinusView.BindEvent(MyCardLevelItemMinusView.EVENT.Minus, (evt, arg) =>
                    {
                        this.DoEvent(EVENT.Minus, arg);
                    });
                }
            }

            for (int i = 0; i < param.itemParams.Count; i++)
            {
                this.items[i].Refresh(param.itemParams[i]);        
            }
        }
    }
}
