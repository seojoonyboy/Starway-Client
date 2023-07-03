using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.view;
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
    public class SubscriptionItemView : View
    {
        [SerializeField] private RawImage background;

        [SerializeField] private TMP_Text buttonText;

        [SerializeField] private Button button;

        public class Params
        {
            public string index;
            public WWWFile.DownloadPath background;
            public string buttonText;
        }

        public enum EVENT
        {
            OnSubscription,
        }   

        public void Refresh(Params param)
        {
            this.background.SetTexture(param.background, true);
            this.buttonText.text = param.buttonText;
        }
    }
}
