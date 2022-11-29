using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.Foundation;
using TMPro;

using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameTimeAttackModeUIView : IngameUpperUIView
    {
        [SerializeField] private TextMeshProUGUI prevScoreHeaderText;
        [SerializeField] private TextMeshProUGUI prevScoreValueText;
        
        [SerializeField] private TextMeshProUGUI currentScoreHeaderText;
        [SerializeField] private TextMeshProUGUI currentScoreValueText;

        [SerializeField] private TextMeshProUGUI timerValueText;
        [SerializeField] private Image timeValueImage;

        private Color32 greenColor = new Color32(0, 176, 80, 255);
        private Color32 redColor = new Color32(201, 60, 60, 255);

        public class Param
        {
            public int prevScoreValue;
        }

        private void Start()
        {
            this.timerValueText.text = string.Empty;
            this.timeValueImage.fillAmount = 1;
            
            this.InitLocales();
            this.InitPrevScore();
        }

        private bool isEnd = false;
        
        public void UpdateRemainTime(float remainTime, float totalClearTimeSec)
        {
            if(isEnd) return;
            
            this.timerValueText.text = string.Format("{0:D2}", (int)remainTime);
            
            float ratio = remainTime / totalClearTimeSec;

            if (ratio < 0.25f)
            {
                this.timerValueText.color = this.redColor;
                this.timeValueImage.color = this.redColor;
            }
            else
            {
                this.timerValueText.color = this.greenColor;
                this.timeValueImage.color = this.greenColor;
            }
            
            this.timeValueImage.fillAmount = ratio;
        }

        private double prevScore;
        public override void UpdateScoreValue(double newScore)
        {
            base.UpdateScoreValue(newScore);
            
            this.TextIncreaseEffect(
                (int)this.prevScore, 
                (int)newScore, 
                0.5f,
                (amount) =>
                {
                    this.currentScoreValueText.text = amount.ConvertCommaString();
                },
                () => { });
            prevScore = newScore;
        }
        
        private void InitPrevScore()
        {
            int prevScore = 0;
            int.TryParse(InGameController.prevRecordedScoreStrValue.Replace(",", ""), out prevScore);
            if (prevScore == 0)
            {
                this.prevScoreValueText.text = String.Empty;
            }
            else
            {
                this.prevScoreValueText.text = InGameController.prevRecordedScoreStrValue;
            }
        }

        private void InitLocales()
        {
            this.currentScoreHeaderText.text = LocaleController.GetSystemLocale(323);
            
            //TODO 로케일 연동
            this.prevScoreHeaderText.text = "이전 점수";
        }

        public override void TimeEnd()
        {
            this.isEnd = true;
            base.TimeEnd();

            this.timerValueText.text = "00";
            this.timerValueText.color = this.redColor;
        }
    }
}
