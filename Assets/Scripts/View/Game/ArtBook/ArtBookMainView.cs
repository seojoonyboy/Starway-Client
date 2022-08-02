using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace com.snowballs.SWHJ.client.view
{
    public class ArtBookMainView : View, IEnhancedScrollerDelegate
    {
        public enum EVENT
        {
            Help,
        }

        /// 스크롤
        [SerializeField] private EnhancedScroller scroller;

        public EnhancedScroller Scroller
        {
            get
            {
                return this.scroller;
            }
        }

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

        ArtBookCellView.OnGetParamDelegate onGetParamDelegate;

        ArtBookCellView.OnClickDelegate onClickDelegate;
        public override void Refresh()
        {
            scroller.Delegate = this;
        }

        public void SetData(int maxCount, float width, ArtBookCellView.OnGetParamDelegate onGetParamDelegate, ArtBookCellView.OnClickDelegate onClickDelegate)
        {
            this.cellHeight = width;

            this.maxCount = maxCount;

            this.onGetParamDelegate = onGetParamDelegate;
            this.onClickDelegate = onClickDelegate;

            this.scroller.ReloadData();
        }

        public int GetNumberOfCells(EnhancedScroller scroller)
        {
            return this.maxCount;
        }

        public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
        {
            return this.cellHeight;
        }

        public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
        {
            ArtBookCellView cellView = scroller.GetCellView(cellViewPrefab) as ArtBookCellView;

            cellView.name = dataIndex.ToString();
            cellView.dataIndex = dataIndex;
            cellView.cellIndex = cellIndex;

            cellView.SetData(this.onGetParamDelegate, onClickDelegate);
            return cellView;
        }

        public void OnClickHelp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Help, go);
        }

    }
}