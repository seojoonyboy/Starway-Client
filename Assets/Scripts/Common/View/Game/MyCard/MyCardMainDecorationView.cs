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
     

            public string decoDesc;
            public string decoPayValue;

            public string decoTicketValue;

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
            Init();
        }

        private void Init()
        {
            this.selectedCard.gameObject.SetActive(false);
            this.emptyObj.SetActive(true);
            
            this.borderNameBg.gameObject.SetActive(false); 
            this.top.gameObject.SetActive(false); 
            
            this.enjoyButton.enabled = false;
            this.enjoyButton.gameObject.SetActive(false);
                
            this.changeButton.enabled = false;
            this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(0);

            this.resetButton.enabled = false;
        }
        
        public void OnRefresh(Params param)
        {
            // 맨 처음 저장된 테두리데이터
            paramBuffer = param;
            if (param.selectedDecoCard != null)
            {
                this.enjoyButton.enabled = true;
                this.enjoyButton.gameObject.SetActive(true);
                
                this.resetButton.enabled = false;
                
                this.top.gameObject.SetActive(true); 
                this.emptyObj.SetActive(false);
                this.borderNameBg.gameObject.SetActive(true); 
                this.selectedCard.gameObject.SetActive(true);
                this.selectedCard.Refresh(param.selectedDecoCard);

                if (param.frameParams != null)
                {
                    this.frameText.text = paramBuffer.frameParams.name;
                    this.selectNum = paramBuffer.frameParams.count;
                    this.selectedCard.FrameRefresh(paramBuffer.frameParams.iconImageAddress);
                    this.SelectView.IsEquip(true);
                    
                    this.resetButton.enabled = true;
                    
                    this.changeButton.enabled = true;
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
                
                    this.frameText.text = LocaleController.GetLocale(GameStorage.PlayerStorage.dummyFrameParts[0].GetCardFrameLocaleByNameLocale());
                    WWWFile.DownloadPath iconImageAddress = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, 
                        AssetPathController.PATH_FOLDER_ASSETS + GameStorage.PlayerStorage.dummyFrameParts[0].GetCardExtraResourceByIconImage().Address);
                
                    this.selectedCard.FrameRefresh(iconImageAddress);
                    
                    this.changeButton.enabled = false;
                    this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(0);
                }
            }
            else
            {
                Init();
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
    }
}
