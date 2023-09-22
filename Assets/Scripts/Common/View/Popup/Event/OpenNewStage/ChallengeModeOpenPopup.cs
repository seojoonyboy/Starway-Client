using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class ChallengeModeOpenPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("스타웨이 모드를 들어갔을때 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    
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
