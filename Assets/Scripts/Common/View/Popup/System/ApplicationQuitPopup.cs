using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ApplicationQuitPopup : Popup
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
