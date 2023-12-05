using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PackageBuyPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("상점에서 패키지를 구매할려고 했을때 패키지팝업이 있을경우 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("패키지 이미지와 시간은 에셋테이블에서 가져와서 사용합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private RawImage image;

  
    [SerializeField] private TMP_Text remainingTime;

    [SerializeField] private TMP_Text price;
    [SerializeField] private TMP_Text count;

    [SerializeField] private TMP_Text infomation;

    [SerializeField] private Button buyButton;

    [SerializeField] private GameObject remainingBackground;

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
        }

        if (param.endTime == DateTime.MaxValue)
        {
            this.remainingBackground.gameObject.SetActive(false);
        }
        else
        {
            this.remainingBackground.gameObject.SetActive(true);

            var now = param.timeFunc();
            var remainingTime = param.endTime - now;

            if (remainingTime.TotalDays >= 1)
            {
                this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.DayHour), remainingTime.Days, remainingTime.Hours);
            }
            else
            {
                var signal = new CancellableSignal(() =>
                {
                    return this == null;
                });

                CoroutineTaskManager.AddTask(this.RemainingTimeTask(signal, param));
            }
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
        if (time.Hours >= 1)
        {
            this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.HourMinute), time.Hours, time.Minutes);
        }
        else
        {
            if (time.Minutes >= 1)
            {
                this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.MinuteSecond), time.Minutes, time.Seconds);
            }
            else
            {
                this.remainingTime.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.Second), time.Seconds);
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

                                this.result.isOnOk = true;
                                this.Close();
                            },false,LocaleController.GetSystemLocale(614));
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

                                this.result.isOnOk = true;
                                this.Close();
                            },false,LocaleController.GetSystemLocale(614));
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
