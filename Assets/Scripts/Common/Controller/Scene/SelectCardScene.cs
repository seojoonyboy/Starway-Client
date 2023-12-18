using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;

using Snowballs.Client.View;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Type;
using Snowballs.Client.Foundation;
using Snowballs.Client.Model;
using Snowballs.Client.Controller;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using Snowballs.Network.Dto;

namespace Snowballs.Client.Scene
{
    public class SelectCardScene : Scene
    {
        [SerializeField] private ResolutionControllerBase resolutionController;

        SelectCardView selectCardView;

        private List<EventStackStorage.OpenPopupStoreEventInfo> _newOpenedPopupStoreEventInfos;

        // 현재 선택된 가챠 패키지 Index.
        int selectedGachaIndex = 0;

        public class CardExP
        {
            public int preExp;
            public int reulstExp;
        }

        // 다회 뽑기를 위해 카드 경험치값을 저장해놓는 딕셔너리
        Dictionary<int, CardExP> resultExp;

        Action<Action> action;
        public class GachaResultInfo
        {
            public int cardCode;
            public int preExp;
            public int currentExp;
            public bool isNew;
        }

        // 한회차회차 값을 저장해 놓는 리스트. 뽑기 수량이랑 동일.
        public List<GachaResultInfo> gachaResult;


        public enum STATE
        {
            None = 0,
            ResizingCanvas = 1,  //runtime 캔버스 해상도 대응
            ResizingCanvasFinished = 2,
            Main = 3,
        }

        private void Awake()
        {
            //MoveEffect.SceneChangeEffect(LoadingIndicator.instance.survivalTime);

            this.selectCardView = (SelectCardView)this.mainSceneView;

            SceneController.SetSceneInstance(this);

            //this.selectCardView.VideoPlayer.prepareCompleted += VideoPlayer_prepareCompleted;

            Application.targetFrameRate = 60;

            this.GetRenew(() =>
            {
                this.StateChange(STATE.ResizingCanvas);
            });
        }

        /* private void VideoPlayer_prepareCompleted(VideoPlayer source)
         {
             if(action != null)
             {
                 LoadingIndicator.Hide();
                 action(() =>
                 {

                 });
             }
         }*/

        private void GetRenew(Action callback)
        {
            if ((GameStorage.PlayerStorage.IsSubscription && GameStorage.PlayerStorage.IsReNewSubscript) || GameStorage.PlayerStorage.IsSubscriptionSelectCardRenew)
            {
                LoadingIndicator.Show();
                var networkManager = GameScene.Instance.NetworkManager;
                networkManager.GetRenew((response) =>
                {
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        LoadingIndicator.Hide();

                        GameStorage.PlayerStorage.ResetReNewSubscript();

                        if (GameStorage.PlayerStorage.IsSubscriptionSelectCardRenew)
                            GameStorage.PlayerStorage.IsSubscriptionSelectCardRenew = false;

                        if (response.data != null)
                        {
                            GameStorage.ItemStorage.GetReward(response.data);
                        }
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                    }

                    if (callback != null)
                        callback();
                });
            }
            else
            {
                if (callback != null)
                    callback();
            }
        }

        private void Start()
        {
            this.BindMainViewEvents();
            this.BindGlobalEvents();
        }

        private void OnDisable()
        {
            this.RemoveMainViewEvents();
            this.RemoveGlobalEvents();
        }

        private void BindMainViewEvents()
        {
            this.selectCardView.BindEvent(SelectCardView.EVENT.Back, (evt, arg) => { this.OnMainBack((GameObject)arg); });
            this.selectCardView.BindEvent(SelectCardView.EVENT.Help, (evt, arg) => { this.OnMainHelp((GameObject)arg); });

            this.selectCardView.BindEvent(SelectCardView.EVENT.GachaBasic, (evt, arg) => { this.OnGachaBasic((GameObject)arg); });
            this.selectCardView.BindEvent(SelectCardView.EVENT.GachaPremium, (evt, arg) => { this.OnGachaPremium((GameObject)arg); });

            this.selectCardView.BindEvent(SelectCardView.EVENT.Probability, (evt, arg) => { this.OnProbability((GameObject)arg); });

            this.selectCardView.BindEvent(SelectCardView.EVENT.SubscriptionGacha, (evt, arg) => { this.OnSubscriptionGacha((GameObject)arg); });
            this.selectCardView.BindEvent(SelectCardView.EVENT.ADGacha, (evt, arg) => { this.OnADGacha((GameObject)arg); });
        }

        private void BindGlobalEvents()
        {
            BroadcastTunnel<string, EventStackStorage.OpenPopupStoreEventInfo>.Add("Snowballs.Client.NewPopupStoreOpen", OnNewPopupEvent);
        }

        private void RemoveMainViewEvents()
        {
            this.selectCardView.RemoveEvent(SelectCardView.EVENT.Back);
            this.selectCardView.RemoveEvent(SelectCardView.EVENT.Help);

            this.selectCardView.RemoveEvent(SelectCardView.EVENT.GachaBasic);
            this.selectCardView.RemoveEvent(SelectCardView.EVENT.GachaPremium);

            this.selectCardView.RemoveEvent(SelectCardView.EVENT.Probability);

            this.selectCardView.RemoveEvent(SelectCardView.EVENT.SubscriptionGacha);
            this.selectCardView.RemoveEvent(SelectCardView.EVENT.ADGacha);
        }

        private void RemoveGlobalEvents()
        {
            BroadcastTunnel<string, EventStackStorage.OpenPopupStoreEventInfo>.Remove("Snowballs.Client.NewPopupStoreOpen", OnNewPopupEvent);
        }

        private void OnNewPopupEvent(EventStackStorage.OpenPopupStoreEventInfo popupStoreEventInfo)
        {
            //5번 유형의 팝업상점 Invoke 정보만 담는다.
            if(popupStoreEventInfo.exposurePos != 5) return;
            this.AddPopupStoreOpenedEvent(popupStoreEventInfo);
        }
        
        private void AddPopupStoreOpenedEvent(EventStackStorage.OpenPopupStoreEventInfo popupStoreEventInfo)
        {
            if (this._newOpenedPopupStoreEventInfos == null)
                this._newOpenedPopupStoreEventInfos = new List<EventStackStorage.OpenPopupStoreEventInfo>();
            
            if(this._newOpenedPopupStoreEventInfos.Exists(x => x.popupStoreCode == popupStoreEventInfo.popupStoreCode))
            {
                return;
            }
            
            SBDebug.Log("Select Card 에서 발생한 Popup Invoke 누적시킴!! code : " + popupStoreEventInfo.popupStoreCode);
            
            this._newOpenedPopupStoreEventInfos.Add(popupStoreEventInfo);
            this._newOpenedPopupStoreEventInfos.Sort(SortPopupStoreEventInfo);
        }

        private int SortPopupStoreEventInfo(EventStackStorage.OpenPopupStoreEventInfo x, EventStackStorage.OpenPopupStoreEventInfo y)
        {
            int dateCompare = x.endAt.CompareTo(y.endAt);

            if (dateCompare != 0)
            {
                return dateCompare;
            }

            return x.popUpStoreTypeCnt.CompareTo(y.popUpStoreTypeCnt);
        }

        public void OpenPopupStorePopup(Action cb)
        {
            if (this._newOpenedPopupStoreEventInfos == null || this._newOpenedPopupStoreEventInfos.Count == 0)
            {
                cb?.Invoke();
                return;
            }
            
            List<PopupStoreStorage.PopupStoreData>
                packageDisplayList = new List<PopupStoreStorage.PopupStoreData>();

            foreach (EventStackStorage.OpenPopupStoreEventInfo eventInfo in this._newOpenedPopupStoreEventInfos)
            {
                var popupStoreSheetData = SBDataSheet.Instance.PopUpStore[eventInfo.popupStoreCode];
                    
                PopupStoreStorage.PopupStoreData popupStoreData = new PopupStoreStorage.PopupStoreData(
                    popupStoreSheetData,
                    eventInfo.endAt
                );
                
                packageDisplayList.Add(popupStoreData);
            }
            
            PopupStorePopup.Params popupParams = new PopupStorePopup.Params();
            popupParams.packageDisplayList = packageDisplayList;
            popupParams.isAutoOpened = true;
            
            Popup.Load("Store/PopupStore/PopupStorePopup", popupParams, (popup, result) =>
            {
                this._newOpenedPopupStoreEventInfos.Clear();
                cb?.Invoke();
            });
        }

        public void OnMainBack(GameObject go)
        {
            LoadingIndicator.Show();
            SceneController.OpenScene(SceneController.Scene.SelectLobby, () => { });
        }

        public void OnMainHelp(GameObject go)
        {
            HelpPopup.Params param = new HelpPopup.Params();

            param.Code = 119;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
            param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());

            var popup = Popup.Load("HelpPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }


        protected override void OnBack()
        {
            switch ((STATE)this.State)
            {
                case STATE.Main:
                    LoadingIndicator.Show();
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
                    var idleFrame = 0;

                    ((SelectCardView)this.mainSceneView).Refresh();

                    this.selectCardView.ScrollerView.Refresh();

                    this.SetState(STATE.Main);

                    GameStorage.StoreStorage.UpdateCardGachaDataList();

                    CommonProcessController.PlayVoice(AudioController.VoiceBundle.EntrySelectCard);

                    this.SetMain();
                    break;
            }
        }
        void SetMain()
        {
            var displayList = GameStorage.StoreStorage.CardGachaDisplayList;
            // 이 값때 문에 한프레임 뒤늦게 시작하게 구현.
            float width = GameScene.Instance.TutorialManager.GetComponent<RectTransform>().rect.width;

            this.CheckEventState();

            this.selectCardView.ScrollerView.SetData(displayList.Count, width, (cell, dataIndex) =>
            {
                return this.GetSelectCardParam(dataIndex);
            }, (cell, dataIndex) =>
            {
                SBDebug.Log("dataIndex = " + dataIndex);
                this.OpenRewardInfoPopup(dataIndex);
            }, (dataIndex) =>
            {
                selectedGachaIndex = dataIndex;

                this.ScrollViewChanged();
                this.selectCardView.Refresh(GetSelectCardViewParam(dataIndex));
                this.CheckEventState();
                this.UpdateSubTextLocales(dataIndex);
            });

            this.ScrollViewChanged();
            
            this.selectCardView.Refresh(GetSelectCardViewParam(this.selectCardView.ScrollerView.PageIndex));
            this.UpdateSubTextLocales(0);
        }

        int ceilingIndex  = 0;

        private void UpdateSubTextLocales(int dataIndex)
        {
            var selectCardParam = this.GetSelectCardParam(dataIndex);

            var selectCardView = this.mainSceneView as SelectCardView;
            selectCardView.RefreshGachaLocaleTexts(
                selectCardParam.oneGachaDescLeft,
                selectCardParam.oneGachaDescRight,
                selectCardParam.tenGachaDescLeft,
                selectCardParam.tenGachaDescRight
            );
            
        }

        private void CheckEventState()
        {
            SBDebug.Log("CheckEventState~~~");

            var gachaData = GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex];

            if(gachaData.StoreData.EventBool)
            {
                this.SetCeilingIndex(gachaData);

                var ceilingEventData = gachaData.StoreData.GetCardGachaEvent()[ceilingIndex];

                var itemCount = GameStorage.PlayerStorage.GetPlayerItemCount(gachaData.StoreData.Countitem);
                if (itemCount >= ceilingEventData.Value)
                {
                    if(ceilingEventData.RewardType == 1)
                    {
                        this.OpenAlarmEventCardPopup(gachaData, ceilingEventData, itemCount);
                    }
                    else
                    {
                        this.OpenSelectEventCardPopup(gachaData, ceilingEventData, itemCount);
                    }
                    /*ViewController.OpenConfirmPopup("", "", (isOk) =>
                    {

                    });*/
                }
                else
                {

                }
            }
        }

        private void ScrollViewChanged()
        {
            BroadcastTunnel<string, int>.Notify(
                "com.snowballs.SWHJ.SelectCard.pageChanged",
                GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].StoreData.Type
            );
        }

        protected override void OnClose()
        {
            this.RemoveMainViewEvents();
        }

        SelectCardScrollCellView.Param GetSelectCardParam(int dataIndex)
        {
            SelectCardScrollCellView.Param param = new SelectCardScrollCellView.Param();

            var data = GameStorage.StoreStorage.CardGachaDisplayList[dataIndex];

            param.background = GameStorage.StoreStorage.CardGachaDisplayList[dataIndex].ProductImagePath;
            // param.trans = resolutionController.FixedBgRect;
            param.isGachaEvent = data.StoreData.EventBool;

            int popupDesBundleCode = data.StoreData.DesLocale;
            var popupDescList = SBDataSheet.Instance.PopupDes.Values.ToList().FindAll(x => x.Bundle == popupDesBundleCode);
            int popupDescCount = popupDescList.Count;
            
            if (data.StoreData.EventBool)
            {
                var eventData = data.StoreData.GetCardGachaEvent();

                param.isReceiveAvaliable = false;

                this.SetCeilingIndex(data);

                param.maxValueText = string.Format("{0}", eventData[ceilingIndex].Value);
                param.valueText = GameStorage.PlayerStorage.GetPlayerItemCount(data.StoreData.Countitem).ConvertCommaString();// "0";
                param.eventCountTitle = LocaleController.GetSystemLocale(482);
                param.eventRewardTitle = LocaleController.GetSystemLocale(481);
                
                var eventMediumDesc2Exist = popupDescList.ElementAtOrDefault(1) != null;
                if (eventMediumDesc2Exist)
                {
                    int systemLocaleCode = popupDescList[ceilingIndex].DesLocale;
                    param.eventMediumTitle2 = LocaleController.GetSystemLocale(systemLocaleCode).Replace(
                        "{0}", 
                        eventData[ceilingIndex].Value.ToString()
                    );
                    
                    param.eventMediumTitleShadow = LocaleController.GetSystemLocale(systemLocaleCode).Replace(
                        "{0}", 
                        eventData[ceilingIndex].Value.ToString()
                    ).Replace("2EFEC8", "000000");
                    
                    SBDebug.Log("eventMediumTitle2 : " + param.eventMediumTitle2);
                }
            }
            
            param.title = LocaleController.GetLocale(data.StoreData.GetProductLocaleByNameLocale());
            
            if (popupDescCount > 0)
            {
                param.oneGachaDescLeft = GetGachaDescText(popupDescList, 2);
                param.oneGachaDescRight = GetGachaDescText(popupDescList, 3);
                param.tenGachaDescLeft = GetGachaDescText(popupDescList, 4);
                param.tenGachaDescRight = GetGachaDescText(popupDescList, 5);
            }
            else
            {
                param.eventLargeTitle = String.Empty;
                param.eventMediumTitle2 = String.Empty;
                param.oneGachaDescLeft = String.Empty;
                param.oneGachaDescRight = String.Empty;
                param.tenGachaDescLeft = String.Empty;
                param.tenGachaDescRight = String.Empty;
            }
            
            // param.desc = LocaleController.GetLocale(data.StoreData.GetProductLocaleByDesLocale());

            param.endTime = data.SellEndAt;
            param.timeFunc = () => { return SBTime.Instance.ServerTime; };

            return param;
        }

        private string GetGachaDescText(List<PopupDes> desList ,int index)
        {
            var gachaDescText = string.Empty;
            
            var gachaOneLeftExist = desList.ElementAtOrDefault(index) != null;
            if (gachaOneLeftExist)
            {
                int systemLocaleCode = desList[index].DesLocale;
                gachaDescText = LocaleController.GetSystemLocale(systemLocaleCode);
            }

            return gachaDescText;
        }
        
        private void SetCeilingIndex(StoreStorage.CardGachaData data)
        {
            var ceilingData = GameStorage.PlayerStorage.PlayerSubDto.ceilings.FirstOrDefault(x => x.code == data.StoreData.Code);

            if (ceilingData == null)
            {
                ceilingIndex = 0;
            }
            else
            {
                ceilingIndex = ceilingData.value;
            }
        }

        public bool IsEventPage()
        {
           var type = (GachaType)GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].StoreData.Type;

            return (type == GachaType.Basic) ? false : true;
        }

        SelectCardView.Param GetSelectCardViewParam(int dataIndex)
        {
            SelectCardView.Param param = new SelectCardView.Param();

            param.type = (GachaType)(GameStorage.StoreStorage.CardGachaDisplayList[dataIndex].StoreData.Type);
            var data = GameStorage.StoreStorage.CardGachaDisplayList[dataIndex];

            if (param.type == GachaType.Basic)
            {
                GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.NormalTicketDiaMileage);
                /*GoodsView.ShowParam showParam = new GoodsView.ShowParam();
                showParam.AddShowList(PaymentItem.NormalTicket);
                showParam.AddShowList(PaymentItem.FreeDiamond);
                showParam.AddShowList(PaymentItem.Mileage);
                GoodsView.Instance.Show(showParam);*/

                if (GameStorage.PlayerStorage.NormalTicket >= SBDataSheet.Instance.GetCardGachaPriceListByBundle(data.StoreData.N1Price).Find(x => x.PriceItem == (int)PaymentItem.NormalTicket).Value)
                {
                    param.isTicketOne = true;
                    param.valueOne = SBDataSheet.Instance.GetCardGachaPriceListByBundle(data.StoreData.N1Price).Find(x => x.PriceItem == (int)PaymentItem.NormalTicket).Value.ConvertCommaString();
                }
                else
                {
                    param.isTicketOne = false;
                    param.valueOne = SBDataSheet.Instance.GetCardGachaPriceListByBundle(data.StoreData.N1Price).Find(x => x.PriceItem == (int)PaymentItem.FreeDiamond).Value.ConvertCommaString();
                }

                if (GameStorage.PlayerStorage.NormalTicket >= SBDataSheet.Instance.GetCardGachaPriceListByBundle(data.StoreData.N10Price).Find(x => x.PriceItem == (int)PaymentItem.NormalTicket).Value)
                {
                    param.isTicketTen = true;
                    param.valueTen = SBDataSheet.Instance.GetCardGachaPriceListByBundle(data.StoreData.N10Price).Find(x => x.PriceItem == (int)PaymentItem.NormalTicket).Value.ConvertCommaString();
                }
                else
                {
                    param.isTicketTen = false;
                    param.valueTen = SBDataSheet.Instance.GetCardGachaPriceListByBundle(data.StoreData.N10Price).Find(x => x.PriceItem == (int)PaymentItem.FreeDiamond).Value.ConvertCommaString();
                }

                param.isSubscriptionGacha = (GameStorage.PlayerStorage.IsSubscription && GameStorage.PlayerStorage.SubscriptionGachaTicket > 0); // 날짜 계산해야함.

                param.isADGacha = GameStorage.ADStorage.IsEnable(ADType.SonGacha);
            }
            else
            {
                GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.EventTicketDiaMileage);
                /*GoodsView.ShowParam showParam = new GoodsView.ShowParam();
                showParam.AddShowList(PaymentItem.EventTicket);
                showParam.AddShowList(PaymentItem.FreeDiamond);
                showParam.AddShowList(PaymentItem.Mileage);
                GoodsView.Instance.Show(showParam);*/

                if (GameStorage.PlayerStorage.EventTicket >= SBDataSheet.Instance.GetCardGachaPriceListByBundle(data.StoreData.N1Price).Find(x => x.PriceItem == (int)PaymentItem.EventTicket).Value)
                {
                    param.isTicketOne = true;
                    param.valueOne = SBDataSheet.Instance.GetCardGachaPriceListByBundle(data.StoreData.N1Price).Find(x => x.PriceItem == (int)PaymentItem.EventTicket).Value.ConvertCommaString();
                }
                else
                {
                    param.isTicketOne = false;
                    param.valueOne = SBDataSheet.Instance.GetCardGachaPriceListByBundle(data.StoreData.N1Price).Find(x => x.PriceItem == (int)PaymentItem.FreeDiamond).Value.ConvertCommaString();
                }

                if (GameStorage.PlayerStorage.EventTicket >= SBDataSheet.Instance.GetCardGachaPriceListByBundle(data.StoreData.N10Price).Find(x => x.PriceItem == (int)PaymentItem.EventTicket).Value)
                {
                    param.isTicketTen = true;
                    param.valueTen = SBDataSheet.Instance.GetCardGachaPriceListByBundle(data.StoreData.N10Price).Find(x => x.PriceItem == (int)PaymentItem.EventTicket).Value.ConvertCommaString();
                }
                else
                {
                    param.isTicketTen = false;
                    param.valueTen = SBDataSheet.Instance.GetCardGachaPriceListByBundle(data.StoreData.N10Price).Find(x => x.PriceItem == (int)PaymentItem.FreeDiamond).Value.ConvertCommaString();
                }
            }

            param.oneAddItem = (PaymentItem)data.StoreData.N1BonusItem;
            param.addValueOne = string.Format("x{0}", data.StoreData.N1BonusValue);

            param.tenAddItem = (PaymentItem)data.StoreData.N10BonusItem;
            param.addValueTen = string.Format("x{0}", data.StoreData.N10BonusValue);

            param.subscriptionText = LocaleController.GetSystemLocale(108);
            param.valueOneTitle = LocaleController.GetSystemLocale(100);
            param.valueTenTitle = LocaleController.GetSystemLocale(101);
            param.valueTenSubTitle = "";
            param.detailText = LocaleController.GetSystemLocale(102);

            param.tenDesc = LocaleController.GetSystemLocale(483);

            return param;
        }

        private void SetVideo(AcquiredItemDto resultData)
        {
            List<int> eventCardCode = GetEventCode();
            
            bool isEventCard = false;
            int cardCount = 0;

            for (int i = 0; i < resultData.acquiredItems.Length; i++)
            {
                var acquiredItem = SBDataSheet.Instance.ItemProduction[resultData.acquiredItems[i].code];

                switch ((ItemDataItemType)acquiredItem.ItemType)
                {
                    case ItemDataItemType.CardSon:

                        var cardData = SBDataSheet.Instance.CardInfoSon[acquiredItem.ConnectCode];

                        if (eventCardCode.Contains(cardData.Code))
                        {
                            isEventCard = true;
                        }

                        cardCount++;

                        break;
                }
            }

            if (isEventCard)
            {
                this.selectCardView.SetVideoClip(SelectCardView.VideoType.Prism);
            }
            else if (cardCount >= 2)
            {
                this.selectCardView.SetVideoClip(SelectCardView.VideoType.Yellow);
            }
            else
            {
                this.selectCardView.SetVideoClip(SelectCardView.VideoType.White);
            }
        }


        private List<int> GetEventCode()
        {
            var storeData = GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].StoreData;
            var cardList = storeData.GetPackageCode();

            List<int> eventCardCode = new List<int>();

            for (int i = 0; i < cardList.Count; i++)
            {
                if (cardList[i].EventBoolean)
                {
                    eventCardCode.Add(cardList[i].CardCode);
                }
            }

            return eventCardCode;
        }
        
        public void OnGachaBasic(GameObject go)
        {
            AcquiredItemDto resultData = null;

            bool isErrorSkip = false;
            
            GameScene.Instance.GoodsView.HidePlusIcon();
            GameScene.Instance.LockBackButton();
            
            Action<Action> action = (reward) =>
            {
                GachaPopup.Params p = GetGachaPopupParam(resultData);

                /*p.videoPlayer = this.selectCardView.VideoPlayer;
                p.videoPlayerBg = this.selectCardView.VideoPlayerBg;

                p.skipVideoText = LocaleController.GetSystemLocale(103);
                p.skipGachaText = LocaleController.GetSystemLocale(104);
                p.confirmText = LocaleController.GetSystemLocale(105);
                p.bonusText = LocaleController.GetSystemLocale(106);*/

                p.isErrorSkipVideo = isErrorSkip;

                var gachaPopup = Popup.Load("GachaPopup", p, (popup, result) =>
                {
                    this.selectCardView.transform.localPosition = Vector3.zero;

                    if (result.isOnOk)
                    {
                        GameScene.Instance.UnLockBackButton();
                        reward();
                        this.selectCardView.Refresh(GetSelectCardViewParam(this.selectCardView.ScrollerView.PageIndex));
                    }
                    
                    GameScene.Instance.GoodsView.ShowPlusIcon();
                }, (asd) =>
                {
                    this.selectCardView.transform.localPosition = new Vector3(0, 100000f, 0);
                });
            };

            //   this.action = action;

            var networkManager = GameScene.Instance.NetworkManager;
            var storeData = GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].StoreData;

            // 현재 선택된 카드 가차 코드.
            int storeDataCode = storeData.Code;
            // 기본이라 1.
            int gachaCount = 1;
            // 플레어의 카드 가차 토탈 카운트.
            int playerGachaTotalCount = (int)GameStorage.Instance.GetStorage<PlayerStorage>().GetCardGachaCounting(storeDataCode).total;
            // 사용할 재화 
            PaymentItem currencyItem = PaymentItem.None;
            //구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량
            int beforeCurrency = 0;
            //소비할 재화 가격
            int price = 0;

            var type = (GachaType)(GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].StoreData.Type);

            if (type == GachaType.Basic)
            {
                if (GameStorage.PlayerStorage.NormalTicket >= SBDataSheet.Instance.GetCardGachaPriceListByBundle(storeData.N1Price).Find(x => x.PriceItem == (int)PaymentItem.NormalTicket).Value)
                {
                    currencyItem = PaymentItem.NormalTicket;
                    beforeCurrency = (int)GameStorage.PlayerStorage.NormalTicket;
                    price = SBDataSheet.Instance.GetCardGachaPriceListByBundle(storeData.N1Price).Find(x => x.PriceItem == (int)PaymentItem.NormalTicket).Value;
                }
                else
                {
                    currencyItem = PaymentItem.FreeDiamond;
                    beforeCurrency = (int)GameStorage.PlayerStorage.Diamond;
                    price = SBDataSheet.Instance.GetCardGachaPriceListByBundle(storeData.N1Price).Find(x => x.PriceItem == (int)PaymentItem.FreeDiamond).Value;
                }
            }
            else
            {
                if (GameStorage.PlayerStorage.EventTicket >= SBDataSheet.Instance.GetCardGachaPriceListByBundle(storeData.N1Price).Find(x => x.PriceItem == (int)PaymentItem.EventTicket).Value)
                {
                    currencyItem = PaymentItem.EventTicket;
                    beforeCurrency = (int)GameStorage.PlayerStorage.EventTicket;
                    price = SBDataSheet.Instance.GetCardGachaPriceListByBundle(storeData.N1Price).Find(x => x.PriceItem == (int)PaymentItem.EventTicket).Value;
                }
                else
                {
                    currencyItem = PaymentItem.FreeDiamond;
                    beforeCurrency = (int)GameStorage.PlayerStorage.Diamond;
                    price = SBDataSheet.Instance.GetCardGachaPriceListByBundle(storeData.N1Price).Find(x => x.PriceItem == (int)PaymentItem.FreeDiamond).Value;
                }
            }     

            if (currencyItem == PaymentItem.FreeDiamond)
            {
                if (GameStorage.PlayerStorage.Diamond < price)
                {
                    ViewController.OpenNotEnoughPopup(59, (isOk) =>
                    {
                        if (isOk)
                        {
                            LoadingIndicator.Show();
                            GameStorage.ShopPageType = ShopPageType.Resource;
                            SceneController.OpenScene(SceneController.Scene.Shop, () =>
                            {
                                LoadingIndicator.Hide();
                            });
                        }
                    });

                    return;

                }
            }


            Action apiAction = () =>
            {
                var now = SBTime.Instance.ServerTime;

                if (now < GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].SellStartAt ||
                    now > GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].SellEndAt)
                {
                    ViewController.OpenConfirmPopup(44, (isOk) =>
                    {
                        LoadingIndicator.Show();
                        SceneController.OpenScene(SceneController.Scene.SelectCard, () =>
                        {
                            LoadingIndicator.Hide();
                        });
                    });

                    return;
                }

                GachaCardBuyDto dto = new GachaCardBuyDto(storeDataCode, gachaCount, playerGachaTotalCount + 1, (int)currencyItem, beforeCurrency);

                RequestDto<GachaCardBuyDto> requestDto = new RequestDto<GachaCardBuyDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                LoadingIndicator.Show();
                networkManager.CardGacha(requestDto, (gachaResponse) =>
                {
                    if ((ResponseCode)gachaResponse.code == ResponseCode.OK)
                    {
                        // 재화 소비.
                        GameStorage.PlayerStorage.ConsumeGoods(currencyItem, price);

                        //GameHistory Ack 체크
                        HistoryDto dto = new HistoryDto("CardGachaSon", playerGachaTotalCount + 1);
                        RequestDto<HistoryDto> requestDto = new RequestDto<HistoryDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                        var networkManager = GameScene.Instance.NetworkManager;
                        networkManager.Ack(requestDto, ackResponse =>
                        {
                            if ((ResponseCode)gachaResponse.code == ResponseCode.OK)
                            {
                                // playerGachaTotalCount 증가.
                                GameStorage.PlayerStorage.UpdateGachaCount(storeDataCode);

                                var acquiredItems = gachaResponse.data.acquiredItems;
                                resultData = gachaResponse.data;
                                /*gachaResult = new List<GachaResultInfo>();

                                Dictionary<int, int> chargeExp = new Dictionary<int, int>();

                                int cardCount = 0;
                                for (int i = 0; i < acquiredItems.Length; i++)
                                {
                                    if (SBDataSheet.Instance.ItemProduction[acquiredItems[i].code].ItemType == (int)ItemDataItemType.Card)
                                    {
                                        cardCount += 1;
                                    }
                                }

                                for (int i = 0; i < cardCount; i++)
                                {
                                    if (SBDataSheet.Instance.ItemProduction[acquiredItems[i].code].ItemType != (int)ItemDataItemType.Card)
                                    {
                                        continue;
                                    }

                                    GachaResultInfo info = new GachaResultInfo();

                                    info.cardCode = SBDataSheet.Instance.ItemProduction[acquiredItems[i].code].ConnectCode;

                                    int current = (GameStorage.MyCardStorage.MyCardDictionary[info.cardCode].grade == CardGradeType.None) ? 0 : SBDataSheet.Instance.CardGrade[(int)GameStorage.MyCardStorage.MyCardDictionary[info.cardCode].grade].CumExp;

                                    int max = SBDataSheet.Instance.CardGrade[(int)GameStorage.MyCardStorage.HighestGrade].CumExp - current;


                                    if (chargeExp.ContainsKey(info.cardCode))
                                    {
                                        info.preExp = (chargeExp[info.cardCode] + GameStorage.MyCardStorage.GetCardPreExp(info.cardCode)) > max ? max : chargeExp[info.cardCode] + GameStorage.MyCardStorage.GetCardPreExp(info.cardCode);

                                    }
                                    else
                                    {
                                        info.preExp = GameStorage.MyCardStorage.GetCardPreExp(info.cardCode);
                                    }

                                    info.isNew = GameStorage.MyCardStorage.MyCardDictionary[info.cardCode].grade == CardGradeType.None;

                                    info.currentExp = info.preExp + (int)acquiredItems[i].count;

                                    gachaResult.Add(info);
                                }*/

                                this.SetVideo(resultData);


                                Debug.Log("this.selectCardView.VideoPlayer.isPrepared = " + this.selectCardView.VideoPlayer.isPrepared);

                                if (this.selectCardView.VideoPlayer.isPrepared)
                                {
                                    LoadingIndicator.Hide();
                                    this.selectCardView.VideoPlayer.time = 0;
                                    action(() =>
                                    {
                                        ViewController.OpenRewardPopup(gachaResponse.data, () =>
                                        {   
                                            // 얻은 상품을 셋팅한다.
                                            GameStorage.ItemStorage.GetReward(gachaResponse.data);

                                            this.OpenPopupStorePopup(() =>
                                            {
                                                this.selectCardView.ScrollerView.Scroller.RefreshActiveCellViews();
                                                this.CheckEventState();
                                            });

                                        }, true, LocaleController.GetSystemLocale(614));
                                    });
                                }
                                else
                                {
                                    StartCoroutine(PrepareVideo((isSkip) =>
                                    {
                                        LoadingIndicator.Hide();

                                        isErrorSkip = isSkip;

                                        action(() =>
                                        {
                                            ViewController.OpenRewardPopup(gachaResponse.data, () =>
                                            {                                                        
                                                GameStorage.ItemStorage.GetReward(gachaResponse.data);

                                                this.OpenPopupStorePopup(() =>
                                                {
                                                    this.selectCardView.ScrollerView.Scroller.RefreshActiveCellViews();

                                                    this.CheckEventState();
                                                });
                                            }, true, LocaleController.GetSystemLocale(614));
                                        });

                                        // this.action = action;
                                        // this.selectCardView.VideoPlayer.Prepare();
                                        //   LoadingIndicator.Hide();
                                    }));
                                }
                            }
                            else
                            {
                                LoadingIndicator.Hide();
                                // 예외 처리 필요. 
                                // 팝업을 띄우던가
                            }
                        });
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        // 예외 처리 필요. 
                        // 팝업을 띄우던가
                    }
                });
            };


            if (GameStorage.CardGachaTodayDate == SBTime.Instance.ServerTime.ToString("yyyyMMdd"))
            {
                apiAction();
            }
            else
            {
                TodayCheckPopup.Params popup = new TodayCheckPopup.Params();
                popup.Code = (currencyItem == PaymentItem.FreeDiamond) ? 57 : 58;

                var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

                popup.contextLocaleCode = data[0].DesLocale;
                popup.contextArgs = new string[] { price.ConvertCommaString() };
                popup.sideContextLocaleCode = data[1].DesLocale;
                popup.noBtnLocaleCode = data[2].DesLocale;
                popup.yesBtnLocaleCode = data[3].DesLocale;

                Popup.Load("System/TodayCheckPopup", popup, (pop, result) =>
                {
                    TodayCheckPopup todayCheckPopup = (TodayCheckPopup)pop;

                    if (result.isOnOk)
                    {
                        if (todayCheckPopup.Today.isOn)
                        {
                            GameStorage.CardGachaTodayDate = SBTime.Instance.ServerTime.ToString("yyyyMMdd");
                        }

                        apiAction();
                    }
                });
            }
        }

        public void OnSubscriptionGacha(GameObject go)
        {
            SBDebug.Log("OnSubscriptionGacha");

            AcquiredItemDto resultData = null;

            bool isErrorSkip = false;

            Action<Action> action = (reward) =>
            {
                GachaPopup.Params p = GetGachaPopupParam(resultData);

                /*p.videoPlayer = this.selectCardView.VideoPlayer;
                p.videoPlayerBg = this.selectCardView.VideoPlayerBg;

                p.skipVideoText = LocaleController.GetSystemLocale(103);
                p.skipGachaText = LocaleController.GetSystemLocale(104);
                p.confirmText = LocaleController.GetSystemLocale(105);
                p.bonusText = LocaleController.GetSystemLocale(106);*/

                p.isErrorSkipVideo = isErrorSkip;

                GameScene.Instance.LockBackButton();
                var gachaPopup = Popup.Load("GachaPopup", p, (popup, result) =>
                {
                    if (result.isOnOk)
                    {
                        GameScene.Instance.UnLockBackButton();
                        reward();
                        this.selectCardView.Refresh(GetSelectCardViewParam(this.selectCardView.ScrollerView.PageIndex));
                    }
                });
            };

            var networkManager = GameScene.Instance.NetworkManager;
            var storeData = GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].StoreData;

            // 현재 선택된 카드 가차 코드.
            int storeDataCode = storeData.Code;
            // 기본이라 1.
            int gachaCount = 1;
            // 플레어의 카드 가차 토탈 카운트.
            int playerGachaTotalCount = (int)GameStorage.Instance.GetStorage<PlayerStorage>().GetCardGachaCounting(storeDataCode).total;
            // 사용할 재화 
            PaymentItem currencyItem = PaymentItem.SubscriptionGachaTicket;
            //구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량
            int beforeCurrency = GameStorage.PlayerStorage.SubscriptionGachaTicket;
            //소비할 재화 가격

            var currencyItemProduction = SBDataSheet.Instance.ItemProduction.Values.FirstOrDefault(x => x.ItemType == 1 && x.ConnectCode == (int)PaymentItem.SubscriptionGachaTicket);

            int price = SBDataSheet.Instance.GetCardGachaPriceListByBundle(storeData.N1Price).Find(x => x.PriceItem == currencyItemProduction.Code).Value;

            Action apiAction = () =>
            {
                GachaCardBuyDto dto = new GachaCardBuyDto(storeDataCode, gachaCount, playerGachaTotalCount + 1, (int)currencyItemProduction.Code, beforeCurrency);

                RequestDto<GachaCardBuyDto> requestDto = new RequestDto<GachaCardBuyDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                LoadingIndicator.Show();
                networkManager.CardGacha(requestDto, (gachaResponse) =>
                {
                    if ((ResponseCode)gachaResponse.code == ResponseCode.OK)
                    {
                        // 재화 소비.
                        GameStorage.PlayerStorage.ConsumeGoods(currencyItem, price);

                        //GameHistory Ack 체크
                        HistoryDto dto = new HistoryDto("CardGachaSon", playerGachaTotalCount + 1);
                        RequestDto<HistoryDto> requestDto = new RequestDto<HistoryDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                        var networkManager = GameScene.Instance.NetworkManager;

                        networkManager.Ack(requestDto, ackResponse =>
                        {
                            if ((ResponseCode)gachaResponse.code == ResponseCode.OK)
                            {
                                // playerGachaTotalCount 증가.
                                GameStorage.PlayerStorage.UpdateGachaCount(storeDataCode);

                                var acquiredItems = gachaResponse.data.acquiredItems;
                                resultData = gachaResponse.data;


                                gachaResult = new List<GachaResultInfo>();

                                /*Dictionary<int, int> chargeExp = new Dictionary<int, int>();

                                int cardCount = 0;
                                for (int i = 0; i < acquiredItems.Length; i++)
                                {
                                    if (SBDataSheet.Instance.ItemProduction[acquiredItems[i].code].ItemType == (int)ItemDataItemType.Card)
                                    {
                                        cardCount += 1;
                                    }
                                }

                                for (int i = 0; i < cardCount; i++)
                                {
                                    if (SBDataSheet.Instance.ItemProduction[acquiredItems[i].code].ItemType != (int)ItemDataItemType.Card)
                                    {
                                        continue;
                                    }

                                    GachaResultInfo info = new GachaResultInfo();

                                    info.cardCode = SBDataSheet.Instance.ItemProduction[acquiredItems[i].code].ConnectCode;

                                    int current = (GameStorage.MyCardStorage.MyCardDictionary[info.cardCode].grade == CardGradeType.None) ? 0 : SBDataSheet.Instance.CardGrade[(int)GameStorage.MyCardStorage.MyCardDictionary[info.cardCode].grade].CumExp;

                                    int max = SBDataSheet.Instance.CardGrade[(int)GameStorage.MyCardStorage.HighestGrade].CumExp - current;


                                    if (chargeExp.ContainsKey(info.cardCode))
                                    {
                                        info.preExp = (chargeExp[info.cardCode] + GameStorage.MyCardStorage.GetCardPreExp(info.cardCode)) > max ? max : chargeExp[info.cardCode] + GameStorage.MyCardStorage.GetCardPreExp(info.cardCode);

                                    }
                                    else
                                    {
                                        info.preExp = GameStorage.MyCardStorage.GetCardPreExp(info.cardCode);
                                    }

                                    info.isNew = GameStorage.MyCardStorage.MyCardDictionary[info.cardCode].grade == CardGradeType.None;

                                    info.currentExp = info.preExp + (int)acquiredItems[i].count;

                                    gachaResult.Add(info);
                                }*/

                                this.SetVideo(resultData);

                                Debug.Log("this.selectCardView.VideoPlayer.isPrepared = " + this.selectCardView.VideoPlayer.isPrepared);
                                if (this.selectCardView.VideoPlayer.isPrepared)
                                {
                                    LoadingIndicator.Hide();
                                    this.selectCardView.VideoPlayer.time = 0;
                                    action(() =>
                                    {
                                        ViewController.OpenRewardPopup(gachaResponse.data, () =>
                                        {
                                            // 얻은 상품을 셋팅한다.
                                            GameStorage.ItemStorage.GetReward(gachaResponse.data);

                                            this.selectCardView.ScrollerView.Scroller.RefreshActiveCellViews();

                                            this.CheckEventState();

                                        }, true, LocaleController.GetSystemLocale(613));
                                    });
                                }
                                else
                                {
                                    StartCoroutine(PrepareVideo((isSkip) =>
                                    {
                                        LoadingIndicator.Hide();

                                        isErrorSkip = isSkip;

                                        action(() =>
                                        {
                                            ViewController.OpenRewardPopup(gachaResponse.data, () =>
                                            {
                                                // 얻은 상품을 셋팅한다.
                                                GameStorage.ItemStorage.GetReward(gachaResponse.data);

                                                this.selectCardView.ScrollerView.Scroller.RefreshActiveCellViews();

                                                this.CheckEventState();

                                            }, true, LocaleController.GetSystemLocale(613));
                                        });
                                    }));
                                }
                            }
                            else
                            {
                                LoadingIndicator.Hide();
                                // 예외 처리 필요. 
                                // 팝업을 띄우던가
                            }
                        });
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        // 예외 처리 필요. 
                        // 팝업을 띄우던가
                    }
                });
            };

            apiAction();

            /*
            if (GameStorage.CardGachaTodayDate == SBTime.Instance.ServerTime.ToString("yyyyMMdd"))
            {
                apiAction();
            }
            else
            {
                TodayCheckPopup.Params popup = new TodayCheckPopup.Params();
                popup.Code = (currencyItem == PaymentItem.FreeDiamond) ? 57 : 58;

                var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

                popup.contextLocaleCode = data[0].DesLocale;
                popup.contextArgs = new string[] { price.ConvertCommaString() };
                popup.sideContextLocaleCode = data[1].DesLocale;
                popup.noBtnLocaleCode = data[2].DesLocale;
                popup.yesBtnLocaleCode = data[3].DesLocale;

                Popup.Load("System/TodayCheckPopup", popup, (pop, result) =>
                {
                    TodayCheckPopup todayCheckPopup = (TodayCheckPopup)pop;

                    if (result.isOnOk)
                    {
                        if (todayCheckPopup.Today.isOn)
                        {
                            GameStorage.CardGachaTodayDate = SBTime.Instance.ServerTime.ToString("yyyyMMdd");
                        }

                        apiAction();
                    }
                });
            }*/
        }

        public void OnADGacha(GameObject go)
        {
            SBDebug.Log("OnADGacha!!!!!");

            AcquiredItemDto resultData = null;

            bool isErrorSkip = false;

            Action<Action> action = (reward) =>
            {

                GachaPopup.Params p = GetGachaPopupParam(resultData);

                /*p.videoPlayer = this.selectCardView.VideoPlayer;
                p.videoPlayerBg = this.selectCardView.VideoPlayerBg;

                p.skipVideoText = LocaleController.GetSystemLocale(103);
                p.skipGachaText = LocaleController.GetSystemLocale(104);
                p.confirmText = LocaleController.GetSystemLocale(105);
                p.bonusText = LocaleController.GetSystemLocale(106);*/

                //GameScene.Instance.LockBackButton();

                p.isErrorSkipVideo = isErrorSkip;

                var gachaPopup = Popup.Load("GachaPopup", p, (popup, result) =>
                {
                    if (result.isOnOk)
                    {
                        GameScene.Instance.UnLockBackButton();
                        reward();
                        this.selectCardView.Refresh(GetSelectCardViewParam(this.selectCardView.ScrollerView.PageIndex));
                    }
                });
            };


            CommonProcessController.ShowRewardVideo(ADType.SonGacha, (isRewarded) =>
            {
                if (isRewarded)
                {
                    var networkManager = GameScene.Instance.NetworkManager;

                    SBDebug.Log("CurrentUUID = " + IronSourceManager.Instance.CurrentUUID);

                    ADDto dto = new ADDto((int)ADType.SonGacha, IronSourceManager.Instance.CurrentUUID);
                    RequestDto<ADDto> requestDto = new RequestDto<ADDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    LoadingIndicator.Show();

                    networkManager.ADReward(requestDto, (response) =>
                    {
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            GameStorage.PlayerStorage.UpdateADInfoCount((int)ADType.SonGacha);

                            HistoryDto dto = new HistoryDto("Advertisement", (int)ADType.SonGacha);

                            RequestDto<HistoryDto> requestDto = new RequestDto<HistoryDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                            var networkManager = GameScene.Instance.NetworkManager;

                            networkManager.Ack(requestDto, ackResponse =>
                            {
                                if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                                {
                                    SBDebug.Log("광고 보상 완료!!!!!!");

                                    var acquiredItems = response.data.acquiredItems;
                                    resultData = response.data;

                                    this.SetVideo(resultData);

                                    if (this.selectCardView.VideoPlayer.isPrepared)
                                    {
                                        LoadingIndicator.Hide();
                                        this.selectCardView.VideoPlayer.time = 0;

                                        action(() =>
                                        {
                                            // 얻은 상품을 셋팅한다.
                                            GameStorage.ItemStorage.GetReward(response.data);

                                            this.OpenPopupStorePopup(() =>
                                            {
                                                this.selectCardView.ScrollerView.Scroller.RefreshActiveCellViews();
                                                this.CheckEventState();
                                            });
                                        });
                                    }
                                    else
                                    {
                                        StartCoroutine(PrepareVideo((isSkip) =>
                                        {
                                            LoadingIndicator.Hide();

                                            isErrorSkip = isSkip;

                                            action(() =>
                                            {
                                                // 얻은 상품을 셋팅한다.
                                                GameStorage.ItemStorage.GetReward(response.data);

                                                this.OpenPopupStorePopup(() =>
                                                {
                                                    this.selectCardView.ScrollerView.Scroller.RefreshActiveCellViews();
                                                    this.CheckEventState();
                                                });
                                            });
                                        }));
                                    }
                                }
                                else
                                {
                                    // 보상 Ack 실패.
                                    LoadingIndicator.Hide();
                                    SBDebug.Log("ADReward Ack Fail.");
                                }
                            });
                        }
                        else
                        {
                            // 보상 요청 실패.
                            LoadingIndicator.Hide();
                            SBDebug.Log("ADReward Fail.");
                        }
                    });
                }
            });
        }


        public void OnGachaPremium(GameObject go)
        {
            AcquiredItemDto resultData = null;

            bool isErrorSkip = false;

            GameScene.Instance.GoodsView.HidePlusIcon();
            GameScene.Instance.LockBackButton();
            
            Action<Action> action = (reward) =>
            {
                GachaPopup.Params p = GetGachaPopupParam(resultData);

                /*p.videoPlayer = this.selectCardView.VideoPlayer;
                p.videoPlayerBg = this.selectCardView.VideoPlayerBg;

                p.skipVideoText = LocaleController.GetSystemLocale(103);
                p.skipGachaText = LocaleController.GetSystemLocale(104);
                p.confirmText = LocaleController.GetSystemLocale(105);
                p.bonusText = LocaleController.GetSystemLocale(106);*/

                p.isErrorSkipVideo = isErrorSkip;

                var gachaPopup = Popup.Load("GachaPopup", p, (popup, result) =>
                {
                    if (result.isOnOk)
                    {
                        GameScene.Instance.UnLockBackButton();
                        reward();
                        this.selectCardView.Refresh(GetSelectCardViewParam(this.selectCardView.ScrollerView.PageIndex));
                    }

                    GameScene.Instance.GoodsView.ShowPlusIcon();
                });
            };


            var networkManager = GameScene.Instance.NetworkManager;
            var storeData = GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].StoreData;

            // 현재 선택된 카드 가차 코드.
            int storeDataCode = storeData.Code;
            // 기본이라 10.
            int gachaCount = 10;
            // 플레어의 카드 가차 토탈 카운트.
            int playerGachaTotalCount = (int)GameStorage.Instance.GetStorage<PlayerStorage>().GetCardGachaCounting(storeDataCode).total;
            // 사용할 재화 
            PaymentItem currencyItem = PaymentItem.None;
            //구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량
            int beforeCurrency = 0;
            //소비할 재화 가격
            int price = 0;

            var type = (GachaType)(GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].StoreData.Type);

            if (type == GachaType.Basic)
            {
                if (GameStorage.PlayerStorage.NormalTicket >= SBDataSheet.Instance.GetCardGachaPriceListByBundle(storeData.N10Price).Find(x => x.PriceItem == (int)PaymentItem.NormalTicket).Value)
                {
                    currencyItem = PaymentItem.NormalTicket;
                    beforeCurrency = (int)GameStorage.PlayerStorage.NormalTicket;
                    price = SBDataSheet.Instance.GetCardGachaPriceListByBundle(storeData.N10Price).Find(x => x.PriceItem == (int)PaymentItem.NormalTicket).Value;
                }
                else
                {
                    currencyItem = PaymentItem.FreeDiamond;
                    beforeCurrency = (int)GameStorage.PlayerStorage.Diamond;
                    price = SBDataSheet.Instance.GetCardGachaPriceListByBundle(storeData.N10Price).Find(x => x.PriceItem == (int)PaymentItem.FreeDiamond).Value;
                }
            }
            else
            {
                if (GameStorage.PlayerStorage.EventTicket >= SBDataSheet.Instance.GetCardGachaPriceListByBundle(storeData.N10Price).Find(x => x.PriceItem == (int)PaymentItem.EventTicket).Value)
                {
                    currencyItem = PaymentItem.EventTicket;
                    beforeCurrency = (int)GameStorage.PlayerStorage.EventTicket;
                    price = SBDataSheet.Instance.GetCardGachaPriceListByBundle(storeData.N10Price).Find(x => x.PriceItem == (int)PaymentItem.EventTicket).Value;
                }
                else
                {
                    currencyItem = PaymentItem.FreeDiamond;
                    beforeCurrency = (int)GameStorage.PlayerStorage.Diamond;
                    price = SBDataSheet.Instance.GetCardGachaPriceListByBundle(storeData.N10Price).Find(x => x.PriceItem == (int)PaymentItem.FreeDiamond).Value;
                }
            }


            if (currencyItem == PaymentItem.FreeDiamond)
            {
                if (GameStorage.PlayerStorage.Diamond < price)
                {
                    ViewController.OpenNotEnoughPopup(59, (isOk) =>
                    {
                        if (isOk)
                        {
                            LoadingIndicator.Show();
                            GameStorage.ShopPageType = ShopPageType.Resource;
                            SceneController.OpenScene(SceneController.Scene.Shop, () =>
                            {
                                LoadingIndicator.Hide();
                            });
                        }
                    });

                    return;
                }
            }

            Action apiAction = () =>
            {
                var now = SBTime.Instance.ServerTime;

                if (now < GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].SellStartAt ||
                    now > GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].SellEndAt)
                {
                    ViewController.OpenConfirmPopup(44, (isOk) =>
                    {
                        LoadingIndicator.Show();
                        SceneController.OpenScene(SceneController.Scene.SelectCard, () =>
                        {
                            LoadingIndicator.Hide();
                        });
                    });

                    return;
                }

                GachaCardBuyDto dto = new GachaCardBuyDto(storeDataCode, gachaCount, playerGachaTotalCount + 1, (int)currencyItem, beforeCurrency);

                RequestDto<GachaCardBuyDto> requestDto = new RequestDto<GachaCardBuyDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                LoadingIndicator.Show();
                networkManager.CardGacha(requestDto, (gachaResponse) =>
                {
                    if (gachaResponse != null && (ResponseCode)gachaResponse.code == ResponseCode.OK)
                    {
                        // 재화 소비.
                        GameStorage.PlayerStorage.ConsumeGoods(currencyItem, price);

                        //GameHistory Ack 체크
                        HistoryDto dto = new HistoryDto("CardGachaSon", playerGachaTotalCount + 1);
                        RequestDto<HistoryDto> requestDto = new RequestDto<HistoryDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                        var networkManager = GameScene.Instance.NetworkManager;

                        networkManager.Ack(requestDto, ackResponse =>
                        {
                            if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                            {
                                // playerGachaTotalCount 증가.
                                GameStorage.PlayerStorage.UpdateGachaCount(storeDataCode);
                                resultData = gachaResponse.data;
                                /*var acquiredItems = gachaResponse.data.acquiredItems;

                                gachaResult = new List<GachaResultInfo>();

                                Dictionary<int, int> chargeExp = new Dictionary<int, int>();

                                int cardCount = 0;
                                for (int i = 0; i < acquiredItems.Length; i++)
                                {
                                    if (SBDataSheet.Instance.ItemProduction[acquiredItems[i].code].ItemType == (int)ItemDataItemType.Card)
                                    {
                                        cardCount += 1;
                                    }
                                }

                                resultExp = new Dictionary<int, CardExP>();

                                for (int i = 0; i < gachaResponse.data.cards.Length; i++)
                                {
                                    int current = (GameStorage.MyCardStorage.MyCardDictionary[gachaResponse.data.cards[i].code].grade == CardGradeType.None) ? 0 : SBDataSheet.Instance.CardGrade[(int)GameStorage.MyCardStorage.MyCardDictionary[gachaResponse.data.cards[i].code].grade].CumExp;
                                    int max = SBDataSheet.Instance.CardGrade[(int)GameStorage.MyCardStorage.HighestGrade].CumExp - current;

                                    CardExP exp = new CardExP();
                                    exp.preExp = GameStorage.MyCardStorage.GetCardPreExp(gachaResponse.data.cards[i].code);
                                    exp.reulstExp = (gachaResponse.data.cards[i].exp - current > max) ? max : gachaResponse.data.cards[i].exp - current;
                                    resultExp.Add(gachaResponse.data.cards[i].code, exp);
                                }

                                for (int i = 0; i < cardCount; i++)
                                {
                                    if (SBDataSheet.Instance.ItemProduction[acquiredItems[i].code].ItemType != (int)ItemDataItemType.Card)
                                    {
                                        continue;
                                    }

                                    GachaResultInfo info = new GachaResultInfo();

                                    info.cardCode = SBDataSheet.Instance.ItemProduction[acquiredItems[i].code].ConnectCode;

                                    int current = (GameStorage.MyCardStorage.MyCardDictionary[info.cardCode].grade == CardGradeType.None) ? 0 : SBDataSheet.Instance.CardGrade[(int)GameStorage.MyCardStorage.MyCardDictionary[info.cardCode].grade].CumExp;

                                    int max = SBDataSheet.Instance.CardGrade[(int)GameStorage.MyCardStorage.HighestGrade].CumExp - current;


                                    if (chargeExp.ContainsKey(info.cardCode))
                                    {
                                        info.preExp = (chargeExp[info.cardCode] + GameStorage.MyCardStorage.GetCardPreExp(info.cardCode)) > max ? max : chargeExp[info.cardCode] + GameStorage.MyCardStorage.GetCardPreExp(info.cardCode);
                                    }
                                    else
                                    {
                                        info.preExp = GameStorage.MyCardStorage.GetCardPreExp(info.cardCode);
                                    }

                                    info.isNew = GameStorage.MyCardStorage.MyCardDictionary[info.cardCode].grade == CardGradeType.None;
                                    info.currentExp = info.preExp + (int)acquiredItems[i].count;

                                    gachaResult.Add(info);

                                    if (chargeExp.ContainsKey(info.cardCode))
                                    {
                                        chargeExp[info.cardCode] += (int)acquiredItems[i].count;
                                    }
                                    else
                                    {
                                        chargeExp.Add(info.cardCode, (int)acquiredItems[i].count);
                                    }
                                }*/
                                
                                this.SetVideo(resultData);

                                Debug.Log("this.selectCardView.VideoPlayer.isPrepared = " + this.selectCardView.VideoPlayer.isPrepared);
                                if (this.selectCardView.VideoPlayer.isPrepared)
                                {
                                    LoadingIndicator.Hide();
                                    this.selectCardView.VideoPlayer.time = 0;
                                    action(() =>
                                    {
                                        ViewController.OpenRewardPopup(gachaResponse.data, () =>
                                        {
                                            GameStorage.ItemStorage.GetReward(gachaResponse.data);

                                            this.OpenPopupStorePopup(() =>
                                            {
                                                this.selectCardView.ScrollerView.Scroller.RefreshActiveCellViews();
                                                this.CheckEventState();
                                            });
                                        }, true, LocaleController.GetSystemLocale(614));
                                    });
                                }
                                else
                                {
                                    StartCoroutine(PrepareVideo((isSkip) =>
                                    {
                                        LoadingIndicator.Hide();

                                        isErrorSkip = isSkip;

                                        action(() =>
                                        {
                                            ViewController.OpenRewardPopup(gachaResponse.data, () =>
                                            {   
                                                // 얻은 상품을 셋팅한다.
                                                GameStorage.ItemStorage.GetReward(gachaResponse.data);
                                                this.OpenPopupStorePopup(() =>
                                                {  
                                                    this.selectCardView.ScrollerView.Scroller.RefreshActiveCellViews();
                                                    this.CheckEventState();
                                                });
                                            }, true, LocaleController.GetSystemLocale(614));
                                        });
                                    }));
                                }
                            }
                            else
                            {
                                LoadingIndicator.Hide();
                                // 예외 처리 필요. 
                                // 팝업을 띄우던가
                            }
                        });
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        // 예외 처리 필요. 
                        // 팝업을 띄우던가
                    }
                });
            };


            if (GameStorage.CardGachaTodayDate == SBTime.Instance.ServerTime.ToString("yyyyMMdd"))
            {
                apiAction();
            }
            else
            {
                TodayCheckPopup.Params popup = new TodayCheckPopup.Params();
                popup.Code = (currencyItem == PaymentItem.FreeDiamond) ? 57 : 58;

                var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

                popup.contextLocaleCode = data[0].DesLocale;
                popup.contextArgs = new string[] { price.ConvertCommaString() };
                popup.sideContextLocaleCode = data[1].DesLocale;
                popup.noBtnLocaleCode = data[2].DesLocale;
                popup.yesBtnLocaleCode = data[3].DesLocale;

                Popup.Load("System/TodayCheckPopup", popup, (pop, result) =>
                {
                    TodayCheckPopup todayCheckPopup = (TodayCheckPopup)pop;

                    if (result.isOnOk)
                    {
                        if (todayCheckPopup.Today.isOn)
                        {
                            GameStorage.CardGachaTodayDate = SBTime.Instance.ServerTime.ToString("yyyyMMdd");
                        }

                        apiAction();
                    }
                });
            }

        }

        protected IEnumerator PrepareVideo(Action<bool> callback)
        {
            bool bgVideoError = false;
            bool frontVideoError = false;
            this.selectCardView.VideoPlayer.Prepare();
            if (this.selectCardView.VideoPlayerBg != null)
            {
                this.selectCardView.VideoPlayerBg.Prepare();
            }
            this.selectCardView.VideoPlayer.errorReceived += (source, message) =>
            {
                frontVideoError = true;
                SBDebug.Log("Test 001");
            };
            if (this.selectCardView.VideoPlayerBg != null)
            {
                this.selectCardView.VideoPlayerBg.errorReceived += (source, message) =>
                {
                    bgVideoError = true;
                    SBDebug.Log("Test 002");
                };
            }

            SBDebug.Log("Test 003");

            while (!this.selectCardView.VideoPlayer.isPrepared || (this.selectCardView.VideoPlayerBg!=null && !this.selectCardView.VideoPlayerBg.isPrepared))
            {
                if (frontVideoError || bgVideoError)
                {
                    SBDebug.Log("Test 004");
                    callback(true);
                    yield break;
                }
                
                yield return null;
            }
            /*while (!this.selectCardView.VideoPlayerBg.isPrepared)
            {
                yield return null;
            }*/

            callback(false);
        }

        public enum VideoType
        {
            White,
            Yellow,
            Prism,
        }

        GachaPopup.Params GetGachaPopupParam(AcquiredItemDto resultData)
        {
            GachaPopup.Params param = new GachaPopup.Params();

            var eventCodeList = GetEventCode();
            
            param.videoPlayer = this.selectCardView.VideoPlayer;
            param.videoPlayerBg = this.selectCardView.VideoPlayerBg;

            param.itemParams = new List<GachaPopup.GachaItemParam>();

            Dictionary<int, int> cardGetList = new Dictionary<int, int>();

            for (int i = 0; i < resultData.acquiredItems.Length; i++)
            {
                var acquiredItem = SBDataSheet.Instance.ItemProduction[resultData.acquiredItems[i].code];

                switch ((ItemDataItemType)acquiredItem.ItemType)
                {
                    case ItemDataItemType.CardSon:
                        GachaPopup.GachaItemParam cardItem = new GachaPopup.GachaItemParam();
                        cardItem.itemType = ItemDataItemType.CardSon;

                        var cardData = SBDataSheet.Instance.CardInfoSon[acquiredItem.ConnectCode];
                        
                        // 이벤트카드
                        cardItem.cardEffectType = eventCodeList.Contains(cardData.Code) ? GachaPopup.CardEffectType.Event : GachaPopup.CardEffectType.Normal;
                        
                        SonCardDto dto = new SonCardDto(cardData.Code, 0, 0, 0, null, null, "", "", "");
                        var card = new MyCardStorage.CardItem(dto);

                        cardItem.cardLargeParam = ViewController.GetLargeCardView(card);
                        cardItem.cardSmallParam = ViewController.GetSmallCardView(card);

                        cardItem.artistNamePath = TextureController.GetTexturePath(card.ArtistData.GetArtistResourceSonByNameImage());
                        cardItem.itemName = card.Name;
                        cardItem.themeName = card.Theme;

                        /////////////// 카드 뽑기 화면처리
                        int plusValue = (cardGetList.ContainsKey(cardData.Code)) ? cardGetList[cardData.Code] : 0;
                        int playerItemCount = GameStorage.PlayerStorage.GetPlayerItemCount(cardData.StarUpItem);

                        var grade = (CardGradeType)((int)GameStorage.MyCardStorage.MyCardDictionary[cardData.Code].grade);

                        var toReachGradeCnt = GameStorage.MyCardStorage.MyCardDictionary[cardData.Code].GetTotalRankUpItemToReachGrade(grade);
                        
                        if (toReachGradeCnt + playerItemCount + plusValue >= GameStorage.MyCardStorage.MyCardDictionary[cardData.Code].GetTotalRankUpItemCnt())
                        {
                            cardItem.openType = GachaPopup.CardGachaOpenType.Max;
                            cardItem.count = string.Format("x{0}", SBDataSheet.Instance.GameConfig[15].integerValue);
                        }
                        
                        else if (grade + toReachGradeCnt + playerItemCount + plusValue > 0)
                        {
                            cardItem.openType = GachaPopup.CardGachaOpenType.Duplication;
                            cardItem.itemPath = TextureController.GetTexturePath(cardData.GetItemProductionByStarUpItem().GetItemResourceByIconImage());
                            cardItem.count = string.Format("x{0}", resultData.acquiredItems[i].count);
                            cardItem.isNew = false;
                        }
                        else
                        {
                            cardItem.openType = GachaPopup.CardGachaOpenType.Normal;
                            cardItem.isNew = true;
                        }
                        /////////////// 카드 뽑기 화면처리
                        
                        param.itemParams.Add(cardItem);


                        if (cardGetList.ContainsKey(cardData.Code))
                        {
                            cardGetList[cardData.Code] += 1;
                        }
                        else
                        {
                            cardGetList.Add(cardData.Code, 1);
                        }

                        break;

                    case ItemDataItemType.LevelUpItem:

                        GachaPopup.GachaItemParam item = new GachaPopup.GachaItemParam();
                        item.cardEffectType = GachaPopup.CardEffectType.Etc;
                        item.itemType = ItemDataItemType.LevelUpItem;
                        item.itemPath = TextureController.GetTexturePath(acquiredItem.GetItemResourceByIconImage());
                        item.artistNamePath = TextureController.GetTexturePath(SBDataSheet.Instance.CardLvUpItemInfoSon[acquiredItem.ConnectCode].GetArtistInfoSonByArtistCode().GetArtistResourceSonByNameImage());
                        item.itemName = LocaleController.GetLocale(SBDataSheet.Instance.ItemProduction[acquiredItem.Code].GetItemLocaleByNameLocale());
                        item.count = string.Format("x{0}", resultData.acquiredItems[i].count);

                        item.isNew = (GameStorage.PlayerStorage.GetPlayerItemCount(resultData.acquiredItems[i].code) == 0) ? true : false;

                        param.itemParams.Add(item);
                        break;

                    case ItemDataItemType.EnhanceItem:

                        GachaPopup.GachaItemParam enhanceItem = new GachaPopup.GachaItemParam();
                        enhanceItem.itemType = ItemDataItemType.CardSon;
                        
                        var enhanceCardData = SBDataSheet.Instance.CardInfoSon[acquiredItem.ConnectCode];
                        
                        // 이벤트카드
                        enhanceItem.cardEffectType = eventCodeList.Contains(enhanceCardData.Code) ? GachaPopup.CardEffectType.Event : GachaPopup.CardEffectType.Normal;
                        
                        SonCardDto enhanceCardDto = new SonCardDto(enhanceCardData.Code, 0, 0, 0, null, null, "", "", "");
                        var enhanceCardItem = new MyCardStorage.CardItem(enhanceCardDto);

                        enhanceItem.cardLargeParam = ViewController.GetLargeCardView(enhanceCardItem);
                        enhanceItem.cardSmallParam = ViewController.GetSmallCardView(enhanceCardItem);

                        enhanceItem.artistNamePath = TextureController.GetTexturePath(enhanceCardItem.ArtistData.GetArtistResourceSonByNameImage());
                        enhanceItem.itemName = enhanceCardItem.CardName;

                        enhanceItem.itemPath = TextureController.GetTexturePath(acquiredItem.GetItemResourceByIconImage());
                        enhanceItem.count = string.Format("x{0}", resultData.acquiredItems[i].count);
                        enhanceItem.openType = GachaPopup.CardGachaOpenType.Duplication;

                        enhanceItem.isNew = false;

                        param.itemParams.Add(enhanceItem);

                        break;

                    // 마일리지 일 경우.
                    case ItemDataItemType.UsableItem:

                        break;
                }
            }


            // 테스트용.
            /*for (int i = 0; i < 3; i++)
            {
                GachaPopup.GachaItemParam item = new GachaPopup.GachaItemParam();
                item.itemType = ItemDataItemType.LevelUpItem;
                item.itemPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemProduction[50001].GetItemResourceByIconImage());
                item.artistNamePath = TextureController.GetTexturePath(SBDataSheet.Instance.CardLvUpItemInfoSon[SBDataSheet.Instance.ItemProduction[50001].ConnectCode].GetArtistInfoSonByArtistCode().GetArtistResourceSonByNameImage());
                item.itemName = LocaleController.GetLocale(SBDataSheet.Instance.ItemProduction[50001].GetItemLocaleByNameLocale());
                item.count = string.Format("x {0}", i + 2);

                param.itemParams.Add(item);
            }

            for (int i = 0; i < 3; i++)
            {
                GachaPopup.GachaItemParam cardItem = new GachaPopup.GachaItemParam();
                cardItem.itemType = ItemDataItemType.CardSon;
                cardItem.openType = GachaPopup.CardGachaOpenType.Normal;

                SonCardDto dto = new SonCardDto(i  + 8, 0, 0, 0 , 0, null, null, "", "", "");
                var card = new MyCardStorage.CardItem(dto);

                cardItem.cardLargeParam = ViewController.GetLargeCardView(card);
                cardItem.cardSmallParam = ViewController.GetSmallCardView(card);

                cardItem.artistNamePath = TextureController.GetTexturePath(card.ArtistData.GetArtistResourceSonByNameImage());
                cardItem.itemName = card.CardName;
                param.itemParams.Add(cardItem);
            }

            for (int i = 0; i < 3; i++)
            {
                var cardItem2 = new GachaPopup.GachaItemParam();
                cardItem2.itemType = ItemDataItemType.CardSon;
                cardItem2.openType = GachaPopup.CardGachaOpenType.Duplication;

                SonCardDto dto = new SonCardDto(i * 2 + 2, 0, 0, 0 , 0, null, null, "", "", "");
                var card = new MyCardStorage.CardItem(dto);

                cardItem2.cardLargeParam = ViewController.GetLargeCardView(card);
                cardItem2.cardSmallParam = ViewController.GetSmallCardView(card);

                cardItem2.itemName = card.CardName;
                cardItem2.itemPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemProduction[60001].GetItemResourceByIconImage());
                cardItem2.count = string.Format("x {0}", 1);

                cardItem2.artistNamePath = TextureController.GetTexturePath(card.ArtistData.GetArtistResourceSonByNameImage());

                param.itemParams.Add(cardItem2);
            }

            var cardItem3 = new GachaPopup.GachaItemParam();
            cardItem3 = new GachaPopup.GachaItemParam();
            cardItem3.itemType = ItemDataItemType.CardSon;
            cardItem3.openType = GachaPopup.CardGachaOpenType.Max;

            SonCardDto dto2 = new SonCardDto(14, 0, 0, 0, 0 , null, null, "", "", "");
            var card2 = new MyCardStorage.CardItem(dto2);

            cardItem3.cardLargeParam = ViewController.GetLargeCardView(card2);
            cardItem3.cardSmallParam = ViewController.GetSmallCardView(card2);

            cardItem3.itemName = card2.CardName;
            cardItem3.count = string.Format("x {0}", 100);

            cardItem3.artistNamePath = TextureController.GetTexturePath(card2.ArtistData.GetArtistResourceSonByNameImage());

            param.itemParams.Add(cardItem3);
            */
            return param;
        }


        GachaPopup.Params GetGachaPopupParamTen()
        {
            GachaPopup.Params param = new GachaPopup.Params();

            param.videoPlayer = this.selectCardView.VideoPlayer;
            param.videoPlayerBg = this.selectCardView.VideoPlayerBg;


            param.itemParams = new List<GachaPopup.GachaItemParam>();

            // 테스트용.
            for (int i = 0; i < 3; i++)
            {
                GachaPopup.GachaItemParam item = new GachaPopup.GachaItemParam();
                item.itemType = ItemDataItemType.LevelUpItem;
                item.itemPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemProduction[50001].GetItemResourceByIconImage());
                item.artistNamePath = TextureController.GetTexturePath(SBDataSheet.Instance.CardLvUpItemInfoSon[SBDataSheet.Instance.ItemProduction[50001].ConnectCode].GetArtistInfoSonByArtistCode().GetArtistResourceSonByNameImage());
                item.itemName = LocaleController.GetLocale(SBDataSheet.Instance.ItemProduction[50001].GetItemLocaleByNameLocale());
                item.count = string.Format("x {0}", i + 2);

                param.itemParams.Add(item);
            }

            for (int i = 0; i < 3; i++)
            {
                GachaPopup.GachaItemParam cardItem = new GachaPopup.GachaItemParam();
                cardItem.itemType = ItemDataItemType.CardSon;
                cardItem.openType = GachaPopup.CardGachaOpenType.Normal;

                SonCardDto dto = new SonCardDto(i + 8, 0, 0, 0, null, null, "", "", "");
                var card = new MyCardStorage.CardItem(dto);

                cardItem.cardLargeParam = ViewController.GetLargeCardView(card);
                cardItem.cardSmallParam = ViewController.GetSmallCardView(card);

                cardItem.artistNamePath = TextureController.GetTexturePath(card.ArtistData.GetArtistResourceSonByNameImage());
                cardItem.itemName = card.CardName;
                param.itemParams.Add(cardItem);
            }

            for (int i = 0; i < 3; i++)
            {
                var cardItem2 = new GachaPopup.GachaItemParam();
                cardItem2.itemType = ItemDataItemType.CardSon;
                cardItem2.openType = GachaPopup.CardGachaOpenType.Duplication;

                SonCardDto dto = new SonCardDto(i * 2 + 2, 0, 0, 0, null, null, "", "", "");
                var card = new MyCardStorage.CardItem(dto);

                cardItem2.cardLargeParam = ViewController.GetLargeCardView(card);
                cardItem2.cardSmallParam = ViewController.GetSmallCardView(card);

                cardItem2.itemName = card.CardName;
                cardItem2.itemPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemProduction[60001].GetItemResourceByIconImage());
                cardItem2.count = string.Format("x {0}", 1);

                cardItem2.artistNamePath = TextureController.GetTexturePath(card.ArtistData.GetArtistResourceSonByNameImage());

                param.itemParams.Add(cardItem2);
            }

            var cardItem3 = new GachaPopup.GachaItemParam();
            cardItem3 = new GachaPopup.GachaItemParam();
            cardItem3.itemType = ItemDataItemType.CardSon;
            cardItem3.openType = GachaPopup.CardGachaOpenType.Max;

            SonCardDto dto2 = new SonCardDto(14, 0, 0, 0, null, null, "", "", "");
            var card2 = new MyCardStorage.CardItem(dto2);

            cardItem3.cardLargeParam = ViewController.GetLargeCardView(card2);
            cardItem3.cardSmallParam = ViewController.GetSmallCardView(card2);

            cardItem3.itemName = card2.CardName;
            cardItem3.count = string.Format("x {0}", 100);

            cardItem3.artistNamePath = TextureController.GetTexturePath(card2.ArtistData.GetArtistResourceSonByNameImage());

            param.itemParams.Add(cardItem3);

            return param;
        }


        public void OpenRewardInfoPopup(int dataIndex)
        {
            GachaEventRewardPopup.Params param = new GachaEventRewardPopup.Params();

            Popup popup = null;

            param.Code = 115;
            param.isCloseBtnNeed = true;

            var data = GameStorage.StoreStorage.CardGachaDisplayList[dataIndex];
            var eventData = data.StoreData.GetCardGachaEvent();

            eventData.Sort((l, r) =>
            {
                return (l.OrderIndex - r.OrderIndex);
            });

            param.items = new List<GachaEventRewardCellView.Param>();

            param.periodTitle = LocaleController.GetSystemLocale(485);
            param.period = string.Format("{0} ~ {1}", data.SellStartAt.ToString("yyyy-MM-dd HH:mm"), data.SellEndAt.ToString("yyyy-MM-dd HH:mm"));

            param.desc = LocaleController.GetSystemLocale(492);

            for (int i = 0; i < eventData.Count; i++)
            {
                GachaEventRewardCellView.Param itemParam = new GachaEventRewardCellView.Param();
                itemParam.index = eventData[i].OrderIndex.ToString();
                itemParam.title = string.Format(LocaleController.GetSystemLocale(486), eventData[i].Value);
                itemParam.desc = string.Format(LocaleController.GetLocale(eventData[i].GetProductLocaleByGachaEventLocale()), eventData[i].Value);

                itemParam.viewType = GachaEventRewardCellView.ViewType.Receive;

                param.items.Add(itemParam);
            }

            param.onClickReceiveDelegate = (view, dataIndex) =>
            {
                SBDebug.Log("dataIndex = " + dataIndex);

                if (eventData[dataIndex].RewardType == 2)
                {
                    //this.OpenSelectEventCardPopup(popup, data);
                }
                else
                {
                    // 랜덤선택 서버 api.
                    popup.Close();
                }
            };

            popup = Popup.Load("GachaEventRewardPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            }, (pop) =>
            {
                GachaEventRewardPopup popup = pop as GachaEventRewardPopup;

                popup.BindEvent(GachaEventRewardPopup.EVENT.Receive, (e, arg) => { this.OnReceiveGachaEventReward(popup); });
            });
        }

        void OpenSelectEventCardPopup(StoreStorage.CardGachaData data, CardGachaEventSon cardGachaEventData, int itemCount)
        {
            SelectEventCardPopup.Params param = new SelectEventCardPopup.Params();

            param.Code = 114;
            var popupData = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            param.contextLocaleCode = popupData[0].DesLocale;
            param.sideContextLocaleCode = popupData[1].DesLocale;
            param.yesBtnLocaleCode = popupData[3].DesLocale;
            GameScene.Instance.LockBackButton();

            List<SelectEventCardRowCellView.Params> cardParams = new List<SelectEventCardRowCellView.Params>();
            var cardList = data.StoreData.GetPackageCode();

            List<CardGachaPackageSon> eventCardList = new List<CardGachaPackageSon>();

            for (int i = 0; i < cardList.Count; i++)
            {
                if (cardList[i].EventBoolean)
                {
                    SelectEventCardRowCellView.Params itemParam = new SelectEventCardRowCellView.Params();

                    itemParam.cardParam = new CardSmallView.Params();

                    SonCardDto dto = new SonCardDto(cardList[i].CardCode, 0, 0, 0, null, null, "", "", "");
                    MyCardStorage.CardItem cardItem = new MyCardStorage.CardItem(dto);

                    itemParam.cardParam = ViewController.GetSmallCardView(cardItem);
                    itemParam.nameText = cardItem.CardName;
                    itemParam.isSelected = false;

                    if (GameStorage.MyCardStorage.MyCardDictionary[cardList[i].CardCode].grade > CardGradeType.None)
                    {
                        itemParam.isCount = true;
                        int count = GameStorage.PlayerStorage.GetPlayerItemCount(GameStorage.MyCardStorage.MyCardDictionary[cardList[i].CardCode].CardData.StarUpItem);
                        itemParam.countText = LocaleController.GetSystemLocale(490);
                    }
                    else
                    {
                        itemParam.isCount = true;
                        itemParam.countText = LocaleController.GetSystemLocale(40701);
                    }
                    cardParams.Add(itemParam);

                    eventCardList.Add(cardList[i]);
                }
            }

            param.items = cardParams;

            //pop.Hide();
          //  GameScene.Instance.GoodsView.Hide();
            var popup = Popup.Load("SelectEventCardPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    var selectEventCardPopup = (SelectEventCardPopup)popup;

                    SBDebug.Log("selectEventCardPopup.SelectedIndex = " + selectEventCardPopup.SelectedIndex);

                    GameScene.Instance.UnLockBackButton();
                    if (result.isOnOk)
                    {
                        var networkManager = GameScene.Instance.NetworkManager;

                        CeilingDto dto = new CeilingDto(data.StoreData.Code, cardGachaEventData.Code, itemCount);

                        dto.cardCode = eventCardList[selectEventCardPopup.SelectedIndex].CardCode;

                        RequestDto<CeilingDto> requestDto = new RequestDto<CeilingDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                        LoadingIndicator.Show();
                        networkManager.Ceiling(requestDto, (ceilingResponse) =>
                        { 
                            if (ceilingResponse != null && (ResponseCode)ceilingResponse.code == ResponseCode.OK)
                            {
                                var no = data.StoreData.GetCardGachaEvent()[ceilingIndex].OrderIndex;
                                HistoryDto dto = new HistoryDto("CardGachaEventSon", no);
                                RequestDto<HistoryDto> requestDto = new RequestDto<HistoryDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                                networkManager.Ack(requestDto, ackResponse =>
                                {
                                    if ((ResponseCode)ackResponse.code == ResponseCode.OK)
                                    {
                                        LoadingIndicator.Hide();
                                        var ceilingData = GameStorage.PlayerStorage.PlayerSubDto.ceilings.FirstOrDefault(x => x.code == data.StoreData.Code);

                                        if (ceilingData == null)
                                        {
                                            var ceilingList = GameStorage.PlayerStorage.PlayerSubDto.ceilings.ToList();

                                            CodeValueDto dto = new CodeValueDto(data.StoreData.Code, 1);

                                            ceilingList.Add(dto);

                                            GameStorage.PlayerStorage.PlayerSubDto.ceilings = ceilingList.ToArray();
                                        }
                                        else
                                        {
                                            int result = ceilingIndex + 1;
                                            if (result >= data.StoreData.GetCardGachaEvent().Count)
                                            {
                                                result = 0;
                                            }
                                            ceilingData.value = result;
                                        }

                                        ViewController.OpenRewardPopup(ceilingResponse.data, () =>
                                        {                              
                                            // 얻은 상품을 셋팅한다.
                                            GameStorage.ItemStorage.GetReward(ceilingResponse.data);

                                            this.CheckEventState();

                                            this.selectCardView.ScrollerView.Scroller.RefreshActiveCellViews();

                                            this.OpenPopupStorePopup(() => { });
                                            //GameScene.Instance.GoodsView.Show();
                                        });
                                    }
                                    else
                                    {
                                        LoadingIndicator.Hide();
                                       // GameScene.Instance.GoodsView.Show();
                                        // ack 실패.
                                    }
                                });
                            }
                            else
                            {
                                LoadingIndicator.Hide();
                             //   GameScene.Instance.GoodsView.Show();
                                // Ceiling 실패.
                            }
                        });
                    }

                }
                else
                {
                    //pop.Show();
                }
            });
        }

        void OpenAlarmEventCardPopup(StoreStorage.CardGachaData data, CardGachaEventSon cardGachaEventData, int itemCount)
        {
            AlarmEventCardPopup.Params param = new AlarmEventCardPopup.Params();

            param.Code = 127;
            var popupData = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            param.contextLocaleCode = popupData[0].DesLocale;
            param.sideContextLocaleCode = popupData[1].DesLocale;
            param.yesBtnLocaleCode = popupData[3].DesLocale;

            GameScene.Instance.LockBackButton();

            List<SelectEventCardRowCellView.Params> cardParams = new List<SelectEventCardRowCellView.Params>();
            var cardList = data.StoreData.GetPackageCode();

            for (int i = 0; i < cardList.Count; i++)
            {
                if (cardList[i].EventBoolean)
                {
                    SelectEventCardRowCellView.Params itemParam = new SelectEventCardRowCellView.Params();

                    itemParam.cardParam = new CardSmallView.Params();

                    SonCardDto dto = new SonCardDto(cardList[i].CardCode, 0, 0, 0, null, null, "", "", "");
                    MyCardStorage.CardItem cardItem = new MyCardStorage.CardItem(dto);

                    itemParam.cardParam = ViewController.GetSmallCardView(cardItem);
                    itemParam.nameText = cardItem.CardName;
                    itemParam.isSelected = false;
                    if (GameStorage.MyCardStorage.MyCardDictionary[cardList[i].CardCode].grade > CardGradeType.None)
                    {
                        itemParam.isCount = true;

                        int count = GameStorage.PlayerStorage.GetPlayerItemCount(GameStorage.MyCardStorage.MyCardDictionary[cardList[i].CardCode].CardData.StarUpItem);
                        itemParam.countText = LocaleController.GetSystemLocale(490);
                    }
                    // 카드 자체가 없다면
                    else
                    {
                        itemParam.isCount = true;
                        
                        itemParam.countText = LocaleController.GetSystemLocale(40701);
                    }
                    cardParams.Add(itemParam);
                }
            }

            param.items = cardParams;

            //pop.Hide();

           // GameScene.Instance.GoodsView.Hide();
            var popup = Popup.Load("AlarmEventCardPopup", param, (popup, result) =>
            {
                GameScene.Instance.UnLockBackButton();

                if (result.isOnOk)
                {
                    var networkManager = GameScene.Instance.NetworkManager;

                    CeilingDto dto = new CeilingDto(data.StoreData.Code, cardGachaEventData.Code, itemCount);

                    RequestDto<CeilingDto> requestDto = new RequestDto<CeilingDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    LoadingIndicator.Show();
                    networkManager.Ceiling(requestDto, (ceilingResponse) =>
                    {
                       
                        if (ceilingResponse != null && (ResponseCode)ceilingResponse.code == ResponseCode.OK)
                        {
                            var no = data.StoreData.GetCardGachaEvent()[ceilingIndex].OrderIndex;
                            HistoryDto dto = new HistoryDto("CardGachaEventSon", no);
                            RequestDto<HistoryDto> requestDto = new RequestDto<HistoryDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                            networkManager.Ack(requestDto, ackResponse =>
                            {
                                if ((ResponseCode)ackResponse.code == ResponseCode.OK)
                                {
                                    LoadingIndicator.Hide();

                                    var ceilingData = GameStorage.PlayerStorage.PlayerSubDto.ceilings.FirstOrDefault(x => x.code == data.StoreData.Code);

                                    if (ceilingData == null)
                                    {
                                        var ceilingList = GameStorage.PlayerStorage.PlayerSubDto.ceilings.ToList();

                                        CodeValueDto dto = new CodeValueDto(data.StoreData.Code, 1);

                                        ceilingList.Add(dto);

                                        GameStorage.PlayerStorage.PlayerSubDto.ceilings = ceilingList.ToArray();
                                    }
                                    else
                                    {
                                        int result = ceilingIndex + 1;
                                        if (result >= data.StoreData.GetCardGachaEvent().Count)
                                        {
                                            result = 0;
                                        }
                                        ceilingData.value = result;
                                    }

                                    ViewController.OpenRewardPopup(ceilingResponse.data, () =>
                                    {          
                                        // 얻은 상품을 셋팅한다.
                                        GameStorage.ItemStorage.GetReward(ceilingResponse.data);

                                        this.CheckEventState();

                                        this.selectCardView.ScrollerView.Scroller.RefreshActiveCellViews();

                                        this.OpenPopupStorePopup(() => { });
                                        
                                        
                                        // GameScene.Instance.GoodsView.Show();
                                    });
                                }
                                else
                                {
                                    LoadingIndicator.Hide();
                                  //  GameScene.Instance.GoodsView.Show();
                                    // ack 실패.
                                }
                            });
                        }
                        else
                        {
                            LoadingIndicator.Hide();
                          //  GameScene.Instance.GoodsView.Show();
                            // Ceiling 실패.
                        }
                    });
                }
            });
        }

        /*List<SelectEventCardRowCellView.Params> GetCardParam(int dataIndex)
        {
            List<SelectEventCardRowCellView.Params> param = new List<SelectEventCardRowCellView.Params>();

            for (int i = 0; i < 7; i++)
            {
                SelectEventCardRowCellView.Params item = new SelectEventCardRowCellView.Params();
                item.cardParam = ViewController.GetSmallCardView(GameStorage.MyCardStorage.MyCardResource[i]);
                item.nameText = "에이티즈 종호";
                item.isSelected = false;
                item.isCount = false;

                param.Add(item);
            }

            return param;
        }*/


        void OnReceiveGachaEventReward(GachaEventRewardPopup popup)
        {

        }

        public void OnProbability(GameObject go)
        {
            ProbabilityPopup.Params param = new ProbabilityPopup.Params();

            param.Code = (GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].StoreData.Type == 1) ? 56 : 55;

            var localeData = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();

            if (GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].StoreData.Type == 1)
            {
                //    param.countTitleText = LocaleController.GetSystemLocale(localeData[0].GetSystemLocaleByDesLocale());
                //     param.detailProbabilityText = LocaleController.GetSystemLocale(localeData[1].GetSystemLocaleByDesLocale());
            }
            else
            {
                //   param.countTitleText = LocaleController.GetSystemLocale(localeData[0].GetSystemLocaleByDesLocale());
                //   param.eventText = LocaleController.GetSystemLocale(localeData[1].GetSystemLocaleByDesLocale());
                //   param.detailProbabilityText = LocaleController.GetSystemLocale(localeData[2].GetSystemLocaleByDesLocale());
            }

            var gachaData = GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex];

            param.eventCardTitle = LocaleController.GetSystemLocale(494);

            param.probabilityTitle = LocaleController.GetSystemLocale(495);
            param.probabilityDetailText = LocaleController.GetSystemLocale(496);
            
            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO: 
                    //note. 권은비의 경우 아티스트 system locale을 카드명으로 대체하여 사용함.
                    param.cardNameText = LocaleController.GetSystemLocale(497);
                    break;
                default:
                    param.cardArtistText = LocaleController.GetSystemLocale(497);
                    break;
            }

            param.cardThemeText = LocaleController.GetSystemLocale(498);
            param.cardProbabilityText = LocaleController.GetSystemLocale(499);

            param.itemText = LocaleController.GetSystemLocale(500);
            param.itemProbabilityText = LocaleController.GetSystemLocale(501);


            param.isCloseBtnNeed = true;

            List<ProbabilityPopup.EventCardParam> eventCardParam = new List<ProbabilityPopup.EventCardParam>();
            List<ProbabilityCardView.Params> cardInfosList = new List<ProbabilityCardView.Params>();
            //  var gachaInfoData = SBDataSheet.Instance.CardGachaInfo;


            var cardList = GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].StoreData.GetPackageCode();
            var itemList = GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].StoreData.GetLvUpPackageCode();


            // 가챠 가중치 총합.
            int allProbability = 0;

            // 카드 가중치 총합.
            int cardProbability = 0;

            //  아이템 가중치 총합.
            int itemProbability = 0;


            for (int i = 0; i < cardList.Count; i++)
            {
                allProbability += cardList[i].Probability;
                cardProbability += cardList[i].Probability;
            }


            for (int i = 0; i < itemList.Count; i++)
            {
                allProbability += itemList[i].Probability;
                itemProbability += itemList[i].Probability;
            }

            for (int i = 0; i < cardList.Count; i++)
            {
                var myCard = GameStorage.MyCardStorage.MyCardDictionary[cardList[i].GetCardInfoSonByCardCode().Code];

                ProbabilityCardView.Params cardInfo = new ProbabilityCardView.Params();
                cardInfo.cardName = myCard.CardName;
                cardInfo.artistName = LocaleController.GetLocale(myCard.ArtistData.GetArtistLocaleSonByNameLocle());
                cardInfo.theme = LocaleController.GetLocale(myCard.ThemeData.GetThemeLocaleSonByNameLocle());
                cardInfo.percentage = string.Format("{0:0.##}%", Truncate((((double)gachaData.StoreData.CardProbability) / (double)cardProbability) * (double)cardList[i].Probability));
                
                cardInfosList.Add(cardInfo);

                if (cardList[i].EventBoolean)
                {
                    ProbabilityPopup.EventCardParam item = new ProbabilityPopup.EventCardParam();
                    item.title = GameStorage.MyCardStorage.MyCardDictionary[cardList[i].GetCardInfoSonByCardCode().Code].CardName;

                    SonCardDto newCard = new SonCardDto((int)cardList[i].GetCardInfoSonByCardCode().Code, 0, 0, (int)CardGradeType.None, null, null, string.Empty, string.Empty, string.Empty);
                    item.cardParam = ViewController.GetSmallCardView(new MyCardStorage.CardItem(newCard));
                    eventCardParam.Add(item);
                }
            }
            param.eventCardList = eventCardParam;
            param.cardInfoList = cardInfosList;

            List<ProbabilityItemView.Params> itemInfoList = new List<ProbabilityItemView.Params>();

            for (int i = 0; i < itemList.Count; i++)
            {
                ProbabilityItemView.Params itemInfo = new ProbabilityItemView.Params();
                itemInfo.itemName = string.Format("{0} x{1}", LocaleController.GetLocale(itemList[i].GetItemProductionByItem().GetItemLocaleByNameLocale()), itemList[i].Value);
                itemInfo.percentage = string.Format("{0:0.##}%", Truncate((((double)gachaData.StoreData.LvUpProbability) / (double)itemProbability) * (double)itemList[i].Probability));
                itemInfoList.Add(itemInfo);
            }
            param.itemInfoList = itemInfoList;

            /*var gachaPackageData = SBDataSheet.Instance.CardGachaPackage;

            List<ProbabilityPopup.EventCardInfo> gachaPackageInfo = new List<ProbabilityPopup.EventCardInfo>();

            var cardList = GameStorage.StoreStorage.CardGachaDisplayList[selectedGachaIndex].StoreData.GetPackageCode();

            // 가챠 가중치 총합.
            int allProbability = 0;

            for (int i = 0; i < cardList.Count; i++)
            {
                allProbability += cardList[i].Probability;

                if (cardList[i].EventBoolean)
                {
                    ProbabilityPopup.EventCardInfo item = new ProbabilityPopup.EventCardInfo();
                    item.artist = GameStorage.MyCardStorage.MyCardDictionary[cardList[i].GetCardInfoSonByCardCode().Code].GetArtistPath(MyCardStorage.SizeType.Small);
                    item.title = GameStorage.MyCardStorage.MyCardDictionary[cardList[i].GetCardInfoSonByCardCode().Code].CardName;

                    gachaPackageInfo.Add(item);
                }
            }
            param.eventCardInfo = gachaPackageInfo;


            List<ProbabilityPopup.ProbabilityInfo> probabilityInfo = new List<ProbabilityPopup.ProbabilityInfo>();
            for (int i = 0; i < cardList.Count; i++)
            {
                ProbabilityPopup.ProbabilityInfo item = new ProbabilityPopup.ProbabilityInfo();

                item.title = GameStorage.MyCardStorage.MyCardDictionary[cardList[i].GetCardInfoSonByCardCode().Code].CardName;

                //  double percentage =  ((double)allProbability / (double)cardList[i].Probability)

                item.probability = string.Format("{0:0.##}%", (100d / (double)allProbability) * (double)cardList[i].Probability);

                probabilityInfo.Add(item);
            }

            param.probabilityInfo = probabilityInfo;*/


            var popup = Popup.Load("ProbabilityPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }

        public double Truncate(double value)
        {
            double aw;
            aw = Math.Truncate(value * 100) / 100;

            return aw;
        }
    }
}