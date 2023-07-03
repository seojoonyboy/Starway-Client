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
    public class MyCardSelectSkillView : View
    {
        private List<MyCardSkillView> items;

        [SerializeField] private MyCardSkillView tempItem;

        [SerializeField] private GameObject parent;

        public class Params
        {
            public List<MyCardSkillView.Param> itemParams;
        }


        public void Refresh(Params param)
        {
            if (items == null)
            {
                items = new List<MyCardSkillView>();

                for (int i = 0; i < param.itemParams.Count; i++)
                {
                    var go = Instantiate(tempItem.gameObject);
                    go.name = i.ToString();
                    go.transform.gameObject.SetActive(true);
                    go.transform.SetParent(parent.transform);
                    go.transform.localPosition = Vector3.zero;
                    go.transform.localRotation = Quaternion.identity;
                    go.transform.localScale = Vector3.one;

                    items.Add(go.GetComponent<MyCardSkillView>());
                }
            }

            for (int i = 0; i < param.itemParams.Count; i++)
            {
                this.items[i].Refresh(param.itemParams[i]);        
            }
        }
    }
}
