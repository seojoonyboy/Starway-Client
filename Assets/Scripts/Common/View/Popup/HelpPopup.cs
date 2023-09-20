using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.view;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class HelpPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("? 버튼 클릭시 나타나는 도움말의 공통적으로 사용됩니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    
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
    }
}
