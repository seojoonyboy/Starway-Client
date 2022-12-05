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
    public class MyCardRewardItemView : View
    {
        public enum EVENT
        {
            Receive,
        }

        public enum RewardState
        {
            None,
            Received,
            Receiveable,
            NotReceive,
        }

        public class Params
        {
            public RewardState rewardState;

            public WWWFile.DownloadPath rewardPath;
            public string rewardTitle;
            public string rewardType;
            public string rewardValue;

            public string receiveText;
            public string rewardText;

            public bool isSelected;
        }

        [SerializeField] private RawImage rewardIcon;

        [SerializeField] private TMP_Text rewardTitle;
       // [SerializeField] private TMP_Text rewardType;
        [SerializeField] private TMP_Text rewardValue;

        [SerializeField] private TMP_Text rewardText;

        [SerializeField] private Button receiveButton;
        [SerializeField] private Image receiveImage;
        [SerializeField] private TMP_Text receiveText;
        [SerializeField] private SpriteMulti receiveSprites;

        [SerializeField] private GameObject receiveCheck;


        [SerializeField] private Image background;
        [SerializeField] private Image bar;

        [SerializeField] private Color normalColor;
        [SerializeField] private Color selectedColor;

        [SerializeField] private Color normalBarColor;
        [SerializeField] private Color selectedBarColor;

        public void Refresh(Params param)
        {
            this.rewardText.text = param.rewardText;

            if (param.rewardPath != null)
            {
                this.rewardIcon.SetTexture(param.rewardPath);
                this.rewardIcon.SetNativeSize();

                float widthRatio =  110f / this.rewardIcon.rectTransform.sizeDelta.x;

                this.rewardIcon.rectTransform.sizeDelta = new Vector2(110f, this.rewardIcon.rectTransform.sizeDelta.y * widthRatio);
            }

            this.receiveText.text = param.receiveText;

            this.rewardTitle.text = param.rewardTitle;
          //  this.rewardType.text = param.rewardType;
            this.rewardValue.text = param.rewardValue;
            this.background.color = (param.isSelected) ? this.selectedColor : this.normalColor;
            this.bar.color = (param.isSelected) ? this.selectedBarColor : this.normalBarColor;

            switch (param.rewardState)
            {
                case RewardState.Received:
                    this.receiveCheck.gameObject.SetActive(true);
                    this.receiveButton.gameObject.SetActive(false);
                    break;

                case RewardState.Receiveable:
                    this.receiveCheck.gameObject.SetActive(false);
                    this.receiveButton.gameObject.SetActive(true);
                    this.receiveButton.interactable = true;
                    this.receiveImage.sprite = this.receiveSprites.GetSprite(1);
                    break;

                case RewardState.NotReceive:
                    this.receiveCheck.gameObject.SetActive(false);
                    this.receiveButton.gameObject.SetActive(true);
                    this.receiveButton.interactable = false;
                    this.receiveImage.sprite = this.receiveSprites.GetSprite(0);
                    break;
            }
        

        }

        // 보상 받기 버튼 클릭.
         public void OnClickReceiveReward(GameObject go)
         {
             CommonProcessController.PlayButtonSound();
             this.DoEvent(EVENT.Receive, go);
         }
    }
}
