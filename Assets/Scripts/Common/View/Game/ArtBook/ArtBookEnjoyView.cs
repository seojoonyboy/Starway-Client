using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using Snowballs.Client.Controller;

using EnhancedUI.EnhancedScroller;
using TMPro;

namespace Snowballs.Client.View
{
    public class ArtBookEnjoyView : View, IEnhancedScrollerDelegate
    {
        public enum EVENT
        {
            Close,
            Left,
            Right,
            All,
            Message,
            SetOnLobby,
            HideUI,
            UnHideUI,
        }

        public class Params
        {
            public bool isNew;
            public bool isAllButtonNew;
            public bool isLobby;

            public bool isLeft;
            public bool isRight;

            public string message;

            public string currentCount;
            public string allCount;

            public string lobbybackgroundText;
            public string lobbybackgroundIngText;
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

        // 스크롤에서 생성되어지는 프리팹
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

        // 기본 Cell의 높이 값.
        [SerializeField] private float cellWidth;

        public float CellWidth
        {
            get
            {
                return this.cellWidth;
            }
        }

        [SerializeField] private SelectCardFlickSnap flickSnap;

        // 총 아이템 개수.
        private int maxCount;

        ArtBookEnjoyCellView.OnGetParamDelegate onGetParamDelegate;

        public delegate void OnCompleteDelegate(int dataIndex);
        OnCompleteDelegate onCompleteDelegate;


        [SerializeField] private GameObject newIcon;
        [SerializeField] private Button leftButton;
        [SerializeField] private Button rightButton;

        [SerializeField] private GameObject onLobby;
        [SerializeField] private GameObject offLobby;


        [SerializeField] private TMP_Text message;
        [SerializeField] private TMP_Text currentCount;
        [SerializeField] private TMP_Text allCount;

        [SerializeField] private GameObject allButtonNew;

        [SerializeField] private TMP_Text lobbyBackgoundOnText;
        [SerializeField] private TMP_Text lobbyBackgoundIngText;

        [SerializeField] private TMP_Text allButtonText;
        [SerializeField] private TMP_Text messageButtonText;

        [SerializeField] private GameObject unHideObj;

        public GameObject UnHideObj => this.unHideObj; 
        

        bool isInit = false;
        public override void Refresh()
        {
            if (!isInit)
            {
                scroller.Delegate = this;
                isInit = true;
            }
        }

        public void RefreshSelectPicture(Params param)
        {
            this.newIcon.SetActive(param.isNew);
            this.offLobby.SetActive(param.isLobby);
            this.onLobby.SetActive(!param.isLobby);


            this.allButtonNew.SetActive(param.isAllButtonNew);
            
            this.leftButton.interactable = param.isLeft;
            this.rightButton.interactable = param.isRight;

            this.message.text = param.message;

            this.currentCount.text = param.currentCount;
            this.allCount.text = param.allCount;

            this.lobbyBackgoundOnText.text = param.lobbybackgroundText;
            this.lobbyBackgoundIngText.text = param.lobbybackgroundIngText;
        }

        public void RefreshHideUI(Params param,List<GameObject> hideList,bool click)
        {
            foreach (var list in hideList)
            {
                list.SetActive(!click);
            }

            // 각각의 매거진 마다 개인적으로 적용 되는 것들
            this.offLobby.SetActive(!click && param.isLobby);
            this.onLobby.SetActive(!click && !param.isLobby);
            this.newIcon.SetActive(!click && param.isNew);

            this.unHideObj.SetActive(click);
        }

        public void SetText(string allText, string messageText)
        {
            this.allButtonText.text = allText;
            this.messageButtonText.text = messageText;
        }

        bool isTween = false;

        int selectedIndex = 0;

        public int SelectedIndex
        {
            get
            {
                return this.selectedIndex;
            }
            set
            {
                this.selectedIndex = value;
            }
        }

        public void SetData(int maxCount, float width, ArtBookEnjoyCellView.OnGetParamDelegate onGetParamDelegate, OnCompleteDelegate onCompleteDelegate)
        {
            this.cellWidth = width;

            this.flickSnap.MaxDataElements =  this.maxCount = maxCount;
            this.flickSnap.PageJumpComplete = (index) =>
            {
                selectedIndex = index;
                this.onCompleteDelegate(index);
            };

            this.onGetParamDelegate = onGetParamDelegate;
            this.onCompleteDelegate = onCompleteDelegate;

            this.scroller.ReloadData();

            this.scroller.ScrollRect.horizontal = false;
        }

        public void ClearCell()
        {
            this.scroller.ClearAll();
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
            ArtBookEnjoyCellView cellView = scroller.GetCellView(cellViewPrefab) as ArtBookEnjoyCellView;

            cellView.name = dataIndex.ToString();
            cellView.dataIndex = dataIndex;
            cellView.cellIndex = cellIndex;

            cellView.SetData(this.onGetParamDelegate);
            return cellView;
        }

        public void SetRect(Vector2 rect)
        {
            this.scroller.transform.parent.GetComponent<RectTransform>().sizeDelta = rect;
        }

        public void OnClickLeft(GameObject go)
        {
            if (this.isTween)
                return;

            this.selectedIndex = this.selectedIndex - 1;

            if (this.selectedIndex < 0)
            {
                this.selectedIndex = this.maxCount - 1;
            }

            this.isTween = true;
            this.flickSnap.scroller.JumpToDataIndex(this.selectedIndex, 0, 0, false, EnhancedScroller.TweenType.easeInQuad, 0.3f, () =>
            {
                this.onCompleteDelegate(selectedIndex);
                this.isTween = false;
            });
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Left, go);
        }

        public void OnClickRight(GameObject go)
        {
            if (this.isTween)
                return;

            this.selectedIndex = this.selectedIndex + 1;

            if (this.selectedIndex > this.maxCount - 1)
            {
                this.selectedIndex = 0;
            }

            this.isTween = true;
            this.flickSnap.scroller.JumpToDataIndex(this.selectedIndex, 0, 0, false, EnhancedScroller.TweenType.easeInQuad, 0.3f, () =>
            {
                this.onCompleteDelegate(selectedIndex);
                this.isTween = false;
            });
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Right, go);
        }

        public void OnClickClose(GameObject go)
        {
            this.selectedIndex = 0; 
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Close, go);
        }

        public void OnClickMessage(GameObject go)
        {
            if (this.isTween || this.scroller.IsTweening)
                return;

            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Message, go);
        }

        public void OnClickAll(GameObject go)
        {
            if (this.isTween || this.scroller.IsTweening)
                return;

            CommonProcessController.PlayButtonSound();
            //onCompleteDelegate = null;
            this.selectedIndex = 0;
            this.DoEvent(EVENT.All, go);
        }

        public void OnClickSetOnLobby(GameObject go)
        {
            if (this.isTween || this.scroller.IsTweening)
                return;

            CommonProcessController.PlayButtonSound();

            CommonProcessController.PlayVoice(AudioController.VoiceBundle.SetLobbyBackground);

            this.DoEvent(EVENT.SetOnLobby, go);
        }

        public void OnClickHideUI(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            
            this.DoEvent(EVENT.HideUI, go);
        }
        
        public void OnClickUnHideUI(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            
            this.DoEvent(EVENT.UnHideUI, go);
        }
    }
}