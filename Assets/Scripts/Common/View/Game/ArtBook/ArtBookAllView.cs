using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace com.snowballs.SWHJ.client.view
{
    public class ArtBookAllView : View, IEnhancedScrollerDelegate
    {
        public enum EVENT
        {
            Back,
            Close,
            Item,
        }
        public class Params
        {
            public MagazineType type;
            public string progressText;
            public string title;
            public string desc;
        }

        /// 스크롤
        [SerializeField] private EnhancedScroller scroller;


        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text desc;

        [SerializeField] private GameObject progress;
        [SerializeField] private TMP_Text progressText;

        public EnhancedScroller Scroller
        {
            get
            {
                return this.scroller;
            }
        }

        // 스크롤에서 생성되어지는 프리팹
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

        // 한줄에 아이템 개수.
        [SerializeField] private int numberOfCellsPerRow = 3;

        public int NumberOfCellsPerRow
        {
            get
            {
                return this.numberOfCellsPerRow;
            }
        }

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

        ArtBookAllCellView.OnEventListener onEventListener;

        //ArtBookAllCellView.OnClickDelegate onClickDelegate;


        public void RefreshAllPictureView(Params param)
        {
            this.title.text = param.title;
            this.desc.text = param.desc;

            if(param.type == MagazineType.Level)
            {
                this.progress.gameObject.SetActive(false);
            }
            else
            {
                this.progress.gameObject.SetActive(true);
                this.progressText.text = param.progressText;
            }
        }


        public override void Refresh()
        {
            scroller.Delegate = this;
        }

        public void SetData(int maxCount, float width, ArtBookAllCellView.OnEventListener onEventListener)
        {
            this.cellHeight = width;

            this.maxCount = maxCount;

            this.onEventListener = onEventListener;

            this.scroller.ReloadData();
        }

        public int GetNumberOfCells(EnhancedScroller scroller)
        {
            return Mathf.CeilToInt((float)maxCount / (float)numberOfCellsPerRow);
        }

        public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
        {
            return this.cellHeight;
        }

        public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
        {
            ArtBookAllCellView cellView = scroller.GetCellView(cellViewPrefab) as ArtBookAllCellView;

            var di = dataIndex * this.numberOfCellsPerRow;

            cellView.name = "Cell " + (di).ToString() + " to " + ((di) + this.numberOfCellsPerRow - 1).ToString();
            cellView.dataIndex = dataIndex;
            cellView.cellIndex = cellIndex;

            cellView.SetData(this.onEventListener, di, (rowCellView) =>
            {
                rowCellView.BindEvent(ArtBookAllRowCellView.EVENT.Item, (evt, arg) =>
                {
                    CommonProcessController.PlayButtonSound();
                    this.DoEvent(EVENT.Item, arg);
                });
            });
            return cellView;
        }


        public void OnClickBack(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Back, go);
        }

        public void OnClickClose(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Close, go);
        }
    }
}