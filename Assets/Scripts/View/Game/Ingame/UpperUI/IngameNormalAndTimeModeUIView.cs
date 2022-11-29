using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.Foundation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameNormalAndTimeModeUIView : IngameUpperUIView
    {
        [SerializeField] private TextMeshProUGUI prevScoreHeaderText;
        [SerializeField] private TextMeshProUGUI prevScoreValueText;
        
        [SerializeField] private TextMeshProUGUI currentScoreHeaderText;
        [SerializeField] private TextMeshProUGUI currentScoreValueText;

        [SerializeField] private TextMeshProUGUI moveCountHeaderText;
        [SerializeField] private TextMeshProUGUI moveCountValueText;

        [SerializeField] private Transform missionIconParent;
        
        [SerializeField] private TextMeshProUGUI remainTimeValueText;

        private void Start()
        {
            this.remainTimeValueText.text = string.Empty;
            this.InitLocales();
            this.InitPrevScore();
        }

        public void UpdatePlayTime(float playTimeSec)
        {
            var timeSpan = TimeSpan.FromSeconds(playTimeSec);
            this.remainTimeValueText.text = string.Format("{0:hh\\:mm\\:ss}", timeSpan);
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
        
        public override void UpdateRemainMoveCount(int remainMoveCount)
        {
            base.UpdateRemainMoveCount(remainMoveCount);
            this.moveCountValueText.text = string.Format("{0:D2}", remainMoveCount);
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
            this.moveCountHeaderText.text = LocaleController.GetSystemLocale(324);
            
            //TODO 로케일 연동
            this.prevScoreHeaderText.text = "이전 점수";
        }
    }
}
