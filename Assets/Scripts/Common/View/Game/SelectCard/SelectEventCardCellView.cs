using EnhancedUI.EnhancedScroller;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.snowballs.SWHJ.client.view
{
    public class SelectEventCardCellView : EnhancedScrollerCellView
    {
        [SerializeField] private SelectEventCardRowCellView[] rowCellViews;

        // 해당 맨앞 아이템의 dataIndex. 한줄에 4개면 0,4,8,12... 로 늘어나간다.
        int di;

        public int Di
        {
            get
            {
                return this.di;
            }
        }

        // BindEvent 한번만 해줘야해서 해줬는지 안했는지 판별하는 변수.
        bool isBindEvent = false;

        public delegate SelectEventCardRowCellView.Params OnEventListener(SelectEventCardCellView cellView, SelectEventCardRowCellView view, int cellIndex, int dataIndex);
        OnEventListener onEventListener;

        public class Params
        {
            public List<SelectEventCardCellView.Params> items; 
        }

        public override void RefreshCellView()
        {
            if (this.onEventListener != null)
            {
                for (var i = 0; i < rowCellViews.Length; i++)
                {
                    rowCellViews[i].gameObject.name = (di + i).ToString();
                    rowCellViews[i].refresh(this.onEventListener(this, rowCellViews[i], this.dataIndex, i));
                }
            }
        }

        public void SetData(OnEventListener handler, int di, Action<SelectEventCardRowCellView> callback = null)
        {
            this.di = di;
            this.onEventListener = handler;

            this.RefreshCellView();

            if (!this.isBindEvent)
            {
                for (var i = 0; i < rowCellViews.Length; i++)
                {
                    if (callback != null)
                        callback(rowCellViews[i]);
                }

                this.isBindEvent = true;
            }
        }
    }
}
