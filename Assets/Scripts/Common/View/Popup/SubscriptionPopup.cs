using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SubscriptionPopup : Popup
{
    [SerializeField] private RawImage image;

    [SerializeField] private GameObject monthComplete;
    [SerializeField] private GameObject yearComplete;

    [SerializeField] private Button monthButton;
    [SerializeField] private TMP_Text monthTitleText;
    [SerializeField] private TMP_Text monthPriceText;

    [SerializeField] private Button yearButton;
    [SerializeField] private TMP_Text yearTitleText;
    [SerializeField] private TMP_Text yearOriginalPriceText;
    [SerializeField] private TMP_Text yearPriceText;

    [SerializeField] private GameObject ingButton;
    [SerializeField] private TMP_Text ingTitleText;
    [SerializeField] private TMP_Text ingRemainingTimeText;

    [SerializeField] private TMP_Text cumMonthText;

    [SerializeField] private TMP_Text rewardMonthText;
    [SerializeField] private RawImage rewardIcon;
    [SerializeField] private TMP_Text rewardTitleText;

    [SerializeField] private TMP_Text rewardListText;

    [SerializeField] private TMP_Text infoText;

    [SerializeField] private TMP_Text termText;
    [SerializeField] private TMP_Text privacyText;
    [SerializeField] private TMP_Text restoreText;

    [SerializeField] private GameObject termsObj;
    [SerializeField] private GameObject policyObj;
    [SerializeField] private GameObject restoreObj;
    public new class Params : Popup.Params
    {
        public StoreStorage.RecommendStoreData data;
        //public string skuMonth;
        //public string skuYear;
        public WWWFile.DownloadPath imagePath;
        public int subscriptionBundle;

        public bool isSubscription; //구독중인지
        public Func<DateTime> timeFunc; 
        public DateTime endTime; // 구독 파기 시간.

        public string cumMonth; // 누적개월수.

        public WWWFile.DownloadPath currentRewardPath;
        public string rewardTitle;
        public string rewardCount;
        public string rewardMonth;

        public bool isReceiveMonth; // 월 결제 보상 받았는지.
        public bool isReceiveYear; // 연 결제 보상 받았는지.

        public string monthButtonText;
        public string monthPrice;

        public string yearButtonText;
        public string yearOriginalPrice;
        public string yearPrice;

        public string ingButtonText;

        public string rewardListText;

        public string infoText;

        public string tearmText;
        public string privacyText;
        public string restoreText;
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;

#if !UNITY_EDITOR && UNITY_ANDROID
        this.restoreObj.SetActive(false);
        this.termsObj.transform.localPosition = new Vector3(-230f, this.termsObj.transform.localPosition.y, 0f);
        this.policyObj.transform.localPosition = new Vector3(160f, this.termsObj.transform.localPosition.y, 0f);
#endif

        this.image.SetTexture(param.imagePath);

        OnRefresh();



        this.rewardMonthText.text = param.rewardMonth;
        this.rewardIcon.SetTexture(param.currentRewardPath, true);
        this.rewardTitleText.text =param.rewardTitle;

        this.rewardListText.text = param.rewardListText;

        this.infoText.text = param.infoText;

        this.termText.text = param.tearmText;
        this.privacyText.text = param.privacyText;
        this.restoreText.text = param.restoreText;
    }

    public void OnRefresh()
    {
        Params param = (Params)this.paramBuffer;

        this.monthComplete.gameObject.SetActive(param.isReceiveMonth);
        this.yearComplete.gameObject.SetActive(param.isReceiveYear);

        this.cumMonthText.text = param.cumMonth;

        if (param.isSubscription)
        {
            this.monthButton.gameObject.SetActive(false);
            this.yearButton.gameObject.SetActive(false);
            this.ingButton.gameObject.SetActive(true);

            this.ingTitleText.text = param.ingButtonText;

            var now = param.timeFunc();
            var remainingTime = param.endTime - now;
            if (remainingTime.TotalDays >= 1)
            {
                this.ingRemainingTimeText.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.DayHour), remainingTime.Days, remainingTime.Hours);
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
        else
        {
            this.monthButton.gameObject.SetActive(true);
            this.yearButton.gameObject.SetActive(true);
            this.ingButton.gameObject.SetActive(false);

            this.monthTitleText.text = param.monthButtonText;
            this.monthPriceText.text = param.monthPrice;

            this.yearTitleText.text = param.yearButtonText;
            this.yearOriginalPriceText.text = param.yearOriginalPrice;
            this.yearPriceText.text = param.yearPrice;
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
            this.ingRemainingTimeText.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.HourMinute), time.Hours, time.Minutes);
        }
        else
        {
            if (time.Minutes >= 1)
            {
                this.ingRemainingTimeText.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.MinuteSecond), time.Minutes, time.Seconds);
            }
            else
            {
                this.ingRemainingTimeText.text = string.Format(CommonProcessController.GetRemainingString(CommonProcessController.TimeStringType.Second), time.Seconds);
            }
        }
    }
    public void OnClickTerms()
    {
		GameScene.Instance.OpenWebView(LocaleController.GetExtraLocale(1));
	}


    public void OnClickPrivacy()
    {
        GameScene.Instance.OpenWebView(LocaleController.GetExtraLocale(2));
    }

    public void OnClickHelp()
    {
        SubscriptionHelpPopup.Params param = new SubscriptionHelpPopup.Params();

        param.Code = 47;

        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
     
        param.contextLocaleCode = data[0].DesLocale;
        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

        this.Hide();
        var popup = Popup.Load("SubscriptionHelpPopup", param, (popup, result) =>
        {
            this.Show();
        });
    }

    public void OnClickMonth()
    {
#if UNITY_EDITOR
        return;
#endif

        Params param = (Params)this.paramBuffer;

        string sku = string.Empty;

        if (Application.platform == RuntimePlatform.Android)
        {
            sku = SBDataSheet.Instance.GetMembershipInfoListByBundle(param.data.StoreData.MembershipCode).Find(x => x.BillingCycleMonth.Equals(1)).GoogleSku;
        }
        else if (Application.platform == RuntimePlatform.IPhonePlayer)
        {
            sku = SBDataSheet.Instance.GetMembershipInfoListByBundle(param.data.StoreData.MembershipCode).Find(x => x.BillingCycleMonth.Equals(1)).AppleSku;
        }

        this.BuySubscriptionProduct(sku);
    }

    public void OnClickYear()
    {
#if UNITY_EDITOR
        return;
#endif
        Params param = (Params)this.paramBuffer;

        string sku = string.Empty;

        if (Application.platform == RuntimePlatform.Android)
        {
            sku = SBDataSheet.Instance.GetMembershipInfoListByBundle(param.data.StoreData.MembershipCode).Find(x => x.BillingCycleMonth.Equals(12)).GoogleSku;
        }
        else if (Application.platform == RuntimePlatform.IPhonePlayer)
        {
            sku = SBDataSheet.Instance.GetMembershipInfoListByBundle(param.data.StoreData.MembershipCode).Find(x => x.BillingCycleMonth.Equals(12)).AppleSku;
        }

        this.BuySubscriptionProduct(sku);
    }

    public void BuySubscriptionProduct(string sku)
    {
        Params param = (Params)this.paramBuffer;

        LoadingIndicator.Show();

        // BuyFromRecommend와 같은 requestDto 를 세팅
        var (requestDto,_) = CommonProcessController.GetRecommendRequestDto(param.data, 0, sku, string.Empty, string.Empty);
                    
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
                CommonProcessController.BuyFromRecommend(param.data, 0, sku, purchaseData, appAccountToken, cb);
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
                                        CommonProcessController.TrackEvent("Economy", "earn_heart", "in_app_product",
                                            value: data.count);
                                    }
                                }
                            }

                            this.GetSubscriptionInfo(() =>
                            {
                                this.OpenSubscriptionConfirmPopup();

                                int heartItemProductionCode = (int)PaymentItem.Heart;
                                int timeChargeInfoCode = SBDataSheet.Instance.UsableItemInfo[heartItemProductionCode]
                                    .TimeChargeInfo;
                                GameStorage.PlayerStorage.HeartDto.chargeReferenceTime =
                                    SBTime.Instance.UTCServerTime.ToString("o");

                                GameScene.Instance.HeartAutoCharger.CheckCondition();
                            });
                            // 해당팝업 리프레시 필요.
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

    public void GetSubscriptionInfo(Action callback)
    {
        LoadingIndicator.Show();

        var networkManager = GameScene.Instance.NetworkManager;
        networkManager.GetSubscription((response) =>
        {
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                LoadingIndicator.Hide();
                GameStorage.PlayerStorage.SetSubscriptionData(response.data);
            }
            else
            {
                // 예외처리.
                LoadingIndicator.Hide();
            }

            if(callback != null)
                callback();
        });
    }


    public void OpenSubscriptionConfirmPopup()
    {
        Popup.Params param = new Popup.Params();

        param.Code = 46;

        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();

        param.contextLocaleCode = data[0].DesLocale;
        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
        param.yesBtnLocaleCode = data[1].DesLocale;

        this.Hide();
        var popup = Popup.Load("SubscriptionConfirmPopup", param, (popup, result) =>
        {
            this.RefreshParam();
            this.OnRefresh();
            this.Show();
            result.isOnOk = true;

            GameStorage.PlayerStorage.IsSubscriptionSelectCardRenew = true;
        });
    }

    public void RefreshParam()
    {
        Params param = (Params)this.paramBuffer;

        param.isSubscription = GameStorage.PlayerStorage.IsSubscription;

        if (param.isSubscription)
        {
            param.endTime = GameStorage.PlayerStorage.SubscriptionExpireTime;
        }

        int cumMonth = GameStorage.PlayerStorage.SubscriptionCumMonth;
        param.cumMonth = cumMonth.ToString();

        var rewardList = SBDataSheet.Instance.GetMembershipCumRewardListByBundle(param.subscriptionBundle);

        int code = 0;

        for (int i = 0; i < rewardList.Count; i++)
        {
            if (cumMonth < rewardList[i].CumMonth)
            {
                code = rewardList[i].Code;
                break;
            }
        }

        var rewardData = SBDataSheet.Instance.MembershipCumReward[code];

        param.currentRewardPath = TextureController.GetTexturePath(rewardData.GetItemProductionByCumReward().GetItemResourceByIconImage());
        param.rewardTitle = string.Format("{0}x{1}", LocaleController.GetLocale(rewardData.GetItemProductionByCumReward().GetItemLocaleByNameLocale()), rewardData.RewardValue.ConvertCommaString());
        param.rewardMonth = string.Format(LocaleController.GetSystemLocale(211), rewardData.CumMonth);

        param.isReceiveMonth = GameStorage.PlayerStorage.IsReceived1Month;
        param.isReceiveYear = GameStorage.PlayerStorage.IsReceived12Month;
    }

    public void OnClickRestore()
    {
#if UNITY_EDITOR
        Toast.Active("Utnity Editor 에서는 지원하지 않는 기능입니다.", 0.8f);
        return;
#endif

        LoadingIndicator.Show();
        PurchaseController.Restore((success) =>
        {
            if (success)
            {
                LoadingIndicator.Hide();
                Toast.Active(LocaleController.GetSystemLocale(SBDataSheet.Instance.ToastMsgInfo[16].MsgLocale), 0.8f);
            }
            else
            {
                LoadingIndicator.Hide();
                Toast.Active(LocaleController.GetSystemLocale(SBDataSheet.Instance.ToastMsgInfo[17].MsgLocale), 0.8f);
            }
        });
      
    }

    /*IEnumerator DelayAction(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);

        PurchasingFinishTransaction();
    }

    public void PurchasingFinishTransaction()
    {
        if (PurchaseController.IsPendingProduct)
        {
            CommonProcessController.AckType ackType = CommonProcessController.AckType.None;

            PurchaseController.PurchasingFinishTransaction((sku, purchaseData, appAccountToken, cb) =>
            {
                if (GameStorage.StoreStorage.GetDiamondProductBySku(sku) != null)
                {
                    // 구글, 애플 결제 완료 후 우리 게임서버로 전달.
                    ackType = CommonProcessController.AckType.Diamond;
                    CommonProcessController.BuyDiamond(GameStorage.StoreStorage.GetDiamondProductBySku(sku), sku, purchaseData, appAccountToken, cb);
                }
                else if (GameStorage.StoreStorage.GetRecommendProductBySku(sku) != null)
                {
                    // 구글, 애플 결제 완료 후 우리 게임서버로 전달.
                    ackType = CommonProcessController.AckType.Recommend;
                    CommonProcessController.BuyFromRecommend(GameStorage.StoreStorage.GetRecommendProductBySku(sku), 0, sku, purchaseData, appAccountToken, cb);
                }
            }, (buyNo, dataCode, cb) =>
            {
                // Ack 처리.
                CommonProcessController.Ack(ackType, buyNo, dataCode, cb);
            }, (result) =>
            {
                if (result.ResponseCode == ResponseCode.OK)
                {
                    if (result.AckResponseCode == ResponseCode.OK)
                    {
                        LoadingIndicator.Hide();

                        List<VariationItemDto> items = result.AcquiredDto.acquiredItems.ToList();

                        ViewController.OpenRewardPopup(items, () =>
                        {
                            GameStorage.ItemStorage.GetReward(result.AcquiredDto);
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
        else
        {
            LoadingIndicator.Hide();
        }
    }*/



    public void OnClickRewards()
    {
        SubscriptionRewardPopup.Params param = new SubscriptionRewardPopup.Params();

        param.Code = 49;

        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();

        param.SubscriptionBundle = ((Params)this.paramBuffer).subscriptionBundle;

       /* param.onGetParamDelegate = (popup, dataIndex) =>
        {
            return 
        };*/

        param.contextLocaleCode = data[0].DesLocale;
        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
        // param.yesBtnLocaleCode = data[1].DesLocale;

        this.Hide();
        var popup = Popup.Load("SubscriptionRewardPopup", param, (popup, result) =>
        {
            this.Show();
        });
    }
}
