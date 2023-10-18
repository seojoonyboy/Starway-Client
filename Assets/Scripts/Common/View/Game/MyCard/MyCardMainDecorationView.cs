using Snowballs.Client.Foundation;
using Snowballs.Client.Type;
using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.View.MyCard;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    public class MyCardMainDecorationView : View,IEnhancedScrollerDelegate
    {
        public enum EVENT
        {
            Empty,
            Enjoy,
            BorderDrawer,
            
            Click,
        }

        public enum State
        {
            Idle=0,
            Select=1,
        }
        
        public class Params
        {
            public WWWFile.DownloadPath namePath;

            public string themeText;
            public string cardText;

            public string levelTitle;
            public string levelText;

            public float gaugeValue;

            public string decoTitle;
            public string decoText;

            public string scoreModeTitle;

            public string bonusTitle;
            public string bonusScore;

            public string bonusMaxTitle;
            public string bonusMaxScore;

            public string expText;

            public int levelSection;

            public CardLargeView.Params selectedDecoCard;

            public List<MyCardPartStatusView.Param> partParams;
     

            public string decoDesc;
            public string decoPayValue;

            public string decoTicketValue;

            public CardGradeType grade;
        }

        private State state = State.Idle;
        
        [SerializeField] private GameObject top;
        [SerializeField] private GameObject borderNameBg;
        [SerializeField] private GameObject borderDrawer;
        [SerializeField] private TextMeshProUGUI themeText;
        [SerializeField] private TextMeshProUGUI cardText;
        [SerializeField] private GameObject emptyText;
        public GameObject BorderDrawer => this.borderDrawer;
        
        [SerializeField] private CardLargeView selectedCard;
        
        MyCardBorderCellView.OnEventListener onEventListener;
        
        private int selectNum = 30;
        
        // 스크롤
        [SerializeField] private EnhancedScroller scroller;

        // 스크롤에서 생성되어지는 프리팹
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
        
        
        private Params paramBuffer = null;
        public Params param => this.paramBuffer;
        
        private void Start()
        {
            this.scroller.Delegate = this;
            RefreshImage(state);
        }

        public void RefreshImage(State state)
        {
            this.top.gameObject.SetActive(state != State.Idle); 
            this.borderNameBg.gameObject.SetActive(state != State.Idle); 
        }
        
        public void OnRefresh(Params param)
        {
            paramBuffer = param;

            if (param.selectedDecoCard != null)
            {
                //this.nameImage.SetTexture(param.namePath);

                this.themeText.text = param.themeText;
                this.cardText.text = param.cardText;
                this.emptyText.SetActive(false);

                // for (int i = 0; i < this.stars.Length; i++)
                // {
                //     if (i < (int)param.grade)
                //     {
                //         this.stars[i].gameObject.SetActive(true);
                //     }
                //     else
                //     {
                //         this.stars[i].gameObject.SetActive(false);
                //     }
                // }
                this.top.gameObject.SetActive(true); 
                this.borderNameBg.gameObject.SetActive(true); 
                this.selectedCard.gameObject.SetActive(true);
                this.selectedCard.Refresh(param.selectedDecoCard);
                //this.releaseButton.interactable = true;
                //this.decoButton.interactable = true;
            }
            else
            {
                this.selectedCard.gameObject.SetActive(false);
                this.emptyText.SetActive(true);
                this.borderNameBg.gameObject.SetActive(false); 
                this.top.gameObject.SetActive(false); 
                //this.releaseButton.interactable = false;
                //this.decoButton.interactable = false;
            }
        }
        
        public void OnRefresh(Params param,State state)
        {
            this.top.gameObject.SetActive(state != State.Idle); 
            this.borderNameBg.gameObject.SetActive(state != State.Idle); 
            
            switch (state)
            {
                case State.Idle:
                    break;
                case State.Select:
                    break;
            }
        }
        
        public void SetData(MyCardBorderCellView.OnEventListener eventListener)
        {
            // 임시
            this.onEventListener = eventListener;
            this.scroller.ReloadData();
        }
        
        public int GetNumberOfCells(EnhancedScroller scroller)
        {
            // 임시
            return 10;
        }
        public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
        {
            const float cellWidth = 120.0f;
            
            return cellWidth;
        }
        public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
        {
            var cellView = scroller.GetCellView(cellViewPrefab) as MyCardBorderCellView;

            var di = dataIndex * 3;
            
            cellView.name = "Cell " + (di).ToString() + " to " + ((di) + 3 - 1).ToString();
            cellView.dataIndex = dataIndex;
            cellView.cellIndex = cellIndex;
            
            cellView.SetData(this.onEventListener, di,selectNum, (rowCellView) =>
            {
                rowCellView.BindEvent(MyCardBorderRowCellView.EVENT.Click, (evt, arg) =>
                {
                    selectNum = int.Parse(((GameObject)arg).name);
                    this.scroller.ReloadData(this.scroller.NormalizedScrollPosition);
                    
                    CommonProcessController.PlayButtonSound();
                    this.DoEvent(EVENT.Click, arg);
                });
            });
            return cellView;
        }
        
        
        public void OnClickBorderDrawer(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.BorderDrawer, go);
        }
        
        public void OnClickCardEmpty(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Empty, go);
        }
        
        public void OnClickCard(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Enjoy, go);
        }
    }
}
