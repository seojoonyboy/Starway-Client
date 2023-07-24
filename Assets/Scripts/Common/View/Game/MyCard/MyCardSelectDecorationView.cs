using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class MyCardSelectDecorationView : View, IEnhancedScrollerDelegate
    {
        public enum EVENT
        {
            Decoration,
        }

        [SerializeField] private Button leftDecoButton;
        [SerializeField] private Button rightDecoButton;

        // �⺻ Cell�� �ʺ� ��.
        [SerializeField] private float cellWidth;

        // �� ������ ����.
        private int maxCount;

        // ��ũ��
        [SerializeField] private EnhancedScroller scroller;

        // ��ũ�ѿ��� �����Ǿ����� ������
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

        [SerializeField] private DecoPackageItemFlickSnap flickSnap;

        [SerializeField] private GameObject package;
        [SerializeField] private GameObject decoButton;
        [SerializeField] private GameObject none;

        [SerializeField] private TMP_Text decoText;
        [SerializeField] private TMP_Text descText;

        PackageScrollCellView.OnGetParamDelegate onGetParamDelegate;
        PackageScrollCellView.OnClickProbablityDelegate onClickProbablityDelegate;
        PackageScrollCellView.OnClickInfoDelegate onClickInfoDelegate;

        Action<int> CompleteCallback;

        int pageIndex;
        bool isTween = false;

        public void Start()
        {
            this.scroller.Delegate = this;

            if(this.decoText != null)
                this.decoText.text = LocaleController.GetSystemLocale(366);

            if (this.descText != null)
                this.descText.text = LocaleController.GetSystemLocale(368);
        }




        public void SetData(int maxCount, float width, PackageScrollCellView.OnGetParamDelegate onGetParamDelegate, PackageScrollCellView.OnClickProbablityDelegate onClickProbablityDelegate, PackageScrollCellView.OnClickInfoDelegate onClickInfoDelegate, Action<int> CompleteCallback)
        {
            this.cellWidth = width;

            this.maxCount = maxCount;

            this.onGetParamDelegate = onGetParamDelegate;
            this.onClickProbablityDelegate = onClickProbablityDelegate;
            this.onClickInfoDelegate = onClickInfoDelegate;

            this.flickSnap.PageJumpComplete = (index) =>
            {
                this.pageIndex = index;
                CheckArrowButton();
                CompleteCallback(this.pageIndex);
            };


            this.CompleteCallback = CompleteCallback;

            this.flickSnap.MaxDataElements = this.maxCount;

            this.scroller.ScrollRect.horizontal = false;

            this.CheckArrowButton();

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
            PackageScrollCellView cellView = scroller.GetCellView(cellViewPrefab) as PackageScrollCellView;

            cellView.name = dataIndex.ToString();
            cellView.dataIndex = dataIndex;
            cellView.cellIndex = cellIndex;

            cellView.SetData(this.onGetParamDelegate, onClickProbablityDelegate, onClickInfoDelegate);
            return cellView;
        }

        public void RefreshDecoItemState(bool isOn)
        {
            if (isOn)
            {
                this.package.gameObject.SetActive(true);

                if(this.decoButton != null)
                    this.decoButton.gameObject.SetActive(true);

                this.none.gameObject.SetActive(false);
            }
            else
            {
                this.package.gameObject.SetActive(false);

                if (this.decoButton != null)
                    this.decoButton.gameObject.SetActive(false);

                this.none.gameObject.SetActive(true);
            }
        }


        public void OnLeft()
        {
            if (this.isTween)
                return;

            if (this.pageIndex <= 0)
            {
                return;
            }
            this.pageIndex = this.pageIndex - 1;

            this.isTween = true;
            this.scroller.JumpToDataIndex(this.pageIndex, 0, 0, false, EnhancedScroller.TweenType.easeInQuad, 0.3f, loopJumpDirection: EnhancedScroller.LoopJumpDirectionEnum.Up, jumpComplete: () =>
            {
                StartCoroutine(ScorllEnd());
            });

            CommonProcessController.PlayButtonSound();

            CompleteCallback(this.pageIndex);
            this.CheckArrowButton();
        }
        public void OnRight()
        {
            if (this.isTween)
                return;

            if (this.pageIndex >= this.maxCount - 1)
            {
                return;
            }

            this.pageIndex = this.pageIndex + 1;

            this.isTween = true;
            this.scroller.JumpToDataIndex(this.pageIndex, 0, 0, false, EnhancedScroller.TweenType.easeInQuad, 0.3f, loopJumpDirection: EnhancedScroller.LoopJumpDirectionEnum.Down, jumpComplete: () =>
            {
                StartCoroutine(ScorllEnd());
            });

            CommonProcessController.PlayButtonSound();

            CompleteCallback(this.pageIndex);
            this.CheckArrowButton();
        }
        IEnumerator ScorllEnd()
        {
            yield return new WaitForSeconds(0.1f);
            this.isTween = false;
        }

        void CheckArrowButton()
        {
            if (this.maxCount == 1)
            {
                this.leftDecoButton.interactable = false;
                this.rightDecoButton.interactable = false;
            }
            else
            {
                if (this.pageIndex == 0)
                {
                    this.leftDecoButton.interactable = false;
                    this.rightDecoButton.interactable = true;
                }
                else if (this.pageIndex == this.maxCount - 1)
                {
                    this.leftDecoButton.interactable = true;
                    this.rightDecoButton.interactable = false;
                }
                else
                {
                    this.leftDecoButton.interactable = true;
                    this.rightDecoButton.interactable = true;
                }
            }
        }

        public void OnDecoration(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Decoration, go);
        }
    }
}
