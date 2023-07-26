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
    public class MyCardMainDecorationView : View, IEnhancedScrollerDelegate
    {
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

        public enum EVENT
        {
            Back,
            MyCard,
            Lobby,
            Help,
            ItemDetail,
            ItemProbability,
            Decoration,
            Apply,
            Area,
            Enjoy,
            SelectCard,


            Empty,
            Release,
        }



        [SerializeField] private CardLargeView selectedCard;

        [SerializeField] private List<Animation> partsAnim;

        [SerializeField] private GameObject fullSet;
        [SerializeField] private DOTweenAnimation fullSetAnim;
        [SerializeField] private TMP_Text fullSetName;
        [SerializeField] private TMP_Text fullSetTitle;

        // 기본 Cell의 너비 값.
        [SerializeField] private float cellWidth;

        // 총 아이템 개수.
        private int maxCount;

        // 스크롤
        [SerializeField] private EnhancedScroller scroller;

        // 스크롤에서 생성되어지는 프리팹
        [SerializeField] private EnhancedScrollerCellView cellViewPrefab;

        [SerializeField] private DecoPackageItemFlickSnap flickSnap;

        [SerializeField] private List<MyCardPartStatusView> parts;

        public List<MyCardPartStatusView> Parts
        {
            get
            {
                return this.parts;
            }
        }

        [SerializeField] private GameObject particle;
        [SerializeField] private GameObject particleBackground;

        [SerializeField] private GameObject noneObj;
        [SerializeField] private GameObject infoObj;


        [Header("Info")]
        [SerializeField] private RawImage nameImage;

        [SerializeField] private TMP_Text themeText;
        [SerializeField] private TMP_Text cardText;

        [SerializeField] private GameObject starObj;
        [SerializeField] private GameObject[] stars;

      //  [SerializeField] private GameObject gradeUpButton;
      //  [SerializeField] private GameObject gradeUpNew;

        [SerializeField] private TMP_Text levelTitle;
        [SerializeField] private TMP_Text levelText;

        [SerializeField] private Image levelGauge;


        [SerializeField] private TMP_Text decoTitle;
        [SerializeField] private TMP_Text decoCount;

        [SerializeField] private TMP_Text scoreModeTitle;

        [SerializeField] private TMP_Text bonusTitle;
        [SerializeField] private TMP_Text bonusScore;

        [SerializeField] private TMP_Text bonusMaxTitle;
        [SerializeField] private TMP_Text bonusMaxScore;

        /*  [SerializeField] private GameObject levelSectionObj;
          [SerializeField] private TMP_Text levelSection;
          [SerializeField] private GameObject[] levelIcons;
          [SerializeField] private GameObject levelHelpButton;*/


        [SerializeField] private Button leftDecoButton;
        [SerializeField] private Button rightDecoButton;



        [SerializeField] private GameObject goldPayButton;
        [SerializeField] private TMP_Text decoGoldPayValue;

        [SerializeField] private GameObject ticketPayButton;
        [SerializeField] private TMP_Text decoTicketPayValue;

        [SerializeField] private Button releaseButton;

        [SerializeField] private Button decoButton;

        PackageScrollCellView.OnGetParamDelegate onGetParamDelegate;

        PackageScrollCellView.OnClickProbablityDelegate onClickProbablityDelegate;
        PackageScrollCellView.OnClickInfoDelegate onClickInfoDelegate;

        [SerializeField] private TMP_Text decoSelectText;
        [SerializeField] private TMP_Text releaseButtonText;
        [SerializeField] private TMP_Text decoButtonText;


        [SerializeField] private TMP_Text nameText1;
        [SerializeField] private TMP_Text nameText2;

        [SerializeField] private float decorationEffectWaitSec = 3.0f;
        
        Action<int> CompleteCallback;

        Params paramBuffer = null;

        int pageIndex;
        bool isTween = false;

        public void Start()
        {
            this.scroller.Delegate = this;

            this.decoSelectText.text = LocaleController.GetSystemLocale(190);
            this.releaseButtonText.text = LocaleController.GetSystemLocale(191);
            this.decoButtonText.text = LocaleController.GetSystemLocale(192);

            if (this.nameText1 != null)
            {
                this.nameText1.text = "KWON";
                // 나중에 로케일 넣어야함.
            }

            if (this.nameText2 != null)
            {
                this.nameText2.text = "EUN BI";
                // 나중에 로케일 넣어야함.
            }
        }

        public Params GetParam()
        {
            if (this.paramBuffer == null)
                return this.paramBuffer = new Params();

            return this.paramBuffer;
        }

        public override void Refresh()
        {
            this.particleBackground.gameObject.SetActive(false);
            scroller.Delegate = this;
        }

        public void RefreshItem()
        {
            this.scroller.RefreshActiveCellViews();
        }

        public void OnRefresh(Params param)
        {
            paramBuffer = param;

            if (param.selectedDecoCard != null)
            {
                this.nameImage.SetTexture(param.namePath);

                this.themeText.text = param.themeText;
                this.cardText.text = param.cardText;

                for (int i = 0; i < this.stars.Length; i++)
                {
                    if (i < (int)param.grade)
                    {
                        this.stars[i].gameObject.SetActive(true);
                    }
                    else
                    {
                        this.stars[i].gameObject.SetActive(false);
                    }
                }

                this.levelTitle.text = param.levelTitle;
                this.levelText.text = param.levelText;

                this.levelGauge.fillAmount = param.gaugeValue;

                this.decoTitle.text = param.decoTitle;
                this.decoCount.text = param.decoText;

                this.scoreModeTitle.text = param.scoreModeTitle;

                this.bonusTitle.text = param.bonusTitle;
                this.bonusScore.text = param.bonusScore;

                this.bonusMaxTitle.text = param.bonusMaxTitle;
                this.bonusMaxScore.text = param.bonusMaxScore;

                this.noneObj.gameObject.SetActive(false);
                this.infoObj.gameObject.SetActive(true);
                this.selectedCard.gameObject.SetActive(true);
                this.selectedCard.Refresh(param.selectedDecoCard);
                this.releaseButton.interactable = true;
                this.decoButton.interactable = true;
            }
            else
            {
                this.noneObj.gameObject.SetActive(true);
                this.infoObj.gameObject.SetActive(false);
                this.selectedCard.gameObject.SetActive(false);
                this.releaseButton.interactable = false;
                this.decoButton.interactable = false;
            }

            for(int i = 0; i < parts.Count; i ++)
            {
                this.parts[i].Refresh(param.partParams[i]);
            }
        }
  
        public void ShowFullSetEffect(string setName, string setTitle)
        {
            this.fullSetName.text = setName;
            this.fullSetTitle.text = setTitle;

            this.fullSet.gameObject.SetActive(true);

            this.fullSetAnim.DORewind();
            this.fullSetAnim.DOPlay();
        }

        public void ShowEffect(int index)
        {
            if (partsAnim[index] != null)
            {
                partsAnim[index].Rewind();
                partsAnim[index].Play();
            }
        }

        public enum DecoPaymentType
        {
            DecoTicket,
            Gold,
        }

        public void OnRefreshGachaPrice(string goldPrice, string decoPrice, DecoPaymentType type)
        {
            this.decoGoldPayValue.text = goldPrice;
            this.decoTicketPayValue.text = decoPrice;

            if (type == DecoPaymentType.Gold)
            {
                this.goldPayButton.gameObject.SetActive(true);
                this.ticketPayButton.gameObject.SetActive(false);
            }
            else
            {
                this.goldPayButton.gameObject.SetActive(false);
                this.ticketPayButton.gameObject.SetActive(true);
            }
        }

        public void OnRefreshSelectItem(Params param)
        {
            Debug.Log("Will be change.");
        }

        public void OnRefreshDecoCard(Params param, Action callback)
        {
            particleBackground.SetActive(true);
            StartCoroutine(StartCardTween(param, callback));
        }

        IEnumerator StartCardTween(Params param, Action callback)
        {
            yield return new WaitForSeconds(0.1f);

            this.particle.SetActive(true);

            yield return new WaitForSeconds(0.4f);

            this.selectedCard.Refresh(param.selectedDecoCard);

            yield return new WaitForSeconds(this.decorationEffectWaitSec);

            particleBackground.SetActive(false);
            this.particle.SetActive(false);
            callback();
        }


        public void SetData(int maxCount, PackageScrollCellView.OnGetParamDelegate onGetParamDelegate, PackageScrollCellView.OnClickProbablityDelegate onClickProbablityDelegate, PackageScrollCellView.OnClickInfoDelegate onClickInfoDelegate, Action<int> CompleteCallback)
        {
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


        public void JumpToDataIndexImmediate(int index)
        {
            this.pageIndex = index;

            this.isTween = true;
            this.scroller.JumpToDataIndex(this.pageIndex, 0, 0, false, loopJumpDirection: EnhancedScroller.LoopJumpDirectionEnum.Closest, jumpComplete: () =>
            {
                StartCoroutine(ScorllEnd());
            });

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


        public void OnClickBack(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Back, go);
        }

        public void OnClickMyCard(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.MyCard, go);
        }

        public void OnClickLobby(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Lobby, go);
        }

        public void OnClickHelp(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Help, go);
        }

        public void OnClickItemDetail(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.ItemDetail, go);
        }

        public void OnClickItemProbability(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.ItemProbability, go);
        }


        public void OnClickCardDecoTry(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Decoration, go);
        }


        public void OnClickCardDecoApply(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Apply, go);
        }


        public void OnClickCardDecoArea(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Area, go);
        }

        public void OnClickCardEnjoy(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Enjoy, go);
        }

        public void OnClickSelectCard(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.SelectCard, go);
        }



        public void OnClickCardEmpty(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Empty, go);
        }

        public void OnClickRelease(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Release, go);
        }

        public void RemoveAllBindEvent()
        {
            if (this.Events != null)
            {
                foreach(var e in this.Events)
                {
                    this.Events.Remove(e.Key.GetHashCode());
                }

                this.Events = null;
            }
        }
    }
}
