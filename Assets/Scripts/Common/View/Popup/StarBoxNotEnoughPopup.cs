using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StarBoxNotEnoughPopup : Popup
{  
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("퍼즐 로비에서 열쇠가 없을때 스타박스를 눌렀을 때 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    
    [SerializeField] private TMP_Text countText;
    [SerializeField] private Image gauge;

    public new class Params : Popup.Params
    {
        public string countText;
        public float gaugeValue;
    }

    public override void OnOpen()
    {
        Params param = (Params)this.paramBuffer;

        base.OnOpen();


        this.countText.text = param.countText;
        this.gauge.fillAmount = param.gaugeValue;
    }
}
