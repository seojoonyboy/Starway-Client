using UnityEngine;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.view;
using System.Collections.Generic;
using Snowballs.Sheets;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.Foundation;
using Snowballs.Sheets.Data;
using com.snowballs.SWHJ.client.model;
using Snowballs.Util;
using System;
using Snowballs.Network.Dto;
using Assets.Scripts.Particle;
using DG.Tweening;

namespace com.snowballs.SWHJ.presenter
{
    public class ShopScene : Scene
    {
        private Dictionary<TYPE, bool> duplicateCheck;
        private bool soundMute;
        
        public static bool shopCheck;
        public static bool effectCheck;

        [SerializeField] private ShopResolutionController resolutionController;
        
        ShopView shopView;

        public enum STATE
        {
            None = 0,
            ResizingCanvas = 1,  //runtime 캔버스 해상도 대응
            ResizingCanvasFinished = 2,
            Main = 3,
        }
        public enum TYPE
        {
            Recommend = 0,
            Mileage = 1,  //runtime 캔버스 해상도 대응
            GoldDia = 2,
        }
        
        private void Awake()
        {
            this.duplicateCheck = new Dictionary<TYPE, bool>()
            {
                { TYPE.Recommend, true },
                { TYPE.Mileage, true },
                { TYPE.GoldDia, true },
            };
            ShopScene.shopCheck = false;
            ShopScene.effectCheck = false;
            soundMute = true;

            this.shopView = (ShopView)this.mainSceneView;
            
            SceneController.SetSceneInstance(this);

            this.StateChange(STATE.ResizingCanvas);
            Application.targetFrameRate = 60;
        }

        private void Start()
        {
            this.ToggleInit();
            this.BindMainViewEvents();
        }
        private void ToggleInit()
        {
            if(shopView.RecommendPanelView.gameObject.activeSelf)
            {
                this.duplicateCheck[TYPE.Recommend] = false;
                this.duplicateCheck[TYPE.Mileage] = true;
                this.duplicateCheck[TYPE.GoldDia] = true;
            }
            else if (shopView.ResourcePanelView.gameObject.activeSelf)
            {
                this.duplicateCheck[TYPE.Recommend] = true;
                this.duplicateCheck[TYPE.Mileage] = true;
                this.duplicateCheck[TYPE.GoldDia] = false;
            }
            else if (shopView.MileagePanelView.gameObject.activeSelf)
            {
                this.duplicateCheck[TYPE.Recommend] = true;
                this.duplicateCheck[TYPE.Mileage] = false;
                this.duplicateCheck[TYPE.GoldDia] = true;
            }
        }

        private void BindMainViewEvents()
        {
            this.shopView.BindEvent(ShopView.ToggleType.Recommend, (evt, arg) => { this.OnRecommendView((GameObject)arg); });
            this.shopView.BindEvent(ShopView.ToggleType.Resource, (evt, arg) => { this.OnResourceView((GameObject)arg); });
            this.shopView.BindEvent(ShopView.ToggleType.Mileage, (evt, arg) => { this.OnMileageView((GameObject)arg); });

            this.shopView.ResourcePanelView.BindEvent(ShopResourcePanelView.EVENT.Ad, (evt, arg) => { this.OnAd((GameObject)arg); });
            this.shopView.ResourcePanelView.BindEvent(ShopResourcePanelView.EVENT.Gold, (evt, arg) => { this.OnGold((GameObject)arg); });
            this.shopView.ResourcePanelView.BindEvent(ShopResourcePanelView.EVENT.Diamond, (evt, arg) => { this.OnDiamond((GameObject)arg); });

            this.shopView.MileagePanelView.BindEvent(ShopMileagePanelView.EVENT.Mileage, (evt, arg) => { this.OnMileage((GameObject)arg); });
            this.shopView.MileagePanelView.BindEvent(ShopMileagePanelView.EVENT.Help, (evt, arg) => { this.OnMileageHelp((GameObject)arg); });
        }

        private void RemoveMainViewEvents()
        {
            this.shopView.RemoveEvent(ShopView.ToggleType.Recommend);
            this.shopView.RemoveEvent(ShopView.ToggleType.Resource);
            this.shopView.RemoveEvent(ShopView.ToggleType.Mileage);

            this.shopView.ResourcePanelView.RemoveEvent(ShopResourcePanelView.EVENT.Ad);
            this.shopView.ResourcePanelView.RemoveEvent(ShopResourcePanelView.EVENT.Gold);
            this.shopView.ResourcePanelView.RemoveEvent(ShopResourcePanelView.EVENT.Diamond);

            this.shopView.MileagePanelView.RemoveEvent(ShopMileagePanelView.EVENT.Mileage);
            this.shopView.MileagePanelView.RemoveEvent(ShopMileagePanelView.EVENT.Help);
        }

        protected override void OnBack()
        {
            ShopScene.shopCheck = false;
            ShopScene.effectCheck = false;
            switch ((STATE)this.State)
            {
                case STATE.Main:
                    LoadingIndicator.Show();
                    CommonProcessController.PlayButtonSound();
                    SceneController.OpenScene(SceneController.Scene.SelectLobby, () => { });
                    break;
            }
        }


        private void StateChange(STATE to)
        {
            this.SetState(to);

            switch (to)
            {
                case STATE.ResizingCanvas:
                    resolutionController.Open(() =>
                    {
                        this.StateChange(STATE.ResizingCanvasFinished);
                    });
                    break;

                case STATE.ResizingCanvasFinished:
                    ((ShopView)this.mainSceneView).Refresh();

                    string recommendText = LocaleController.GetSystemLocale(200);
                    string resourceText = LocaleController.GetSystemLocale(206);
                    string mileageText = LocaleController.GetSystemLocale(207);

                    ((ShopView)this.mainSceneView).SetText(recommendText, resourceText, mileageText);

                    this.SetState(STATE.Main);

                    CommonProcessController.PlayVoice(AudioController.VoiceBundle.EntryShop);

                    switch (GameStorage.ShopPageType)
                    {
                        case ShopPageType.Recommend:
                            ((ShopView)this.mainSceneView)._Toggle(ShopView.ToggleType.Recommend);
                            this.OnRecommendView(this.gameObject);
                            break;

                        case ShopPageType.Resource:
                            ((ShopView)this.mainSceneView)._Toggle(ShopView.ToggleType.Resource);
                            this.OnResourceView(this.gameObject);
                            break;

                        case ShopPageType.Mileage:
                            ((ShopView)this.mainSceneView)._Toggle(ShopView.ToggleType.Mileage);
                            this.OnMileageView(this.gameObject);
                            break;
                    }
                    break;
            }
        }

        public ShopView.ToggleType GetCurrentToggleType()
        {
            ShopView shopView = mainSceneView as ShopView;
            return shopView.GetCurrentToggleType;
        }

        void OnRecommendDetailPopup(int dataIndex)
        {
            var item = GameStorage.StoreStorage.RecommendStoreDisplayList[dataIndex];

            PackageBuyPopup.Params detailPopup = new PackageBuyPopup.Params();
            detailPopup.Code = 89;

            var passLocaleData = SBDataSheet.Instance.PopupInfo[detailPopup.Code].GetPopUpLocale();

            detailPopup.isCloseBtnNeed = true;

            detailPopup.imagePath = TextureController.GetTexturePath(item.StoreData.GetStoreResourceByDesImage());

            detailPopup.timeFunc = () =>
            {
                return SBTime.Instance.ServerTime;
            };

            detailPopup.endTime = item.SellEndAt;

            detailPopup.price = string.Empty;
            if (item.InAppBool)
            {
                if(PurchaseController.GetProductInfo(item.Sku) != null)
                {
                    detailPopup.price = PurchaseController.GetProductInfo(item.Sku).CurrencyString;
                }
                else
                {
                    detailPopup.price = "￦ " + item.StoreData.InAppPriceKo.ConvertCommaString();
                }
            }
            else
            {
                detailPopup.price = item.GoodsPrice.ConvertCommaString();
            }

        //    detailPopup.price = (item.InAppBool && PurchaseController.GetProductInfo(item.Sku) != null) ? PurchaseController.GetProductInfo(item.Sku).CurrencyString : item.GoodsPrice.ConvertCommaString();

            detailPopup.data = item;

            detailPopup.count = string.Empty;

            // 하루 구매제한.
            if (item.StoreData.BuyLimitPerDay > 0)
            {
                int buyCount = (int)GameStorage.PlayerStorage.GetRecommendStoreCounting(item.Code).daily;
                detailPopup.count = string.Format(LocaleController.GetSystemLocale(204), item.StoreData.BuyLimitPerDay - buyCount, item.StoreData.BuyLimitPerDay);

                if ((item.StoreData.BuyLimitPerDay - buyCount) <= 0)
                {
                    detailPopup.isSoldOut = true;
                }
            }
            // 계정당 횟수 제한.
            if (item.StoreData.BuyLimitPerAccount > 0)
            {
                // 쿨타임이 있음.
                if (item.StoreData.GoodsCoolTime > 0)
                {
                    int buyCount = (int)GameStorage.PlayerStorage.GetRecommendStoreCounting(item.Code).inResetCycle;
                    detailPopup.count = string.Format(LocaleController.GetSystemLocale(203), item.StoreData.BuyLimitPerAccount - buyCount);

                    if ((item.StoreData.BuyLimitPerAccount - buyCount) <= 0)
                    {
                        detailPopup.isSoldOut = true;
                    }
                }
                else
                {
                    int buyCount = (int)GameStorage.PlayerStorage.GetRecommendStoreCounting(item.Code).total;
                    detailPopup.count = string.Format(LocaleController.GetSystemLocale(203), item.StoreData.BuyLimitPerAccount - buyCount);

                    if ((item.StoreData.BuyLimitPerAccount - buyCount) <= 0)
                    {
                        detailPopup.isSoldOut = true;
                    }
                }
            }

            if(item.InAppBool)
            {
                detailPopup.infomationText = LocaleController.GetSystemLocale(205);//  "[청약철회 규정] 구매일로부터 7일이 지났거나 사용 시 청약철회가 불가능합니다. 개봉 / 확률형 아이템은 개봉 즉시 사용한 것으로 간주합니다. 미성년자가 법정 대리인의 동의 없이 결제한 경우, 약관에 의거해 결제를 취소할 수 있습니다. 패키지에 포함된 무제한 아이템은 구매 즉시 사용이 시작됩니다. 판매 가격은 부가세 10 % 가 포함된 가격입니다.";
            }

            detailPopup.soldOutText = LocaleController.GetSystemLocale(212);// "구매완료";

            Popup.Load("PackageBuyPopup", detailPopup, (pop, result) =>
            {
                if (result.isOnOk)
                {
                    OnRecommendView(null);
                }
                else
                {

                }
            });

        }

        void OnRecommendItem(int dataIndex)
        {
            var item = GameStorage.StoreStorage.RecommendStoreDisplayList[dataIndex];

            switch ((RecommendProductType)item.GoodsType)
            {
                case RecommendProductType.Subscription:
                    SubscriptionPopup.Params popup = new SubscriptionPopup.Params();
                    popup.Code = 48;

                    var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

                    popup.data = item;

                    popup.isCloseBtnNeed = true;

                    popup.imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[popup.Code].GetSystemResourceByDesImage());
                    popup.subscriptionBundle = SBDataSheet.Instance.MembershipInfo[item.StoreData.MembershipCode].Bundle;

                    string skuMonth = string.Empty;
                    string skuYear = string.Empty;
                    if (Application.platform == RuntimePlatform.Android)
                    {

                        skuMonth = SBDataSheet.Instance.GetMembershipInfoListByBundle(item.StoreData.MembershipCode).Find(x => x.BillingCycleMonth.Equals(1)).GoogleSku;
                        skuYear = SBDataSheet.Instance.GetMembershipInfoListByBundle(item.StoreData.MembershipCode).Find(x => x.BillingCycleMonth.Equals(12)).GoogleSku;
                    }
                    else if (Application.platform == RuntimePlatform.IPhonePlayer)
                    {
                        skuMonth = SBDataSheet.Instance.GetMembershipInfoListByBundle(item.StoreData.MembershipCode).Find(x => x.BillingCycleMonth.Equals(1)).AppleSku;
                        skuYear = SBDataSheet.Instance.GetMembershipInfoListByBundle(item.StoreData.MembershipCode).Find(x => x.BillingCycleMonth.Equals(12)).AppleSku;
                    }

                    popup.isSubscription = GameStorage.PlayerStorage.IsSubscription;
                    popup.timeFunc = () =>
                    {
                        return SBTime.Instance.ServerTime;
                    };

                    popup.endTime = DateTime.MinValue;

                    if (popup.isSubscription)
                    {
                        popup.endTime = GameStorage.PlayerStorage.SubscriptionExpireTime;                
                    }

                    int cumMonth = GameStorage.PlayerStorage.SubscriptionCumMonth;
                    popup.cumMonth = cumMonth.ToString();

                    var rewardList = SBDataSheet.Instance.GetMembershipCumRewardListByBundle(popup.subscriptionBundle);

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

                    popup.currentRewardPath = TextureController.GetTexturePath(rewardData.GetItemProductionByCumReward().GetItemResourceByIconImage());
                    popup.rewardTitle = string.Format("{0}x{1}", LocaleController.GetLocale(rewardData.GetItemProductionByCumReward().GetItemLocaleByNameLocale()), rewardData.RewardValue.ConvertCommaString());
                    popup.rewardMonth = string.Format(LocaleController.GetSystemLocale(211), rewardData.CumMonth);

                    popup.isReceiveMonth = GameStorage.PlayerStorage.IsReceived1Month;
                    popup.isReceiveYear = GameStorage.PlayerStorage.IsReceived12Month;

                    popup.monthButtonText = LocaleController.GetSystemLocale(12404);//"구독하기";
#if UNITY_EDITOR
                    popup.monthPrice = "￦ " + SBDataSheet.Instance.GetMembershipInfoListByBundle(item.StoreData.MembershipCode).Find(x => x.BillingCycleMonth.Equals(1)).InAppPriceKo.ConvertCommaString();
#else
                    popup.monthPrice = PurchaseController.GetProductInfo(skuMonth).CurrencyString;
#endif

                    popup.yearButtonText = LocaleController.GetSystemLocale(12405);// "구독하기 (12개월)";

#if UNITY_EDITOR
                    popup.yearOriginalPrice = "￦ " +  (SBDataSheet.Instance.GetMembershipInfoListByBundle(item.StoreData.MembershipCode).Find(x => x.BillingCycleMonth.Equals(1)).InAppPriceKo * 12).ConvertCommaString();
                    popup.yearPrice = "￦ " +   (SBDataSheet.Instance.GetMembershipInfoListByBundle(item.StoreData.MembershipCode).Find(x => x.BillingCycleMonth.Equals(12)).InAppPriceKo).ConvertCommaString();
#else
                    popup.yearOriginalPrice = string.Format("{0}{1}", PurchaseController.GetProductInfo(skuMonth).Symbol, (PurchaseController.GetProductInfo(skuMonth).Amount * 12d).ConvertCommaString(2));
                    popup.yearPrice = PurchaseController.GetProductInfo(skuYear).CurrencyString;
#endif
                    popup.infoText = LocaleController.GetSystemLocale(12409);//"해당 상품은 부가세가 포함된 금액이며, \n구매 즉시 사용한 것으로 간주되어 청약 철회가 불가능합니다. (법정 대리인 동의없는 미성년자명의 결제 시 취소 가능) \n관련 주의사항 내용은(!) 느낌표 아이콘을 눌럭 확인해주세요.";

                    popup.ingButtonText = LocaleController.GetSystemLocale(210);
                    popup.rewardListText = LocaleController.GetSystemLocale(12410);//"보상 리스트";
                    popup.tearmText = LocaleController.GetSystemLocale(12406);// "이용약관";
                    popup.privacyText = LocaleController.GetSystemLocale(12407);//"개인정보 보호정책";
                    popup.restoreText = LocaleController.GetSystemLocale(12408);// "구매복원";

                    Popup.Load("SubscriptionPopup", popup, (pop, result) =>
                    {
                        if(result.isOnOk)
                        {
                            OnRecommendView(null);
                        }
                    });

                    break;

                case RecommendProductType.Pass:

                    PassBuyPopup.Params passPopup = new PassBuyPopup.Params();
                    passPopup.Code = 76;

                    passPopup.isCloseBtnNeed = true;

                    int passCode = GameStorage.PlayerStorage.PlayerSubDto.pass.code;
                    passPopup.imagePath = TextureController.GetPassMainTexturePathByPassCode(passCode);

                    passPopup.timeFunc = () =>
                    {
                        return SBTime.Instance.ServerTime;
                    };

                    /*passPopup.OnClickBuy = (popup) =>
                    {
                        this.BuyRecommendPackageItem(dataIndex, popup);
                    };*/
                    passPopup.data = item;

                    passPopup.endTime = item.SellEndAt;

                    string sku = string.Empty;

                    sku = item.Sku;

#if UNITY_EDITOR
                    passPopup.price = "￦ " + item.StoreData.InAppPriceKo.ConvertCommaString();
#else
                    passPopup.price = (PurchaseController.GetProductInfo(item.Sku) != null) ? PurchaseController.GetProductInfo(sku).CurrencyString : "￦ " + item.StoreData.InAppPriceKo.ConvertCommaString();
#endif

                    passPopup.isBuyAvaliable = (GameStorage.PlayerStorage.GetRecommendStoreCounting(item.Code).total == 0);

                    passPopup.alreadyActiveText = LocaleController.GetSystemLocale(81); //"활성화 완료";

                    passPopup.infomationText = LocaleController.GetSystemLocale(205);// "[청약철회 규정] 구매일로부터 7일이 지났거나 사용 시 청약철회가 불가능합니다. 개봉 / 확률형 아이템은 개봉 즉시 사용한 것으로 간주합니다. 미성년자가 법정 대리인의 동의 없이 결제한 경우, 약관에 의거해 결제를 취소할 수 있습니다. 패키지에 포함된 무제한 아이템은 구매 즉시 사용이 시작됩니다. 판매 가격은 부가세 10 % 가 포함된 가격입니다.";
            

                    Popup.Load("PassBuyPopup", passPopup, (pop, result) =>
                    {
                        if (result.isOnOk)
                        {
                            OnRecommendView(null);
                            
                            //감상하기로 빠지는 경우 isOnOk 가 아님
                            //PlayerStorage 갱신 [프리미엄 구독 상태로 변경]
                            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                            playerStorage.PlayerSubDto.pass.isPremium = true;
                
                            //EventStorage 갱신 [프리미엄 구독 상태로 변경]
                            EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
                            var targetEventData = eventStorage.GetPassEventData(playerStorage.PlayerSubDto.pass.code);
                            targetEventData.passDto.isPremium = true;
                        }
                    });

                    break;

                case RecommendProductType.Package:

                    this.BuyRecommendPackageItem(dataIndex);

                    break;
            }
        }

        void OnRecommendView(GameObject go)
        {
            if (!soundMute)
            {
                CommonProcessController.PlayButtonSound();
            }

            this.duplicateCheck[TYPE.Mileage] = true;
            this.duplicateCheck[TYPE.GoldDia] = true;

            if (go != null)
            {
                if (!duplicateCheck[TYPE.Recommend]) return;
            }
            ShopScene.shopCheck = true;
            ShopScene.effectCheck = false;

            this.shopView.MileageHelp.SetActive(false);
            ((ShopView)this.mainSceneView)._Toggle(ShopView.ToggleType.Recommend);
            
            GameStorage.StoreStorage.UpdateRecommendStoreDataList();

            var data = GameStorage.StoreStorage.RecommendStoreDisplayList;

            List<RecommendProductType> typeList = new List<RecommendProductType>();
            for (int i = 0; i < data.Count; i++)
            {
                typeList.Add((RecommendProductType)data[i].GoodsType);
            }

            typeList.Add(RecommendProductType.None);

            this.shopView.RecommendPanelView.SetData(typeList, data.Count + 1, (cell, dataIndex) =>
            {
                return GetShopPackageParam(dataIndex);// GetPackagePanelViewParam(dataIndex);
            }, (cell, dataIndex) => // Buy.
            {
                this.OnRecommendItem(dataIndex);
            }, (cell, dataIndex) => // Detail.
            {
                this.OnRecommendDetailPopup(dataIndex);
            });
            
            GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.HeartGoldDia);

            duplicateCheck[TYPE.Recommend] = false;

            soundMute = false;
        }

        void OnResourceView(GameObject go)
        {
            if (!soundMute)
            {
                CommonProcessController.PlayButtonSound();
            }
            
            duplicateCheck[TYPE.Recommend] = true;
            duplicateCheck[TYPE.Mileage] = true;
            
            if (!duplicateCheck[TYPE.GoldDia]) return;
            
            this.shopView.ResourceScroll.verticalNormalizedPosition = 1;

            ShopScene.shopCheck = true;

            this.shopView.MileageHelp.SetActive(false);
            
            ((ShopView)this.mainSceneView)._Toggle(ShopView.ToggleType.Resource);
            
            this.shopView.ResourcePanelView.Refresh(GetResourcePanelViewParam());
            
            GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.HeartGoldDia);

            duplicateCheck[TYPE.GoldDia] = false;
            
            soundMute = false;
        }

        void OnMileageView(GameObject go)
        {
            if (!soundMute)
            {
                CommonProcessController.PlayButtonSound();
            }
            
            duplicateCheck[TYPE.Recommend] = true;
            duplicateCheck[TYPE.GoldDia] = true;
            
            if (!duplicateCheck[TYPE.Mileage]) return;
            
            this.shopView.MileageScroll.verticalNormalizedPosition = 1;

            ShopScene.shopCheck = true;

            this.shopView.MileageHelp.SetActive(true);
            
            ((ShopView)this.mainSceneView)._Toggle(ShopView.ToggleType.Mileage);
            
            this.shopView.MileagePanelView.Refresh(GetMileagePanelViewParam());
            
            GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.HeartGoldMileage);

            duplicateCheck[TYPE.Mileage] = false;
            
            soundMute = false;
        }
        
        void OnAd(GameObject go)
        {
            SBDebug.Log("ONAd !!!!");

            CommonProcessController.ShowRewardVideo(ADType.Shop, (isRewarded) =>
            {
                if (isRewarded)
                {
                    //서버와 api 통신 후 

                    var networkManager = GameScene.Instance.NetworkManager;

                    SBDebug.Log("CurrentUUID = " + IronSourceManager.Instance.CurrentUUID);

                    ADDto dto = new ADDto((int)ADType.Shop, IronSourceManager.Instance.CurrentUUID);
                    RequestDto<ADDto> requestDto = new RequestDto<ADDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    networkManager.ADReward(requestDto, (response) =>
                    {
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            GameStorage.PlayerStorage.UpdateADInfoCount((int)ADType.Shop);

                            HistoryDto dto = new HistoryDto("Advertisement", (int)ADType.Shop);

                            RequestDto<HistoryDto> requestDto = new RequestDto<HistoryDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                            var networkManager = GameScene.Instance.NetworkManager;
                            networkManager.Ack(requestDto, ackResponse =>
                            {
                                if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                                {
                                    SBDebug.Log("광고 보상 완료!!!!!!");

                                    ViewController.OpenRewardPopup(response.data, () =>
                                    {
                                        // 얻은 상품을 셋팅한다.
                                        GameStorage.ItemStorage.GetReward(response.data);

                                        this.shopView.ResourcePanelView.Refresh(GetResourcePanelViewParam());
                                    });  
                                }
                                else
                                {
                                    // 보상 Ack 실패.
                                    SBDebug.Log("ADReward Ack Fail.");
                                }
                            });
                        }
                        else
                        {
                            // 보상 요청 실패.
                            SBDebug.Log("ADReward Fail.");
                        }
                    });
                  
                }
            });
        }

        void OnGold(GameObject go)
        {
            int code = int.Parse(go.name);

            Debug.Log("On Gold = " + code);

            this.BuyGold(code);
        }

        void OnDiamond(GameObject go)
        {
            int code = int.Parse(go.name);

            Debug.Log("On Diamond = " + code);

            this.BuyDiamond(code);
        }

        void OnMileage(GameObject go)
        {
            int code = int.Parse(go.name);

            Debug.Log("On Mileage = " + code);

            this.BuyMileageItem(code);
        }

        void OnMileageHelp(GameObject go)
        {
            HelpPopup.Params param = new HelpPopup.Params();

            param.Code = 77;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
            param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());

            var popup = Popup.Load("HelpPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }


        // 골드 사기.
        void BuyGold(int code)
        {
            int index = code - 1;
            var data = GameStorage.StoreStorage.GoldStoreDisplayList[index];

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

                ViewController.OpenNotEnoughPopup(popupCode, (isOk) =>
                {
                    if (isOk)
                    {

                    }
                });
                return;
            }

            ViewController.OpenBuyConfirmPopup((isOk) =>
            {
                if (isOk)
                {
                    LoadingIndicator.Show();

                    CommonProcessController.BuyGold(data, currencyItem, (response, buyNo, dataCode) =>
                    {
                        // BuyGold 성공.
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            CommonProcessController.TrackEvent("Economy", "use_dia", "buy_gold", "Shop", data.GoodsPrice);
                            CommonProcessController.TrackEvent("Economy", "earn_gold", "buy_gold", value: data.GoodsPrice);

                            CommonProcessController.Ack(CommonProcessController.AckType.Gold, buyNo, dataCode, (ackResponse) =>
                            {
                                // Ack 성공.
                                if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                                {
                                    LoadingIndicator.Hide();

                                    ViewController.OpenRewardPopup(response.data, () =>
                                    {
                                        // 얻은 상품을 셋팅한다.
                                        GameStorage.ItemStorage.GetReward(response.data);
                                    });
                                }
                                // Ack 실패.
                                else
                                {
                                    LoadingIndicator.Hide();

                                    /*ConfirmPopup.Params popup = new ConfirmPopup.Params();

                                    popup.dummyHeaderText = "Ack 실패!";
                                    popup.dummyContext = string.Format("에러 코드 : {0}", ackResponse.code);
                                    Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
                                    {

                                    });*/
                                }
                            });
                        }
                        //  BuyGold 실패.
                        else
                        {
                            LoadingIndicator.Hide();

                            /*ConfirmPopup.Params popup = new ConfirmPopup.Params();

                            popup.dummyHeaderText = "BuyGold 실패!";
                            popup.dummyContext = string.Format("에러 코드 : {0}", response.code);
                            Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
                            {

                            });*/
                        }
                    });
                }
            });
        }


        // 다이아몬드 사기.
        void BuyDiamond(int code)
        {
            int index = code - 1;
            var data = GameStorage.StoreStorage.DiamondStoreDisplayList[index];

            ViewController.OpenBuyConfirmPopup((isOk) =>
            {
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

                                    this.shopView.ResourcePanelView.Refresh(GetResourcePanelViewParam());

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
            });
        }


        // 마일리지 사기.
        void BuyMileageItem(int code)
        {
            int index = code - 1;
            var data = GameStorage.StoreStorage.MileageStoreDisplayList[index];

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

                ViewController.OpenNotEnoughPopup(popupCode, (isOk) =>
                {
                    if (isOk)
                    {

                    }
                });
                return;
            }


            ViewController.OpenBuyConfirmPopup((isOk) =>
            {
                if (isOk)
                {
                    LoadingIndicator.Show();

                    CommonProcessController.BuyByMileage(data, currencyItem, (response, buyNo, dataCode) =>
                    {
                        // BuyByMileage 성공.
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            CommonProcessController.TrackEvent("Economy", "use_mileage", data.GoodsPrice);

                            CommonProcessController.Ack(CommonProcessController.AckType.Mileage, buyNo, dataCode, (ackResponse) =>
                            {
                                // Ack 성공.
                                if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                                {
                                    LoadingIndicator.Hide();

                                    this.shopView.MileagePanelView.Refresh(GetMileagePanelViewParam());

                                    ViewController.OpenRewardPopup(response.data, () =>
                                    {
                                        // 얻은 상품을 셋팅한다.
                                        GameStorage.ItemStorage.GetReward(response.data);

                                        // Tapjoy Custom Event.
                                        if (response.data != null && response.data.acquiredItems != null)
                                        {
                                            for (int i = 0; i < response.data.acquiredItems.Length; i++)
                                            {
                                                var data = response.data.acquiredItems[i];
                                                if ((PaymentItem)data.code == PaymentItem.Heart)
                                                {
                                                    CommonProcessController.TrackEvent("Economy", "earn_heart", "buy_heart_by_mileage", value: data.count);
                                                }
                                            }
                                        }

                                    });
                                    /*List<VariationItemDto> items = response.data.acquiredItems.ToList();

                                    List<CardDto> cards = response.data.cards.ToList();

                                    ViewController.OpenCardRewardPopup(cards, () =>
                                    {
                                        ViewController.OpenRewardPopup(items, () =>
                                        {
                                            // 얻은 상품을 셋팅한다.
                                            GameStorage.ItemStorage.GetReward(response.data);
                                        });
                                    });*/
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
                        //  BuyByMileage 실패.
                        else
                        {
                            LoadingIndicator.Hide();

                            ConfirmPopup.Params popup = new ConfirmPopup.Params();

                            popup.dummyHeaderText = "BuyByMileage 실패!";
                            popup.dummyContext = string.Format("에러 코드 : {0}", response.code);
                            Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
                            {

                            });
                        }
                    });
                }
            });
        }


        void BuyRecommendPackageItem(int dataIndex, Popup pop = null)
        {
            var data = GameStorage.StoreStorage.RecommendStoreDisplayList[dataIndex];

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

                ViewController.OpenNotEnoughPopup(popupCode, (isOk) =>
                {
                    if (isOk)
                    {

                    }
                });
                return;
            }

            Action action = () =>
            {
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

                                    if (pop != null)
                                    {
                                        pop.Close();
                                    }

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
                                                    CommonProcessController.TrackEvent("Economy", "earn_dia",
                                                        "in_app_product", value: data.count);
                                                }
                                                else if ((PaymentItem)data.code == PaymentItem.Gold)
                                                {
                                                    CommonProcessController.TrackEvent("Economy", "earn_gold",
                                                        "in_app_product", value: data.count);
                                                }
                                                else if ((PaymentItem)data.code == PaymentItem.Heart)
                                                {
                                                    CommonProcessController.TrackEvent("Economy", "earn_heart",
                                                        "in_app_product", value: data.count);
                                                }
                                            }
                                        }

                                        OnRecommendView(null);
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

                                    ViewController.OpenRewardPopup(response.data, () =>
                                    {
                                        // 얻은 상품을 셋팅한다.
                                        GameStorage.ItemStorage.GetReward(response.data);

                                        OnRecommendView(null);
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
            };

            if (data.InAppBool)
            {
                action();
            }
            else
            {
                ViewController.OpenBuyConfirmPopup((isOk) =>
                {
                    if (isOk)
                    {
                        action();
                    }
                });
            }

        }

        ShopResourcePanelView.Param GetResourcePanelViewParam()
        {
            ShopResourcePanelView.Param param = new ShopResourcePanelView.Param();

            param.isAdAvailable = GameStorage.ADStorage.IsEnable(ADType.Shop);
            param.revoke = LocaleController.GetSystemLocale(205);
            param.ad = LocaleController.GetSystemLocale(213);
            param.goldItemParams = this.GetShopGoldParam();
            param.diamondItemParams = this.GetShopDiamondParam();

            if (SBDataSheet.Instance.Advertisement != null)
            {
                param.adImagePath = TextureController.GetTexturePath(SBDataSheet.Instance.Advertisement[(int)ADType.Shop].GetSystemResourceByImage());
            }

            return param;
        }

        ShopMileagePanelView.Params GetMileagePanelViewParam()
        {
            ShopMileagePanelView.Params param = new ShopMileagePanelView.Params();

            param.mileageItemsParams = this.GetShopMileageParam();

            var endAt = SBDataSheet.Instance.MileageStoreInfo[GameStorage.StoreStorage.CurrentMileageStoreCode].DT_SellEndAt;

             if (endAt.Year == 1970 && endAt.Month == 1 && endAt.Day == 1)
            {
                param.endTime = DateTime.MaxValue;          
            }
            else
            {
                param.endTime = SBDataSheet.Instance.MileageStoreInfo[GameStorage.StoreStorage.CurrentMileageStoreCode].DT_SellEndAt;
            }
            param.timeFunc = () => { return SBTime.Instance.ServerTime; };

            param.RefreshStore = () =>
            {
                GameStorage.StoreStorage.UpdateMileageStoreDataList();
                this.shopView.MileagePanelView.Refresh(GetMileagePanelViewParam());
            };

            return param;
        }

        RecommendCellView.Params GetShopPackageParam(int dataIndex)
        {
            RecommendCellView.Params param = new RecommendCellView.Params();

            if (GameStorage.StoreStorage.RecommendStoreDisplayList.Count == dataIndex)
            {
                param.productType = RecommendProductType.None;
                param.revoke = LocaleController.GetSystemLocale(205); //"[청약철회 규정] 구매일로부터 7일이 지났거나 사용 시 청약철회가 불가능합니다. 개봉/확률형 아이템은 개봉 즉시 사용한 것으로 간주합니다. 미성년자가 법정 대리인의 동의 없이 결제한 경우, 약관에 의거해 결제를 취소할 수 있습니다. 패키지에 포함된 무제한 아이템은 구매 즉시 사용이 시작됩니다. 판매 가격은 부가세 10%가 포함된 가격입니다.";
                return param;
            }

            var item = GameStorage.StoreStorage.RecommendStoreDisplayList[dataIndex];

            switch ((RecommendProductType)item.GoodsType)
            {
                case RecommendProductType.Subscription:
                    param.productType = RecommendProductType.Subscription;
                    param.subscriptionParam = GetSubscriptionParam(item);
                    break;

                case RecommendProductType.Pass:
                    param.productType = RecommendProductType.Pass;
                    param.passParam = GetPassParam(item);
                    break;

                case RecommendProductType.Package:
                    param.productType = RecommendProductType.Package;
                    param.packageParam = GetPackageParam(item);
                    break;
            }
            
            return param;
        }

        SubscriptionItemView.Params GetSubscriptionParam(StoreStorage.RecommendStoreData data)
        {
            SubscriptionItemView.Params param = new SubscriptionItemView.Params();

            param.background = data.ProductImagePath;
            param.buttonText = (GameStorage.PlayerStorage.IsSubscription) ? LocaleController.GetSystemLocale(210) : LocaleController.GetSystemLocale(201);

            return param;
        }

        PassPackageItemView.Params GetPassParam(StoreStorage.RecommendStoreData data)
        {
            PassPackageItemView.Params param = new PassPackageItemView.Params();

            param.background = data.ProductImagePath;
            param.endTime = data.SellEndAt;
            param.timeFunc = () => { return SBTime.Instance.ServerTime; };

            param.isBuy = (GameStorage.PlayerStorage.GetRecommendStoreCounting(data.Code).total == 0);

            if (param.isBuy)
            {
                param.buttonText = LocaleController.GetSystemLocale(202);// "활성화";
            }
            else
            {
                param.buttonText = LocaleController.GetSystemLocale(81); // "활성화 완료";
            }

            return param;
        }

        PackageItemView.Params GetPackageParam(StoreStorage.RecommendStoreData data)
        {
            PackageItemView.Params param = new PackageItemView.Params();

            param.background = data.ProductImagePath;
            param.endTime = data.SellEndAt;
            param.timeFunc = () => { return SBTime.Instance.ServerTime; };      

            param.background = data.ProductImagePath;
            param.payment = (data.InAppBool) ? 0 : (PaymentItem)data.CurrencyItem;

            param.price = string.Empty;

            if (data.InAppBool)
            {
                if (PurchaseController.GetProductInfo(data.Sku) != null)
                {
                    param.price = PurchaseController.GetProductInfo(data.Sku).CurrencyString;
                }
                else
                {
                    param.price = "￦ " + data.StoreData.InAppPriceKo.ConvertCommaString();
                }
            }
            else
            {
                param.price = data.GoodsPrice.ConvertCommaString();
            }

            param.isDetailPopup = data.StoreData.PopUpBool;

            param.isSoldOut = false;
            param.soldOutText = LocaleController.GetSystemLocale(212);// "구매완료";

            param.remainingCount = string.Empty;

            // 하루 구매제한.
            if (data.StoreData.BuyLimitPerDay > 0)
            {
                int buyCount = (int)GameStorage.PlayerStorage.GetRecommendStoreCounting(data.Code).daily;
                param.remainingCount = string.Format(LocaleController.GetSystemLocale(204), data.StoreData.BuyLimitPerDay - buyCount, data.StoreData.BuyLimitPerDay);

                if ((data.StoreData.BuyLimitPerDay - buyCount) <= 0)
                {
                    param.isSoldOut = true;
                }
            }

            // 계정당 횟수 제한.
            if (data.StoreData.BuyLimitPerAccount > 0)
            {
                // 쿨타임이 있음.
                if (data.StoreData.GoodsCoolTime > 0)
                {
                    int buyCount = (int)GameStorage.PlayerStorage.GetRecommendStoreCounting(data.Code).inResetCycle;
                    param.remainingCount = string.Format(LocaleController.GetSystemLocale(203), data.StoreData.BuyLimitPerAccount - buyCount);

                    if ((data.StoreData.BuyLimitPerAccount - buyCount) <= 0)
                    {
                        param.isSoldOut = true;
                    }
                }
                else
                {
                    int buyCount = (int)GameStorage.PlayerStorage.GetRecommendStoreCounting(data.Code).total;
                    param.remainingCount = string.Format(LocaleController.GetSystemLocale(203), data.StoreData.BuyLimitPerAccount - buyCount);

                    if ((data.StoreData.BuyLimitPerAccount - buyCount) <= 0)
                    {
                        param.isSoldOut = true;
                    }
                }
            }

            return param;
        }

        List<ShopGoodsItemView.Param> GetShopGoldParam()
        {
            List<ShopGoodsItemView.Param> param = new List<ShopGoodsItemView.Param>();


            for (int i = 0; i < GameStorage.StoreStorage.GoldStoreDisplayList.Count; i++)
            {
                ShopGoodsItemView.Param itemParam = new ShopGoodsItemView.Param();

                var data = GameStorage.StoreStorage.GoldStoreDisplayList[i];

                itemParam.background = data.ProductImagePath;
                itemParam.payment = (PaymentItem)data.CurrencyItem;
                itemParam.price = data.GoodsPrice.ConvertCommaString();

                itemParam.bouns = (data.StoreData.BonusItemValue > 0) ? string.Format("+{0}", data.StoreData.BonusItemValue.ConvertCommaString()) : string.Empty;
                itemParam.count = data.StoreData.ProvideItemValue.ConvertCommaString();

                param.Add(itemParam);
            }

            return param;
        }

        List<ShopGoodsItemView.Param> GetShopDiamondParam()
        {
            List<ShopGoodsItemView.Param> param = new List<ShopGoodsItemView.Param>();

            for (int i = 0; i < GameStorage.StoreStorage.DiamondStoreDisplayList.Count; i++)
            {
                ShopGoodsItemView.Param itemParam = new ShopGoodsItemView.Param();

                var data = GameStorage.StoreStorage.DiamondStoreDisplayList[i];
                // 이벤트 가능한지.
                bool isEvent = false;
                DiaEvent eventData = null;

                if (SBDataSheet.Instance.DiaEvent.ContainsCode(data.StoreData.DiaEvent))
                {
                    eventData = SBDataSheet.Instance.DiaEvent[data.StoreData.DiaEvent];

                    DateTime now = SBTime.Instance.ServerTime;

                    if (now >= eventData.DT_SellStartAt && now < eventData.DT_SellEndAt)
                    {
                        if ((int)GameStorage.PlayerStorage.GetDiaStoreCounting(data.Code).total < eventData.BuyLimitPerAccount)
                        {
                            isEvent = true;
                        }
                    }
                }

                itemParam.background = (isEvent) ? TextureController.GetTexturePath(eventData.GetStoreResourceByGoodsImage()) : data.ProductImagePath;
                itemParam.payment = PaymentItem.None;

                string sku = string.Empty;

#if UNITY_ANDROID
                sku = data.StoreData.GoogleSku;
#elif UNITY_IOS
                sku = data.StoreData.AppleSku;
#endif
                itemParam.price = (PurchaseController.GetProductInfo(sku) != null) ? PurchaseController.GetProductInfo(sku).CurrencyString : "￦ " + data.InAppPriceKo.ConvertCommaString(); 

                if (isEvent)
                {
                    itemParam.bouns = (eventData.BonusItemValue > 0) ? string.Format("+{0}", eventData.BonusItemValue.ConvertCommaString()) : string.Empty;
                    itemParam.count = eventData.ProvideDia.ConvertCommaString();
                }
                else
                {
                    itemParam.bouns = (data.StoreData.BonusItemValue > 0) ? string.Format("+{0}", data.StoreData.BonusItemValue.ConvertCommaString()) : string.Empty;
                    itemParam.count = data.StoreData.ProvideDia.ConvertCommaString();
                }

                param.Add(itemParam);
            }

            return param;
        }

        List<ShopMileageItemView.Params> GetShopMileageParam()
        {
            List<ShopMileageItemView.Params> param = new List<ShopMileageItemView.Params>();

            for (int i = 0; i < GameStorage.StoreStorage.MileageStoreDisplayList.Count; i++)
            {
                ShopMileageItemView.Params itemParam = new ShopMileageItemView.Params();

                var data = GameStorage.StoreStorage.MileageStoreDisplayList[i];


                itemParam.background = data.ProductImagePath;
                itemParam.payment = (PaymentItem)data.CurrencyItem;
                itemParam.price = data.GoodsPrice.ConvertCommaString();

                itemParam.title = data.Title;
                itemParam.itemIconPath = data.ItemIconPath;
                itemParam.count = string.Format("x{0}", data.StoreData.ProvideItemValue.ConvertCommaString());

                int buyCount = (int)GameStorage.PlayerStorage.GetMileageStoreCounting(data.Code).inResetCycle;

                itemParam.isSoldOut = (buyCount >= data.StoreData.BuyLimit);
                itemParam.soldOutText = LocaleController.GetSystemLocale(212); //"구매완료";

                itemParam.remainingCount = string.Format(LocaleController.GetSystemLocale(209), data.StoreData.BuyLimit - buyCount);

                param.Add(itemParam);
            }

            return param;
        }


        protected override void OnClose()
        {
            //GameStorage.ShopPageType = ShopPageType.Recommend;
            this.RemoveMainViewEvents();

            DOTween.Kill("Shop");
            DOTween.Kill("GoldDia");
            DOTween.Kill("Mileage");
            DOTween.Kill("sceneChange");
        }
    }
}
