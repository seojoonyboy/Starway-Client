using com.snowballs.SWHJ.Foundation;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class ScoreModeThemeCellView : EnhancedScrollerCellView
    {
        List<MyCardRowCellView> rowCellViews;

        [SerializeField] private MyCardRowCellView temp;

        [SerializeField] private GameObject background;

        [SerializeField] private TMP_Text themeTitle;

      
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

        public delegate ScoreModeThemeCellView.Params OnEventListener(ScoreModeThemeCellView cellView, int cellIndex, int dataIndex);
        OnEventListener onEventListener;

        public delegate int GetThemeCardCount(int dataIndex);
        GetThemeCardCount getThemeCardCount;

        public class Params
        {
            public string themeTitle;
            public List<MyCardRowCellView.Params> items;

            public void Dispose()
            {

            }
        }
        public void Start()
        {
        
        }
        public override void RefreshCellView()
        {
            if (this.onEventListener != null)
            {
                this.themeTitle.text = this.onEventListener(this, this.cellIndex, this.dataIndex).themeTitle;

                for (var i = 0; i < rowCellViews.Count; i++)
                {
                    rowCellViews[i].gameObject.name = (i).ToString();

                    if (i < getThemeCardCount(dataIndex))
                    {
                        rowCellViews[i].gameObject.SetActive(true);
                        rowCellViews[i].refresh(this.onEventListener(this, this.cellIndex, this.dataIndex).items[i]);
                    }
                    else
                    {
                        rowCellViews[i].gameObject.SetActive(false);
                    }
                }
            }
        }

        public void SetData(OnEventListener handler, GetThemeCardCount getThemeCardCount, int di, int artistCount, Action<MyCardRowCellView> callback = null)
        {
            this.di = di;
            this.onEventListener = handler;
            this.getThemeCardCount = getThemeCardCount;

            if (rowCellViews == null)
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
