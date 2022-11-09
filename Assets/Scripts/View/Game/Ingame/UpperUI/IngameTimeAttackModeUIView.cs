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

        public class Param
        {
            public int prevScoreValue;
        }

        private void Start()
        {
            this.timerValueText.text = string.Empty;
            this.timeValueImage.fillAmount = 1;
        }

        public void UpdateRemainTime(float remainTime, float totalClearTimeSec)
        {
            this.timerValueText.text = string.Format("{0:D2}", (int)remainTime);

            float ratio = remainTime / totalClearTimeSec;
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
    }
}
