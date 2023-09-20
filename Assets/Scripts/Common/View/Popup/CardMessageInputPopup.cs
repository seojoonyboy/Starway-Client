using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.view;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardMessageInputPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("매거진에서 내 매거진의 메시지를 작성하거나 // 내카드관리창에서 메시지 버튼을 눌렀을때 나타납니다. ")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion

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
