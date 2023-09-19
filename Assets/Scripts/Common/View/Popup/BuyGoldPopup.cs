using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using UnityEngine;
using UnityEngine.UI;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.presenter;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;

using TMPro;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.client.view;
using Snowballs.Network.Dto;
using com.snowballs.SWHJ.view;
using NaughtyAttributes;

public class BuyGoldPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("인게임 이어하기(김강장?) // 클로버,골드,하트,몇몇 상품 구매할 때 골드가 부족하면 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("버튼 제외 골드 구매이미지 전체를 에셋테이블에서 가져옵니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private RawImage image;

    [SerializeField] private List<ShopGoodsItemView> goldItemViewList;

    [SerializeField] private PackageItemView packageItem;

    [SerializeField] private TMP_Text revokeText;

    public new class Params : Popup.Params
    {
        public List<StoreStorage.GoldStoreData> goldSoreDataParams;
        public List<ShopGoodsItemView.Param> goldviewParams;

        public StoreStorage.RecommendStoreData  recommendStoreData;
        public PackageItemView.Params packageParam;

        public WWWFile.DownloadPath imagePath;

        public string revokeText;

    }
    
    public override void OnOpen()
    {
        this.viewMode = GoodsView.ViewMode.HeartGoldDia;

        base.OnOpen();

        Params param = (Params)this.paramBuffer;


        this.image.SetTexture(param.imagePath);

        for(int i = 0; i < this.goldItemViewList.Count; i++)
        {
            this.goldItemViewList[i].Refresh(param.goldviewParams[i]);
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
        
        if (SceneController.currentSceneSceneId == SceneController.Scene.InGame)
        {
            this.viewMode = !InGameController.isScoreModeSelected ? 
                GoodsView.ViewMode.HeartGoldDia : 
                GoodsView.ViewMode.CloverGoldDia;
        }
        else
        {
            this.viewMode = PopupRoot.Instance.FindPopup("BeforeStartPopup") != null ? 
                GoodsView.ViewMode.HeartGoldDia : 
                GoodsView.ViewMode.CloverGoldDia;
        }
    }


    public void OnClickBuyGold(int index)
    {
        SBDebug.Log("OnClickBuyGold!");

        Params param = (Params)this.paramBuffer;


        var data = param.goldSoreDataParams[index];

        var currencyItem = (PaymentItem)data.CurrencyItem;

        // 재화 부족.
        if (GameStorage.PlayerStorage.GetCurrencyItemValue(currencyItem) < data.GoodsPrice)
        {
            int popupCode = 0;
            switch (currencyItem)
            {
                case PaymentItem.Gold:
                    popupCode = 40;
                    break;
                case PaymentItem.FreeDiamond:
                    popupCode = 41;
                    break;
                case PaymentItem.Mileage:
                    popupCode = 42;
                    break;
            }

            this.Hide();
            ViewController.OpenNotEnoughPopup(popupCode, (isOk) =>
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
                else
                {
                    this.Show();
                }
            });

            return;
        }

        LoadingIndicator.Show();

        CommonProcessController.BuyGold(data, currencyItem, (response, buyNo, dataCode) =>
        {
            // BuyGold 성공.
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                CommonProcessController.TrackEvent("Economy", "use_dia", "buy_gold", "Shop", data.GoodsPrice);

                CommonProcessController.Ack(CommonProcessController.AckType.Gold, buyNo, dataCode, (ackResponse) =>
                {
                    CommonProcessController.TrackEvent("Economy", "earn_gold", "buy_gold", value: data.GoodsPrice);
                    // Ack 성공.
                    if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                    {
                        LoadingIndicator.Hide();

                        this.Hide();
                        ViewController.OpenRewardPopup(response.data, () =>
                        {
                            this.Show();
                            // 얻은 상품을 셋팅한다.
                            GameStorage.ItemStorage.GetReward(response.data);
                        });
                    }
                    // Ack 실패.
                    else
                    {
                        LoadingIndicator.Hide();            
                    }
                });
            }
            //  BuyByMileage 실패.
            else
            {
                LoadingIndicator.Hide(); 
            }
        });
    }


    public void OnClickBuyRecommend()
    {
        SBDebug.Log("OnClickBuyHeart!");

        Params param = (Params)this.paramBuffer;

        var data = param.recommendStoreData;

        var currencyItem = (PaymentItem)data.GoodsPrice;

        // 재화 부족.
        if (GameStorage.PlayerStorage.GetCurrencyItemValue(currencyItem) < data.GoodsPrice)
        {
            int popupCode = 0;
            switch (currencyItem)
            {
                case PaymentItem.Gold:
                    popupCode = 40;
                    break;
                case PaymentItem.FreeDiamond:
                    popupCode = 41;
                    break;
                case PaymentItem.Mileage:
                    popupCode = 42;
                    break;
            }

            this.Hide();
            ViewController.OpenNotEnoughPopup(popupCode, (isOk) =>
            {
                if (isOk)
                {
                    this.Show();
                }
            });
            return;
        }

#if UNITY_EDITOR
        if (data.InAppBool)
        {
            Debug.LogWarning("UNITY_EDITOR 에서는 인앱상품을 지원하지 않습니다.");
            return;
        }
#endif

        LoadingIndicator.Show();

        // 인앱상품일때.
        if (data.InAppBool)
        {
            string sku = data.Sku;

            // BuyFromRecommend와 같은 requestDto 를 세팅
            var (requestDto,_) = CommonProcessController.GetRecommendRequestDto(data, 0, sku, string.Empty, string.Empty);
                    
            var networkManager = GameScene.Instance.NetworkManager;

            networkManager.InAppRecommendCheck(requestDto, (response) =>
            {
                if (response == null || (ResponseCode)response.code != ResponseCode.OK) {
                    LoadingIndicator.Hide();
                    return;
                }
                
                PurchaseController.BuyProduct(sku, (sku, purchaseData, appAccountToken, cb) =>
                {
                    // 구글, 애플 결제 완료 후 우리 게임서버로 전달.
                    CommonProcessController.BuyFromRecommend(data, 0, sku, purchaseData, appAccountToken, cb);
                }, (buyNo, dataCode, cb) =>
                {
                    // Ack 처리.
                    CommonProcessController.Ack(CommonProcessController.AckType.Recommend, buyNo, dataCode, cb);
                }, (result) =>
                {
                    // BuyDiamond, Ack 결과에 따라 처리.
                    if (result.ResponseCode == ResponseCode.OK)
                    {
                        if (result.AckResponseCode == ResponseCode.OK)
                        {
                            LoadingIndicator.Hide();

                            this.Hide();
                            ViewController.OpenRewardPopup(result.AcquiredDto, () =>
                            {
                                GameStorage.ItemStorage.GetReward(result.AcquiredDto);

                                if (result.AcquiredDto != null && result.AcquiredDto.acquiredItems != null)
                                {
                                    for (int i = 0; i < result.AcquiredDto.acquiredItems.Length; i++)
                                    {
                                        var data = result.AcquiredDto.acquiredItems[i];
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

                                this.packageItem.gameObject.SetActive(false);

                                this.Show();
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
                });
            });
        }
        // 일반 상품일때.
        else
        {
            CommonProcessController.BuyFromRecommend(data, currencyItem, string.Empty, string.Empty, string.Empty, (response, buyNo, dataCode) =>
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
                                GameStorage.ItemStorage.GetReward(response.data);
                                this.packageItem.gameObject.SetActive(false);
                                this.Show();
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
            });
        }
    }
}
