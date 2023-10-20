using UnityEngine;
using UnityEngine.UI;

using Snowballs.Client.Model;
using Snowballs.Client.Type;
using Snowballs.Client.View;
using Snowballs.Client.Scene;
using NaughtyAttributes;
using Snowballs.Sheets.Data;
using Snowballs.Network.Dto;

using TMPro;
using Random = UnityEngine.Random;

public class BuyUnlimitedPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("부스터 아이템(폭탄,로켓 등등)을 눌렀는데 부스터 아이템이 존재하지 않을때 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("부스터 아이템 이미지는 에셋테이블에서 가져옵니다.\n" + "이 안에 Package와 프리팹으로 된 Package는 일부가 달라서 이 안에 있는 Package를 수정하시는게 좋습니다. ",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private RawImage item;

    [SerializeField] private RawImage buttonIconImage;
    [SerializeField] private TMP_Text buyButtonText;
    [SerializeField] private TMP_Text price;

    [SerializeField] private PackageItemView packageItem;

    [SerializeField] private TMP_Text revokeText;

    public new class Params : Popup.Params
    {
        public StagePurchaseInfo data;

        public StoreStorage.RecommendStoreData  recommendStoreData;
        public PackageItemView.Params packageParam;

        public WWWFile.DownloadPath itemPath;
        public WWWFile.DownloadPath buttonIconPath;
        
        public string buyButtonText;
        public string price;

        public string revokeText;
    }
    
    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;
        
        this.item.SetTexture(param.itemPath);
        this.buttonIconImage.SetTexture(param.buttonIconPath);
        
        this.buyButtonText.text = param.buyButtonText;
        this.price.text = param.price;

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
            //this.viewMode = PopupRoot.Instance.FindPopup("BeforeStartPopup") != null ? 
            //    GoodsView.ViewMode.HeartGoldDia : 
            //    GoodsView.ViewMode.CloverGoldDia;
            this.viewMode = PuzzleLobbyView.instance.isScoeMode ?
                GoodsView.ViewMode.CloverGoldDia :
                GoodsView.ViewMode.HeartGoldDia;
        }
    }

    public void OnClickBuyUnlimited()
    {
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

        Params param = (Params)this.paramBuffer;

        var data = param.data;

        var currencyItem = (PaymentItem)data.PriceItem;
        
        var recommendDataPool = GameStorage.StoreStorage.GetRecommendStorePackagesByPopupCode(param.Code);

        if (recommendDataPool.Count > 0)
        {
            int rndIndex = Random.Range(0, recommendDataPool.Count);
            StoreStorage.RecommendStoreData recommendData = recommendDataPool[rndIndex];
            if (recommendData != null)
            {
                param.recommendStoreData = recommendData;
                param.packageParam = ViewController.GetPackageParam(recommendData);
            }
            else { param.packageParam = null; }
        }
        else { param.packageParam = null; }

        // 재화 부족.
        if (GameStorage.PlayerStorage.GetCurrencyItemValue(currencyItem) < data.PriceValue)
        {
            int popupCode = 0;
            switch (currencyItem)
            {
                case PaymentItem.Gold:
                    popupCode = 33;
                    break;

                case PaymentItem.FreeDiamond:
                    popupCode = 101;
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
                }
                else
                {
                    this.Show();
                }
            });
            return;
        }

        LoadingIndicator.Show();

        CommonProcessController.BuyChance(data, currencyItem, (response, buyNo, dataCode) =>
        {
            // BuyByMileage 성공.
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {

                switch((PaymentItem)data.ProvideItem)
                {
                    case PaymentItem.SlotItem1:
                        CommonProcessController.TrackEvent("BuyStageItem", "ready_buy_cross", 1);
                        CommonProcessController.TrackEvent("Economy", "use_gold", "buy_cross", value: data.PriceValue);
                        break;

                    case PaymentItem.SlotItem2:
                        CommonProcessController.TrackEvent("BuyStageItem", "ready_buy_bomb", 1);
                        CommonProcessController.TrackEvent("Economy", "use_gold", "buy_bomb", value: data.PriceValue);
                        break;

                    case PaymentItem.SlotItem3:
                        CommonProcessController.TrackEvent("BuyStageItem", "ready_buy_mirrorball", 1);
                        CommonProcessController.TrackEvent("Economy", "use_gold", "buy_mirrorball", value: data.PriceValue);
                        break;
                }

                


                var nextPlayInfo = GameStorage.PlayerStorage.LoadNextPlayInfo();

                switch (nextPlayInfo.stageMode)
                {
                    case StageMode.NORMAL:
                        CommonProcessController.TrackEvent("StageItem", "stage_buyitem", "Normal", nextPlayInfo.stageLevel.ToString(), 1);
                        break;

                    case StageMode.CHALLENGE:
                        CommonProcessController.TrackEvent("StageItem", "stage_buyitem", "Challenge", nextPlayInfo.stageLevel.ToString(), 1);
                        break;

                    case StageMode.INFINITE:
                        CommonProcessController.TrackEvent("StageItem", "stage_buyitem", "Infinite", nextPlayInfo.stageLevel.ToString(), 1);
                        break;
                }



                CommonProcessController.Ack(CommonProcessController.AckType.StagePurchase, buyNo, dataCode, (ackResponse) =>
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

                            this.result.isOnOk = true;
                            this.Close();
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
        SBDebug.Log("OnClickBuyRecommend!");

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
