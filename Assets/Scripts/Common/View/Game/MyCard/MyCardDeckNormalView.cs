using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace com.snowballs.SWHJ.client.view
{
    public class MyCardDeckNormalView : View
    {
        [SerializeField] private List<MyCardMainLeaderView> leaders;

        [SerializeField] private TMP_Text autoText;
        [SerializeField] private TMP_Text releaseText;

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

        public void Start()
        {
            this.autoText.text = LocaleController.GetSystemLocale(152);
            this.releaseText.text = LocaleController.GetSystemLocale(153);
        }

        public void Refresh(Param param)
        {
            for (int i = 0; i < leaders.Count; i++)
            {
                this.leaders[i].Refresh(param.items[i]);

                if (!isBindEvent)
                {
                    this.leaders[i].BindEvent(MyCardMainLeaderView.EVENT.Equip, (evt, arg) =>
                    {
                        CommonProcessController.PlayButtonSound();
                        this.DoEvent(EVENT.Equip, arg);
                    });

                    this.leaders[i].BindEvent(MyCardMainLeaderView.EVENT.Card, (evt, arg) =>
                    {
                        CommonProcessController.PlayButtonSound();
                        this.DoEvent(EVENT.Card, arg);
                    });
     
                }
            }

            isBindEvent = true;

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
