using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace com.snowballs.SWHJ.client.view
{
    public class MyCardCardBookMainView : View, IEnhancedScrollerDelegate
    {
        public enum EVENT
        {
            Item,

            Sort,
            Filter,
            Order,
        }

        /*public enum OrderType
        {
            Acquired = 1,
            Update = 2,
            Grade = 3,
            Level = 4,
            BattleModeScore = 5,
        }*/


        // 스크롤
        [SerializeField] private EnhancedScroller scroller;

        // 스크롤에서 생성되어지는 프리팹
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

        // 한줄에 아이템 개수.
        [SerializeField] private int numberOfCellsPerRow = 4;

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

        MyCardCellView.OnEventListener onEventListener;

        // 스위치 토글
        [SerializeField] private SwitchToggle switchToggle;

        bool isToggleInit = false;

        public void Start()
        {
            this.scroller.Delegate = this;
        }


        public void SetData(int maxCount, OrderType type, MyCardCellView.OnEventListener eventListener)
        {
            if (!this.isToggleInit)
            {
                if (type == OrderType.Desc)
                {
                    this.switchToggle.RefreshToggle(false, true);
                }
                else
                {
                    this.switchToggle.RefreshToggle(true, true);
                }
                this.isToggleInit = true;
            }

            this.maxCount = maxCount;
            this.onEventListener = eventListener;
            this.scroller.ReloadData();
        }
        public void ReloadData()
        {
            this.scroller.ReloadData();
        }

        public void RefreshScroll()
        {
            this.scroller.RefreshActiveCellViews();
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
            MyCardCellView cellView = scroller.GetCellView(cellViewPrefab) as MyCardCellView;

            // data index of the first sub cell
            var di = dataIndex * this.numberOfCellsPerRow;

            cellView.name = "Cell " + (di).ToString() + " to " + ((di) + this.numberOfCellsPerRow - 1).ToString();
            cellView.dataIndex = dataIndex;
            cellView.cellIndex = cellIndex;

            // pass in a reference to our data set with the offset for this cell
            cellView.SetData(this.onEventListener, di, (rowCellView) =>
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

        public void RefreshOderText(OrderType type)
        {
            switch(type)
            {
                /*case OrderType.UpdateAsc:
                    this.orderText.text = LocaleController.GetSystemLocale(43);
                    break;

                case OrderType.UpdateDesc:
                    this.orderText.text = LocaleController.GetSystemLocale(44);
                    break;

                case OrderType.GradeAsc:
                    this.orderText.text = LocaleController.GetSystemLocale(45);
                    break;

                case OrderType.GradeDesc:
                    this.orderText.text = LocaleController.GetSystemLocale(46);
                    break;*/
            }
        }

        public void OnItem(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Item, go);
        }

        public void OnCardBookFilter(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Filter, go);
        }

        public void OnCardBookSort(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Sort, go);
        }

        public void OnCardBookOder(SwitchToggle go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Order, go);
        }
    }
}
