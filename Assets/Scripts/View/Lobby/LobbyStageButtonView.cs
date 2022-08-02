using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using TMPro;
using UnityEngine;

namespace com.snowballs.SWHJ.client.view
{
    public class LobbyStageButtonView : View
    {
        [SerializeField] private GameObject normalStageButtonObj;
        [SerializeField] private GameObject challengeStageButtonObj;
        [SerializeField] private GameObject infiniteStageButtonObj;

        [SerializeField] private TextMeshProUGUI normalStageHeaderText;
        [SerializeField] private TextMeshProUGUI normalStageValueText;
        
        [SerializeField] private TextMeshProUGUI challengeStageValueText;
        [SerializeField] private TextMeshProUGUI challengeStageHeaderText;

        public class Params
        {
            public StageMode stageMode;
            public int stageLevel;
        }
        
        public void OnRefresh(Params p)
        {
            this.Toggle(p.stageMode, p.stageLevel);
        }

        private void Toggle(StageMode stageMode, int level)
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            string playerLocale = playerStorage.Locale;
            
            this.normalStageButtonObj.SetActive(false);
            this.challengeStageButtonObj.SetActive(false);
            this.infiniteStageButtonObj.SetActive(false);
            
            switch (stageMode)
            {
                case StageMode.NORMAL:
                    if (playerLocale == "en")
                        this.normalStageHeaderText.text = SBDataSheet.Instance.SystemLocale[1].EnUS;
                    else if (playerLocale == "ko")
                        this.normalStageHeaderText.text = SBDataSheet.Instance.SystemLocale[1].KoKR;
                    this.normalStageButtonObj.SetActive(true);
                    this.normalStageValueText.text = string.Format(
                        "{0}", 
                        level
                    );
                    break;
                case StageMode.INFINITE:
                    this.infiniteStageButtonObj.SetActive(true);
                    break;
                case StageMode.CHALLENGE:
                    if (playerLocale == "en")
                        this.challengeStageHeaderText.text = SBDataSheet.Instance.SystemLocale[2].EnUS;
                    else if (playerLocale == "ko")
                        this.challengeStageHeaderText.text = SBDataSheet.Instance.SystemLocale[2].KoKR;
                    this.challengeStageButtonObj.SetActive(true);
                    this.challengeStageValueText.text = string.Format(
                        "{0}", 
                        level
                    );
                    break;
            }
        }
    }
}
