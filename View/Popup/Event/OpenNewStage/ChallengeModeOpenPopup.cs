using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChallengeModeOpenPopup : Popup
{
    [SerializeField] private RawImage mainImage;
    
    public new class Params : Popup.Params
    {
        public Texture2D texture;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();
        
        Params param = this.paramBuffer as Params;
        mainImage.texture = param.texture;
    }
}
