using com.snowballs.SWHJ.presenter;
using DG.Tweening;
using Snowballs.Util;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class MenuItemView : View
    {
        public enum STATE
        {
            Off,
            On,
        }

        [SerializeField] private GameObject offObj;
        [SerializeField] private GameObject onObj;

        [SerializeField] private TMP_Text title;
        // 로딩시간이 짧아서 임시상수 추가
        [SerializeField] private float surviveTime;

        public void RefreshState(STATE state)
        {
            switch(state)
            {
                case STATE.Off:
                    this.offObj.SetActive(true);
                    this.onObj.SetActive(false);
                    break;

                case STATE.On:
                    this.offObj.SetActive(false);
                    this.onObj.SetActive(true);
                    // 수치 조절 필요
                    MenuView.menuViewInstance._activeObj.transform.DOMoveX(this.onObj.transform.position.x,LoadingIndicator.instance.survivalTime+surviveTime).SetEase(Ease.InSine);
                    break;
            }
        }

        public void SetText(string text)
        {
            this.title.text = text;
        }
    }
}

