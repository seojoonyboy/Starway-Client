using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.Foundation;
using DG.Tweening;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class LobbyStageButtonView : View
    {
        [SerializeField] private GameObject normalStageButtonObj;
        [SerializeField] private GameObject challengeStageButtonObj;
        [SerializeField] private GameObject infiniteStageButtonObj;
        [SerializeField] private GameObject infiniteStageBoxObj;
        [SerializeField] private GameObject HardStageButtonObj;
        [SerializeField] private GameObject StarwayStageButtonObj;

        [SerializeField] private TextMeshProUGUI normalStageHeaderText;
        [SerializeField] private TextMeshProUGUI normalStageValueText;
        
        [SerializeField] private TextMeshProUGUI challengeStageValueText;
        [SerializeField] private TextMeshProUGUI challengeStageHeaderText;
        
        [SerializeField] private TextMeshProUGUI HardStageValueText;
        [SerializeField] private TextMeshProUGUI StarwayStageValueText;

        [SerializeField] private Image normalStageButtonImage;
        [SerializeField] private SpriteMulti normalSprties;

        // [SerializeField] private GameObject defaultButtonEffect;
        // [SerializeField] private GameObject clickedButtonEffect;
        // [SerializeField] private Animator clickedButtonAnimator;
        
        public GameObject infinteBox => this.infiniteStageBoxObj;

        //public StageMode stage;


        public class Params
        {
            public StageMode stageMode;
            public int stageLevel;
            public int stageDifficult;
        }
        
        public void OnRefresh(Params p)
        {
            this.Toggle(p.stageMode, p.stageLevel, p.stageDifficult);
        }

        private void Toggle(StageMode stageMode, int level, int difficult)
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            string playerLocale = playerStorage.Locale;
            
            this.normalStageButtonObj.SetActive(false);
            this.challengeStageButtonObj.SetActive(false);
            this.infiniteStageButtonObj.SetActive(false);
            this.infiniteStageBoxObj.SetActive(false);

            switch (stageMode)
            //switch (stage)            
            {
                case StageMode.NORMAL:
                    this.normalStageHeaderText.text = LocaleController.GetSystemLocale(1);
                    this.normalStageButtonObj.SetActive(true);
                    this.normalStageValueText.text = string.Format(
                        "{0}", 
                        level
                    );

                    this.normalStageButtonImage.sprite = this.normalSprties.GetSprite(difficult - 1);

                    break;
                case StageMode.INFINITE:
                    this.infiniteStageButtonObj.SetActive(true);
                    this.infiniteStageBoxObj.SetActive(true);
                    break;
                case StageMode.CHALLENGE:
                    this.normalStageHeaderText.text = LocaleController.GetSystemLocale(2);
                    this.challengeStageButtonObj.SetActive(true);
                    this.challengeStageValueText.text = string.Format(
                        "{0}", 
                        level
                    );
                    break;

                //case StageMode.HARD:
                //    if (playerLocale == "en")
                //        this.challengeStageHeaderText.text = SBDataSheet.Instance.SystemLocale[2].EnUS;
                //    else if (playerLocale == "ko")
                //        this.challengeStageHeaderText.text = SBDataSheet.Instance.SystemLocale[2].KoKR;
                //    this.challengeStageButtonObj.SetActive(true);
                //    this.challengeStageValueText.text = string.Format(
                //        "{0}",
                //        level
                //    );
                //    break;

                //case StageMode.STARWAY:
                //    if (playerLocale == "en")
                //        this.challengeStageHeaderText.text = SBDataSheet.Instance.SystemLocale[2].EnUS;
                //    else if (playerLocale == "ko")
                //        this.challengeStageHeaderText.text = SBDataSheet.Instance.SystemLocale[2].KoKR;
                //    this.challengeStageButtonObj.SetActive(true);
                //    this.challengeStageValueText.text = string.Format(
                //        "{0}",
                //        level
                //    );
                //    break;
            }
        }

        //private bool isAnim = false;
        // public void OnClickStartButton(Action callback)
        // {
        //     if(isAnim) return;
        //     isAnim = true;
        //     
        //     float duration = 0.66f;
        //     
        //     this.defaultButtonEffect.SetActive(false);
        //     this.clickedButtonEffect.SetActive(true);
        //     this.clickedButtonAnimator.Play(
        //         "Animation_Bt_Start", -1, 0
        //     );
        //     StartCoroutine(DoAnim(() => { callback?.Invoke(); }));
        //     
        //     IEnumerator DoAnim(Action onAnimFinished)
        //     {
        //         this.clickedButtonAnimator.enabled = true;
        //         
        //         yield return new WaitForSeconds(duration);
        //         
        //         this.defaultButtonEffect.SetActive(true);
        //         this.clickedButtonEffect.SetActive(false);
        //
        //         this.clickedButtonAnimator.Play(
        //             "Default", -1, 0
        //         );
        //         isAnim = false;
        //         onAnimFinished?.Invoke();
        //     }
        // }
    }
}
