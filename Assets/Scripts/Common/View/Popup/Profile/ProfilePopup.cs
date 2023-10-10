using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Snowballs.Client.Controller.Profile;

using EnhancedUI.EnhancedScroller;
using NaughtyAttributes;

namespace Snowballs.Client.View.Profile
{
    public class ProfilePopup : Popup, IEnhancedScrollerDelegate
    {
        private const int numberOfCellsPerRow = 4;

        [Space(10)]
        [Header("팝업 설명")]
        [Space(10)]
        [InfoBox("로비 -> 프로필클릭 -> 내정보창에서 프로필 밑에 버튼 클릭 // 프로필 관리 팝업입니다.")]
        [HorizontalLine(color: EColor.Red)]
        [Header("특이 사항")]
        [Space(10)]
        [InfoBox("ProfileCellView,ProfileSlot을 사용합니다.", EInfoBoxType.Warning)]
        [HorizontalLine(color: EColor.Blue)]
        [Space(20)]
        [Header("Icon")]
        [SerializeField]
        private GameObject filterCheck;

        [SerializeField] private GameObject filterPlus;
        [SerializeField] private GameObject shadowImage;

        [Header("EnhancedScroll")] [SerializeField]
        private EnhancedScroller scroller;

        public EnhancedScroller Scroller => this.scroller;

        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

        [SerializeField] private int screenCount;
        [SerializeField] private double screenMaxCount;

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
            this.screenCount = (this.scroller.EndDataIndex + 1) * ProfilePopup.numberOfCellsPerRow;
            this.screenMaxCount =
                System.Math.Truncate(this.scroller.ScrollRectSize / 180) * ProfilePopup.numberOfCellsPerRow;
            SetShadow(ProfileController.Instance().data);
        }

        public int GetNumberOfCells(EnhancedScroller scroller) =>
            Mathf.CeilToInt(ProfileController.Instance().data.Count / (float)ProfilePopup.numberOfCellsPerRow);

        public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
        {
            const float cellHeight = 140.0f;
            return cellHeight;
        }

        public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
        {
            var cellView = scroller.GetCellView(cellViewPrefab) as ProfileCellView;

            var di = dataIndex * ProfilePopup.numberOfCellsPerRow;

            cellView!.name = "Cell " + (di).ToString() + " to " + ((di) + ProfilePopup.numberOfCellsPerRow - 1).ToString();

            cellView.SetData(ProfileController.Instance().data, di);

            return cellView;
        }

        public void OpenProfileFilter(GameObject go) => this.DoEvent(EVENT.ClickFilter, go);

        public void SetFilter(ProfileController.ProfileSortType state)
        {
            switch (state)
            {
                case ProfileController.ProfileSortType.ProfileNone:
                    this.filterPlus.SetActive(true);
                    this.filterCheck.SetActive(false);
                    break;
                default:
                    this.filterPlus.SetActive(false);
                    this.filterCheck.SetActive(true);
                    break;
            }
        }

        public void SetShadow(List<ProfileController.Params> info)
        {
            this.shadowImage.SetActive(info.Count > this.screenCount && (screenCount > this.screenMaxCount));
        }
    }
}