using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.Foundation;
using TMPro;
using UnityEngine;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameNormalAndTimeModeResultView : IngameResultView
    {
        [SerializeField] private Transform[] subPanels;
        
        [SerializeField] private TextMeshProUGUI levelHeaderText, levelValueText;
        [SerializeField] private TextMeshProUGUI decoBonusHeaderText, decoBonusValueText;
        [SerializeField] private TextMeshProUGUI finishTimeHeaderText, finishTimeValueText;
        [SerializeField] private TextMeshProUGUI themeBonusHeaderText, themeBonusValueText;
        
        [SerializeField] private TextMeshProUGUI finalScoreHeaderText, finalScoreValueText;
        [SerializeField] private TextMeshProUGUI goldBonusHeaderText, goldValueText;
        [SerializeField] private TextMeshProUGUI buffCardApplyHeaderText;
        
        [SerializeField] private TextMeshProUGUI touchToExitText;
        
        private Action onClickToExitCallback;
        public class Params
        {
            public double normalBlockScore;
            public int decoBonusScore;
            public DateTime finishTime;
            public int themeBonusScore;

            public int finalScore;
            public int goldReward;

            public Action onClickToExitCallback;
        }

        public void Refresh(Params p)
        {
            this.onClickToExitCallback = p.onClickToExitCallback;
            this.InitLocales();
            this.InitScores(p);
        }

        public void InitLocales()
        {
            this.levelHeaderText.text = LocaleController.GetSystemLocale(470);
            this.decoBonusHeaderText.text = LocaleController.GetSystemLocale(472);
            this.finalScoreHeaderText.text = LocaleController.GetSystemLocale(473);
            this.themeBonusHeaderText.text = LocaleController.GetSystemLocale(471);

            this.finalScoreHeaderText.text = LocaleController.GetSystemLocale(474);
            this.goldBonusHeaderText.text = LocaleController.GetSystemLocale(475);

            this.buffCardApplyHeaderText.text = LocaleController.GetSystemLocale(476);

            this.touchToExitText.text = LocaleController.GetSystemLocale(477);
        }

        public void InitScores(Params p)
        {
            this.levelValueText.text = "+" + p.normalBlockScore.ConvertCommaString(1);
            this.decoBonusValueText.text = "+" + p.decoBonusScore;
            this.finishTimeValueText.text = p.finishTime.ToString("hh:mm:ss");
            this.themeBonusValueText.text = "+" + p.themeBonusScore;
            
            this.finalScoreValueText.text = p.finalScore.ConvertCommaString();
            this.goldValueText.text = p.goldReward.ConvertCommaString();
        }

        public override void OnClickToExit()
        {
            base.OnClickToExit();
            
            this.onClickToExitCallback?.Invoke();
        }
    }
}
