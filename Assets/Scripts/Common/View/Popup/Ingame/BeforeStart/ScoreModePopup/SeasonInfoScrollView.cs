using com.snowballs.SWHJ.Foundation;
using Snowballs.Client.Type;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.view
{
    public class SeasonInfoScrollView : View, IEnhancedScrollerDelegate
    {
        // ��ũ��
        [SerializeField] private EnhancedScroller scroller;

        public EnhancedScroller Scroller
        {
            get
            {
                return this.scroller;
            }
        }

        // ��ũ�ѿ��� �����Ǿ����� ������
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

        [SerializeField] private DecoPackageItemFlickSnap flickSnap;

        public DecoPackageItemFlickSnap FlickSnap
        {
            get
            {
                return this.flickSnap;
            }
        }

        // �⺻ Cell�� �ʺ� ��.
        [SerializeField] private float cellWidth;

        // �� ������ ����.
        private int maxCount;

        private int pageIndex = 0;

        public void Start()
        {
            this.scroller.Delegate = this;
        }

        SeasonInfoCellView.OnGetParamDelegate onGetParamDelegate;

        SeasonInfoCellView.OnClickRewardDelegate onClickRewardDelegate;
        SeasonInfoCellView.OnClickInfoDelegate onClickInfoDelegate;


        public void SetData(int maxCount, float width, SeasonInfoCellView.OnGetParamDelegate onGetParamDelegate, SeasonInfoCellView.OnClickRewardDelegate onClickRewardDelegate, SeasonInfoCellView.OnClickInfoDelegate onClickInfoDelegate, Action<int> CompleteCallback)
        {
            this.cellWidth = width;

            this.maxCount = maxCount;

            this.onGetParamDelegate = onGetParamDelegate;
            this.onClickRewardDelegate = onClickRewardDelegate;
            this.onClickInfoDelegate = onClickInfoDelegate;

            this.flickSnap.PageJumpComplete = (index) =>
            {
                this.pageIndex = index;
                //CheckArrowButton();
                CompleteCallback(this.pageIndex);
            };


        //    this.CompleteCallback = CompleteCallback;

            this.flickSnap.MaxDataElements = this.maxCount;

            this.scroller.ScrollRect.horizontal = false;

         //   this.CheckArrowButton();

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
            return this.cellWidth;
        }

        public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
        {
            SeasonInfoCellView cellView = scroller.GetCellView(cellViewPrefab) as SeasonInfoCellView;

            cellView.name = dataIndex.ToString();
            cellView.dataIndex = dataIndex;
            cellView.cellIndex = cellIndex;

            cellView.SetData(this.onGetParamDelegate, onClickRewardDelegate, onClickInfoDelegate);
            return cellView;
        }

    }
}
