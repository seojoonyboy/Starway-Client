using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using TMPro;
using DG.Tweening;
using com.snowballs.SWHJ.client.model;
using System.Web.UI.HtmlControls;
using EnhancedUI.EnhancedScroller;
using static MyCardSelectPopup;
using Snowballs.Sheets;
using System.Runtime.Remoting.Contexts;

public class ProfileManagePopup : Popup
{
    [SerializeField] private TextMeshProUGUI buttonText;
    [SerializeField] private TextMeshProUGUI desText;

    [SerializeField] private RawImage profileImage;
    [SerializeField] private GameObject lockObj;

    [SerializeField] private GameObject escButton;  // 취소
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

        // 텍스트 불러오기
        string localeDescText = String.Empty;
        localeDescText = SBDataSheet.Instance.CardProfileLocale[(int)this.paramBuffer.contextLocaleCode].KoKR;
        this.profileImage.texture = this.paramBuffer.tex;
        context.text = localeDescText;


        // 취소 버튼 텍스트적용 하기위해 주석처리
        //if (pB.buttonTextcode.HasValue)
        //{
        //    this.buttonText.text = this.GetSystemLocale(pB.buttonTextcode.Value);
        //}

        if (paramBuffer.isEquip)
        {
            escButton.SetActive(false);
            equipButton.SetActive(false);
        }

        else if (paramBuffer.isLock)
        {
            Color color = equipButton.GetComponent<Image>().color;
            color.a = 0.0f;
            equipButton.GetComponent<Image>().color = color;
            equipButton.GetComponent<Button>().interactable = false;
        }
        else
        {
            equipButton.SetActive(true);
        }
    }
    public void OnEquip()
    {
        for (int i = 0; i < ProfilePopup.instance._maxCount; i++)
        {
            ProfilePopup.instance.data[i].isEquipped = false;
        }
        ProfilePopup.instance.data[this.paramBuffer.index-1].isEquipped = true;

        ProfilePopup.instance._scroller.ReloadData();
    }
}
