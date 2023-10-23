using Snowballs.Client.Foundation;
using Snowballs.Client.Type;
using EnhancedUI.EnhancedScroller;
using Snowballs.Client.Model;
using Snowballs.Client.View.MyCard;
using TMPro;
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

            public CardLargeView.Params selectedDecoCard;

            public MyCardBorderRowCellView.Params frameParams;
            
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
        
        private void Start()
        {
            this.scroller.Delegate = this;
            OnRefresh(paramBuffer, true);
        }
        
        public void OnRefresh(Params param, bool isInit=false)
        {
            paramBuffer = isInit ? null : param;

            var isSelectCard = !isInit && param.selectedDecoCard != null;
            
            this.enjoyButton.enabled = isSelectCard;
            this.enjoyButton.gameObject.SetActive(isSelectCard);
            
            this.resetButton.enabled = !isSelectCard;
            
            this.top.gameObject.SetActive(isSelectCard); 
            this.emptyObj.SetActive(!isSelectCard);
            this.borderNameBg.gameObject.SetActive(isSelectCard); 
            this.selectedCard.gameObject.SetActive(isSelectCard);
            
            if (isSelectCard)
            {
                this.selectedCard.Refresh(param.selectedDecoCard);

                RefreshFrame();
            }
            else
            {
                this.changeButton.enabled = false;
                this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(0);
            }
        }

        private void RefreshFrame()
        {
            var isFrame = paramBuffer.frameParams != null;
            this.frameText.text = isFrame ? paramBuffer.frameParams.name : LocaleController.GetLocale(GameStorage.PlayerStorage.dummyFrameParts[0].GetCardFrameLocaleByNameLocale());
            
            WWWFile.DownloadPath imageAddress = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, 
                AssetPathController.PATH_FOLDER_ASSETS + GameStorage.PlayerStorage.dummyFrameParts[0].GetCardExtraResourceByIconImage().Address);
            this.selectedCard.FrameRefresh(isFrame ? paramBuffer.frameParams.iconImageAddress : imageAddress);
            
            this.changeButton.enabled = isFrame;
            
            if (paramBuffer.frameParams != null)
            {
                this.selectNum = paramBuffer.frameParams.count;
                this.SelectView.IsEquip(true);
                    
                this.resetButton.enabled = true;
                
                this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(1);
            }
            else
            {
                if (SelectView != null)
                {
                    this.SelectView.IsEquip(false);
                }
                this.SelectView = null;
                this.selectNum = -1;
                
                this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(0);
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

                    this.paramBuffer.frameParams = rowCellView.Data;
                    this.SelectView = rowCellView;
                    
                    this.OnRefresh(this.paramBuffer);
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
