using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

using Snowballs.Client.Foundation;
using Snowballs.Client.Type;
using Snowballs.Client.Model;
using Snowballs.Client.View.MyCard;
using Snowballs.Sheets;

using EnhancedUI.EnhancedScroller;
using TMPro;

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
            Deco,
            Reset,
            
            DropDown,
            Order,
        }
        
        public class Params
        {
            public WWWFile.DownloadPath namePath;

            public string themeText;
            public string memberText;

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

            public string frameText;
            public int equipPartsCode;

            public CardLargeView.Params selectedDecoCard;

            public MyCardBorderRowCellView.Params frameParams;
            
            public CardGradeType grade;
        }
        
        [Header("Top")]
        [SerializeField] private GameObject top;
        
        [SerializeField] private TextMeshProUGUI memberText;
        [SerializeField] private TextMeshProUGUI shadowText;
        
        
        [Header("Middle")]
        [SerializeField] private CardLargeView selectedCard;
        
        [SerializeField] private GameObject emptyObj;
        [SerializeField] private GameObject inventory;
        
        [SerializeField] private GameObject arrowImage;
        [SerializeField] private GameObject redDot;

        [SerializeField] private TMP_Dropdown dropdown;
        
        [SerializeField] private GameObject buttonEnabled;
        
        [SerializeField] private Toggle toggle;
        
        [Header("Bottom")]
        [SerializeField] private GameObject borderNameBg;
        
        [SerializeField] private Button resetButton;
        [SerializeField] private Button enjoyButton;
        [SerializeField] private Button changeButton;
        
        [SerializeField] private SpriteMulti changeSpriteMulti;
        [SerializeField] private SpriteMulti resetSpriteMulti;
        
        [SerializeField] private TextMeshProUGUI frameText;
        
        [SerializeField] private TMP_Text resetButtonText;
        [SerializeField] private TMP_Text selectButtonText;
        [SerializeField] private TMP_Text changeButtonText;

        [SerializeField] private TMP_Text dropDownText;
        
        
        [Header("EnhancedScroller")]
        [SerializeField] private EnhancedScroller scroller;
        
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
        
        MyCardBorderCellView.OnEventListener onEventListener;
        
        private Params paramBuffer = null;
        
        public int selectFrameCode = -1;

        public enum State
        {
            Init,
            
            SelectCard_Base,                        // 기본테두리로 장착됐을때
            SelectCard_Other,                       // 다른테두리로 장착됐을때
            SelectCard_Base_Preview,                // 기본테두리로 장착됐는데 테두리미리보기로 된 상태
            SelectCard_Other_Preview,               // 다른테두리로 장착됐는데 테두리미리보기로 된 상태
        }

        public State state;
        
        private void Start()
        {
            this.scroller.Delegate = this;
            this.state = State.Init;
            
            ChangeState(state);
        }

        public void ChangeState(State state,Params param=null)
        {
            switch (state)
            {
                case State.Init:
                    this.state = State.Init;
                    this.InitState();
                    break;
                case State.SelectCard_Base:
                    this.state = State.SelectCard_Base;
                    this.SelectCard(param);
                    break;
                case State.SelectCard_Other:
                    this.state = State.SelectCard_Other;
                    this.SelectCard(param);
                    break;
                case State.SelectCard_Base_Preview:
                    this.state = State.SelectCard_Base_Preview;
                    this.SelectPreview(param);
                    break;
                case State.SelectCard_Other_Preview:
                    this.state = State.SelectCard_Other_Preview;
                    this.SelectPreview(param);
                    break;
            }
        }

        private void InitState()
        {
            if (this.paramBuffer != null)
            {
                this.paramBuffer.selectedDecoCard = null;
            }
            
            for (int i = 0; i < 3; i++)
            {
                this.dropdown.options[i].text = LocaleController.GetSystemLocale(15012 + i);
            }
            this.dropDownText.text = LocaleController.GetSystemLocale(15011 + GameStorage.MyFrameSortType);
            this.dropdown.value = GameStorage.MyFrameSortType - 1;
            
            this.toggle.isOn = GameStorage.MyFrameOrderType == (int)OrderType.Asc;
            
            this.selectFrameCode = -1;
            
            this.resetButtonText.text = LocaleController.GetSystemLocale(15005);
            this.selectButtonText.text = LocaleController.GetSystemLocale(15006);
            this.changeButtonText.text = LocaleController.GetSystemLocale(15007);
            
            this.redDot.SetActive(GameStorage.PlayerStorage.IsRedDot);

            this.enjoyButton.enabled = false;
            this.enjoyButton.gameObject.SetActive(false);
            
            this.resetButton.enabled = false;
            this.resetButton.GetComponent<Image>().sprite = this.resetSpriteMulti.GetSprite(0);
            
            this.resetButtonText.color = Color.white;
            
            this.changeButton.enabled = false;
            this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(0);
            
            this.RefreshObj(false);
        }
        
        private void SelectPreview(Params param)
        {
            this.RefreshUI(true);
            
            this.RefreshCard(param);
        }
        
        private void SelectCard(Params param)
        {
            this.selectFrameCode = -1;
            
            this.scroller.ReloadData(this.scroller.NormalizedScrollPosition);
            
            this.paramBuffer = param;

            this.RefreshUI(false);

            this.memberText.text = param.memberText;
            this.shadowText.text = param.memberText;
            
            if (this.state == State.SelectCard_Base_Preview)
                this.paramBuffer.equipPartsCode = 0;

            this.RefreshCard(param,true);
        }

        #region EnhancedScroller
        public void SetData(MyCardBorderCellView.OnEventListener eventListener)
        {
            this.onEventListener = eventListener;
            this.scroller.ReloadData();
        }
        public int GetNumberOfCells(EnhancedScroller scroller)
        {
            return GameStorage.PlayerStorage.myFrame.Count < 3 ? 1 : GameStorage.PlayerStorage.myFrame.Count / 3 + 1;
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
            
            cellView.SetData(this.onEventListener, di, this.selectFrameCode, (rowCellView) =>
            {
                rowCellView.BindEvent(MyCardBorderRowCellView.EVENT.Click, (evt, arg) =>
                {
                    CommonProcessController.PlayEffectSound("Card", 3);
                    switch (this.state)
                    {
                        case State.SelectCard_Base:
                            this.state = State.SelectCard_Base_Preview;
                            break;
                        
                        case State.SelectCard_Other:
                            this.state = State.SelectCard_Other_Preview;
                            break;
                    }
                    this.RefreshClick(this.state, rowCellView);
                    this.scroller.ReloadData(this.scroller.NormalizedScrollPosition);
                });
            });
            return cellView;
        }
        #endregion

        #region Refresh 
        private void RefreshUI(bool isPreview)
        {
            this.RefreshButton(isPreview);
            
            this.RefreshObj(true);
        }
        
        private void RefreshObj(bool isOn)
        {
            this.top.gameObject.SetActive(isOn);
            this.emptyObj.SetActive(!isOn);
            this.borderNameBg.gameObject.SetActive(isOn); 
            this.selectedCard.gameObject.SetActive(isOn);
        }

        private void RefreshButton(bool isPreview)
        {
            this.enjoyButton.enabled = true;
            this.enjoyButton.gameObject.SetActive(true);
            
            this.changeButton.enabled = isPreview;
            this.changeButton.GetComponent<Image>().sprite = isPreview ? this.changeSpriteMulti.GetSprite(1) : this.changeSpriteMulti.GetSprite(0);
            
            var activeReset = isPreview || this.state == State.SelectCard_Other;
            
            this.resetButton.enabled = activeReset;
            this.resetButton.GetComponent<Image>().sprite = activeReset? this.resetSpriteMulti.GetSprite(1) : this.resetSpriteMulti.GetSprite(0);
            this.resetButtonText.color = activeReset ?  Color.black : Color.white;
        }

        private void RefreshCard(Params param,bool isSelectCard=false)
        {
            if (isSelectCard)
            {
                this.paramBuffer.selectedDecoCard.borderPath = this.paramBuffer.equipPartsCode != 0
                    ? TextureController.GetTexturePath(SBDataSheet.Instance.CardFramePartsSon[this.paramBuffer.equipPartsCode].GetCardFrameResourceByResource())
                    : null;
            
                this.frameText.text = this.paramBuffer.equipPartsCode == 0 ? this.paramBuffer.frameText :LocaleController.GetFrameLocale(this.paramBuffer.equipPartsCode);
            }
            else
            {
                this.frameText.text = param.frameParams.name;
                this.paramBuffer.selectedDecoCard.borderPath = param.frameParams.iconImageAddress;
            }
            
            this.selectedCard.Refresh(param.selectedDecoCard);
        }
        
        private void RefreshClick(State stateInfo, MyCardBorderRowCellView rowCellView)
        {
            if (this.selectFrameCode == rowCellView.Data.code)
            {
                this.selectFrameCode = -1;
                this.ChangeState(stateInfo == State.SelectCard_Base_Preview ? State.SelectCard_Base : State.SelectCard_Other, this.paramBuffer);
            }
            else
            {
                this.paramBuffer.frameParams = rowCellView.Data;
                this.selectFrameCode = rowCellView.Data.code;
                this.ChangeState(stateInfo,this.paramBuffer);
            }
        }
        
        public void RefreshInventory(bool isClick, float offset)
        {
            this.scroller.ReloadData();

            this.buttonEnabled.SetActive(!isClick);
            this.redDot.SetActive(false);

            this.arrowImage.gameObject.transform.localScale =
                isClick
                    ? new Vector3(1.0f, 1.0f, 0.0f)
                    : new Vector3(-1.0f, 1.0f, 0.0f);
            
            var offSet = isClick
                ? 725.0f + offset
                : 70.0f + offset;
            
            this.inventory.transform.DOLocalMove(new Vector3(offSet, 200, 0), 0.5f).SetEase(Ease.OutCubic);
        }
        #endregion
        
        #region Event
        public void SetDropDownText(TMP_Dropdown select)
        {
            this.dropDownText.text = select.options[select.value].text;
        }
        
        public void SetInventoryButtonPos(float offset)
        {
            this.inventory.transform.localPosition = new Vector3(725.0f + offset, 200.0f, 0.0f);
        }
        
        public void OnClickReset(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Reset, go);
        }
        
        public void OnClickDeco(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Deco, go);
        }
        
        public void OnClickBorderDrawer(GameObject go)
        {
            // CommonProcessController.PlayButtonSound();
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
        
        public void OnClickDropDown(TMP_Dropdown go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.DropDown, go);
        }

        public void OnClickOrder(SwitchToggle go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Order, go);
        }
        #endregion
    }
}
