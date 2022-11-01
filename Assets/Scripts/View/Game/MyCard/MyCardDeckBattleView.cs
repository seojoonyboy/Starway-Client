using DG.Tweening;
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


        [SerializeField] private GameObject viewObj;

        [SerializeField] private GameObject lineBarObj;

        ViewState state = ViewState.BonusScore;

        public enum ViewState
        {
            BonusScore,
            BlockScore,
        }

        public enum EVENT
        {
            Equip,
            Card,

            AutoEquip,
            Release,

            BonusScore,
            BlockScore,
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

        public void ChangeView(ViewState state)
        {
            this.state = state;

            switch (state)
            {
                case ViewState.BonusScore:
                    this.viewObj.transform.DOLocalMove(new Vector3(0, -545f, 0), 0.5f).SetEase(Ease.OutCubic);
                    this.lineBarObj.transform.DOLocalMove(new Vector3(-245, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                    break;

                case ViewState.BlockScore:
                    this.viewObj.transform.DOLocalMove(new Vector3(-3000, -545f, 0), 0.5f).SetEase(Ease.OutCubic);
                    this.lineBarObj.transform.DOLocalMove(new Vector3(245, 0, 0), 0.5f).SetEase(Ease.OutCubic);
                    break;
            }
        }

        public void initView()
        {
            this.state = ViewState.BonusScore;

            this.viewObj.transform.localPosition = new Vector3(0, -545f, 0);
            this.lineBarObj.transform.localPosition = new Vector3(-245, 0, 0);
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

        public void OnBonusScore(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.BonusScore, go);
        }

        public void OnBlockScore(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.BlockScore, go);
        }
    }
}
