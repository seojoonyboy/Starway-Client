using com.snowballs.SWHJ.view;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ArtBookEnjoyCellView : EnhancedScrollerCellView
{
    [SerializeField] private RawImage background;

    public delegate Param OnGetParamDelegate(ArtBookEnjoyCellView view, int dataIndex);
    OnGetParamDelegate onGetParamDelegate;

    public enum EVENT
    {
        Item,
    }

    public class Param
    {
        public WWWFile.DownloadPath background;
        public RectTransform trans;
    }
    public override void RefreshCellView()
    {
        if (this.onGetParamDelegate != null)
        {
            var p = this.onGetParamDelegate(this, this.dataIndex);
      
            this.background.SetTexture(p.background, true);
        //    this.background.rectTransform.anchoredPosition = p.trans.anchoredPosition;
       //     this.background.rectTransform.sizeDelta = p.trans.rect.size;
        }
    }

    bool isInstantiate;

    public void SetData(OnGetParamDelegate onGetParamDelegate)
    {
        if (this.isInstantiate)
        {
            this.RefreshCellView();
            return;
        }

        this.onGetParamDelegate = onGetParamDelegate;

        this.isInstantiate = true;
        this.RefreshCellView();

    }
}
