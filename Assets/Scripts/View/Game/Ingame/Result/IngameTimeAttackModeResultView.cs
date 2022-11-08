using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.Foundation;
using TMPro;
using UnityEngine;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameTimeAttackModeResultView : IngameResultView
    {
        [SerializeField] private TextMeshProUGUI levelHeaderText, levelValueText;
        [SerializeField] private TextMeshProUGUI decoBonusHeaderText, decoBonusValueText;
        
        [SerializeField] private TextMeshProUGUI finalScoreHeaderText, finalScoreValueText;
        [SerializeField] private TextMeshProUGUI goldBonusRewardHeaderText, goldBonusRewardValueText;
        [SerializeField] private TextMeshProUGUI buffApplyHeaderText;
        
        [SerializeField] private TextMeshProUGUI touchToExitText;

        private Action onClickToExitCallback;

        public class Params
        {
            public double normalBlockScore;
            public int decoBonusScore;
            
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

            this.finalScoreHeaderText.text = LocaleController.GetSystemLocale(474);
            this.goldBonusRewardHeaderText.text = LocaleController.GetSystemLocale(475);

            this.buffApplyHeaderText.text = LocaleController.GetSystemLocale(476);

            this.touchToExitText.text = LocaleController.GetSystemLocale(477);
        }

        public void InitScores(Params p)
        {
            this.levelValueText.text = "+" + p.normalBlockScore.ConvertCommaString(1);
            this.decoBonusValueText.text = "+" + p.decoBonusScore;
            
            this.finalScoreValueText.text = p.finalScore.ConvertCommaString();
            this.goldBonusRewardValueText.text = p.goldReward.ConvertCommaString();
        }
        
        public override void OnClickToExit()
        {
            base.OnClickToExit();
            
            this.onClickToExitCallback?.Invoke();
        }
    }
}
