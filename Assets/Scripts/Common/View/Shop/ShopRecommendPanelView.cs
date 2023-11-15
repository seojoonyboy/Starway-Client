using System.Collections.Generic;
using Snowballs.Client.Type;
using EnhancedUI.EnhancedScroller;
using UnityEngine;

namespace Snowballs.Client.View
{
    public class ShopRecommendPanelView : ShopSubView, IEnhancedScrollerDelegate
    {

        RecommendCellView.OnGetParamDelegate onGetParamDelegate;
        RecommendCellView.OnClickDelegate onClickDelegate;
        RecommendCellView.OnDetailDelegate onDetailDelegate;

        // 기본 Cell의 너비 값.
        [SerializeField] private float cellHeight;

        // 총 아이템 개수.
        private int maxCount;

        // 보이고 있는 아이템 갯수
        private int activeCount;

        // 스크롤
        [SerializeField] private EnhancedScroller scroller;
        // 스크롤
        public EnhancedScroller Scroller
        {
            get { return this.scroller; }
        }

        // 스크롤에서 생성되어지는 프리팹
        [SerializeField] private EnhancedScrollerCellView recommendCellViewPrefab;

        public class Params
        {
            public RecommendCellView.Params recommendItemParam;
        }
        public enum EVENT
        {
            Recommend,
        }

        public List<RecommendProductType> ProductTypeList;
        
        public void Start()
        {
            this.scroller.Delegate = this;
            this.scroller.ReloadData();
            
            this.scroller.scrollerScrolled += (enhancedScroller, val, position) =>
            {
                if (activeCount == 0)
                {
                    activeCount = this.scroller.EndCellViewIndex;
                }
            };
        }

        public void SetData(List<RecommendProductType> productTypeList, int maxCount, RecommendCellView.OnGetParamDelegate onGetParamDelegate, RecommendCellView.OnClickDelegate onClickDelegate, RecommendCellView.OnDetailDelegate onDetailDelegate)
        {
            ProductTypeList = productTypeList;

            this.maxCount = maxCount;

            this.onGetParamDelegate = onGetParamDelegate;
            this.onClickDelegate = onClickDelegate;
            this.onDetailDelegate = onDetailDelegate;

            this.scroller.ReloadData();
        }

        public void ReSize()
        {
            this.scroller.RefreshActiveCellViews();
        }

        public int GetNumberOfCells(EnhancedScroller scroller)
        {
            return this.maxCount;
        }

        public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
        {
            if (ProductTypeList[dataIndex] == RecommendProductType.Subscription)
            {
                return 376f;
            }
            else if (ProductTypeList[dataIndex] == RecommendProductType.Pass)
            {
                return 333f;
            }
            else if (ProductTypeList[dataIndex] == RecommendProductType.Package)
            {
                return 333f;
            }
            else
            {
                return 120f;
            }
        }

        public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
        {
            RecommendCellView cellView = scroller.GetCellView(recommendCellViewPrefab) as RecommendCellView;

            cellView.name = dataIndex.ToString();
            cellView.dataIndex = dataIndex;
            cellView.cellIndex = cellIndex;
            
            cellView.SetData(this.onGetParamDelegate, onClickDelegate, this.onDetailDelegate,this.activeCount);

            return cellView;
        }
        public void OnClickRecommend(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Recommend, go);
        }

        public override void Refresh()
        {
            base.Refresh();
        }
    }
}
