using com.snowballs.SWHJ.view;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace com.snowballs.SWHJ.client.view
{
    public class RewardCellView : EnhancedScrollerCellView
    {
        [SerializeField] private RawImage icon;

        [SerializeField] private TMP_Text rewardTitle;
        [SerializeField] private TMP_Text count;

        [SerializeField] private TMP_Text period;

        public delegate Params OnGetParamDelegate(RewardCellView view, int dataIndex);
        OnGetParamDelegate onGetParamDelegate;

        public class Params
        {
            public WWWFile.DownloadPath iconPath;
            public string rewardTitle;
            public string count;
            public string period;
        }

        public override void RefreshCellView()
        {
            if (this.onGetParamDelegate != null)
            {
                var p = this.onGetParamDelegate(this, this.dataIndex);

                this.icon.SetTexture(p.iconPath, true);

                this.rewardTitle.text = p.rewardTitle;
                this.count.text = p.count;
                this.period.text = p.period;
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
}
