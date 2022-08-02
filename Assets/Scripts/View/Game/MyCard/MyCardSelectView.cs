using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class MyCardSelectView : View
    {
        public class Params
        {
            public bool isEquip;

            public CardGradeType grade;
            public string gradeText;

            public string name;

            public CardLargeView.Params cardParam;
            public ExpGaugeView.Params gaugeParam;

            public List<MyCardSkillView.Param> skillParams;

            public Func<bool> isAllEquip;

            public bool isRedDot;

            public string upgradeText;
            public string upgradeRewardText;

            public string decoButtonText;
            public string equipButtonText;
            public string releaseButtonText;
        }

        [SerializeField] private Image grade;
        [SerializeField] private SpriteMulti gradeSprites;
        [SerializeField] TMP_Text gradeText;

        [SerializeField] TMP_Text name;

        [SerializeField] private CardLargeView card;
        [SerializeField] private ExpGaugeView gauge;
        [SerializeField] private GameObject upgrade;

        [SerializeField] private GameObject max;

        [SerializeField] private List<MyCardSkillView> skills;

        public List<MyCardSkillView> Skills
        {
            get
            {
                return this.skills;
            }
        }
        [SerializeField] private ScrollRect scrollrect;

        [SerializeField] private Button releaseButton;
        [SerializeField] private Button equipButton;

        [SerializeField] private GameObject redDot;

        [SerializeField] TMP_Text decoButtonText;
        [SerializeField] TMP_Text equipButtonText;
        [SerializeField] TMP_Text releaseButtonText;

        [SerializeField] TMP_Text upgradeRewardText;
        [SerializeField] TMP_Text upgradeText;

        bool isSetScrollPosition;
        public enum EVENT
        {
            Back,
            Help,
            Enjoy,
            Message,
            Upgrade,
            Decorate,
            Equip,
            Release,
        }

        public void RefreshSelectCard(Params param, bool isScroll = true)
        {
            this.grade.sprite = this.gradeSprites.GetSprite((int)param.grade - 1);
            this.gradeText.text = param.gradeText;

            this.upgradeRewardText.text = param.upgradeRewardText;
            this.upgradeText.text = param.upgradeText;

            this.decoButtonText.text = param.decoButtonText;
            this.equipButtonText.text = param.equipButtonText;
            this.releaseButtonText.text = param.releaseButtonText;

            this.name.text = param.name;

            this.card.Refresh(param.cardParam);

            if (param.gaugeParam.status == ExpGaugeView.ExpStatus.Max)
            {
                this.gauge.gameObject.SetActive(false);
                this.upgrade.gameObject.SetActive(false);
                this.max.gameObject.SetActive(true);
            }
            else
            {
                this.max.gameObject.SetActive(false);

                if (param.gaugeParam.status == ExpGaugeView.ExpStatus.Over)
                {
                    this.upgrade.gameObject.SetActive(true);
                    this.gauge.gameObject.SetActive(false);
                }
                else
                {
                    this.upgrade.gameObject.SetActive(false);
                    this.gauge.gameObject.SetActive(true);
                    this.gauge.Refresh(param.gaugeParam);
                }
            }

            for (int i = 0; i < this.skills.Count; i++)
            {
                if (param.skillParams.Count > i && param.skillParams[i] != null)
                {
                    this.skills[i].gameObject.SetActive(true);
                    this.skills[i].Refresh(param.skillParams[i]);
                }
                else
                {
                    this.skills[i].gameObject.SetActive(false);
                }
            }

            if (param.isEquip)
            {
                this.releaseButton.gameObject.SetActive(true);
                this.equipButton.gameObject.SetActive(false);
            }
            else
            {
                this.releaseButton.gameObject.SetActive(false);
                this.equipButton.gameObject.SetActive(true);

                if (param.isAllEquip())
                {
                    this.equipButton.interactable = false;
                }
                else
                {
                    this.equipButton.interactable = true;
                }
            }

            this.redDot.gameObject.SetActive(param.isRedDot);

            if (isScroll)
            {
                float value = ((float)((int)param.grade - 1)) / ((float)(param.skillParams.Count - 3));

                //Debug.Log("value = " + value);

                if (((float)((int)param.grade - 1) / (float)(param.skillParams.Count - 3)) > 1.0f)
                {
                    value = 1.0f;
                }

                //Debug.Log("value 2 = " + value);

                this.scrollrect.verticalNormalizedPosition = 1f - value;
            }
        }

        public void OnClickEquip(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Equip, go);
        }

        public void OnClickRelease(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Release, go);
        }

        public void OnClickUpgrade(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Upgrade, go);
        }

        public void OnClickHelp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Help, go);
        }

        public void OnClickEnjoy(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Enjoy, go);
        }

        public void OnClickBackMessage(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Message, go);
        }

        public void OnClickDecorate(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Decorate, go);
        }

        public void OnClickBack(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Back, go);
        }


    }
}
