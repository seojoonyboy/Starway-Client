using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Cysharp.Threading.Tasks;
using Snowballs.Client.Controller.Etc;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Client.View;
using Snowballs.Client.View.PopupStorePopup;
using Snowballs.Network;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using UnityEngine;

using Snowballs.Sheets.Data;
using Snowballs.Util;
using SuperScrollView;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PopupStorePopup : Popup
{
    [SerializeField] 
    private PopupStorePackageView packageItemView;

    [SerializeField] 
    private LoopListView2 loopListView;

    private List<PopupStoreStorage.PopupStoreData> availablePopupStoreList;

    [SerializeField]
    private GameObject leftArrowObj;
    
    [SerializeField] 
    private GameObject rightArrowObj;

    [SerializeField] 
    private TextMeshProUGUI arrowLeftText, arrowRightText;

    [SerializeField] 
    private ContentSizeFitter textAreaSizeFitter;
    
    [Space(10)] 
    [SerializeField] private GameObject purchaseButton;
    [SerializeField] private Button purchaseButtonComp;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI remainCountText;
    [SerializeField] private RawImage paymentIconImage;
    [SerializeField] private Texture2D emptyIconImage;

    private Dictionary<int, Coroutine> remainTimeTasks;
    
    private int selectedIndex = 0;
    private bool _isDragging = false;
    private Vector2 _dragStartPosition = Vector2.zero;

    public new class Params : Popup.Params
    {
        public List<PopupStoreStorage.PopupStoreData> packageDisplayList;
        public bool isAutoOpened = false;
    }
    
    public Func<DateTime> timeFunc = () =>
    {
        return SBTime.Instance.ServerTime;
    };

    public override void OnOpen()
    {
        base.OnOpen();

        Params pB = this.paramBuffer as Params;

        this.availablePopupStoreList = pB.packageDisplayList;

        this.InitPagination();
        
        this.loopListView.InitListView(availablePopupStoreList.Count, OnGetItemByIndex);

        this.loopListView.mOnSnapNearestChanged = OnScrollChanged;
        
        this.InitArrowState();

        //유저가 직접 팝업 로비 아이콘을 클릭해서 오픈했을 때 레드닷을 제거한다.
        if (!pB.isAutoOpened)
        {
            string[] redDotArgs = new string[] { "Game", "MainMenu:SelectLobby" };
            RedDotRecorder.Instance.RemoveRedDot(redDotArgs);
        }
        
        //패키지 갯수만큼 타이머를 각각 돌린다.
        //각각에 대한 남은 시간을 보여줘야 함
        this.remainTimeTasks = new Dictionary<int, Coroutine>();

        for (int i = 0; i < this.availablePopupStoreList.Count; i++)
        {
            CancellableSignal signal = new CancellableSignal(() => { return this == null; });
            Coroutine task = StartCoroutine(RemainingTimeTask(i, signal, this.availablePopupStoreList[i].EndTime));

            if (!this.availablePopupStoreList.Exists(x => x.Code == this.availablePopupStoreList[i].Code))
            {
                this.remainTimeTasks.Add( this.availablePopupStoreList[i].Code, task);   
            }
        }
        
        this.loopListView.mOnBeginDragAction = OnBeginDrag;
        this.loopListView.mOnEndDragAction = OnEndDrag;

        GameStorage.PopupStoreStorage.OnPopupStoreChanged += OnPopupStoreChanged;
    }

    private void OnPopupStoreChanged()
    {
        this.result = new Result();
        this.result.args = true;
        
        this.OnTriggerX();
    }

    private void OnEndDrag()
    {
        if (_isDragging)
        {
            _isDragging = false;

            var delta = this.loopListView.PointerEventData.position - _dragStartPosition;

            bool isLeftDrag = delta.x > 0;
            if (isLeftDrag)
            {
                this.OnClickLeftArrowButton();
            }
            else
            {
                this.OnClickRightArrowButton();
            }
        }
    }

    private void OnBeginDrag()
    {
        _isDragging = true;
        _dragStartPosition = this.loopListView.PointerEventData.position;
    }

    private void UpdatePurchaseButtonCondition()
    {
        var selectedStoreData = this.availablePopupStoreList[this.selectedIndex];
        var storeData = selectedStoreData.StoreData;
        
        if (selectedStoreData.IsInApp)
        {
            this.paymentIconImage.gameObject.SetActive(false);
            this.priceText.text = LocaleController.GetLocalePrice(storeData);
            
            //인앱은 텍스트 가운데 정렬
            this.priceText.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Center;
        }
        else
        {
            //파일 불러오는 동안 잠시 안보이게 투명 이미지로 세팅해준다.
            this.paymentIconImage.texture = this.emptyIconImage;
            this.paymentIconImage.gameObject.SetActive(true);
            
            this.priceText.text = storeData.BuyItemCnt.ToString();
            
            var itemResourcePath = TextureController
                .GetTexturePath(SBDataSheet.Instance.ItemResource[storeData.PopUpStoreUseItem]);
            this.paymentIconImage.SetTexture(itemResourcePath);
            
            //일반 구매는 텍스트 좌측 정렬
            this.priceText.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.Left;
        }
        
        StringBuilder remainCountTextSB = new StringBuilder();
        remainCountTextSB
            .Append("구매 횟수 ")
            .Append(selectedStoreData.BuyCount)
            .Append("/")
            .Append(storeData.LimitedPurchase);
        this.remainCountText.text = remainCountTextSB.ToString();
    }

    private void InitPagination()
    {
        this.arrowLeftText.text = (this.selectedIndex + 1).ToString();
        this.arrowRightText.text = this.availablePopupStoreList.Count.ToString();

        CoroutineTaskManager.AddTask(UpdateSizeFitter());
        
        IEnumerator UpdateSizeFitter()
        {
            this.textAreaSizeFitter.enabled = false;
            yield return new WaitForEndOfFrame();
            this.textAreaSizeFitter.enabled = true;   
        }
    }

    private void InitArrowState()
    {
        if (this.availablePopupStoreList.Count <= 1)
        {
            this.leftArrowObj.SetActive(false);
            this.rightArrowObj.SetActive(false);
        }
        else
        {
            this.leftArrowObj.SetActive(true);
            this.rightArrowObj.SetActive(true);
        }
    }

    private PopupStorePackageView currentItemView;

    private void OnScrollChanged(LoopListView2 arg1, LoopListViewItem2 arg2)
    {
        this.currentItemView = arg2.GetComponent<PopupStorePackageView>();
        
        int dataIndex = this.selectedIndex = arg1.CurSnapNearestItemIndex;

        this.leftArrowObj.SetActive(dataIndex > 0);
        this.rightArrowObj.SetActive(dataIndex < this.availablePopupStoreList.Count - 1);
    }

    private LoopListViewItem2 OnGetItemByIndex(LoopListView2 listView, int index)
    {
        if (this.availablePopupStoreList == null) return null;
        if (this.availablePopupStoreList.Count == 0) return null;
        
        if (index < 0 || index >= this.availablePopupStoreList.Count)
        {
            return null;
        }
        
        LoopListViewItem2 item = null;
        item = listView.NewListViewItem("PopupPackage");
        
        PopupStorePackageView itemData = item.GetComponent<PopupStorePackageView>();
        PopupStorePackageView.Params itemParm = new PopupStorePackageView.Params();
        itemParm.popupStoreData = this.availablePopupStoreList[index];
        itemParm.onClickAction = OnBannerAreaClicked;
        itemData.OnRefresh(itemParm);
        
        return item;
    }

    IEnumerator RemainingTimeTask(int dataIndex, CancellableSignal signal, DateTime endTime)
    {
        var wfef = new WaitForEndOfFrame();

        DateTime now;
        TimeSpan remainingTime;
            
        bool isPassEndTaskCalled = false;
        do
        {
            now = SBTime.Instance.ServerTime;

            if (now <= endTime)
            {
                remainingTime = endTime - now;
                this.UpdateRemainingTime(dataIndex, remainingTime);
            }
            else
            {
                StartCoroutine(this.OnEndTime(dataIndex));
            }
            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (now <= endTime);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        GameStorage.PopupStoreStorage.OnPopupStoreChanged -= OnPopupStoreChanged;
    }

    private void UpdateRemainingTime(int dataIndex, TimeSpan timeSpan)
    {
        var currentPageIndex = this.loopListView.CurSnapNearestItemIndex;
        if(currentPageIndex != dataIndex) return;

        var remainTime = this.availablePopupStoreList[dataIndex].RemainTime;
        
        if(this.currentItemView != null)
            this.currentItemView.UpdateRemainTimeUI(remainTime);
        
        this.UpdatePurchaseButtonCondition();
        // this.remainTimeText.text = remainTime.ToString("HH:mm:ss");
    }
    
    private IEnumerator OnEndTime(int dataIndex)
    {
        SBDebug.Log(dataIndex + "번째 상품 만료됨");
        
        if (this.availablePopupStoreList.Count == 0)
        {
            this.purchaseButtonComp.interactable = false;
        }
        else
        {
            yield return new WaitForSeconds(0.2f);
            
            GameStorage.PopupStoreStorage
                .RemoveAvailablePopupStore(this.availablePopupStoreList[dataIndex].Code);
            
            this.availablePopupStoreList.RemoveAt(dataIndex);
        }
    }

    private void OnBannerAreaClicked(PopupStorePackageView.OnClickParams arg)
    {
        var selectedStoreData = arg.selectedPopupStoreData;
        this.OnClickPurchaseButton();
    }
    
    //구매 버튼 클릭
    public void OnClickPurchaseButton()
    {
        if(this.availablePopupStoreList == null) return;
        if(this.availablePopupStoreList.Count == 0) return;

        var selectedStoreData = this.availablePopupStoreList[this.selectedIndex];
        SBDebug.Log(
            string.Format("PopupStore code {0} 상품 구매 시도", 
                selectedStoreData.Code)
        );
        
        this.Hide();
        
        ViewController.OpenBuyConfirmPopup((isOk) =>
        {
            if (isOk)
            {
                var networkManager = GameScene.Instance.NetworkManager;
                
                if (selectedStoreData.IsInApp)
                {
#if UNITY_EDITOR
                    SBDebug.LogWarning("UNITY_EDITOR 에서는 인앱상품을 지원하지 않습니다.");
                    this.Show();
                    return;
#endif
                    string sku = selectedStoreData.Sku;
                    var (requestDto,_) = CommonProcessController.GetPopupStoreRequestDto(
                        selectedStoreData, 
                        0, sku, 
                        string.Empty,
                        String.Empty
                    );
                    
                    LoadingIndicator.Show();                                                //로딩 인디케이터 활성화
                    
                    //1. 구매 가능 상황인지 확인
                    networkManager.InAppPopupStoreCheck(requestDto, (response) =>
                    {
                        //case. 구매 불가능한 상황
                        if (response == null || (ResponseCode)response.code != ResponseCode.OK) {
                            LoadingIndicator.Hide();                                        //로딩 인디케이터 비활성화
                            return;
                        }
                        
                        //2. 구매 프로토콜 진행 시작
                        PurchaseController.BuyProduct(
                            sku, 
                            //OnRequestGameCallback...
                            (sku, purchaseData, appAccountToken, cb) =>
                            {
                                //3. 구글, 애플 결제 완료 후 우리 게임서버로 전달.
                                CommonProcessController.BuyFromPopUp(
                                    selectedStoreData, 
                                    0, 
                                    sku, 
                                    purchaseData, 
                                    appAccountToken, 
                                    cb
                                );
                            }, 
                            //OnRequestAckCallback...
                            (buyNo, dataCode, cb) =>
                            {
                                //4. Ack 처리 요청
                                CommonProcessController.Ack(CommonProcessController.AckType.PopupStore, buyNo, dataCode, cb);
                            }, 
                            //OnPurchaseResultCallback...
                            (purchaseResult) =>
                            {
                                //OnPurchaseResultCallback 성공 결과
                                if (purchaseResult.ResponseCode == ResponseCode.OK)
                                {
                                    if (purchaseResult.AckResponseCode == ResponseCode.OK)
                                    {
                                        LoadingIndicator.Hide();                            //로딩 인디케이터 비활성화

                                        this.Hide();
                                        
                                        ViewController.OpenRewardPopup(purchaseResult.AcquiredDto, () =>
                                        {
                                            GameStorage.ItemStorage.GetReward(purchaseResult.AcquiredDto);
                                            
                                            this.Show();
                                            
                                            //팝업 상점을 닫아준다.
                                            this.OnTriggerX();
                                        });
                                    }
                                    //Ack 실패
                                    else
                                    {
                                        LoadingIndicator.Hide();
                                        
                                        this.Show();
                                            
                                        //팝업 상점을 닫아준다.
                                        this.OnTriggerX();
                                    }
                                }
                                else
                                {
                                    LoadingIndicator.Hide();
                                    this.Show();
                                }
                            });
                        }
                    );
                }
                else
                {
                    string sku = selectedStoreData.Sku;
                    
                    int itemProductionCode = selectedStoreData.StoreData.PopUpStoreUseItem;
                    var currencyItem = (PaymentItem)itemProductionCode;
                    int beforeCurrency = GameStorage.PlayerStorage.GetCurrencyItemValue(currencyItem);
                    int priceValue = selectedStoreData.StoreData.BuyItemCnt;
                    
                    int popupCode = 0;
                    switch (currencyItem)
                    {
                        //Note. 골드, 다이아 이외의 재화가 사용된다면 case 더 추가해 줘야함
                        case PaymentItem.Gold:
                            popupCode = 40;
                            break;
                        case PaymentItem.FreeDiamond:
                            popupCode = 41;
                            break;
                    }
                    
                    //프로토콜을 보내기 이전에 잔여 재화 검사
                    
                    //1. 재화 부족시
                    if (beforeCurrency < priceValue)
                    {
                        ViewController.OpenNotEnoughPopup(popupCode, (popupResponse) =>
                        {
                            if (currencyItem == PaymentItem.FreeDiamond)
                            {
                                ViewController.OpenBuyDiamondPopup((_isOnOk) =>
                                {
                                    //다이아몬드 구매팝업 -> 완료
                                    if (_isOnOk)
                                    {
                                        //재화 부족 팝업 닫기
                                        this.OnTriggerX();
                                    }
                                    //다이아몬드 구매팝업 -> 닫기
                                    else
                                    {
                                        this.Show();
                                    }
                                });
                            }
                            else if(currencyItem == PaymentItem.Gold)
                            {
                                ViewController.OpenBuyGoldPopup((_isOnOk) =>
                                {
                                    //골드 구매팝업 -> 완료
                                    if (_isOnOk)
                                    {
                                        //재화 부족 팝업 닫기
                                        this.OnTriggerX();
                                    }
                                    //골드 구매팝업 -> 닫기
                                    else
                                    {
                                        this.Show();
                                    }
                                });
                            }
                            else
                            {
                                this.Show();
                            }
                        });
                        return;
                    }
                    
                    CommonProcessController.BuyFromPopUp(
                        selectedStoreData, 
                        (PaymentItem)selectedStoreData.StoreData.PopUpStoreUseItem, 
                        sku, 
                        String.Empty, 
                        String.Empty,
                        (response, buyNo, dataCode) =>
                        {
                            SBDebug.Log("BuyFromPopUp buyNo : " + buyNo);
                            
                            // 팝업 상점 상품 구매 성공.
                            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                            {
                                GameStorage.PopupStoreStorage.RemoveAvailablePopupStore(selectedStoreData.Code);
                                
                                CommonProcessController.Ack(CommonProcessController.AckType.PopupStore, buyNo, dataCode, (ackResponse) =>
                                {
                                    // Ack 성공.
                                    if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                                    {
                                        LoadingIndicator.Hide();
                                        
                                        ViewController.OpenRewardPopup(response.data, () =>
                                        {
                                            // 얻은 재화를 갱신한다.
                                            GameStorage.ItemStorage.GetReward(response.data);
                                            this.Show();
                                            
                                            //팝업 상점을 닫아준다.
                                            
                                            this.OnTriggerX();
                                        });
                                    }
                                    // Ack 실패.
                                    else
                                    {
                                        LoadingIndicator.Hide();
                                        this.Show();
                                        
                                        //팝업 상점을 닫아준다.
                                        this.OnTriggerX();
                                    }
                                });
                            }
                            //  BuyFromRecommend 실패.
                            else
                            {
                                LoadingIndicator.Hide();
                                this.Show();
                            }
                        }
                    );
                    
                    LoadingIndicator.Show();        //로딩 인디케이터 활성화
                }
            }
            this.Show();
        });
    }

    public void OnClickLeftArrowButton()
    {
        var itemIndex = this.loopListView.CurSnapNearestItemIndex;
        itemIndex -= 1;
        if (itemIndex < 0) itemIndex = 0;
        this.loopListView.SetSnapTargetItemIndex(itemIndex, 0);
        this.loopListView.FinishSnapImmediately();
        
        this.arrowLeftText.text = (itemIndex + 1).ToString();
    }

    public void OnClickRightArrowButton()
    {
        var itemIndex = this.loopListView.CurSnapNearestItemIndex;
        itemIndex += 1;
        if (itemIndex > this.availablePopupStoreList.Count - 1) itemIndex = this.availablePopupStoreList.Count;
        this.loopListView.SetSnapTargetItemIndex(itemIndex, 0);
        this.loopListView.FinishSnapImmediately();
        
        this.arrowLeftText.text = (itemIndex + 1).ToString();
    }
}
