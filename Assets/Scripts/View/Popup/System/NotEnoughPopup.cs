using UnityEngine;
using UnityEngine.UI;

public class NotEnoughPopup : Popup
{  
    [SerializeField] private RawImage iconImage;

    public new class Params : Popup.Params
    {
        public WWWFile.DownloadPath iconPath;
    }

    public override void OnOpen()
    {
        Params param = (Params)this.paramBuffer;

        base.OnOpen();

        this.iconImage.SetTexture(param.iconPath);
    }
}
