using Snowballs.Client.Foundation;
using Snowballs.Client.Type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Client.Model;
using Snowballs.Client.View.MyCard;
using Snowballs.Sheets;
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
            Deco,
            Reset,
            
            DropDown,
            Order,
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

            public int equipPartsCode;

            public CardLargeView.Params selectedDecoCard;

            public MyCardBorderRowCellView.Params frameParams;

            public bool touchSameCard;
            
            public CardGradeType grade;
        }
        
        [Header("Top")]
        [SerializeField] private GameObject top;
        
        [SerializeField] private TextMeshProUGUI groupText;
        [SerializeField] private TextMeshProUGUI memberText;
        
        
        [Header("Middle")]
        [SerializeField] private CardLargeView selectedCard;
        
        [SerializeField] private GameObject emptyObj;
        [SerializeField] private GameObject Inventory;
        public GameObject inventory => this.Inventory;
        
        [SerializeField] private GameObject arrowImage;
        public GameObject arrow => this.arrowImage;

        [SerializeField] private TMP_Dropdown dropdown;
        public TMP_Dropdown Dropdown => this.dropdown;
        
        
        [Header("Bottom")]
        [SerializeField] private GameObject resetObj;
        [SerializeField] private GameObject enjoyObj;
        [SerializeField] private GameObject selectObj;
        [SerializeField] private GameObject changeObj;
        [SerializeField] private GameObject borderNameBg;
        
        [SerializeField] private Button resetButton;
        [SerializeField] private Button enjoyButton;
        [SerializeField] private Button changeButton;
        
        [SerializeField] private SpriteMulti changeSpriteMulti;
        
        [SerializeField] private TextMeshProUGUI frameText;
        
        
        [Header("EnhancedScroller")]
        [SerializeField] private EnhancedScroller scroller;
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
        
        [Header("Etc")]
        MyCardBorderCellView.OnEventListener onEventListener;
        
        private Params paramBuffer = null;
        public Params param => this.paramBuffer;

        // 미리보기로 선택된 데이터
        private MyCardBorderRowCellView SelectView = null;
        public MyCardBorderRowCellView selectView => this.SelectView;
        
        private int selectNum = -1;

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

        public void ChangeState(State state,Params param=null,MyCardBorderRowCellView.Params frameParam=null)
        {
            switch (state)
            {
                case State.Init:
                    this.state = State.Init;
                    this.InitState();
                    break;
                case State.SelectCard_Base:
                    this.state = State.SelectCard_Base;
                    this.SelectCard_BaseState(param);
                    break;
                case State.SelectCard_Other:
                    this.state = State.SelectCard_Other;
                    this.SelectCard_OtherState(param);
                    break;
                case State.SelectCard_Base_Preview:
                    this.state = State.SelectCard_Base_Preview;
                    this.SelectCard_Base_PreviewState(frameParam);
                    break;
                case State.SelectCard_Other_Preview:
                    this.state = State.SelectCard_Other_Preview;
                    this.SelectCard_Other_PreviewState(frameParam);
                    break;
            }
        }

        private void InitState()
        {
            if (SelectView != null)
            {
                SelectView.IsEquip(false);
                SelectView = null;
            }

            if (paramBuffer != null)
            {
                this.paramBuffer.selectedDecoCard = null;
            }

            this.enjoyButton.enabled = false;
            this.enjoyButton.gameObject.SetActive(false);
            
            this.resetButton.enabled = false;
            
            this.changeButton.enabled = false;
            this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(0);
            
            this.top.gameObject.SetActive(false);
            this.emptyObj.SetActive(true);
            this.borderNameBg.gameObject.SetActive(false); 
            this.selectedCard.gameObject.SetActive(false);
        }
        
        private void SelectCard_BaseState(Params param)
        {
            this.scroller.ReloadData(this.scroller.NormalizedScrollPosition);
            
            paramBuffer = param;
            
            this.enjoyButton.enabled = true;
            this.enjoyButton.gameObject.SetActive(true);
            
            this.resetButton.enabled = false;
            
            this.changeButton.enabled = false;
            this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(0);
            
            this.top.gameObject.SetActive(true);
            this.emptyObj.SetActive(false);
            this.borderNameBg.gameObject.SetActive(true); 
            this.selectedCard.gameObject.SetActive(true);
            
            WWWFile.DownloadPath imageAddress = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, 
                AssetPathController.PATH_FOLDER_ASSETS + SBDataSheet.Instance.CardFramePartsSon[1].GetCardFrameResourceByResource().ImageAddress);
            
            this.paramBuffer.selectedDecoCard.borderPath = imageAddress;
            this.frameText.text = LocaleController.GetFrameLocale(1);
            this.selectedCard.Refresh(param.selectedDecoCard);
        }
        
        private void SelectCard_Base_PreviewState(MyCardBorderRowCellView.Params frameParams)
        {
            this.enjoyButton.enabled = true;
            this.enjoyButton.gameObject.SetActive(true);
            
            this.resetButton.enabled = true;
            
            this.changeButton.enabled = true;
            this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(1);
            
            this.top.gameObject.SetActive(true);
            this.emptyObj.SetActive(false);
            this.borderNameBg.gameObject.SetActive(true); 
            this.selectedCard.gameObject.SetActive(true);

            this.frameText.text = frameParams.name;
            this.paramBuffer.selectedDecoCard.borderPath = frameParams.iconImageAddress;
            this.selectedCard.Refresh(param.selectedDecoCard);
        }
        
        private void SelectCard_OtherState(Params param)
        {
            this.scroller.ReloadData(this.scroller.NormalizedScrollPosition);
            
            paramBuffer = param;
            
            this.enjoyButton.enabled = true;
            this.enjoyButton.gameObject.SetActive(true);
            
            this.resetButton.enabled = true;
            
            this.changeButton.enabled = false;
            this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(0);
            
            this.top.gameObject.SetActive(true);
            this.emptyObj.SetActive(false);
            this.borderNameBg.gameObject.SetActive(true); 
            this.selectedCard.gameObject.SetActive(true);
            
            WWWFile.DownloadPath imageAddress = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, 
                AssetPathController.PATH_FOLDER_ASSETS + SBDataSheet.Instance.CardFramePartsSon[paramBuffer.equipPartsCode].GetCardFrameResourceByResource().ImageAddress);
            
            this.paramBuffer.selectedDecoCard.borderPath = imageAddress;
            this.frameText.text = LocaleController.GetFrameLocale(paramBuffer.equipPartsCode);
            this.selectedCard.Refresh(param.selectedDecoCard);
        }
        
        private void SelectCard_Other_PreviewState(MyCardBorderRowCellView.Params frameParams)
        {
            this.enjoyButton.enabled = true;
            this.enjoyButton.gameObject.SetActive(true);
            
            this.resetButton.enabled = true;
            
            this.changeButton.enabled = true;
            this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(1);
            
            this.top.gameObject.SetActive(true);
            this.emptyObj.SetActive(false);
            this.borderNameBg.gameObject.SetActive(true); 
            this.selectedCard.gameObject.SetActive(true);
            
            this.frameText.text = frameParams.name;
            this.paramBuffer.selectedDecoCard.borderPath = frameParams.iconImageAddress;
            this.selectedCard.Refresh(param.selectedDecoCard);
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
            return 2;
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
            
            cellView.SetData(this.onEventListener, di, (rowCellView) =>
            {
                rowCellView.BindEvent(MyCardBorderRowCellView.EVENT.Click, (evt, arg) =>
                {
                    this.scroller.ReloadData(this.scroller.NormalizedScrollPosition);
                    
                    switch (this.state)
                    {
                        case State.SelectCard_Base:
                            this.ChangeState(State.SelectCard_Base_Preview,null,rowCellView.Data);
                            this.SelectView = rowCellView;
                            this.SelectView.IsEquip(true);
                            break;
                        case State.SelectCard_Other:
                            this.ChangeState(State.SelectCard_Other_Preview,null,rowCellView.Data);
                            this.SelectView = rowCellView;
                            this.SelectView.IsEquip(true);
                            break;
                        case State.SelectCard_Base_Preview:
                            if (rowCellView == this.SelectView)
                            {
                                rowCellView.Data.isSame = !rowCellView.Data.isSame;
                            }
                            if (rowCellView.Data.isSame)
                            {
                                this.ChangeState(State.SelectCard_Base,paramBuffer);
                            }
                            else
                            {
                                this.ChangeState(State.SelectCard_Base_Preview,null,rowCellView.Data);
                                this.SelectView = rowCellView;
                                this.SelectView.IsEquip(true);
                            }
                            break;
                        case State.SelectCard_Other_Preview:
                            if (rowCellView == this.SelectView)
                            {
                                rowCellView.Data.isSame = !rowCellView.Data.isSame;
                            }
                            if (rowCellView.Data.isSame)
                            {
                                this.ChangeState(State.SelectCard_Other,paramBuffer);
                            }
                            else
                            {
                                this.ChangeState(State.SelectCard_Other_Preview,null,rowCellView.Data);
                                this.SelectView = rowCellView;
                                this.SelectView.IsEquip(true);
                            }
                            break;
                    }
                });
            });
            return cellView;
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
    }
}
