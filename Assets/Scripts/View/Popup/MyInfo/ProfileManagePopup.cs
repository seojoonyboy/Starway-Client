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

    [SerializeField] private GameObject escButton;  // 취소
    [SerializeField] private GameObject equipBg;    // 잠금
    [SerializeField] private GameObject equipButton;// 장착된버튼

    public new class Params : Popup.Params
    {
        public Int32 profileCode;
        public Int32? buttonTextcode;
        public Texture2D texture;
        public bool isLocked;
        public bool isEquipped;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params pB = (Params)this.paramBuffer;
        
        // 취소 버튼 텍스트적용 하기위해 주석처리
        //if (pB.buttonTextcode.HasValue)
        //{
        //    this.buttonText.text = this.GetSystemLocale(pB.buttonTextcode.Value);
        //}
        
        this.profileImage.texture = pB.texture;
        this.lockObj.SetActive(false);

        if(pB.isEquipped)
        {
            escButton.SetActive(false);
            equipButton.SetActive(false);
        }

        else if (pB.isLocked)
        {
            equipBg.SetActive(false);
        }
        else
        {
            equipButton.SetActive(true);
        }
        // this.lockObj.SetActive(pB.isLocked);
    }
}
