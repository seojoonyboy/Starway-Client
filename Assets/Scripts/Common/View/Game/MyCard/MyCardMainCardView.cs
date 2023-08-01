using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class MyCardMainCardView : View, IEnhancedScrollerDelegate
    {
        public enum EVENT
        {
            Item,

            Sort,
            Filter,
            Order,

            SelectCard,
        }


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


        [SerializeField] private Image filterImage;
        [SerializeField] private SpriteMulti filterSprites;


        [SerializeField] private TMP_Text filterText;
        [SerializeField] private TMP_Text sortText;
        [SerializeField] private TMP_Text cardbookText;
        [SerializeField] private TMP_Text decoText;

        [SerializeField] private GameObject noneCard;


        [SerializeField] private GameObject switchButtonUpOn;
        [SerializeField] private GameObject switchButtonDownOn;

        [SerializeField] private GameObject switchButtonUpOff;
        [SerializeField] private GameObject switchButtonDownOff;


        public void Start()
        {
            this.scroller.Delegate = this;
            this.filterText.text = LocaleController.GetSystemLocale(144);

            if (this.cardbookText != null)
            {
                this.cardbookText.text = LocaleController.GetSystemLocale(140);
            }

            if (this.decoText != null)
            {
                this.decoText.text = LocaleController.GetSystemLocale(141);
            }
        }

        public void SetAlignGameObject(OrderType type)
        {
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                    //SetSwtchButton(type);
                    SetSwitchToggle(type);
                    break;
                default:
                    SetSwitchToggle(type);
                    break;
            }
        }

        public void SetSwitchToggle(OrderType type)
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
        }

        public void SetSwtchButton(OrderType type)
        {
            if(type == OrderType.Desc)
            {
                this.switchButtonUpOn.SetActive(true);
                this.switchButtonDownOn.SetActive(false);

                this.switchButtonUpOff.SetActive(false);
                this.switchButtonDownOff.SetActive(true);
            }
            else
            {
                this.switchButtonUpOn.SetActive(false);
                this.switchButtonDownOn.SetActive(true);

                this.switchButtonUpOff.SetActive(true);
                this.switchButtonDownOff.SetActive(false);

            }
        }


        public void SetData(int maxCount, OrderType type, MyCardCellView.OnEventListener eventListener)
        {
            this.SetAlignGameObject(type);

            this.maxCount = maxCount;

            if(maxCount == 0)
            {
                this.noneCard.gameObject.SetActive(true);
            }
            else
            {
                this.noneCard.gameObject.SetActive(false);
            }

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

        public void RefreshFilterIcon(bool isFilterSelected)
        {
            if(isFilterSelected)
            {
                filterImage.sprite = filterSprites.GetSprite(1);
            }
            else
            {
                filterImage.sprite = filterSprites.GetSprite(0);
            }     
        }

        public void RefreshSortText(string text)
        {
            this.sortText.text = text;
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

        public void OnMyCardOrder(SwitchToggle go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Order, go);
        }

        public void OnSelectCard(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.SelectCard, go);
        }
    }
}
