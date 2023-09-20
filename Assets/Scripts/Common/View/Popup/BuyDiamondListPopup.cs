using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.view;
using NaughtyAttributes;
using Snowballs.Network.Dto;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyDiamondListPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("인게임 이어하기 // 클로버,골드,하트,몇몇 상품 구매할 때 다이아가 부족하면 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("버튼 제외 다이아 구매이미지 전체를 에셋테이블에서 가져옵니다.\nPackage는 사용하지 않습니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private RawImage image;
    
    [SerializeField] private List<ShopGoodsItemView> diamondItemViewList;
    [SerializeField] private List<StoreStorage.DiamondStoreData> diamondStoreDataList;
    
    [SerializeField] private PackageItemView packageItem;
    [SerializeField] private TextMeshProUGUI revokeText;
    
    public new class Params : Popup.Params
    {
        public List<StoreStorage.DiamondStoreData> diamondStoreDataList;
        public List<ShopGoodsItemView.Param> diamondViewParams;
        
        public StoreStorage.RecommendStoreData  recommendStoreData;
        public PackageItemView.Params packageParam;
        
        public string revokeText;
    }

    public override void OnOpen()
    {
        this.viewMode = GoodsView.ViewMode.HeartGoldDia;
        
        base.OnOpen();

        Params param = (Params)this.paramBuffer;
        this.diamondStoreDataList = param.diamondStoreDataList;
        
        for(int i = 0; i < this.diamondStoreDataList.Count; i++)
        {
            if (this.diamondItemViewList[i] != null)
            {
                param.diamondViewParams[i].onClickToPurchase = (p, obj) => { OnClickToPurchase(p, obj); };
                this.diamondItemViewList[i].Refresh(param.diamondViewParams[i]);
                this.diamondItemViewList[i].name = i.ToString();
            }
        }

        this.revokeText.text = param.revokeText;

        if (param.recommendStoreData != null)
        {
            this.packageItem.gameObject.SetActive(true);
            this.packageItem.Refresh(param.packageParam);
        }
        else
        {
            this.packageItem.gameObject.SetActive(false);
        }
    }

    private void OnClickToPurchase(ShopGoodsItemView.Param p, GameObject obj)
    {
        int code = int.Parse(obj.name);
        this.BuyDiamond(code);
    }

    private void BuyDiamond(int code)
    {
        var data = GameStorage.StoreStorage.DiamondStoreDisplayList[code];
        
        this.Hide();
        
        ViewController.OpenBuyConfirmPopup((isOk) =>
        {
            this.Show();
            
            if (isOk)
            {
#if UNITY_EDITOR
                if (data.InAppBool)
                {
                    Debug.LogWarning("UNITY_EDITOR 에서는 인앱상품을 지원하지 않습니다.");
                    return;
                }
#endif

                LoadingIndicator.Show();

                string sku = data.Sku;
                //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                // 테스트로 넣어놓은 코드. 입앤 등록이 1개만 되어있는 상태라. 강제로 아래 sku로 고정. 나중에 삭제 해야함.
/*#if UNITY_ANDROID
                sku = "swkimhj.google.iap.test";

#elif UNITY_IOS
                sku = "swkimhj.ios.iap.dia.test";
#endif*/
                //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

                // BuyDiamond와 같은 requestDto 를 세팅
                var (requestDto, _) = CommonProcessController.GetDiaRequestDto(data, string.Empty, string.Empty);
                    
                var networkManager = GameScene.Instance.NetworkManager;

                networkManager.InAppDiamondCheck(requestDto, response =>
                {
                    if (response == null || (ResponseCode)response.code != ResponseCode.OK) {
                        LoadingIndicator.Hide();
                        return;
                    }
                    
                    PurchaseController.BuyProduct(sku, (sku, purchaseData, appAccountToken, cb) =>
                        {
                            // 구글, 애플 결제 완료 후 우리 게임서버로 전달.
                            CommonProcessController.BuyDiamond(data, sku, purchaseData, appAccountToken, cb);
                        }, (buyNo, dataCode, cb) =>
                        {
                            // Ack 처리.
                            CommonProcessController.Ack(CommonProcessController.AckType.Diamond, buyNo, dataCode, cb);
                        }, (result) =>
                        {
                            // BuyDiamond, Ack 결과에 따라 처리.

                            if (result.ResponseCode == ResponseCode.OK)
                            {
                                if (result.AckResponseCode == ResponseCode.OK)
                                {
                                    LoadingIndicator.Hide();

                                    // this.shopView.ResourcePanelView.Refresh(GetResourcePanelViewParam());

                                    ViewController.OpenRewardPopup(result.AcquiredDto, () =>
                                    {
                                        GameStorage.ItemStorage.GetReward(result.AcquiredDto);

                                        // Tapjoy Custom Event.
                                        if (result.AcquiredDto != null && result.AcquiredDto.acquiredItems != null)
                                        {
                                            for (int i = 0; i < result.AcquiredDto.acquiredItems.Length; i++)
                                            {
                                                var data = result.AcquiredDto.acquiredItems[i];
                                                if ((PaymentItem)data.code == PaymentItem.FreeDiamond)
                                                {
                                                    CommonProcessController.TrackEvent("Economy", "earn_dia",
                                                        "in_app_product", value: data.count);
                                                }
                                            }
                                        }

                                        this.OnTriggerOk();
                                    });
                                }
                                else
                                {
                                    LoadingIndicator.Hide();
                                    // Ack Fail.
                                }
                            }
                            else
                            {
                                LoadingIndicator.Hide();
                                // BuyDiamond Fail.
                            }
                        }
                    );
                });
            }
        });
    }
}
