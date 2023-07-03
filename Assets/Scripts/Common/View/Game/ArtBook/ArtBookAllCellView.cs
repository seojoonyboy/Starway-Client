using EnhancedUI.EnhancedScroller;
using System;
using UnityEngine;

namespace com.snowballs.SWHJ.client.view
{
    public class ArtBookAllCellView : EnhancedScrollerCellView
    {
        [SerializeField] private ArtBookAllRowCellView[] rowCellViews;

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

        public delegate ArtBookAllRowCellView.Params OnEventListener(ArtBookAllCellView cellView, ArtBookAllRowCellView view, int cellIndex, int dataIndex);
        OnEventListener onEventListener;

        public class Param
        {
            public void Dispose()
            {

            }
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

        public void SetData(OnEventListener handler, int di, Action<ArtBookAllRowCellView> callback = null)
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
