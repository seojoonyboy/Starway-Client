using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.view;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GachaEventRewardCellView : EnhancedScrollerCellView
{
    [SerializeField] private TMP_Text index;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text desc;

  //  [SerializeField] private Button receiveButton;

    public delegate Param OnGetParamDelegate(GachaEventRewardCellView view, int dataIndex);
    OnGetParamDelegate onGetParamDelegate;

    public delegate void OnClickReceiveDelegate(GachaEventRewardCellView view, int dataIndex);
    OnClickReceiveDelegate onClickReceiveDelegate;

    bool isInstantiate;

    public enum ViewType
    {
        NotReceive,
        Receive,
    }

    public class Param
    {
        public string index;

        public string title;
        public string desc;

        public ViewType viewType;
    }
    public override void RefreshCellView()
    {
        if (this.onGetParamDelegate != null)
        {
            var p = this.onGetParamDelegate(this, this.dataIndex);

            this.index.text = p.index;

            this.title.text = p.title;
            this.desc.text = p.desc;

          //  this.receiveButton.interactable = (p.viewType == ViewType.Receive) ? true : false;
        }
    }

    public void SetData(OnGetParamDelegate onGetParamDelegate, OnClickReceiveDelegate onClickReceiveDelegate)
    {
        if (this.isInstantiate)
        {
            this.RefreshCellView();
            return;
        }

        this.onGetParamDelegate = onGetParamDelegate;
        this.onClickReceiveDelegate = onClickReceiveDelegate;

        this.isInstantiate = true;
        this.RefreshCellView();
    }

    public void OnReceive(GameObject go)
    {
        if (this.onClickReceiveDelegate != null)
        {
            CommonProcessController.PlayButtonSound();
            this.onClickReceiveDelegate(this, this.dataIndex);
        }
    }
}
