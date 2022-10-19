using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace com.snowballs.SWHJ.client.view
{
    public class MyCardDeckBattleView : View
    {
        List<MyCardMainLeaderView> cellViews;

        [SerializeField] private MyCardMainLeaderView temp;

        [SerializeField] private GameObject parent;

        bool isBindEvent = false;

        public enum EVENT
        {
            Equip,
            Card,

            AutoEquip,
            Release,
        }

        public class Param
        {
            public List<MyCardMainLeaderView.Param> items;
        }

        public void Refresh(Param param)
        {
            if (cellViews == null)
            {
                cellViews = new List<MyCardMainLeaderView>();

                for (int i = 0; i < param.items.Count; i++)
                {
                    var go = Instantiate(temp.gameObject);
                    go.transform.gameObject.SetActive(true);
                    go.name = (i+1).ToString();
                    go.transform.SetParent(parent.transform);
                    go.transform.localPosition = Vector3.zero;
                    go.transform.localRotation = Quaternion.identity;
                    go.transform.localScale = Vector3.one;//new Vector3(0.5f, 0.5f, 0.5f);

                    var item = go.GetComponent<MyCardMainLeaderView>();

                    cellViews.Add(item);

                    item.Refresh(param.items[i]);

                    if (!isBindEvent)
                    {
                        this.cellViews[i].BindEvent(MyCardMainLeaderView.EVENT.Equip, (evt, arg) =>
                        {
                            CommonProcessController.PlayButtonSound();
                            this.DoEvent(EVENT.Equip, arg);
                        });

                        this.cellViews[i].BindEvent(MyCardMainLeaderView.EVENT.Card, (evt, arg) =>
                        {
                            CommonProcessController.PlayButtonSound();
                            this.DoEvent(EVENT.Card, arg);
                        });

                    }
                }

                isBindEvent = true;
            }
            else
            {
                for (int i = 0; i < param.items.Count; i++)
                {
                    cellViews[i].Refresh(param.items[i]);
                }
            }
        }

        public void OnAutoEquip(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.AutoEquip, go);
        }


        public void OnAllRelease(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Release, go);
        }
    }
}
