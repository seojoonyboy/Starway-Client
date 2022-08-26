using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using TMPro;
using DG.Tweening;

public class ProfileManagePopup : Popup
{
    [SerializeField] private TextMeshProUGUI buttonText;
    
    [SerializeField] private RawImage profileImage;
    [SerializeField] private GameObject lockObj;
    
    public new class Params : Popup.Params
    {
        public Int32 profileCode;
        public Int32? buttonTextcode;
        public Texture2D texture;
        public bool isLocked;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params pB = (Params)this.paramBuffer;
        
        if (pB.buttonTextcode.HasValue)
        {
            this.buttonText.text = this.GetSystemLocale(pB.buttonTextcode.Value);
        }
        
        this.profileImage.texture = pB.texture;
        this.lockObj.SetActive(false);
        // this.lockObj.SetActive(pB.isLocked);
    }
}
