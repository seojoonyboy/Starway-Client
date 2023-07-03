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
    public class MyCardSelectRewardView : View
    {
        public enum EVENT
        {
            Receive,
        }

        private List<MyCardRewardItemView> items;

        [SerializeField] private MyCardRewardItemView tempItem;

        [SerializeField] private GameObject parent;

        public class Params
        {
            public List<MyCardRewardItemView.Params> itemParams;
        }


        public void Refresh(Params param)
        {
            if (items == null)
            {
                items = new List<MyCardRewardItemView>();

                for (int i = 0; i < param.itemParams.Count; i++)
                {
                    var go = Instantiate(tempItem.gameObject);
                    go.name = i.ToString();
                    go.transform.gameObject.SetActive(true);
                    go.transform.SetParent(parent.transform);
                    go.transform.localPosition = Vector3.zero;
                    go.transform.localRotation = Quaternion.identity;
                    go.transform.localScale = Vector3.one;

                    items.Add(go.GetComponent<MyCardRewardItemView>());

                    this.items[i].BindEvent(MyCardRewardItemView.EVENT.Receive, (evt, arg) =>
                    {
                        this.DoEvent(EVENT.Receive, arg);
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
