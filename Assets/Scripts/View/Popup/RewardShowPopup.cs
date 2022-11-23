using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.type;
using Snowballs.Network.Dto;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardShowPopup : Popup
{  
    [SerializeField] private RawImage iconImage;


    [SerializeField] private TMP_Text count;

    public new class Params : Popup.Params
    {
        public WWWFile.DownloadPath iconPath;
        public string count;
    }

    public override void OnOpen()
    {
        Params param = (Params)this.paramBuffer;

        base.OnOpen();

        this.iconImage.SetTexture(param.iconPath);
        this.count.text = param.count;
    }
}
