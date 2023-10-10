using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Snowballs.Client.Controller.IdCard;

using EnhancedUI.EnhancedScroller;
using NaughtyAttributes;

namespace Snowballs.Client.View.IdCard
{
    public class IdCardPopup : Popup, IEnhancedScrollerDelegate
    {
        private const int numberOfCellsPerRow = 2;

        #region Info

        [Space(10)]
        [Header("팝업 설명")]
        [Space(10)]
        [InfoBox("로비-> 내정보 -> 명함 오른쪽 아이콘 클릭 // 명함 관리 팝업입니다.")]
        [HorizontalLine(color: EColor.Red)]
        [Header("특이 사항")]
        [Space(10)]
        [InfoBox("IdCardCellView,IdCardSlot을 사용합니다.", EInfoBoxType.Warning)]
        [HorizontalLine(color: EColor.Blue)]
        [Space(20)]

        #endregion

        [Header("Icon")]
        [SerializeField]
        private GameObject filterCheck;

        [SerializeField] private GameObject filterPlus;
        [SerializeField] private GameObject shadowImage;

        [Header("EnhancedScroll")] [SerializeField]
        private EnhancedScroller scroller;

        public EnhancedScroller Scroller => this.scroller;

        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

        [SerializeField] private int maxCurrentCell;
        [SerializeField] private double maxRectPerCell;

        public enum EVENT
        {
            ClickFilter,
        }

        public override void OnOpen()
        {
            this.scroller.Delegate = this;

            base.OnOpen();
            StartCoroutine(WaitEnhancedScroll());
        }

        private IEnumerator WaitEnhancedScroll()
        {
            // EnhancedScroller이 만들어 지고 나서 EndDataIndex를 가져오기 위해
            yield return null;
            this.maxCurrentCell = (this.scroller.EndDataIndex + 1) * IdCardPopup.numberOfCellsPerRow;
            this.maxRectPerCell = (System.Math.Truncate(this.scroller.ScrollRectSize / 260)) * IdCardPopup.numberOfCellsPerRow;
            SetShadow(IdCardController.Instance().data);
        }

        public int GetNumberOfCells(EnhancedScroller scroller) =>
            Mathf.CeilToInt(IdCardController.Instance().data.Count / (float)IdCardPopup.numberOfCellsPerRow);

        public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
        {
            const float idCardCellHeight = 120.0f;

            return idCardCellHeight;
        }

        public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
        {
            var cellView = scroller.GetCellView(cellViewPrefab) as IdCardCellView;

            var di = dataIndex * IdCardPopup.numberOfCellsPerRow;

            cellView!.name = "Cell " + (di).ToString() + " to " + ((di) + IdCardPopup.numberOfCellsPerRow - 1).ToString();

            cellView.SetData(IdCardController.Instance().data, di);

            return cellView;
        }

        public void OpenFilter(GameObject go) => this.DoEvent(EVENT.ClickFilter, go);

        public void SetFilter(IdCardController.SortType state)
        {
            switch (state)
            {
                case IdCardController.SortType.IdCardNone:
                    this.filterPlus.SetActive(true);
                    this.filterCheck.SetActive(false);
                    break;
                default:
                    this.filterPlus.SetActive(false);
                    this.filterCheck.SetActive(true);
                    break;
            }
        }

        public void SetShadow(List<IdCardController.Params> info)
        {
            this.shadowImage.SetActive(info.Count > this.maxCurrentCell && (maxCurrentCell > this.maxRectPerCell));
        }
    }
}