using com.snowballs.SWHJ.client.view;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FullImagePopup : Popup
{
    [SerializeField] private RawImage Image;

    public new class Params : Popup.Params
    {
        public WWWFile.DownloadPath imagePath;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;

        //this.Image.GetComponent<RectTransform>().sizeDelta = new Vector2(this.Image.GetComponent<RectTransform>().sizeDelta.x, PopupRoot.Instance.GetHeight());

        this.Image.SetTexture(param.imagePath);
    }
}
