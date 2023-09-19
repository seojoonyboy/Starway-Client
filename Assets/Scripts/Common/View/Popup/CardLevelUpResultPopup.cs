using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using System;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardLevelUpResultPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("카드관리창에서 카드의 레벨업을 진행 했을 때 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    #endregion
    
    [Header("None Step")]

    [SerializeField] private GameObject noneStepObj;

    [SerializeField] private TMP_Text nonePreviousLevelText;
    [SerializeField] private TMP_Text noneCurrentLevelText;

    [SerializeField] private TMP_Text noneDesc;

    [Header("Step Up")]

    [SerializeField] private GameObject stepUpObj;

    [SerializeField] private TMP_Text previousLevelText;
    [SerializeField] private TMP_Text previousLevelSectionText;
    [SerializeField] private Image[] previousSections;

    [SerializeField] private TMP_Text currentLevelText;
    [SerializeField] private TMP_Text currentLevelSectionText;
    [SerializeField] private Image[] currentSections;

    [SerializeField] private TMP_Text desc1;
    [SerializeField] private TMP_Text desc2;

    [Header("Common")]

    [SerializeField] private SpriteMulti sectionsSprites;

    public enum ViewType
    {
        NoneStep,
        StepUp,
    }

    public new class Params : Popup.Params
    {
        public ViewType viewType;

        public string previousLevel;
        public string currentLevel;

        public string previousSectionLevelText;
        public string currentSectionLevelText;

        public int previousSectionLevel;
        public int currentSectionLevel;

        public string levelScoreDesc;
        public string decoAreaCountDesc;
    }
    public override void OnOpen()
    {
        Params param = this.paramBuffer as Params;

        base.OnOpen();


        switch(param.viewType)
        {
            case ViewType.NoneStep:

                this.noneStepObj.gameObject.SetActive(true);
                this.stepUpObj.gameObject.SetActive(false);

                this.nonePreviousLevelText.text = param.previousLevel;
                this.noneCurrentLevelText.text = param.currentLevel;

                this.noneDesc.text = param.levelScoreDesc;

                break;


            case ViewType.StepUp:
                this.noneStepObj.gameObject.SetActive(false);
                this.stepUpObj.gameObject.SetActive(true);

                this.previousLevelText.text = param.previousLevel;
                this.previousLevelSectionText.text = param.previousSectionLevelText;

                for(int i = 0; i < previousSections.Length; i++)
                {
                    if(i < param.previousSectionLevel)
                    {
                        this.previousSections[i].sprite = this.sectionsSprites.GetSprite(1);
                    }
                    else
                    {
                        this.previousSections[i].sprite = this.sectionsSprites.GetSprite(0);
                    }
                }

                this.currentLevelText.text = param.currentLevel;
                this.currentLevelSectionText.text = param.currentSectionLevelText;

                for (int i = 0; i < currentSections.Length; i++)
                {
                    if (i < param.currentSectionLevel)
                    {
                        this.currentSections[i].sprite = this.sectionsSprites.GetSprite(1);
                    }
                    else
                    {
                        this.currentSections[i].sprite = this.sectionsSprites.GetSprite(0);
                    }
                }

                this.desc1.text = param.levelScoreDesc;
                this.desc2.text = param.decoAreaCountDesc;

                break;
        }
    }
}
