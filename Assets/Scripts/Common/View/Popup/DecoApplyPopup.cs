using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DecoApplyPopup : Popup
{
    [SerializeField] private TMP_Text message;

    [SerializeField] private TMP_Text currentText;
    [SerializeField] private TMP_Text decoText;

    [SerializeField] private CardLargeView currentCard;

    [SerializeField] private CardLargeView decoCard;

    public new class Params : Popup.Params
    {
        public string message;
        public string currentText;
        public string decoText;

        public CardLargeView.Params currentCard;
        public CardLargeView.Params decoCard;
    }

    public override void OnOpen()
    {
        Params param = this.paramBuffer as DecoApplyPopup.Params;

        base.OnOpen();

        this.message.text = param.message;
        this.currentText.text = param.currentText;
        this.decoText.text = param.decoText;

        this.currentCard.Refresh(param.currentCard);
        this.decoCard.Refresh(param.decoCard);
    }
}
