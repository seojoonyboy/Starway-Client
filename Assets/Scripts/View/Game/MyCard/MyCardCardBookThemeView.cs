using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace com.snowballs.SWHJ.client.view
{
    public class MyCardCardBookThemeView : View, IEnhancedScrollerDelegate
    {
        public enum EVENT
        {
            Item,

            Sort,
            Filter,
        }

        // 스크롤
        [SerializeField] private EnhancedScroller scroller;

        // 스크롤에서 생성되어지는 프리팹
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

        // 기본 Cell의 높이 값.
        [SerializeField] private float cellHeight;

        public float CellHeight
        {
            get
            {
                return this.cellHeight;
            }
        }


        // 총 아이템 개수.
        private int maxCount;

        // 총 아티스트 수.
        private int artistCount;

        MyCardThemeCellView.OnEventListener onEventListener;

        public void Start()
        {
            this.scroller.Delegate = this;
        }


        public void SetData(int maxCount, int artistCount, MyCardThemeCellView.OnEventListener eventListener)
        {
            this.maxCount = maxCount;
            this.artistCount = artistCount;
            this.onEventListener = eventListener;
            this.scroller.ReloadData();
        }


        public void RefreshScroll()
        {
            this.scroller.RefreshActiveCellViews();
        }

        public int GetNumberOfCells(EnhancedScroller scroller)
        {
            return Mathf.CeilToInt((float)maxCount / (float)artistCount);
        }

        public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
        {
            return this.cellHeight;
        }

        public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
        {
            MyCardThemeCellView cellView = scroller.GetCellView(cellViewPrefab) as MyCardThemeCellView;

            var di = dataIndex * this.artistCount;

            cellView.name = "Cell " + (di).ToString() + " to " + ((di) + this.artistCount - 1).ToString();
            cellView.dataIndex = dataIndex;
            cellView.cellIndex = cellIndex;

            // pass in a reference to our data set with the offset for this cell
            cellView.SetData(this.onEventListener, di, artistCount, (rowCellView) =>
            {
                rowCellView.BindEvent(MyCardRowCellView.EVENT.Item, (evt, arg) =>
                {
                    CommonProcessController.PlayButtonSound();
                    this.DoEvent(EVENT.Item, arg);
                });
            });

            // return the cell to the scroller
            return cellView;
        }

     
        public void OnItem(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Item, go);
        }

        public void OnMyCardSort(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Sort, go);
        }

        public void OnMyCardFilter(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Filter, go);
        }
    }
}
