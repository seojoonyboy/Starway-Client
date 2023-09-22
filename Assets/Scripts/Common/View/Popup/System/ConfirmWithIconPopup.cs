using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmWithIconPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("아이콘이 있는 확인 팝업입니다. ")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    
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
