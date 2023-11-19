using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class StarBoxOpenPopup : Popup
{  
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("퍼즐 로비에서 열쇠가 있는 상황에서 스타박스를 눌렀을 때 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion


    [SerializeField] private Button tenButton;    
    [SerializeField] private TMP_Text oneText;
    [SerializeField] private TMP_Text tenText;

    public new class Params : Popup.Params
    {
        public string oneOpenText;
        public string tenOpenText;

        public Action<Popup> onOneOpenDelegate;
        public Action<Popup> onTenOpenDelegate;

        public bool isTenOpenAvaliable;
    }

    public override void OnOpen()
    {
        Params param = (Params)this.paramBuffer;

        base.OnOpen();

        this.oneText.text = param.oneOpenText;
        this.tenText.text = param.tenOpenText;

        tenButton.interactable = param.isTenOpenAvaliable;
    }


    public void OnClickOpenOne()
    {
        SBDebug.Log("OnClickOpenOne : 1");

        Params param = (Params)this.paramBuffer;

        param.onOneOpenDelegate(this);
    }

    public void OnClickOpenTen()
    {
        SBDebug.Log("OnClickOpenTen : 10");

        Params param = (Params)this.paramBuffer;

        param.onTenOpenDelegate(this);
    }

}
