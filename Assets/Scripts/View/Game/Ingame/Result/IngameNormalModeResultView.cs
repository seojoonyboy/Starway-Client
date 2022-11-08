using System;
using System.Collections;
using System.Collections.Generic;
using Artistar.Puzzle.Core;
using TMPro;
using UnityEngine;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameNormalModeResultView : IngameResultView
    {
        [SerializeField] private TextMeshProUGUI touchToExitText;
        
        private Action onClickToExitCallback;
        
        public class Params
        {
            public Action onClickToExitCallback;
            public double normalBlockScore;
        }
        
        public void Refresh(Params p)
        {
            this.onClickToExitCallback = p.onClickToExitCallback;
            this.InitLocales();
            this.InitScores(p);
        }
        
        public void InitLocales()
        {
            this.touchToExitText.text = LocaleController.GetSystemLocale(477);
        }

        public void InitScores(Params p)
        {
            
        }
        
        public override void OnClickToExit()
        {
            base.OnClickToExit();
            
            this.onClickToExitCallback?.Invoke();
        }
    }
}
