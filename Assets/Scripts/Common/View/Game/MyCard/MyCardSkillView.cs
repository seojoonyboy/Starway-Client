using com.snowballs.SWHJ.Foundation;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class MyCardSkillView : View
    {

        public enum SkillState
        {
            None,
            Previous,
            Current,
            Next,
        }

        /*public enum RewardState
        {
            None,
            Received,
            Receiveable,
            Next,
        }*/


        /*public enum EVENT
        {
            Receive,
        }*/

        public class Param
        {
            public SkillState skillState;
        //    public RewardState rewardState;

            public WWWFile.DownloadPath skillPath;
            public string skillTitle;
            public string skillDescTitle;
            public string skillDesc;

            public bool isSelected;

        /*    public WWWFile.DownloadPath rewardPath;
            public string rewardTitle;
            public string rewardType;
            public string rewardValue;

            public string rewardText;*/
        }

        [SerializeField] private Image background;

        [SerializeField] private RawImage skillIcon;
        [SerializeField] private TMP_Text skillTitle;

        [SerializeField] private TMP_Text skillDescTitle;
        [SerializeField] private TMP_Text skillDesc;

        /*  [SerializeField] private RawImage rewardIcon;

          [SerializeField] private TMP_Text rewardTitle;
          [SerializeField] private TMP_Text rewardType;
          [SerializeField] private TMP_Text rewardValue;

          [SerializeField] private TMP_Text rewardText;

          [SerializeField] private GameObject receiveButton;

          [SerializeField] private GameObject receiveCheck;

          [SerializeField] private Material materialGray;

          [SerializeField] private Color colorGray;
          [SerializeField] private Color colorWhite;
          [SerializeField] private Color colorYellow;*/

        [SerializeField] private Image bar;

        [SerializeField] private Color normalColor;
        [SerializeField] private Color selectedColor;

        [SerializeField] private Color normalBarColor;
        [SerializeField] private Color selectedBarColor;

        public void Refresh(Param param)
        {
            if(param.skillPath != null)
                this.skillIcon.SetTexture(param.skillPath);

            this.skillTitle.text = param.skillTitle;
            this.skillDescTitle.text = param.skillDescTitle;
            this.skillDesc.text = param.skillDesc;

            this.background.color = (param.isSelected) ? this.selectedColor : this.normalColor;
            this.bar.color = (param.isSelected) ? this.selectedBarColor : this.normalBarColor;
            //this.rewardText.text = param.rewardText;

            /*
            switch(param.skillState)
            {
                case SkillState.Previous:
                    this.skillTitle.text = LocaleController.GetSystemLocale(75);// "이전 등급 스킬";
                    this.rewardTitle.color = this.skillTitle.color = colorGray;
                    this.skillIcon.material = this.materialGray;
                    break;

                case SkillState.Current:
                    this.skillTitle.text = LocaleController.GetSystemLocale(50);//  "현재 등급 스킬";
                    this.rewardTitle.color = this.skillTitle.color = colorWhite;
                    this.skillIcon.material = null;
                    break;

                case SkillState.Next:
                    this.skillTitle.text = LocaleController.GetSystemLocale(52);// "다음 등급 스킬";
                    this.rewardTitle.color = this.skillTitle.color = colorYellow;
                    this.skillIcon.material = null;
                    break;
            }*/

            //  if (param.rewardPath != null)
            //     this.rewardIcon.SetTexture(param.rewardPath);

            //    this.rewardTitle.text = param.rewardTitle;
            //   this.rewardType.text = param.rewardType;
            //   this.rewardValue.text = param.rewardValue;

            /*      switch(param.rewardState)
                  {
                      case RewardState.Received:
                          this.receiveCheck.gameObject.SetActive(true);
                          this.receiveButton.gameObject.SetActive(false);
                          break;

                      case RewardState.Receiveable:
                          this.receiveCheck.gameObject.SetActive(false);
                          this.receiveButton.gameObject.SetActive(true);
                          break;

                      case RewardState.Next:
                          this.receiveCheck.gameObject.SetActive(false);
                          this.receiveButton.gameObject.SetActive(false);
                          break;
                  }*/
        }

        // 보상 받기 버튼 클릭.
       /* public void OnClickReceiveReward(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Receive, go);
        }*/

    }
}
