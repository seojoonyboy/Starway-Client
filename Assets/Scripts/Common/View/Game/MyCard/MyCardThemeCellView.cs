using com.snowballs.SWHJ.Foundation;
using EnhancedUI.EnhancedScroller;
using System;
using System.Collections.Generic;
using Snowballs.Sheets.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class MyCardThemeCellView : EnhancedScrollerCellView
    {
        List<MyCardRowCellView> rowCellViews;

        [SerializeField] private MyCardRowCellView temp;

        [SerializeField] private GameObject background;

        [SerializeField] private TMP_Text themeTitle;

        [SerializeField] private GameObject rewardObj;

        [SerializeField] private Button receiveButton;
        [SerializeField] private Image receiveButtonImgae;
        [SerializeField] private TMP_Text receiveText;
        [SerializeField] private SpriteMulti receiveButtonSprites;

        [SerializeField] private GameObject alreadyButton;
        public enum RewardState
        {
            None, // 보상이 없는상태.
            NotAvaliable, // 보상을 받을수 없는상태.
            Avaliable, // 보상을 받을수 있는 상태.
            Received, // 보상을 받은 상태.
        }
        // 해당 맨앞 아이템의 dataIndex. 한줄에 4개면 0,4,8,12... 로 늘어나간다.
        int di;

        public int Di
        {
            get
            {
                return this.di;
            }
        }

        // BindEvent 한번만 해줘야해서 해줬는지 안했는지 판별하는 변수.
        bool isBindEvent = false;

        public delegate MyCardThemeCellView.Params OnEventListener(MyCardThemeCellView cellView, int cellIndex, int dataIndex);
        OnEventListener onEventListener;

        public delegate int GetThemeCardCount(int dataIndex);
        GetThemeCardCount getThemeCardCount;

        Action<int> onClickReward;
        Action<int> onClickReceive;

        public class Params
        {
            public string themeTitle;
            public List<MyCardRowCellView.Params> items;
            public RewardState state;

            public ThemeInfoSon themeInfoSon;

            public void Dispose()
            {

            }
        }
        public void Start()
        {
            this.receiveText.text = LocaleController.GetSystemLocale(25);
        }
        public override void RefreshCellView()
        {
            if (this.onEventListener != null)
            {
                this.themeTitle.text = this.onEventListener(this, this.cellIndex, this.dataIndex).themeTitle;
                var themeInfoSon = this.onEventListener(this, this.cellIndex, this.dataIndex).themeInfoSon;
                
                switch(this.onEventListener(this, this.cellIndex, this.dataIndex).state)
                {
                    case RewardState.None:
                        this.rewardObj.gameObject.SetActive(false);
                        break;

                    case RewardState.NotAvaliable:
                        this.rewardObj.gameObject.SetActive(true);

                        if (themeInfoSon.RewardBool)
                        {
                            this.receiveButton.gameObject.SetActive(true);
                            this.receiveButtonImgae.sprite = this.receiveButtonSprites.GetSprite(0);
                            this.receiveButton.interactable = false;
                        }
                        else
                        {
                            this.receiveButton.gameObject.SetActive(false);
                        }

                        this.alreadyButton.gameObject.SetActive(false);
                        break;

                    case RewardState.Avaliable:
                        this.rewardObj.gameObject.SetActive(true);

                        if (themeInfoSon.RewardBool)
                        {
                            this.receiveButton.gameObject.SetActive(true);
                            this.receiveButtonImgae.sprite = this.receiveButtonSprites.GetSprite(1);
                            this.receiveButton.interactable = true;
                        }
                        else
                        {
                            this.receiveButton.gameObject.SetActive(false);
                        }

                        this.alreadyButton.gameObject.SetActive(false);
                        break;
                    case RewardState.Received:
                        this.rewardObj.gameObject.SetActive(true);

                        this.receiveButton.gameObject.SetActive(false);

                        this.alreadyButton.gameObject.SetActive(true);
                        break;
                }

                for (var i = 0; i < rowCellViews.Count; i++)
                {
                    rowCellViews[i].gameObject.name = (i).ToString();

                    if( i < getThemeCardCount(dataIndex))
                    {
                        rowCellViews[i].gameObject.SetActive(true);
                        rowCellViews[i].refresh(this.onEventListener(this, this.cellIndex, this.dataIndex).items[i]);
                    }
                    else
                    {
                        rowCellViews[i].gameObject.SetActive(false);
                    }
                  
                }
            }
        }

        public void SetData(OnEventListener handler, GetThemeCardCount getThemeCardCount, int di, int artistCount, Action<int> onClickReward, Action<int> onClickReceive, Action<MyCardRowCellView> callback = null)
        {
            this.di = di;
            this.onEventListener = handler;
            this.getThemeCardCount = getThemeCardCount;

            if (rowCellViews == null)
            {
                rowCellViews = new List<MyCardRowCellView>();

                for (int i = 0; i < artistCount; i++)
                {
                    var go = Instantiate(temp.gameObject);
                    go.transform.gameObject.SetActive(true);
                    go.transform.SetParent(background.transform);
                    go.transform.localPosition = Vector3.zero;
                    go.transform.localRotation = Quaternion.identity;
                    go.transform.localScale = new Vector3(0.65f, 0.65f, 0.65f);

                    rowCellViews.Add(go.GetComponent<MyCardRowCellView>());
                }

                this.onClickReward = onClickReward;
                this.onClickReceive = onClickReceive;
            }

            this.RefreshCellView();

            if (!this.isBindEvent)
            {
                for (var i = 0; i < rowCellViews.Count; i++)
                {
                    if (callback != null)
                        callback(rowCellViews[i]);
                }

                this.isBindEvent = true;
            }
        }

        public void OnClickReward()
        {
            if (this.onClickReward != null)
            {
                CommonProcessController.PlayButtonSound();
                this.onClickReward(this.dataIndex);
            }
        }

        public void OnClickReceive()
        {
            if (this.onClickReceive != null)
            {
                CommonProcessController.PlayButtonSound();
                this.onClickReceive(this.dataIndex);
            }
        }
    }
}
