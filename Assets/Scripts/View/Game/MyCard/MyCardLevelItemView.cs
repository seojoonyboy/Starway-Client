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
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace com.snowballs.SWHJ.client.view
{
    public class MyCardLevelItemView : View, IPointerDownHandler, IPointerUpHandler
    {
        public enum EVENT
        {
            Item,
        }


        public enum State
        {
            NotAvaliable,
            Avaliable,
        }

        [SerializeField] private Button button;

        [SerializeField] private TMP_Text count;

        [SerializeField] private TMP_Text use;

        bool pointerDown = false;
        float pointerDownTimer;
        float pointerDownTimer2;
        float requiredholdTime = 1f;
        float waitingTime = 0.1f;
        public class Params
        {
            public string count;
            public string use;
            public State state;
        }

        public void Refresh(Params param)
        {
            this.count.text = param.count;
            this.use.text = param.use;

            switch(param.state)
            {
                case State.NotAvaliable:
                    this.button.interactable = false;
                    break;

                case State.Avaliable:
                    this.button.interactable = true;
                    break;
            }
        }

        public void OnClickItem(GameObject go)
        {
            if (pointerDownStart)
                return;

                this.DoEvent(EVENT.Item, go);
        }

        public void Update()
        {
            if(pointerDown)
            {
                pointerDownTimer += Time.deltaTime;
                if (pointerDownTimer >= requiredholdTime)
                {
                    pointerDownStart = true;

                    pointerDownTimer2 += Time.deltaTime;
                    if (pointerDownTimer2 > waitingTime)
                    {
                        this.DoEvent(EVENT.Item, this.gameObject);
                        pointerDownTimer2 = 0f;
                    }
                }
            }
            else
            {
                pointerDownTimer = 0;
            }
        }
        bool pointerDownStart = false;
        public void OnPointerDown(PointerEventData eventData)
        {
            pointerDown = true;
   
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            pointerDown = false;

            if (pointerDownStart)
            StartCoroutine(OnPointerUp());
        }

        IEnumerator OnPointerUp()
        {
            yield return new WaitForSeconds(0.1f);

            pointerDownStart = false;
        }
    }
}
