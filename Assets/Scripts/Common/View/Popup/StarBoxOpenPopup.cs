using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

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
    
    [SerializeField] private TMP_Text countText;


    public new class Params : Popup.Params
    {
      
    }

    public override void OnOpen()
    {
        Params param = (Params)this.paramBuffer;

        base.OnOpen();

    }


    public void OnClickOpenOne()
    {
        SBDebug.Log("OnClickOpenOne : 1");
    }

    public void OnClickOpenTen()
    {
        SBDebug.Log("OnClickOpenTen : 10");
    }

}
