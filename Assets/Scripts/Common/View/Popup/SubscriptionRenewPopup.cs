using com.snowballs.SWHJ.presenter;
using Snowballs.Sheets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SubscriptionRenewPopup : Popup
{
    [SerializeField] private RawImage image;

    public new class Params : Popup.Params
    {
        public WWWFile.DownloadPath imagePath;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;

        this.image.SetTexture(param.imagePath);
    }
}
