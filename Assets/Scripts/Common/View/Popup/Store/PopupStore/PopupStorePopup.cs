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
using UnityEngine.UI;

public class PopupStorePopup : Popup
{
    [SerializeField] 
    private PopupStorePackageView packageItemView;

    [SerializeField] 
    private TextMeshProUGUI packageNameText;
    
    [SerializeField] 
    private TextMeshProUGUI remainTimeText;

    [SerializeField] 
    private LoopListView2 loopListView;

    private List<PopupStoreStorage.PopupStoreData> availablePopupStoreList;

    [SerializeField]
    private GameObject leftArrowObj;
    
    [SerializeField] 
    private GameObject rightArrowObj;

    [SerializeField] 
    private PaginationDotController paginationDotController;

    [Space(10)] 
    [SerializeField] private GameObject purchaseButton;
    [SerializeField] private Button purchaseButtonComp;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI remainCountText;
    [SerializeField] private RawImage paymentIconImage;
    [SerializeField] private Texture2D emptyIconImage;
    
    private int selectedIndex = 0;

    private Dictionary<int, Coroutine> remainTimeTasks;

    public new class Params : Popup.Params
    {
        public WWWFile.DownloadPath bannerImageDownloadPath;
        public PopUpStore storeData;
    }
    
    public Func<DateTime> timeFunc = () =>
    {
        return SBTime.Instance.ServerTime;
    };

    public override void OnOpen()
    {
        base.OnOpen();

        Params pB = this.paramBuffer as Params;

        this.availablePopupStoreList = this.GetAvailablePopupStoreList();

        this.InitPagination();
        
        this.loopListView.InitListView(availablePopupStoreList.Count, OnGetItemByIndex);

        this.loopListView.mOnSnapNearestChanged = OnScrollChanged;
        
        this.InitArrowState();

        string[] redDotArgs = new string[] { "Game", "MainMenu:SelectLobby" };
        RedDotRecorder.Instance.RemoveRedDot(redDotArgs);
        
        //패키지 갯수만큼 타이머를 각각 돌린다.
        //각각에 대한 남은 시간을 보여줘야 함
        this.remainTimeTasks = new Dictionary<int, Coroutine>();

        for (int i = 0; i < this.availablePopupStoreList.Count; i++)
        {
            CancellableSignal signal = new CancellableSignal(() => { return this == null; });
            Coroutine task = StartCoroutine(RemainingTimeTask(i, signal, this.availablePopupStoreList[i].EndTime));
            this.remainTimeTasks.Add( this.availablePopupStoreList[i].Code, task);
        }
    }

    private void InitPagination()
    {
        PaginationDotController.Param paginationParm = new PaginationDotController.Param();
        paginationParm.itemCount = this.availablePopupStoreList.Count;
        this.paginationDotController.OnOpen(paginationParm);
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

    private void OnScrollChanged(LoopListView2 arg1, LoopListViewItem2 arg2)
    {
        SBDebug.Log("Scroll Changed : " + arg1.CurSnapNearestItemIndex);
        
        int dataIndex = this.selectedIndex = arg1.CurSnapNearestItemIndex;

        var targetStoreLocale =
            SBDataSheet.Instance.StoreLocale[this.availablePopupStoreList[dataIndex].StoreData.PopUpName];
        this.packageNameText.text = LocaleController.GetStoreLocale(targetStoreLocale);
        
        this.paginationDotController.OnIndexChanged(dataIndex);

        {
            this.leftArrowObj.SetActive(dataIndex > 0);
            this.rightArrowObj.SetActive(dataIndex < this.availablePopupStoreList.Count - 1);
        }
        
        this.UpdatePurchaseButtonCondition();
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

    private List<PopupStoreStorage.PopupStoreData> GetAvailablePopupStoreList()
    {
        List<PopupStoreStorage.PopupStoreData> availablePopupStore = GameStorage.PopupStoreStorage
            .GetAvailablePopupStore();

        return availablePopupStore;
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
                this.UpdateSeasonRemainingTime(dataIndex, remainingTime);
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
    
    private void UpdateSeasonRemainingTime(int dataIndex, TimeSpan timeSpan)
    {
        var currentPageIndex = this.loopListView.CurSnapNearestItemIndex;
        if(currentPageIndex != dataIndex) return;

        var remainTime = this.availablePopupStoreList[dataIndex].RemainTime;
        this.remainTimeText.text = remainTime.ToString("HH:mm:ss");
        // SBDebug.Log(dataIndex + " 남은 시간 " + dt.ToString("HH:mm:ss"));
    }

    private void UpdatePurchaseButtonCondition()
    {
        var selectedStoreData = this.availablePopupStoreList[this.selectedIndex];
        var storeData = selectedStoreData.StoreData;
        
        if (selectedStoreData.IsInApp)
        {
            this.paymentIconImage.gameObject.SetActive(false);
            this.priceText.text = LocaleController.GetLocalePrice(storeData);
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
        }
        
        //TODO 실제 남은 구매 가능 횟수 및 로케일 적용
        StringBuilder remainCountTextSB = new StringBuilder();
        remainCountTextSB
            .Append("구매 횟수 ")
            .Append("0")
            .Append("/")
            .Append(storeData.LimitedPurchase);
        this.remainCountText.text = remainCountTextSB.ToString();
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
            BroadcastTunnel<string, int>.Notify(
                "Snowballs.Client.RefreshPopupStore", 
                this.availablePopupStoreList[dataIndex].StoreData.Code
            );

            yield return new WaitForSeconds(0.2f);
            if(this == null) yield break;
        
            this.result = new Result();
            this.result.args = true;
            this.OnTriggerX();
        }
    }

    private void OnBannerAreaClicked(PopupStorePackageView.OnClickParams arg)
    {
        var selectedStoreData = arg.selectedPopupStoreData;
        SBDebug.Log("!!!");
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
                                CommonProcessController.Ack(CommonProcessController.AckType.Recommend, buyNo, dataCode, cb);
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

                                            if (purchaseResult.AcquiredDto != null && purchaseResult.AcquiredDto.acquiredItems != null)
                                            {
                                                for (int i = 0; i < purchaseResult.AcquiredDto.acquiredItems.Length; i++)
                                                {
                                                    var data = purchaseResult.AcquiredDto.acquiredItems[i];
                                                    if ((PaymentItem)data.code == PaymentItem.FreeDiamond)
                                                    {
                                                        CommonProcessController.TrackEvent("Economy", "earn_dia", "in_app_product",
                                                            value: data.count);
                                                    }
                                                    else if ((PaymentItem)data.code == PaymentItem.Gold)
                                                    {
                                                        CommonProcessController.TrackEvent("Economy", "earn_gold", "in_app_product",
                                                            value: data.count);
                                                    }
                                                    else if ((PaymentItem)data.code == PaymentItem.Heart)
                                                    {
                                                        CommonProcessController.TrackEvent("Economy", "earn_heart",
                                                            "in_app_product", value: data.count);
                                                    }
                                                }
                                            }
                                            
                                            this.Show();
                                        });
                                    }
                                    else
                                    {
                                        LoadingIndicator.Hide();
                                        //OnPurchaseResultCallback Ack 실패 결과
                                    }
                                }
                                else
                                {
                                    LoadingIndicator.Hide();
                                    // OnPurchaseResultCallback 실패 결과
                                }
                            });
                        }
                    );
                }
                else
                {
                    string sku = selectedStoreData.Sku;
                    
                    CommonProcessController.BuyFromPopUp(
                        selectedStoreData, 
                        (PaymentItem)selectedStoreData.StoreData.PopUpStoreUseItem, 
                        sku, 
                        String.Empty, 
                        String.Empty,
                        (response, buyNo, dataCode) =>
                        {
                            // BuyFromRecommend 성공.
                            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                            {
                                CommonProcessController.Ack(CommonProcessController.AckType.Recommend, buyNo, dataCode, (ackResponse) =>
                                {
                                    // Ack 성공.
                                    if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                                    {
                                        LoadingIndicator.Hide();

                                        this.Hide();
                                        ViewController.OpenRewardPopup(response.data, () =>
                                        {
                                            // 얻은 상품을 셋팅한다.
                                            // GameStorage.ItemStorage.GetReward(response.data);
                                            // this.packageItem.gameObject.SetActive(false);
                                            // this.Show();
                                        });
                                    }
                                    // Ack 실패.
                                    else
                                    {
                                        LoadingIndicator.Hide();
                                    }
                                });
                            }
                            //  BuyFromRecommend 실패.
                            else
                            {
                                LoadingIndicator.Hide();
                            }
                        }
                    );
                    
                    LoadingIndicator.Show();                                                //로딩 인디케이터 활성화
                }
            }
            this.Show();
        });
    }

    public void OnClickLeftArrowButton()
    {
        var itemIndex = this.loopListView.CurSnapNearestItemIndex;
        this.loopListView.MovePanelToItemIndex(itemIndex - 1, 0);
        this.loopListView.FinishSnapImmediately();
    }

    public void OnClickRightArrowButton()
    {
        var itemIndex = this.loopListView.CurSnapNearestItemIndex;
        this.loopListView.MovePanelToItemIndex(itemIndex + 1, 0);
        this.loopListView.FinishSnapImmediately();
    }
}
