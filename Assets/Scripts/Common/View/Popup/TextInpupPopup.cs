using System;
using Snowballs.Sheets;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.snowballs.SWHJ.client.model;
using NaughtyAttributes;

public class TextInpupPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("로비->내정보->설정->닉네임변경 아이콘 클릭시 // 닉네임 변경 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("확인 버튼 이미지를 바꾸는게 아니라 Button 안에서 이미지를 바꿔야 합니다. ",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private TMP_InputField inputField;

    [SerializeField] private GameObject costIconGroupObj;
    
    [SerializeField] private TextMeshProUGUI context1, context2, context3;
    [SerializeField] private TextMeshProUGUI confirmBtnText, priceText;
    [SerializeField] private TextMeshProUGUI placeholderText;
    [SerializeField] private Image confirmBtnIcon;
    [SerializeField] private Button confirmButton;
    
    public new class Params : Popup.Params
    {
        public Int32? context1LocaleCode;
        public Int32? context2LocaleCode;
        public Int32? context3LocaleCode;
        public Int32? confirmBtnTextLocaleCode;
        public Int32? placeholderLocaleCode;

        public string defaultInputVal = string.Empty;
        public bool needCostIcon = false;
        public bool defaultButtonInteractable = true;

        public bool isChangeNickname;
        public string nickname;
    }

    public override void OnOpen()
    {
        Params pB = (Params)this.paramBuffer;

        base.OnOpen();

        if (!string.IsNullOrEmpty(pB.defaultInputVal))
        {
            inputField.text = pB.defaultInputVal;
        }
        if (pB.context1LocaleCode.HasValue)
        {
            this.context1.text = this.GetSystemLocale(pB.context1LocaleCode.Value);
        }

        if (pB.context2LocaleCode.HasValue)
        {
            this.context2.text = this.GetSystemLocale(pB.context2LocaleCode.Value);
        }

        if (pB.context3LocaleCode.HasValue)
        {
            this.context3.text = this.GetSystemLocale(pB.context3LocaleCode.Value);
        }

        if (pB.placeholderLocaleCode.HasValue)
        {
            this.placeholderText.text = this.GetSystemLocale(pB.placeholderLocaleCode.Value);

            if (string.IsNullOrEmpty(this.placeholderText.text))
            {
                this.placeholderText.text = LocaleController.GetSystemLocale(pB.placeholderLocaleCode.Value);
            }
        }


        if (pB.needCostIcon)
        {
            this.costIconGroupObj.SetActive(true);
            Sprite spr = Resources.Load<Sprite>(AssetPathController.PATH_RESOURCE_ICON_DIAMOND.ToString());
            confirmBtnIcon.sprite = spr;
        }
        else { this.costIconGroupObj.SetActive(false); }
        
        if (pB.confirmBtnTextLocaleCode.HasValue)
        {
            try
            {
                string localeText = this.GetSystemLocale(pB.confirmBtnTextLocaleCode.Value);
                this.confirmBtnText.text = localeText;
                
                this.priceText.text = SBDataSheet.Instance.GameConfig[5].integerValue.ToString();
            }
            catch (Exception ex)
            {
                
            }
        }
        this.confirmButton.interactable = !inputField.text.Equals(pB.nickname) && pB.defaultButtonInteractable;
        this.inputField.onValueChanged.AddListener(this.OnInputFieldChanged);        
    }

    private void OnInputFieldChanged(string inputText)
    {
        Params param = (Params)this.paramBuffer;
        
        if (!this.confirmButton.interactable)
        {            
            this.confirmButton.interactable = true;
        }            

        if (param.isChangeNickname)
        { if (inputField.text.Equals(param.nickname))
            {                
                if (this.confirmButton.interactable)
                {                    
                    this.confirmButton.interactable = false;
                    //this.confirmBtnText.color = Color.black;
                }                    
            }
        }
    }

    public void Update()
    {
        if(string.IsNullOrEmpty(inputField.text))
        {
            if(this.confirmButton.interactable)
                this.confirmButton.interactable = false;
        }
    }

    public override void OnTriggerOk()
    {
        Params param = (Params)this.paramBuffer;

        if (param.isChangeNickname)
        {
            if (GameStorage.PlayerStorage.Diamond < SBDataSheet.Instance.GameConfig[5].integerValue)
            {
                this.Hide();
                ViewController.OpenNotEnoughPopup(41, (isOk) =>
                {
                    this.Show();
                });

                return;
            }
        }

        string inputVal = inputField.text;
        base.OnTriggerOk();
    }

    public string InputString()
    {
        return inputField.text;
    }

    public void ClearInputField()
    {
        
        this.inputField.text = string.Empty;
    }
}
