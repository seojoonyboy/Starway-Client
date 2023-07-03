using TMPro;
using UnityEngine;

public class DebugErrorPopup : Popup
{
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
