using System;

using UnityEngine;
using UnityEngine.UI;

using TMPro;
using DG.Tweening;

public class YesNoPopup : Popup
{
    /*[SerializeField] private Button confirmBtn;
    [SerializeField] private Button cancelBtn;

    [SerializeField] private GameObject contextObj;
    [SerializeField] private GameObject sideContextObj;

    [SerializeField] private TextMeshProUGUI headerText;
    [SerializeField] private TextMeshProUGUI context;
    [SerializeField] private TextMeshProUGUI sideContext;
    [SerializeField] private TextMeshProUGUI yesBtnText, noBtnText;*/
    
    public new class Params : Popup.Params
    {
      /*  public Int32? contextLocaleCode;
        public Int32? sideContextLocaleCode;
        public Int32? yesBtnLocaleCode;
        public Int32? noBtnLocaleCode;
        
        public string dummyHeaderText = String.Empty;       //상단 제목
        public string dummyContext = String.Empty;          //메인 설명
        public string dummySideContext = String.Empty;      //하단에 쪼그만 설명*/
    }

    public override void OnOpen()
    {
        Params pB = (Params)this.paramBuffer;

        base.OnOpen();

        /*string localeHeaderText = this.GetLocaleHeaderText();
        this.headerText.text = !string.IsNullOrEmpty(localeHeaderText) 
            ? localeHeaderText 
            : pB.dummyHeaderText;

        this.context.text = pB.contextLocaleCode.HasValue
            ? this.GetSystemLocale(pB.contextLocaleCode.Value)
            : pB.dummyContext;

        if (pB.yesBtnLocaleCode.HasValue)
        {
            this.yesBtnText.text = this.GetSystemLocale(pB.yesBtnLocaleCode.Value);
        }

        if (pB.noBtnLocaleCode.HasValue)
        {
            this.noBtnText.text = this.GetSystemLocale(pB.noBtnLocaleCode.Value);
        }
       
        if (pB.sideContextLocaleCode.HasValue)
        {
            this.sideContextObj.SetActive(true);
            this.sideContext.text = this.GetSystemLocale(pB.sideContextLocaleCode.Value);
        }
        else
        {
            if (!string.IsNullOrEmpty(pB.dummySideContext))
            {
                this.sideContextObj.SetActive(true);
                this.sideContext.text = pB.dummySideContext;
            }
            else
            {
                this.sideContextObj.SetActive(false);
            }
        }*/
    }
}
