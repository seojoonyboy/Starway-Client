using NaughtyAttributes;
using TMPro;
using UnityEngine;

public class DebugErrorPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("오류가 발생했을때 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    
    [SerializeField] private TextMeshProUGUI debugHeaderText;
    [SerializeField] private TextMeshProUGUI debugContext;
    
    [SerializeField] private RectTransform debugContextRect;
    
    public new class Params : Popup.Params
    {
        public string debugHeaderText;
        public string debugContext;
    }
    
    public override void OnOpen()
    {
        base.OnOpen(); 
        
        DebugErrorPopup.Params pB = (DebugErrorPopup.Params)this.paramBuffer;
        this.debugHeaderText.text = pB.debugHeaderText;
        this.debugContext.text = pB.debugContext;

        this.debugContextRect.sizeDelta = new Vector2(
            this.debugContext.preferredWidth, 
            this.debugContext.preferredHeight
        );
    }
}
