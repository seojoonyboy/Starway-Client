using System;
using System.Collections.Generic;
using UnityEngine;

using EnhancedUI.EnhancedScroller;

namespace Snowballs.Client.View.MyCard
{
    public class MyCardBorderCellView : EnhancedScrollerCellView
    {
        [SerializeField] private List<MyCardBorderRowCellView> myCardBorderRowCellViews;

        int num;

        public int Num => this.num;

        // BindEvent 한번만 해줘야해서 해줬는지 안했는지 판별하는 변수.
        bool isBindEvent;

        private int equipNum;

        public delegate MyCardBorderRowCellView.Params OnEventListener(MyCardBorderCellView cellView, MyCardBorderRowCellView view, int cellIndex, int dataIndex);

        OnEventListener onEventListener;

        public void RefreshCellView()
        {
            if (this.onEventListener != null)
            {
                for (var i = 0; i < this.myCardBorderRowCellViews.Count; i++)
                {
                    this.myCardBorderRowCellViews[i].gameObject.name = (this.num + i).ToString();
                    this.myCardBorderRowCellViews[i].Refresh(this.onEventListener(this, this.myCardBorderRowCellViews[i], this.dataIndex, i),this.equipNum);
                }
            }
        }

        public void SetData(OnEventListener handler, int di, int equipCode, Action<MyCardBorderRowCellView> callback = null)
        {
            this.num = di;
            this.onEventListener = handler;
            this.equipNum = equipCode;

            this.RefreshCellView();

            if (!this.isBindEvent)
            {
                for (var i = 0; i < this.myCardBorderRowCellViews.Count; i++)
                {
                    if (callback != null)
                        callback(this.myCardBorderRowCellViews[i]);
                }

                this.isBindEvent = true;
            }
        }
    }
}
