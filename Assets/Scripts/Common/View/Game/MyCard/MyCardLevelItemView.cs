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
            Plus,
            Minus,
        }


        public enum State
        {
            NotAvaliable,
            Avaliable,
            Max,
        }

        [SerializeField] private RawImage itemImage;

        [SerializeField] private Button button;

        [SerializeField] private MyCardLevelItemMinusView minusButton;
        public MyCardLevelItemMinusView MyCardLevelItemMinusView
        {
            get
            {
                return this.minusButton;
            }
        }

        [SerializeField] private TMP_Text count;

        [SerializeField] private TMP_Text use;

        [SerializeField] private GameObject maxObj;

        bool pointerDown = false;
        float pointerDownTimer;
        float pointerDownTimer2;
        float requiredholdTime = 1f;
        float waitingTime = 0.1f;
        public class Params
        {
            public WWWFile.DownloadPath itemPath;
            public string count;
            public string use;
            public State plusState;
            public MyCardLevelItemMinusView.State minusState;
        }

        public void Refresh(Params param)
        {
            this.itemImage.SetTexture(param.itemPath, true);
            this.count.text = param.count;
            this.use.text = param.use;

            switch(param.plusState)
            {
                case State.NotAvaliable:
                    this.maxObj.gameObject.SetActive(false);
                    this.button.interactable = false;
                    break;
                case State.Max:
                    this.maxObj.gameObject.SetActive(true);
                    this.button.interactable = false;

                    break;

                case State.Avaliable:
                    this.maxObj.gameObject.SetActive(false);
                    this.button.interactable = true;
                    break;
            }

            this.minusButton.Refresh(param.minusState);


        }

        public void OnClickItem(GameObject go)
        {
            if (pointerDownStart)
                return;

                this.DoEvent(EVENT.Plus, go);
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
                        this.DoEvent(EVENT.Plus, this.gameObject);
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
