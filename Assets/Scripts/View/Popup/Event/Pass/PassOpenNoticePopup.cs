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
    [SerializeField] private TextMeshProUGUI toggleContext;
    
    public new class Params : Popup.Params
    {
        public Int32? toggleContextLocaleCode;
        public Texture2D mainTexture;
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
        
        if (toggleContextLocaleCode.HasValue)
        {
            if (playerStorage.Locale == "ko")
            {
                this.toggleContext.text = SBDataSheet.Instance.SystemLocale[toggleContextLocaleCode.Value].KoKR;
            }
            else
            {
                this.toggleContext.text = SBDataSheet.Instance.SystemLocale[toggleContextLocaleCode.Value].EnUS;
            }
        }
    }
}
