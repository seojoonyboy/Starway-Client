using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace com.snowballs.SWHJ.client.view
{
    public class MyCardMainView : View, IEnhancedScrollerDelegate
    {
        public enum EVENT
        {
            Help,
            OrderShow,
            OrderHide,
            Item,
            ReleaseAll,
            AutoEquip,
            SelectLeaderClose,
            UpdateAsc,
            UpdateDesc,
            GradeAsc,
            GradeDesc,
        }

        public enum OrderType
        {
            UpdateAsc = 1,
            UpdateDesc = 2,
            GradeAsc = 3,
            GradeDesc = 4,
        }


        // 스크롤
        [SerializeField] private EnhancedScroller scroller;

        // 스크롤에서 생성되어지는 프리팹
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

        // 한줄에 아이템 개수.
        [SerializeField] private int numberOfCellsPerRow = 4;

        [SerializeField] private TMP_Text releaseText;
        [SerializeField] private TMP_Text equipText;

        [SerializeField] private GameObject orderList;
        [SerializeField] private TMP_Text order1Text;
        [SerializeField] private TMP_Text order2Text;
        [SerializeField] private TMP_Text order3Text;
        [SerializeField] private TMP_Text order4Text;

        [SerializeField] private TMP_Text orderText;

        [SerializeField] private GameObject buttons;

        [SerializeField] private List <MyCardMainLeaderView> leaderCards;

        [SerializeField] private RectTransform gameObjectRect;
        public List<MyCardMainLeaderView> LeaderCards
        {
            get
            {
                return this.leaderCards;
            }
        }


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

        public void Start()
        {
            this.scroller.Delegate = this;
        }

        public void SetButtonText(string releaseText, string equipText)
        {
            this.releaseText.text = releaseText;
            this.equipText.text = equipText;

            this.order1Text.text = LocaleController.GetSystemLocale(43);
            this.order2Text.text = LocaleController.GetSystemLocale(44);
            this.order3Text.text = LocaleController.GetSystemLocale(45);
            this.order4Text.text = LocaleController.GetSystemLocale(46);
        }

        public void Refresh(List<MyCardMainLeaderView.Param> param)
        {
            // 리더 카드 셋팅.
            for(int i = 0; i < leaderCards.Count; i++)
            {
                this.leaderCards[i].Refresh(param[i]);
            }
        }

        public void SetData(int maxCount, MyCardCellView.OnEventListener eventListener)
        {
            this.maxCount = maxCount;
            this.onEventListener = eventListener;
            this.scroller.ReloadData();

            original = gameObjectRect.offsetMax.y;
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


        public void ShowOrderList()
        {
            this.orderList.SetActive(true);
        }


        public void HideOrderList()
        {
            this.orderList.SetActive(false);
        }

        float original = 0;

        public void SelectLeader()
        {
            this.buttons.gameObject.SetActive(false);
            gameObjectRect.offsetMax = new Vector2(gameObjectRect.offsetMax.x, original + 160f);
        }

        public void Main()
        {
            this.buttons.gameObject.SetActive(true);
            gameObjectRect.offsetMax = new Vector2(gameObjectRect.offsetMax.x, original);
        }


        public void RefreshOderText(OrderType type)
        {
            switch(type)
            {
                case OrderType.UpdateAsc:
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
                    break;
            }
        }

        public void OnShowOrderList(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.OrderShow, go);
        }

        public void OnHideOrderList(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.OrderHide, go);
        }

        public void OnCardOder1(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.UpdateAsc, go);
        }
        public void OnCardOder2(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.UpdateDesc, go);
        }
        public void OnCardOder3(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.GradeAsc, go);
        }
        public void OnCardOder4(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.GradeDesc, go);
        }



        public void OnClickSelectLeaderClose(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.SelectLeaderClose, go);
        }


        public void OnClickReleaseAll(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.ReleaseAll, go);
        }

        public void OnClickAutoEquip(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.AutoEquip, go);
        }

        public void OnClickHelp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Help, go);
        }
    }
}
