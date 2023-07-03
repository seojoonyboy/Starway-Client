using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmWithIconPopup : Popup
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI buttonText;
    
    public new class Params : Popup.Params
    {
        public Sprite iconImage;
    }

    public override void OnOpen()
    {
        Params pB = (Params)this.paramBuffer;
        base.OnOpen();
        this.iconImage.sprite = pB.iconImage;
    }
}
