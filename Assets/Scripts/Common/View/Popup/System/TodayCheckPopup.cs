using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class TodayCheckPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("카드 뽑기 할때 카드 날짜랑 서버 날짜랑 다를때 호출되는걸로 추정됩니다.. ")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    
    [SerializeField] private Toggle today;
    public Toggle Today
    {
        get
        {
            return this.today;
        }
    }

    public new class Params : Popup.Params
    {
     
    }

    public override void OnOpen()
    {
        Params param = (Params)this.paramBuffer;

        base.OnOpen();
    }


    public void OnToggle(Toggle togle)
    {

    }

}
