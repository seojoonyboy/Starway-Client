using System;

using UnityEngine;
using UnityEngine.UI;

using TMPro;
using DG.Tweening;

public class YesNoPopup : Popup
{
    public new class Params : Popup.Params
    {
        public string headerText;
        public string context;
        
        public string noBtnText;
        public string yesBtnText;
    }

    public override void OnOpen()
    {
        Params pB = (Params)this.paramBuffer;

        base.OnOpen();
    }
    
    public void RefreshUIText(Params p)
    {
        this.headerText.text = p.headerText;
        this.context.text = p.context;
        
        this.yesBtnText.text = p.yesBtnText;
        this.noBtnText.text = p.noBtnText;
    }
}
