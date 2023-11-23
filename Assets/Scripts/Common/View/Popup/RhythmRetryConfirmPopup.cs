using Snowballs.Client.View;
using Snowballs.Client.Foundation;
using Snowballs.Client.Type;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RhythmRetryConfirmPopup : Popup
{

    [SerializeField]
    private TMP_Text yesNeedValue;

    [SerializeField]
    private TMP_Text needTitle;

    [SerializeField]
    private TMP_Text needValue;

    [SerializeField]
    private TMP_Text haveTitle;

    [SerializeField]
    private TMP_Text haveValue;

    public new class Params : Popup.Params
    {
        public string needTitle;
        public string needValue;

        public string haveTitle;
        public string haveValue;

        public bool isRetryAvaliable;
    }

    public override void OnOpen()
    {
        Params param = this.paramBuffer as RhythmRetryConfirmPopup.Params;

        base.OnOpen();

        this.yesNeedValue.text = string.Format("-{0}", param.needValue);

        this.needTitle.text = param.needTitle;
        this.needValue.text = param.needValue;

        this.haveTitle.text = param.haveTitle;
        this.haveValue.text = param.haveValue;

        if(!param.isRetryAvaliable)
        {
            this.confirmBtn.interactable = false;
        }

    }
}
