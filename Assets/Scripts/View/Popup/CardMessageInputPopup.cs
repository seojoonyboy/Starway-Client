using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.view;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardMessageInputPopup : Popup
{

    [SerializeField] private TMP_InputField inputField;

    [SerializeField] private TMP_Text placeholder;

    public delegate void ValidCheckCallback(CardMessageInputPopup pop, string message);

    public new class Params : Popup.Params
    {
        public string backMessage;

        public int LimitCount;
        public Action<CardMessageInputPopup, string> confirmCallback;

        public string placeholderText;

        public ValidCheckCallback tryConfirmCallback;
    }
    public override void OnOpen()
    {
        Params param = this.paramBuffer as CardMessageInputPopup.Params;

        base.OnOpen();

        if (!string.IsNullOrEmpty(param.backMessage))
        {
            inputField.text = param.backMessage;
        }

        placeholder.text = param.placeholderText;
        inputField.characterLimit = param.LimitCount;
        
        GoodsView.Instance.Hide();
    }

    public override void OnTriggerOk()
    {
        base.OnTriggerOk();
        
        GoodsView.Instance.ShowWithScale();
    }

    public override void OnTriggerX()
    {
        base.OnTriggerX();
        
        GoodsView.Instance.ShowWithScale();
    }

    public void OnCliCkConfirm()
    {
        Params param = this.paramBuffer as CardMessageInputPopup.Params;

        if (param.tryConfirmCallback != null)
        {
            param.tryConfirmCallback(this, this.inputField.text);
        }
    }


}
