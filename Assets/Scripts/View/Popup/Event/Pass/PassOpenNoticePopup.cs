using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using Snowballs.Sheets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PassOpenNoticePopup : Popup
{
    [SerializeField] private Toggle today;
    
    [SerializeField] private RawImage mainImage;
    [SerializeField] private TextMeshProUGUI confirmButtonText;
    
    public new class Params : Popup.Params
    {
        public Int32? toggleContextLocaleCode;
        public Texture2D mainTexture;
        
        public DateTime endTime;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();
        
        Params pB = this.paramBuffer as Params;
        mainImage.texture = pB.mainTexture;
        
        this.SetLocales(pB.toggleContextLocaleCode);
    }

    private void SetLocales(Int32? toggleContextLocaleCode)
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

        Int32 confirmButtonLocaleCode = 3;
        if (toggleContextLocaleCode.HasValue)
        {
            if (playerStorage.Locale == "ko")
            {
                this.confirmButtonText.text = SBDataSheet.Instance
                    .EventLocale[confirmButtonLocaleCode]
                    .KoKR;
            }
            else
            {
                this.confirmButtonText.text = SBDataSheet.Instance
                    .EventLocale[confirmButtonLocaleCode]
                    .EnUS;
            }
        }
    }

    public void OnCloseBtn()
    {
        result.args = false;
        base.OnTriggerOk();
    }

    public void OnUrlMove()
    {
        result.args = true;
        base.OnTriggerOk();
        
        //Pass 팝업을 활성화 시킨다.
        EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
        var eventData = eventStorage.GetPassEventData();

        if (eventData != null)
        {
            PassPopup.Params p = new PassPopup.Params();
            p.passDto = eventData.passDto;
            p.passCode = eventData.Code;
            p.passInfo = eventData.passInfo;
            p.passReward = eventData.playerRewards;
            
            Popup.Load("Event/Pass/PassPopup", p, (popup, result) => { });
        }
    }
}
