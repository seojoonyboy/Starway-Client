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
    public class MyCardDecorateView : View, IEnhancedScrollerDelegate
    {

        public class Params
        {
            public WWWFile.DownloadPath selectedPackagePath;

            public CardLargeView.Params decorationCard;
            public CardLargeView.Params currentCard;

            public List<MyCardPartStatusView.Param> partParams;
            //public string decoTitle;

            //public bool isFullSet;
            //  public string fullSetTitle;
            // public string fullSetDesc;

            public string decoDesc;
            public string decoPayValue;

            public string decoTicketValue;

            //public string currentCardText;

            public CardGradeType grade;
            public string gradeText;

            public string detailButtonText;
            public string probabilityButtonText;
            public string decoAreaButtonText;

            public string decoButtonText;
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
        }



        [SerializeField] private RawImage package;

        [SerializeField] private CardLargeView decorationCard;
        [SerializeField] private DOTweenAnimation tweenCard;
        [SerializeField] private CardLargeView currentCard;

        [SerializeField] private TMP_Text detailButtonText;
        [SerializeField] private TMP_Text probabilityButtonText;

        [SerializeField] private TMP_Text decoAreaButtonText;

        [SerializeField] private GameObject goldPayButton;
        [SerializeField] private TMP_Text goldPayButtonText;
        [SerializeField] private TMP_Text decoPayValue;

        [SerializeField] private GameObject ticketPayButton;
        [SerializeField] private TMP_Text ticketPayButtonText;
        [SerializeField] private TMP_Text decoTicketPayValue;

        [SerializeField] private Image grade;
        [SerializeField] private SpriteMulti gradeSprites;

        [SerializeField] private TMP_Text gradeName;

        [SerializeField] private List<Animation> partsAnim;


        [SerializeField] private Animation backgroundAnim;
        [SerializeField] private Animation borderAnim;
        [SerializeField] private Animation upperLeftAnim;
        [SerializeField] private Animation upperRightAnim;
        [SerializeField] private Animation bottomLeftAnim;
        [SerializeField] private Animation bottomRightAnim;
        [SerializeField] private Animation decoAnim;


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

        // 스크롤에서 생성되어지는 프리팹
        [SerializeField] private List<MyCardPartStatusView> parts;

        public List<MyCardPartStatusView> Parts
        {
            get
            {
                return this.parts;
            }
        }

        [SerializeField] private ParticleSystem particle;
        [SerializeField] private GameObject particleBackground;

        PackageScrollCellView.OnGetParamDelegate onGetParamDelegate;

        PackageScrollCellView.OnClickDelegate onClickDelegate;

        Params paramBuffer = null;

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

            this.package.SetTexture(param.selectedPackagePath, true);

            this.detailButtonText.text = param.detailButtonText;
            this.probabilityButtonText.text = param.probabilityButtonText;
            this.decoAreaButtonText.text = param.decoAreaButtonText;

            this.goldPayButtonText.text = this.ticketPayButtonText.text = param.decoButtonText;

            this.decorationCard.Refresh(param.decorationCard);
            this.currentCard.Refresh(param.currentCard);

           // this.decoTitle.text = param.decoTitle;

            /*if(param.isFullSet)
            {
                this.decoFullSet.gameObject.SetActive(true);
                this.decoDesc.gameObject.SetActive(false);

                this.decoFullSetTitle.text = param.fullSetTitle;
                this.decoFullSetDesc.text = param.fullSetDesc;
            }
            else
            {
                this.decoFullSet.gameObject.SetActive(false);
                this.decoDesc.gameObject.SetActive(true);
                this.decoDesc.text = param.decoDesc;
            }*/

            
            this.decoPayValue.text = param.decoPayValue;

            //this.currentCardText.text = param.currentCardText;

            this.grade.sprite = this.gradeSprites.GetSprite((int)param.grade - 1);

            this.gradeName.text = param.gradeText;

            for(int i = 0; i < parts.Count; i ++)
            {
                this.parts[i].Refresh(param.partParams[i]);
            }
        }

        /*public void OnDecoRefresh(Params param)
        {
            if (param.isFullSet)
            {
                this.decoFullSet.gameObject.SetActive(true);
                this.decoDesc.gameObject.SetActive(false);

                this.decoFullSetTitle.text = param.fullSetTitle;
                this.decoFullSetDesc.text = param.fullSetDesc;
            }
            else
            {
                this.decoFullSet.gameObject.SetActive(false);
                this.decoDesc.gameObject.SetActive(true);
                this.decoDesc.text = param.decoDesc;
            }
        }*/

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
            this.decoPayValue.text = goldPrice;
            this.decoTicketPayValue.text = decoPrice;

            if(type == DecoPaymentType.Gold)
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
            this.package.SetTexture(param.selectedPackagePath, true);
        }

        public void OnRefreshDecoCard(Params param, Action callback)
        {
            particleBackground.SetActive(true);
            StartCoroutine(StartCardTween(param, callback));
        }

        IEnumerator StartCardTween(Params param, Action callback)
        {
            yield return new WaitForSeconds(0.1f);

            this.particle.Play();

            yield return new WaitForSeconds(0.4f);

            this.decorationCard.Refresh(param.decorationCard);


            yield return new WaitForSeconds(0.7f);
            /*var wfef = new WaitForEndOfFrame();
            do
            {
                yield return wfef;
            } while (this.particle.isPlaying);*/

            particleBackground.SetActive(false);
            callback();
        }


        public void SetData(int maxCount, float width, PackageScrollCellView.OnGetParamDelegate onGetParamDelegate, PackageScrollCellView.OnClickDelegate onClickDelegate)
        {
            this.cellWidth = width;

            this.maxCount = maxCount;

            this.onGetParamDelegate = onGetParamDelegate;
            this.onClickDelegate = onClickDelegate;

            this.scroller.ReloadData();
        }

        public void ReSize()
        {
            this.scroller.RefreshActiveCellViews();
        }

        public int GetNumberOfCells(EnhancedScroller scroller)
        {
            return this. maxCount;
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

            cellView.SetData(this.onGetParamDelegate, onClickDelegate);
            return cellView;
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
    }
}
