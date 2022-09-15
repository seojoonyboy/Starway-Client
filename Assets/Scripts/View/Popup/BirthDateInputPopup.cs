using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BirthDateInputPopup : Popup
{

    [SerializeField] private TMP_InputField inputField;

    [SerializeField] private TMP_Text placeholder;

    public delegate void ValidCheckCallback(BirthDateInputPopup pop, string message);

    public new class Params : Popup.Params
    {
        public string backMessage;

        public int LimitCount;
        public Action<BirthDateInputPopup, string> confirmCallback;

        public string placeholderText;

        public ValidCheckCallback tryConfirmCallback;
    }
    public override void OnOpen()
    {
        Params param = this.paramBuffer as BirthDateInputPopup.Params;

        base.OnOpen();

        if (!string.IsNullOrEmpty(param.backMessage))
        {
            inputField.text = param.backMessage;
        }

        placeholder.text = param.placeholderText;
        inputField.characterLimit = param.LimitCount;
    }

    public override void OnTriggerOk()
    {
        base.OnTriggerOk();
    }

    public void OnCliCkConfirm()
    {
        Params param = this.paramBuffer as BirthDateInputPopup.Params;

        if (param.tryConfirmCallback != null)
        {
            param.tryConfirmCallback(this, this.inputField.text);
        }
    }


}
