using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EnhancedUI.EnhancedScroller;
using TMPro;

public class GoldBundleItemView : EnhancedScrollerCellView
{
    [SerializeField] private TextMeshProUGUI costText;
    
    // Start is called before the first frame update
    public void SetData(GoldBundleBuyPopup.Item data)
    {
        this.costText.text = data.costText;
    }
}
