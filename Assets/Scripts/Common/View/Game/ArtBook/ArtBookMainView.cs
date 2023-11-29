using Snowballs.Client.Type;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.Foundation.Tutorial;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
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
        [SerializeField] private GameObject speciaNew;
        [SerializeField] private TMP_Text specialText;


        [SerializeField] private GameObject levelButton;
        [SerializeField] private GameObject levelNew;
        [SerializeField] private TMP_Text levelText;

        [SerializeField] private DOTweenAnimation tween;

        // 스크롤에서 생성되어지는 프리팹
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

        // 기본 Cell의 높이 값.
        [SerializeField] private float cellHeight;

        private TutorialContentLink _tutorialContentLink;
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

        public void SetText(string level, string special)
        {
            this.levelText.text = level;
            this.specialText.text = special;
        }

        public void SetData(TutorialContentLink contentLink, int maxCount, float width, ArtBookCellView.OnGetParamDelegate onGetParamDelegate, ArtBookCellView.OnClickDelegate onClickDelegate)
        {
            this._tutorialContentLink = contentLink;
            
            this.cellHeight = width;

            this.maxCount = maxCount;

            if(maxCount == 1)
            {
                this.scroller.padding.top = 240 + (int)PopupRoot.Instance.GetHeight() - 1920;
                this.scroller.padding.bottom = 240;

                this.onGetParamDelegate = onGetParamDelegate;
                this.onClickDelegate = onClickDelegate;

                this.scroller.GetComponent<ScrollRect>().vertical = false;

                this.scroller.ReloadData(1);
            }
            else
            {
                this.scroller.padding.top = 100;
                this.scroller.padding.bottom = 240;

                this.onGetParamDelegate = onGetParamDelegate;
                this.onClickDelegate = onClickDelegate;

                this.scroller.GetComponent<ScrollRect>().vertical = true;
                this.scroller.ReloadData();
            }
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

            {
                if (dataIndex == this.maxCount - 1 && this._tutorialContentLink != null)
                {
                    var backgroundObj = cellView.BackgroundObj
                        .transform
                        .Find("TargetForTutorialMask")
                        .gameObject;
                    this._tutorialContentLink.AddRuntimeTarget(23002, cellView.TopBackgroundObj);
                    this._tutorialContentLink.AddRuntimeTarget(23003, backgroundObj);
                }
            }
            
            return cellView;
        }

        public void OnClickHelp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Help, go);
        }


        public void ChangeState(MagazineType type, bool isNew)
        {
            if(type == MagazineType.Level)
            {
                this.levelButton.gameObject.SetActive(false);
                this.specialButton.gameObject.SetActive(true);

                this.speciaNew.gameObject.SetActive(isNew);
            }
            else
            {
                this.levelButton.gameObject.SetActive(true);
                this.specialButton.gameObject.SetActive(false);

                this.levelNew.gameObject.SetActive(isNew);
            }
        }

        public void HideSpecialButton()
        {
            this.specialButton.gameObject.SetActive(false);
        }

    }
}
