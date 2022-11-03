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
    [SerializeField] private GameObject equipLockButton;// 장착된버튼

    Params param;

    public new class Params : Popup.Params
    {
        public Int32 profileCode;
        public Int32 desLocale;
        public int profileIndex;
        public Texture2D texture;
        public bool isLocked;
        public bool isEquipped;
        public Int32? buttonTextcode;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();

        param = (Params)this.paramBuffer;

        // 텍스트 불러오기
        string localeDescText = String.Empty;
        localeDescText = SBDataSheet.Instance.CardProfileLocale[(int)param.desLocale].KoKR;
        this.profileImage.texture = param.texture;
        context.text = localeDescText;

        string headerDescText = String.Empty;
        headerDescText = SBDataSheet.Instance.SystemLocale[10104].KoKR;
        headerText.text = headerDescText;

        // 취소 버튼 텍스트적용 하기위해 주석처리
        //if (pB.buttonTextcode.HasValue)
        //{
        //    this.buttonText.text = this.GetSystemLocale(pB.buttonTextcode.Value);
        //}

        if (param.isEquipped)
        {
            escButton.SetActive(false);
            equipButton.SetActive(false);
            equipLockButton.SetActive(false);
        }

        else if (param.isLocked)
        {
            equipButton.SetActive(false);
            equipLockButton.SetActive(true);
            equipLockButton.GetComponent<Button>().interactable = false;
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
            if (ProfilePopup.instance.data[i].profileCode == param.profileCode)
            {
                ProfilePopup.instance.data[i].isEquipped = true;
                ProfilePopup.profileAfterEquip = ProfilePopup.instance.data[i].profileCode;
            }
        }
        
        ProfilePopup.instance._scroller.ReloadData();
    }
}
