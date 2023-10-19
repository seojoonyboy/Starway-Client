using Snowballs.Client.Foundation;
using Snowballs.Client.Type;
using EnhancedUI.EnhancedScroller;
using System.Collections.Generic;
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

            public List<MyCardPartStatusView.Param> partParams;
     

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
        
        
        [Header("Bottom")]
        [SerializeField] private GameObject resetObj;
        [SerializeField] private GameObject enjoyObj;
        [SerializeField] private GameObject selectObj;
        [SerializeField] private GameObject changeObj;
        [SerializeField] private GameObject borderNameBg;
        
        
        [SerializeField] private Button enjoyButton;
        [SerializeField] private Button changeButton;
        
        [SerializeField] private SpriteMulti changeSpriteMulti;
        
        [SerializeField] private TextMeshProUGUI frameText;
        
        
        [Header("EnhancedScroller")]
        [SerializeField] private EnhancedScroller scroller;
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
        private int selectNum = 0;
        
        
        [Header("Etc")]
        MyCardBorderCellView.OnEventListener onEventListener;
        
        private Params paramBuffer = null;
        public Params param => this.paramBuffer;
        
        private void Start()
        {
            this.scroller.Delegate = this;
            Init();
        }

        public void Init()
        {
            this.top.gameObject.SetActive(false); 
            this.borderNameBg.gameObject.SetActive(false);
            
            this.enjoyButton.enabled = false;
            this.enjoyObj.SetActive(false);

            this.changeButton.enabled = false;
            this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(0);
        }
        
        public void OnRefresh(Params param)
        {
            paramBuffer = param;

            if (param.selectedDecoCard != null)
            {
                this.emptyObj.SetActive(false);
                this.enjoyButton.enabled = true;
                this.enjoyButton.gameObject.SetActive(true);
                
                this.changeButton.enabled = true;
                this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(1);
                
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
            }
            else
            {
                this.selectedCard.gameObject.SetActive(false);
                this.emptyObj.SetActive(true);
                this.enjoyButton.enabled = false;
                this.enjoyButton.gameObject.SetActive(false);
                this.borderNameBg.gameObject.SetActive(false); 
                this.top.gameObject.SetActive(false); 
                
                this.changeButton.enabled = false;
                this.changeButton.GetComponent<Image>().sprite = this.changeSpriteMulti.GetSprite(1);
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
            return 1;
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
                    
                    EquipData(rowCellView);
                    
                });
            });
            return cellView;
        }

        private void EquipData(MyCardBorderRowCellView rowCellView)
        {
            selectNum = rowCellView.Data.count;
            GameStorage.PlayerStorage.EquipFrame(rowCellView.Data.code);
            this.frameText.text = LocaleController.GetLocale(GameStorage.PlayerStorage.dummyFramePart.GetCardFrameLocaleByNameLocale());
            this.selectedCard.FrameRefresh(rowCellView.Data.iconImageAddress);
            rowCellView.SelectUI();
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
