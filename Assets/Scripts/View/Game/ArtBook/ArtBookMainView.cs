using com.snowballs.SWHJ.type;
using DG.Tweening;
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

        [SerializeField] private GameObject specialButton;
        [SerializeField] private GameObject levelButton;

        [SerializeField] private DOTweenAnimation tween;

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

        public void ClearData()
        {
            this.scroller.ClearAll();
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


        public void ChangeState(MagazineType type)
        {
            if(type == MagazineType.Level)
            {
                this.levelButton.gameObject.SetActive(false);
                this.specialButton.gameObject.SetActive(true);
            }
            else
            {
                this.levelButton.gameObject.SetActive(true);
                this.specialButton.gameObject.SetActive(false);

            }
        }

        public void OnHide()
        {
            this.tween.endValueV3 = new Vector3(-3000f, 0f, 0f);
            this.tween.RewindThenRecreateTweenAndPlay();
        }

    }
}