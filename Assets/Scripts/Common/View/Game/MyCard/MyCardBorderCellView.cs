using System;
using System.Collections.Generic;
using EnhancedUI.EnhancedScroller;
using UnityEngine;

namespace Snowballs.Client.View.MyCard
{
    public class MyCardBorderCellView : EnhancedScrollerCellView
    {
        [SerializeField] private List<MyCardBorderRowCellView> myCardBorderRowCellViews;

        int num;

        public int Num
        {
            get { return this.num; }
        }

        // BindEvent 한번만 해줘야해서 해줬는지 안했는지 판별하는 변수.
        bool isBindEvent = false;

        public delegate MyCardBorderRowCellView.Params OnEventListener(MyCardBorderCellView cellView, MyCardBorderRowCellView view, int cellIndex, int dataIndex);

        OnEventListener onEventListener;

        public void RefreshCellView(int selectNum)
        {
            if (this.onEventListener != null)
            {
                for (var i = 0; i < myCardBorderRowCellViews.Count; i++)
                {
                    myCardBorderRowCellViews[i].gameObject.name = (this.num + i).ToString();
                    myCardBorderRowCellViews[i].Refresh(this.onEventListener(this, myCardBorderRowCellViews[i], this.dataIndex, i), selectNum);
                }
            }
        }

        public void SetData(OnEventListener handler, int di, int selectNum, Action<MyCardBorderRowCellView> callback = null)
        {
            this.num = di;
            this.onEventListener = handler;

            this.RefreshCellView(selectNum);

            if (!this.isBindEvent)
            {
                for (var i = 0; i < myCardBorderRowCellViews.Count; i++)
                {
                    if (callback != null)
                        callback(myCardBorderRowCellViews[i]);
                }

                this.isBindEvent = true;
            }
        }
    }
}
