using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ThemeRewardPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("이벤트 보상에서 명함을 획득 할 때 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    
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
