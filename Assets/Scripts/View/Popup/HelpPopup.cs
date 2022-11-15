using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.view;
using UnityEngine;
using UnityEngine.UI;

public class HelpPopup : Popup
{

    [SerializeField] private RawImage helpImage;

    public new class Params : Popup.Params
    {
        public WWWFile.DownloadPath helpPath;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;

        this.helpImage.SetTexture(param.helpPath);
        
        GoodsView.Instance.Hide();
    }

    public override void OnTriggerOk()
    {
        base.OnTriggerOk();
        
        GoodsView.Instance.ShowWithScale();
    }

    public override void OnTriggerX()
    {
        base.OnTriggerX();

        GoodsView.Instance.ShowWithScale();
    }
}
