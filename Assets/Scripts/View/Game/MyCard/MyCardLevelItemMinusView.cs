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
    public class MyCardLevelItemMinusView : View, IPointerDownHandler, IPointerUpHandler
    {
        public enum EVENT
        {
            Minus,
        }


        public enum State
        {
            NotAvaliable,
            Avaliable,
        }

        [SerializeField] private Button button;

        [SerializeField] GameObject parent;

        [SerializeField] GameObject group;

        bool pointerDown = false;
        float pointerDownTimer;
        float pointerDownTimer2;
        float requiredholdTime = 1f;
        float waitingTime = 0.1f;
        public class Params
        {
            public State state;
        }

        public void Refresh(State state)
        {
            switch(state)
            {
                case State.NotAvaliable:
                    this.group.gameObject.SetActive(false);
                    this.button.interactable = false;
                    break;

                case State.Avaliable:
                    this.group.gameObject.SetActive(true);
                    this.button.interactable = true;
                    break;
            }
        }

        public void OnClickItem(GameObject go)
        {
            if (pointerDownStart)
                return;

                this.DoEvent(EVENT.Minus, go);
        }

        public void Update()
        {
            if(pointerDown)
            {
                pointerDownTimer += Time.deltaTime;
                if (pointerDownTimer >= requiredholdTime)
                {
                    pointerDownStart = true;

                    if(!this.button.interactable)
                    {
                        pointerDown = false;
                    }

                    pointerDownTimer2 += Time.deltaTime;
                    if (pointerDownTimer2 > waitingTime)
                    {
                        this.DoEvent(EVENT.Minus, parent);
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
