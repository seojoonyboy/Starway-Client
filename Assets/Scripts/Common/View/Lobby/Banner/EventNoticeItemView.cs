using System.Collections;
using System.Collections.Generic;
using EnhancedUI.EnhancedScroller;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EventNoticeItemView : EnhancedScrollerCellView
{
    [SerializeField] private RawImage bannerImage;

    public delegate Params OnGetParamDelegate(EventNoticeItemView view, int dataIndex);
    OnGetParamDelegate onGetParamDelegate;


    public delegate void OnClickDelegate(EventNoticeItemView view, int dataIndex);
    OnClickDelegate onClickDelegate;

    public class Params
    {
        public WWWFile.DownloadPath itemPath;
    }
    public override void RefreshCellView()
    {
        if (this.onGetParamDelegate != null)
        {
            var p = this.onGetParamDelegate(this, this.dataIndex);

            this.bannerImage.SetTexture(p.itemPath, true);
        }
    }

    bool isInstantiate;

    public void SetData(OnGetParamDelegate onGetParamDelegate, OnClickDelegate onClickDelegate)
    {
        if (this.isInstantiate)
        {
            this.RefreshCellView();
            return;
        }

        this.onGetParamDelegate = onGetParamDelegate;
        this.onClickDelegate = onClickDelegate;

        this.isInstantiate = true;
        this.RefreshCellView();
    }

    public void OnClickItem(GameObject go)
    {
        if (this.onClickDelegate != null)
        {
            CommonProcessController.PlayButtonSound();
            this.onClickDelegate(this, this.dataIndex);
        }
    }
}
