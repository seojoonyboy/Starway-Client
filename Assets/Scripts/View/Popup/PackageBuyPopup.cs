using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PackageBuyPopup : Popup
{
    [SerializeField] private RawImage image;

    [SerializeField] private GameObject remainingTimeObj;

    [SerializeField] private TMP_Text remainingTime;

    [SerializeField] private TMP_Text price;
    [SerializeField] private TMP_Text count;

    [SerializeField] private TMP_Text infomation;

    [SerializeField] private Button buyButton;

    public new class Params : Popup.Params
    {
        public StoreStorage.RecommendStoreData data;

        public WWWFile.DownloadPath imagePath;
     
        public Func<DateTime> timeFunc; 
        public DateTime endTime;

        public string price;
        public string count;

        public bool isSoldOut;
        public string soldOutText;
        public string infomationText;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;

        this.image.SetTexture(param.imagePath);

        this.buyButton.interactable = !param.isSoldOut;

        if (param.isSoldOut)
        {
            this.price.text = param.soldOutText;
        }
        else
        {
            this.price.text = param.price;
        }
        this.count.text = param.count;


        if(param.data.InAppBool)
        {
            this.infomation.text = param.infomationText;
            this.buyButton.transform.localPosition = new Vector3(0f, -638f, 0f);
        }
        else
        {
            this.buyButton.transform.localPosition = new Vector3(0f, -566f, 0f);
        }

        if (param.endTime == DateTime.MaxValue)
        {
            this.remainingTimeObj.SetActive(false);
        }
        else
        {
            this.remainingTimeObj.SetActive(true);
            var now = param.timeFunc();
            var remainingTime = param.endTime - now;

            var signal = new CancellableSignal(() =>
            {
                return this == null;
            });

            CoroutineTaskManager.AddTask(this.RemainingTimeTask(signal, param));
        }

    }

    IEnumerator RemainingTimeTask(CancellableSignal signal, Params param)
    {
        var wfef = new WaitForEndOfFrame();

        DateTime now;
        TimeSpan remainingTime;
        do
        {
            now = param.timeFunc();

            if (now <= param.endTime)
            {
                remainingTime = param.endTime - now;
                this.UpdateSeasonRemainingTime(remainingTime);
            }
            else
            {
                //this.SetEndTime();
            }
            yield return wfef;
            if (CancellableSignal.IsCanceled(signal)) { yield break; }
        }
        while (now <= param.endTime);

        // this.SetEndTime();
    }

    void UpdateSeasonRemainingTime(TimeSpan time)
    {
        if (time.Days >= 1)
        {
            this.remainingTime.text = string.Format("{0}일 {1}시간 {2}분 {3}초", time.Days, time.Hours, time.Minutes, time.Seconds);
        }
        else if (time.Hours >= 1)
        {
            this.remainingTime.text = string.Format("{0}시간 {1}분 {2}초", time.Hours, time.Minutes, time.Seconds);
        }
        else
        {
            if (time.Minutes >= 1)
            {
                this.remainingTime.text = string.Format("{0}분 {1}초", time.Minutes, time.Seconds);
            }
            else
            {
                this.remainingTime.text = string.Format("{0}초 남음", time.Seconds);
            }
        }
    }


    public void OnClickBuy()
    {
        Params param = (Params)this.paramBuffer;

        var data = param.data;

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
                if (isOk)
                {
                    this.Show();
                }
            });
            return;
        }

#if UNITY_EDITOR
        if (param.data.InAppBool)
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
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // 테스트로 넣어놓은 코드. 입앤 등록이 1개만 되어있는 상태라. 강제로 아래 sku로 고정. 나중에 삭제 해야함.
/*#if UNITY_ANDROID
            sku = "swkimhj.google.iap.test";

#elif UNITY_IOS
              sku = "swkimhj.ios.iap.dia.test";
#endif*/
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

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

                       // GameStorage.StoreStorage.UpdateRecommendStoreDataList();
                      //  this.shopView.RecommendPanelView.Scroller.RefreshActiveCellViews();

                        List<VariationItemDto> items = result.AcquiredDto.acquiredItems.ToList();

                        this.Hide();
                        ViewController.OpenRewardPopup(items, () =>
                        {
                            GameStorage.ItemStorage.GetReward(result.AcquiredDto);

                            if (result.AcquiredDto != null && result.AcquiredDto.acquiredItems != null)
                            {
                                for (int i = 0; i < result.AcquiredDto.acquiredItems.Length; i++)
                                {
                                    var data = result.AcquiredDto.acquiredItems[i];
                                    if ((PaymentItem)data.code == PaymentItem.FreeDiamond)
                                    {
                                        CommonProcessController.TrackEvent("Economy", "earn_dia", "in_app_product", value: data.count);
                                    }
                                    else if ((PaymentItem)data.code == PaymentItem.Gold)
                                    {
                                        CommonProcessController.TrackEvent("Economy", "earn_gold", "in_app_product", value: data.count);
                                    }
                                    else if ((PaymentItem)data.code == PaymentItem.Heart)
                                    {
                                        CommonProcessController.TrackEvent("Economy", "earn_heart", "in_app_product", value: data.count);
                                    }
                                }
                            }

                            this.result.isOnOk = true;
                            this.Close();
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

                       //     GameStorage.StoreStorage.UpdateRecommendStoreDataList();
                       //     this.shopView.RecommendPanelView.Scroller.RefreshActiveCellViews();

                            List<VariationItemDto> items = response.data.acquiredItems.ToList();

                            this.Hide();
                            ViewController.OpenRewardPopup(items, () =>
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

                            ConfirmPopup.Params popup = new ConfirmPopup.Params();

                            popup.dummyHeaderText = "Ack 실패!";
                            popup.dummyContext = string.Format("에러 코드 : {0}", ackResponse.code);
                            Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
                            {

                            });
                        }
                    });
                }
                //  BuyFromRecommend 실패.
                else
                {
                    LoadingIndicator.Hide();

                    ConfirmPopup.Params popup = new ConfirmPopup.Params();

                    popup.dummyHeaderText = "BuyFromRecommend 실패!";
                    popup.dummyContext = string.Format("에러 코드 : {0}", response.code);
                    Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
                    {

                    });
                }
            });
        }
    }
}
