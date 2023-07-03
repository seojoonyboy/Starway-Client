using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ThemeRewardPopup : Popup
{

    [SerializeField] private RawImage itemImage;

    [SerializeField] private TMP_Text itemName;

    public new class Params : Popup.Params
    {
        public WWWFile.DownloadPath itemPath;
        public string itemName;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;

        this.itemImage.SetTexture(param.itemPath);
        this.itemName.text = param.itemName;
    }
}
