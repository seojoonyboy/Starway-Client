using com.snowballs.SWHJ.client.view;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace com.snowballs.SWHJ.view
{
    public class SelectCardScrollView : View, IEnhancedScrollerDelegate
    {
        // 스크롤
        [SerializeField] private EnhancedScroller scroller;

        public EnhancedScroller Scroller
        {
            get
            {
                return scroller;
            }
        }

        // 스크롤에서 생성되어지는 프리팹
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

        // 기본 Cell의 높이 값.
        [SerializeField] private float cellWidth;

        [SerializeField] private SelectCardFlickSnap flickSnap;

        [SerializeField] private GameObject dotParent;
        [SerializeField] private GameObject dot;


    
        bool isTween = false;
        
        int pageIndex = 0;
        public int PageIndex => this.pageIndex;
        
        List<DotView> dots = new List<DotView>();





        // 총 아이템 개수.
        private int maxCount;

        public float CellWidth
        {
            get
            {
                return this.cellWidth;
            }
        }

        SelectCardScrollCellView.OnGetParamDelegate onGetParamDelegate;
        SelectCardScrollCellView.OnClickRewardDelegate onClickRewardDelegate;

        public override void Refresh()
        {
            scroller.Delegate = this;
        }

        Action<int> CompleteCallback;

        public void SetData(int maxCount, float width , SelectCardScrollCellView.OnGetParamDelegate onGetParamDelegate, SelectCardScrollCellView.OnClickRewardDelegate onClickRewardDelegate, Action<int> CompleteCallback)
        {
            this.cellWidth = width;

            this.flickSnap.MaxDataElements = this.maxCount = maxCount;
            this.flickSnap.PageJumpComplete = (index) =>
            {
                if (this.pageIndex != index)
                {
                    //Debug.Log("!!!!!!");
                }
                
                this.pageIndex = index;
                this.RefreshDot();

                CompleteCallback(this.pageIndex);
            };

            this.onGetParamDelegate = onGetParamDelegate;
            this.onClickRewardDelegate = onClickRewardDelegate;

            this.CompleteCallback = CompleteCallback;

            this.scroller.ReloadData();

            this.scroller.ScrollRect.horizontal = false;

            this.SetDot();
            this.RefreshDot();
        }

        public void SetDot()
        {
            for (int i = 0; i < this.maxCount; i++)
            {
                var go = (GameObject)Instantiate(this.dot);
                go.transform.SetParent(this.dotParent.transform);
                go.transform.name = i.ToString();
                go.transform.localPosition = new Vector3(0, 0, 0);
                go.transform.localScale = Vector3.one;

                dots.Add(go.GetComponent<DotView>());
            }
        }

        public void RefreshDot()
        {
            for (int i = 0; i < this.dots.Count; i++)
            {
                this.dots[i].RefreshDot(this.pageIndex == i);
            }
        }


   

        public enum EVENT
        {

        }
        public int GetNumberOfCells(EnhancedScroller scroller)
        {
            return this.maxCount;
        }

        public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
        {
            return this.cellWidth;
        }

        public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
        {
            SelectCardScrollCellView cellView = scroller.GetCellView(cellViewPrefab) as SelectCardScrollCellView;

            cellView.name = dataIndex.ToString();
            cellView.dataIndex = dataIndex;
            cellView.cellIndex = cellIndex;

            cellView.SetData(this.onGetParamDelegate, this.onClickRewardDelegate);
            return cellView;
        }


        public void OnLeft()
        {
            if (this.isTween)
                return;

            this.pageIndex = this.pageIndex - 1;

            if (this.pageIndex < 0)
            {
                this.pageIndex = this.maxCount - 1;
            }

            this.isTween = true;
            this.scroller.JumpToDataIndex(this.pageIndex, 0, 0, false, EnhancedScroller.TweenType.easeInQuad, 0.3f, loopJumpDirection : EnhancedScroller.LoopJumpDirectionEnum.Up, jumpComplete: ()=>
            {
                StartCoroutine(ScorllEnd());
            });
            CommonProcessController.PlayButtonSound();
            CompleteCallback(this.pageIndex);
            this.RefreshDot();
        }

        IEnumerator ScorllEnd()
        {
            yield return new WaitForSeconds(0.1f);
            this.isTween = false;
        }

        public void OnRight()
        {
            if (this.isTween)
                return;

            this.pageIndex = this.pageIndex + 1;

            if (this.pageIndex > this.maxCount - 1)
            {
                this.pageIndex = 0;
            }

            this.isTween = true;
            this.scroller.JumpToDataIndex(this.pageIndex, 0, 0, false, EnhancedScroller.TweenType.easeInQuad, 0.3f, loopJumpDirection: EnhancedScroller.LoopJumpDirectionEnum.Down, jumpComplete: () =>
            {
                StartCoroutine(ScorllEnd());
            });
            CommonProcessController.PlayButtonSound();
            CompleteCallback(this.pageIndex);
            this.RefreshDot();
        }
    }
}
