using EnhancedUI.EnhancedScroller;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.snowballs.SWHJ.client.view
{
    public class MyCardThemeCellView : EnhancedScrollerCellView
    {
        List<MyCardRowCellView> rowCellViews;

        [SerializeField] private MyCardRowCellView temp;

        [SerializeField] private GameObject background;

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

        public delegate MyCardRowCellView.Params OnEventListener(MyCardThemeCellView cellView, MyCardRowCellView view, int cellIndex, int dataIndex);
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
                for (var i = 0; i < rowCellViews.Count; i++)
                {
                    rowCellViews[i].gameObject.name = (di + i).ToString();
                    rowCellViews[i].refresh(this.onEventListener(this, rowCellViews[i], this.dataIndex, i));
                }
            }
        }

        public void SetData(OnEventListener handler, int di, int artistCount, Action<MyCardRowCellView> callback = null)
        {
            this.di = di;
            this.onEventListener = handler;

            if(rowCellViews == null)
            {
                rowCellViews = new List<MyCardRowCellView>();

                for (int i = 0; i < artistCount; i++)
                {
                    var go = Instantiate(temp.gameObject);
                    go.transform.gameObject.SetActive(true);
                    go.transform.SetParent(background.transform);
                    go.transform.localPosition = Vector3.zero;
                    go.transform.localRotation = Quaternion.identity;
                    go.transform.localScale = new Vector3(0.65f, 0.65f, 0.65f);

                    rowCellViews.Add(go.GetComponent<MyCardRowCellView>());
                }
            }

            this.RefreshCellView();

            if (!this.isBindEvent)
            {
                for (var i = 0; i < rowCellViews.Count; i++)
                {
                    if (callback != null)
                        callback(rowCellViews[i]);
                }

                this.isBindEvent = true;
            }
        }
    }
}
