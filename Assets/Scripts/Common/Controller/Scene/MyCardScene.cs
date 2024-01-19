using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using EnhancedUI;

using Snowballs.Util;

using Snowballs.Sheets;
using Snowballs.Network.Dto;
using Snowballs.Sheets.Data;

using Snowballs.Client.Type;
using Snowballs.Client.View;
using Snowballs.Client.Foundation;
using Snowballs.Client.Model;
using Snowballs.Client.Controller;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.View.MyCard;
using TMPro;

namespace Snowballs.Client.Scene
{
    public class MyCardScene : Scene
    {
        [SerializeField] private ResolutionControllerBase resolutionController;
        MyCardView myCardView;
        
        public enum ViewState
        {
            ClickCard,
            ClickMenu,
            ClickRhythm,
            ClickScoreCard,
        }

        public static MyCardScene.ViewState myCardForcedState = ViewState.ClickMenu;
        public static MyCardScene Instance = null;

        public static bool isOpen;

        STATE previousState;
        public enum STATE
        {
            None = 0,
            ResizingCanvas = 1,  //runtime 캔버스 해상도 대응
            ResizingCanvasFinished = 2,

            // 기본 내카드 화면.
            Main = 3,

            SelectCard = 4,

            // 도감.
            CardBook = 5,

            // 덱 관리.
            Deck = 6,
            RhythmDeck=7,
        }

        // 현재 선택된 카드 정보.
        MyCardStorage.CardItem selectedCard;

        // 현재 선택된 꾸미기 패키지 ID.
        int selectedDecoPackageIndex = 0;

        int selectedDecoPackageItem = 0;

        // 꾸미기에 올려놓은 카드.
        MyCardStorage.CardItem selectedDecoCard;
        
        List<PlayerStorage.FrameItem> selectFrame = new ();

        Dictionary<FilterType, List<int>> myCardSelectedList = new Dictionary<FilterType, List<int>>();
        Dictionary<FilterType, List<int>> cardBookSelectedList = new Dictionary<FilterType, List<int>>();
        Dictionary<FilterType, List<int>> themeSelectedList = new Dictionary<FilterType, List<int>>();

        private bool clickBorder;
        private float widthOffset;
        
        private void Awake()
        {
            this.myCardView = (MyCardView)this.mainSceneView;

            SceneController.SetSceneInstance(this);

            this.StateChange(STATE.ResizingCanvas);

            this.ChangeStartView();

            Instance = this;
            
            Application.targetFrameRate = 60;
        }

        private void Start()
        {
            this.BindMainViewEvents();

            // 초기화.
            this.myCardView.MyCardMainView.MyCardMainCardView.RefreshSortText(this.GetSortText((SortType)GameStorage.MyCardSortType));
            this.myCardView.MyCardCardBookView.MyCardCardBookMainView.RefreshSortText(this.GetSortText((SortType)GameStorage.MyCardSortType));
            this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.RefreshSortText(this.GetSortText((SortType)GameStorage.MyCardThemeSortType));

            this.widthOffset = (mainSceneView.GetComponent<RectTransform>().rect.width - 1080.0f) * 0.5f;
            this.myCardView.MyCardMainView.MyCardMainDecorationView.SetInventoryButtonPos(this.widthOffset);
        }
        
        private void BindMainViewEvents()
        {
            this.myCardView.BindEvent(MyCardView.EVENT.Puzzle, (evt, arg) => { this.OnDeck((GameObject)arg); });
            this.myCardView.BindEvent(MyCardView.EVENT.Rhythm, (evt, arg) => { this.OnRhythmDeck((GameObject)arg); });
            
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.Back, (evt, arg) => { this.OnMainBack((GameObject)arg); });
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.Help, (evt, arg) => { this.OnMainHelp((GameObject)arg); });
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.MyCard, (evt, arg) => { this.OnMainMyCard((GameObject)arg); });
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.Decoration, (evt, arg) => { this.OnDecoration((GameObject)arg); });
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.Cardbook, (evt, arg) => { this.OnCardBook((GameObject)arg); });
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.Deck, (evt, arg) => { this.OnDeck((GameObject)arg); });
            
            this.myCardView.MyCardMainView.MyCardMainCardView.BindEvent(MyCardMainCardView.EVENT.Sort, (evt, arg) => { this.OnMyCardSort((GameObject)arg); });
            this.myCardView.MyCardMainView.MyCardMainCardView.BindEvent(MyCardMainCardView.EVENT.Filter, (evt, arg) => { this.OnMyCardFilter((GameObject)arg); });
            this.myCardView.MyCardMainView.MyCardMainCardView.BindEvent(MyCardMainCardView.EVENT.Order, (evt, arg) => { this.OnMyCardOrder((SwitchToggle)arg); });
            this.myCardView.MyCardMainView.MyCardMainCardView.BindEvent(MyCardMainCardView.EVENT.Item, (evt, arg) => { this.OnCard((GameObject)arg); });
            this.myCardView.MyCardMainView.MyCardMainCardView.BindEvent(MyCardMainCardView.EVENT.SelectCard, (evt, arg) => { this.OnSelectCard((GameObject)arg); });
            
            this.myCardView.MyCardMainView.MyCardMainDecorationView.BindEvent(MyCardMainDecorationView.EVENT.Empty, (evt, arg) => { this.OnEmpty((GameObject)arg); });
            this.myCardView.MyCardMainView.MyCardMainDecorationView.BindEvent(MyCardMainDecorationView.EVENT.BorderDrawer, (evt, arg) => { this.OnBorderDrawer((GameObject)arg); });
            this.myCardView.MyCardMainView.MyCardMainDecorationView.BindEvent(MyCardMainDecorationView.EVENT.Enjoy, (evt, arg) => { this.OnSelectCardEnjoy((GameObject)arg); });
            this.myCardView.MyCardMainView.MyCardMainDecorationView.BindEvent(MyCardMainDecorationView.EVENT.Deco, (evt, arg) => { this.OnDeco((GameObject)arg); });
            this.myCardView.MyCardMainView.MyCardMainDecorationView.BindEvent(MyCardMainDecorationView.EVENT.Reset, (evt, arg) => { this.OnReset((GameObject)arg); });
            this.myCardView.MyCardMainView.MyCardMainDecorationView.BindEvent(MyCardMainDecorationView.EVENT.DropDown, (evt, arg) => { this.OnDropDown((TMP_Dropdown)arg); });
            this.myCardView.MyCardMainView.MyCardMainDecorationView.BindEvent(MyCardMainDecorationView.EVENT.Order, (evt, arg) => { this.OnMyBorderOrder((SwitchToggle)arg); });

            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Back, (evt, arg) => { this.OnSelectCardBack((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Help, (evt, arg) => { this.OnSelectCardHelp((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Lobby, (evt, arg) => { this.OnSelectCardLobby((GameObject)arg); });

            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.GradeUp, (evt, arg) => { this.OnSelectCardGradeUp((GameObject)arg); });

            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Enjoy, (evt, arg) => { this.OnSelectCardEnjoy((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Message, (evt, arg) => { this.OnSelectCardMessage((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.LevelHelp, (evt, arg) => { this.OnSelectCardLevelHelp((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.RhythmInfoHelp, (evt, arg) => { this.OnSelectCardRhythmInfoHelp((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.PuzzleInfoHelp, (evt, arg) => { this.OnSelectCardPuzzleInfoHelp((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Voice, (evt, arg) => { this.OnSelectCardVoice((GameObject)arg); });

            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.LevelUp, (evt, arg) => { this.OnSelectCardLevelUp((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Skill, (evt, arg) => { this.OnSelectCardSkill((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Reward, (evt, arg) => { this.OnSelectCardReward((GameObject)arg); });
            
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.PuzzleInfo, (evt, arg) => { this.OnSelectCardPuzzleInfo((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.RhythmInfo, (evt, arg) => { this.OnSelectCardRhythmInfo((GameObject)arg); });
            
            this.myCardView.MyCardSelectView.MyCardSelectLevelView.BindEvent(MyCardSelectLevelView.EVENT.Plus, (evt, arg) => { this.OnSelectCardLevelPlusItem((GameObject)arg); });
            this.myCardView.MyCardSelectView.MyCardSelectLevelView.BindEvent(MyCardSelectLevelView.EVENT.Minus, (evt, arg) => { this.OnSelectCardLevelMinusItem((GameObject)arg); });
            this.myCardView.MyCardSelectView.MyCardSelectLevelView.BindEvent(MyCardSelectLevelView.EVENT.AutoExp, (evt, arg) => { this.OnSelectCardAutoExp((GameObject)arg); });
            this.myCardView.MyCardSelectView.MyCardSelectLevelView.BindEvent(MyCardSelectLevelView.EVENT.LevelUp, (evt, arg) => { this.OnSelectCardTryLevelUp((GameObject)arg); });


            this.myCardView.MyCardSelectView.MyCardSelectRewardView.BindEvent(MyCardSelectRewardView.EVENT.Receive, (evt, arg) => { this.OnReceiveReward((GameObject)arg); });


            //this.myCardView.MyCardSelectView.MyCardSelectDecorationView.BindEvent(MyCardSelectDecorationView.EVENT.Decoration, (evt, arg) => { this.OnSelectCardDeco((GameObject)arg); });

            this.myCardView.MyCardCardBookView.BindEvent(MyCardCardBookView.EVENT.Back, (evt, arg) => { this.OnCardBookBack((GameObject)arg); });
            this.myCardView.MyCardCardBookView.BindEvent(MyCardCardBookView.EVENT.Lobby, (evt, arg) => { this.OnCardBookLobby((GameObject)arg); });
            this.myCardView.MyCardCardBookView.BindEvent(MyCardCardBookView.EVENT.Help, (evt, arg) => { this.OnCardBookHelp((GameObject)arg); });
            this.myCardView.MyCardCardBookView.BindEvent(MyCardCardBookView.EVENT.CardBook, (evt, arg) => { this.OnCardBookMain((GameObject)arg); });
            this.myCardView.MyCardCardBookView.BindEvent(MyCardCardBookView.EVENT.Theme, (evt, arg) => { this.OnCardBookTheme((GameObject)arg); });

            this.myCardView.MyCardCardBookView.MyCardCardBookMainView.BindEvent(MyCardCardBookMainView.EVENT.Item, (evt, arg) => { this.OnCardBookCard((GameObject)arg); });
            this.myCardView.MyCardCardBookView.MyCardCardBookMainView.BindEvent(MyCardCardBookMainView.EVENT.Sort, (evt, arg) => { this.OnCardBookSort((GameObject)arg); });
            this.myCardView.MyCardCardBookView.MyCardCardBookMainView.BindEvent(MyCardCardBookMainView.EVENT.Filter, (evt, arg) => { this.OnCardBookFilter((GameObject)arg); });
            this.myCardView.MyCardCardBookView.MyCardCardBookMainView.BindEvent(MyCardCardBookMainView.EVENT.Order, (evt, arg) => { this.OnCardBookOrder((SwitchToggle)arg); });



            this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.BindEvent(MyCardCardBookThemeView.EVENT.Item, (evt, arg) => { this.OnThemeCard((MyCardCardBookThemeView.ThemeInfo)arg); });
            this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.BindEvent(MyCardCardBookThemeView.EVENT.Reward, (evt, arg) => { this.OnThemeReward((int)arg); });
            this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.BindEvent(MyCardCardBookThemeView.EVENT.Receive, (evt, arg) => { this.OnThemeReceive((int)arg); });
            this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.BindEvent(MyCardCardBookThemeView.EVENT.Filter, (evt, arg) => { this.OnThemeFilter((GameObject)arg); });
            this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.BindEvent(MyCardCardBookThemeView.EVENT.Sort, (evt, arg) => { this.OnThemeSort((GameObject)arg); });
            this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.BindEvent(MyCardCardBookThemeView.EVENT.Order, (evt, arg) => { this.OnThemeOrder((SwitchToggle)arg); });


            this.myCardView.MyCardDeckView.BindEvent(MyCardDeckView.EVENT.Back, (evt, arg) => { this.OnDeckBack((GameObject)arg); });
            this.myCardView.MyCardDeckView.BindEvent(MyCardDeckView.EVENT.Lobby, (evt, arg) => { this.OnDeckLobby((GameObject)arg); });
            this.myCardView.MyCardDeckView.BindEvent(MyCardDeckView.EVENT.Help, (evt, arg) => { this.OnDeckHelp((GameObject)arg); });
            this.myCardView.MyCardDeckView.BindEvent(MyCardDeckView.EVENT.Normal, (evt, arg) => { this.OnDeckNormal((GameObject)arg); });
            this.myCardView.MyCardDeckView.BindEvent(MyCardDeckView.EVENT.Battle, (evt, arg) => { this.OnDeckBattle((GameObject)arg); });

            this.myCardView.MyCardDeckView.MyCardDeckNormalView.BindEvent(MyCardDeckNormalView.EVENT.Equip, (evt, arg) => { this.OnNormalDeckEquip((GameObject)arg); });
            this.myCardView.MyCardDeckView.MyCardDeckNormalView.BindEvent(MyCardDeckNormalView.EVENT.Card, (evt, arg) => { this.OnNormalDeckCard((GameObject)arg); });
            this.myCardView.MyCardDeckView.MyCardDeckNormalView.BindEvent(MyCardDeckNormalView.EVENT.AutoEquip, (evt, arg) => { this.OnNormalDeckAutoEquip((GameObject)arg); });
            this.myCardView.MyCardDeckView.MyCardDeckNormalView.BindEvent(MyCardDeckNormalView.EVENT.Release, (evt, arg) => { this.OnNormalDeckRelease((GameObject)arg); });

            this.myCardView.MyCardDeckView.MyCardDeckBattleView.BindEvent(MyCardDeckBattleView.EVENT.Equip, (evt, arg) => { this.OnBattleDeckEquip((GameObject)arg); });
            this.myCardView.MyCardDeckView.MyCardDeckBattleView.BindEvent(MyCardDeckBattleView.EVENT.Card, (evt, arg) => { this.OnBattleDeckCard((GameObject)arg); });
            this.myCardView.MyCardDeckView.MyCardDeckBattleView.BindEvent(MyCardDeckBattleView.EVENT.AutoEquip, (evt, arg) => { this.OnBattleDeckAutoEquip((GameObject)arg); });
            this.myCardView.MyCardDeckView.MyCardDeckBattleView.BindEvent(MyCardDeckBattleView.EVENT.Release, (evt, arg) => { this.OnBattleDeckRelease((GameObject)arg); });
            this.myCardView.MyCardDeckView.MyCardDeckBattleView.BindEvent(MyCardDeckBattleView.EVENT.BonusScore, (evt, arg) => { this.OnBattleDeckBonusScore((GameObject)arg); });
            this.myCardView.MyCardDeckView.MyCardDeckBattleView.BindEvent(MyCardDeckBattleView.EVENT.BlockScore, (evt, arg) => { this.OnBattleDeckBlockScore((GameObject)arg); });
            
            
            this.myCardView.MyCardRhythmDeckView.BindEvent(MyCardRhythmDeckView.EVENT.Back, (evt, arg) => { this.OnDeckBack((GameObject)arg); });
            this.myCardView.MyCardRhythmDeckView.BindEvent(MyCardRhythmDeckView.EVENT.Lobby, (evt, arg) => { this.OnDeckLobby((GameObject)arg); });
            this.myCardView.MyCardRhythmDeckView.BindEvent(MyCardRhythmDeckView.EVENT.Help, (evt, arg) => { this.OnDeckHelp((GameObject)arg); });
            this.myCardView.MyCardRhythmDeckView.BindEvent(MyCardRhythmDeckView.EVENT.Normal, (evt, arg) => { this.OnRhythmDeckNormal((GameObject)arg); });
            this.myCardView.MyCardRhythmDeckView.BindEvent(MyCardRhythmDeckView.EVENT.Battle, (evt, arg) => { this.OnRhythmDeckBattle((GameObject)arg); });
            
            this.myCardView.MyCardRhythmDeckView.MyCardRhythmDeckNormalView.BindEvent(MyCardRhythmDeckNormalView.EVENT.Equip, (evt, arg) => { this.OnRhythmDeckEquip((GameObject)arg); });
            this.myCardView.MyCardRhythmDeckView.MyCardRhythmDeckNormalView.BindEvent(MyCardRhythmDeckNormalView.EVENT.AutoEquip, (evt, arg) => { this.OnRhythmDeckAutoEquip((GameObject)arg); });
            this.myCardView.MyCardRhythmDeckView.MyCardRhythmDeckNormalView.BindEvent(MyCardRhythmDeckNormalView.EVENT.Release, (evt, arg) => { this.OnRhythmDeckRelease((GameObject)arg); });
            
            BroadcastTunnel<string, EventStackStorage.OpenPopupStoreEventInfo>.Add("Snowballs.Client.NewPopupStoreOpen", OnNewPopupEvent);
        }

        private void OnNewPopupEvent(EventStackStorage.OpenPopupStoreEventInfo popupStoreEventInfo)
        {
            if(popupStoreEventInfo.exposurePos != 4) return;
            this.AddPopupStoreOpenedEvent(popupStoreEventInfo);
            
            SBDebug.Log(
                "<color=red>내카드 화면의 PopupStore Invoke 처리 PopupStoreCode : " + 
                popupStoreEventInfo.popupStoreCode + "</color>"
            );
        }
        
        private List<EventStackStorage.OpenPopupStoreEventInfo> _newOpenedPopupStoreEventInfos;
        private void AddPopupStoreOpenedEvent(EventStackStorage.OpenPopupStoreEventInfo popupStoreEventInfo)
        {
            if (this._newOpenedPopupStoreEventInfos == null)
                this._newOpenedPopupStoreEventInfos = new List<EventStackStorage.OpenPopupStoreEventInfo>();
            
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

        private void RemoveMainViewEvents()
        {
            BroadcastTunnel<string, EventStackStorage.OpenPopupStoreEventInfo>.Remove("Snowballs.Client.NewPopupStoreOpen", OnNewPopupEvent);
        }
        
        private void ChangeStartView()
        {
            switch (myCardForcedState)
            {
                case ViewState.ClickCard:
                    CoroutineTaskManager.AddTask(PlayTutorial(0.2f, 8));
                    this.OnDeck(null);
                    break;
                case ViewState.ClickMenu:
                    CoroutineTaskManager.AddTask(PlayTutorial(0.2f, 5));
                    break;
                case ViewState.ClickRhythm:
                    this.OnRhythmDeck(null);
                    break;
                case ViewState.ClickScoreCard:
                    this.OnBattle(null);
                    break;
            }
        }

        protected override void OnBack()
        {
            switch ((STATE)this.State)
            {
                case STATE.Main:
                    LoadingIndicator.Show();
                    SceneController.OpenScene(SceneController.Scene.SelectLobby, () => { });
                    break;

                case STATE.SelectCard:
                    this.OnSelectCardBack(null);
                    break;

                case STATE.CardBook:
                    this.OnCardBookBack(null);
                    break;

                case STATE.Deck:
                    this.OnDeckBack(null);
                    break;
            }
        }

        public bool IsTopGoodsViewOn()
        {
            return (STATE)this.State == STATE.SelectCard;
        }

        public void OnMainBack(GameObject go)
        {
            switch (this.myCardView.MyCardMainView.MyCardMainDecorationView.state)
            {
                case MyCardMainDecorationView.State.SelectCard_Base_Preview:
                case MyCardMainDecorationView.State.SelectCard_Other_Preview:
                {
                    YesNoPopup.Params popup = new YesNoPopup.Params();
                    popup.Code = 39;
                    var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();
                    
                    popup.dummyContext = LocaleController.GetSystemLocale(15011);
                    popup.noBtnLocaleCode = data[1].DesLocale;
                    popup.yesBtnLocaleCode = data[2].DesLocale;

                    Popup.Load("System/YesNoPopup_Card", popup, (popup1, result1) =>
                    {
                        if (result1.isOnOk)
                        {
                            LoadingIndicator.Show();
                            SceneController.OpenScene(SceneController.Scene.SelectLobby, () => { });
                        }
                    });
                }
                    break;
                default:
                    LoadingIndicator.Show();
                    SceneController.OpenScene(SceneController.Scene.SelectLobby, () => { });
                    break;
            }
        }

        public void OnMainHelp(GameObject go)
        {
            HelpPopup.Params param = new HelpPopup.Params();

            param.Code = (this.myCardView.MyCardMainView.State == MyCardMainView.ViewState.MyCard) ? 60 : 65;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
            param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());

            Popup.Load("HelpPopup", param, (popup, result) => { });
        }



        public void OnSelectCard(GameObject go)
        {
            LoadingIndicator.Show();
            SceneController.OpenScene(SceneController.Scene.SelectCard, () => { LoadingIndicator.Hide(); });
        }

        public void OnMainMyCard(GameObject go)
        {
            switch (this.myCardView.MyCardMainView.MyCardMainDecorationView.state)
            {
                case MyCardMainDecorationView.State.SelectCard_Base_Preview:
                case MyCardMainDecorationView.State.SelectCard_Other_Preview:
                    YesNoPopup.Params popup = new YesNoPopup.Params();
                    popup.Code = 39;
                    var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();
                    popup.dummyContext = LocaleController.GetSystemLocale(15011);
                    popup.noBtnLocaleCode = data[1].DesLocale;
                    popup.yesBtnLocaleCode = data[2].DesLocale;

                    Popup.Load("System/YesNoPopup_Card", popup, (popup1, result1) =>
                    {
                        if (result1.isOnOk)
                        {
                            this.ChangeMyCardView();
                            this.myCardView.MyCardMainView.MyCardMainDecorationView.state = MyCardMainDecorationView.State.Init;
                        }
                    });
                    break;
                default:
                    this.ChangeMyCardView();
                    break;
            }
        }

        private void ChangeMyCardView()
        {
            GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);
            GameStorage.MyCardStorage.SetMyCardMainCardResource(ViewController.GetFilterOrderCardItem(true, myCardSelectedList));
            ViewController.GetCardListSorting(GameStorage.MyCardStorage.MyCardMainCardResource, (SortType)GameStorage.MyCardSortType, (OrderType)GameStorage.MyCardOrderType);

            this.MyCardMainSrollerSetData();
            
            this.myCardView.MyCardMainView.ChangeView(MyCardMainView.ViewState.MyCard);
        }
        

        DG.Tweening.Sequence goodsView;

        public void OnDecoration(GameObject go)
        {
            CommonProcessController.PlayVoice(AudioController.VoiceBundle.EntryCardDeco);
            
            GameScene.Instance.TutorialManager.PlayTutorial(7);
            
            GameStorage.PlayerStorage.AddMyFrame();
            
            this.SetFrame();
            
            this.FrameScrollerSetData();
            
            this.myCardView.MyCardMainView.MyCardMainDecorationView.ChangeState(MyCardMainDecorationView.State.Init);
            this.SetMyCardSceneSelectedCard(null);
            this.selectedDecoCard = null;
            
            this.myCardView.MyCardMainView.ChangeView(MyCardMainView.ViewState.Decoration);
        }

        public void OnCardBook(GameObject go)
        {
            this.myCardView.MyCardMainView.gameObject.SetActive(false);
            this.myCardView.MyCardSelectView.gameObject.SetActive(false);
            this.myCardView.MyCardCardBookView.gameObject.SetActive(true);
            this.myCardView.MyCardDeckView.gameObject.SetActive(false);
            this.StateChange(STATE.CardBook);
        }

        public void OnDeck(GameObject go)
        {
            this.ChangeDeckView();
            this.myCardView.MyCardDeckView.ChangeView(MyCardDeckView.ViewState.Normal, true);

            this.StateChange(STATE.Deck);

            if (GameStorage.MyCardForcedView == MyCardMainView.ViewState.Deck)
            {
                GameStorage.MyCardForcedView = MyCardMainView.ViewState.MyCard;
            }
            
        }

        public void OnBattle(GameObject go)
        {
            this.ChangeDeckView();
            this.myCardView.MyCardDeckView.ChangeView(MyCardDeckView.ViewState.Battle, true);

            this.StateChange(STATE.Deck);
        }

        private void ChangeDeckView()
        {
            this.myCardView.MyCardMainView.gameObject.SetActive(false);
            this.myCardView.MyCardSelectView.gameObject.SetActive(false);
            this.myCardView.MyCardCardBookView.gameObject.SetActive(false);
            this.myCardView.MyCardDeckView.gameObject.SetActive(true);
            this.myCardView.MyCardRhythmDeckView.gameObject.SetActive(false);

            this.myCardView.MyCardDeckView.MyCardDeckBattleView.ChangeView(MyCardDeckBattleView.ViewState.BonusScore, true);
        }
        
        public void OnRhythmDeck(GameObject go)
        {
            this.myCardView.MyCardMainView.gameObject.SetActive(false);
            this.myCardView.MyCardSelectView.gameObject.SetActive(false);
            this.myCardView.MyCardCardBookView.gameObject.SetActive(false);
            this.myCardView.MyCardDeckView.gameObject.SetActive(false);
            this.myCardView.MyCardRhythmDeckView.gameObject.SetActive(true);
            
            this.myCardView.MyCardRhythmDeckView.ChangeView(MyCardRhythmDeckView.ViewState.Normal, true);

            this.StateChange(STATE.RhythmDeck);
        }
        

        public void OnSelectCardBack(GameObject go)
        {
            switch (previousState)
            {
                case STATE.Main:
                    this.myCardView.MyCardMainView.gameObject.SetActive(true);
                    this.myCardView.MyCardSelectView.gameObject.SetActive(false);
                    this.myCardView.MyCardCardBookView.gameObject.SetActive(false);
                    this.myCardView.MyCardDeckView.gameObject.SetActive(false);

                    this.myCardView.MyCardMainView.MyCardMainCardView.RefreshScroll();
                    this.SetState(STATE.Main);
                    
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);
                    break;

                case STATE.CardBook:
                    this.myCardView.MyCardMainView.gameObject.SetActive(false);
                    this.myCardView.MyCardSelectView.gameObject.SetActive(false);
                    this.myCardView.MyCardCardBookView.gameObject.SetActive(true);
                    this.myCardView.MyCardDeckView.gameObject.SetActive(false);

                    this.myCardView.MyCardCardBookView.MyCardCardBookMainView.RefreshScroll();
                    this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.RefreshScroll();
                    this.SetState(STATE.CardBook);

                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);
                    break;

                case STATE.Deck:
                    this.myCardView.MyCardMainView.gameObject.SetActive(false);
                    this.myCardView.MyCardSelectView.gameObject.SetActive(false);
                    this.myCardView.MyCardCardBookView.gameObject.SetActive(false);
                    this.myCardView.MyCardDeckView.gameObject.SetActive(true);

                    this.StateChange(STATE.Deck);

                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);

                    break;
            }

            this.myCardView.RefreshTop((STATE)this.State);

            this.LevelItemInit();

            this.myCardView.MyCardSelectView.ChangeView(MyCardSelectView.ViewState.LevelUp, true);

        }

        public void OnSelectCardLobby(GameObject go)
        {
            LoadingIndicator.Show();
            SceneController.OpenScene(SceneController.Scene.SelectLobby, () => { });
        }

        public void OnSelectCardGradeUp(GameObject go)
        {
            CardGradeUpPopup.Params param = this.GetCardGradeUpPopupParam();

            var popup = Popup.Load("CardGradeUpPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    // 서버 통신 후 
                    var networkManager = GameScene.Instance.NetworkManager;

                    CodeValueDto dto = new CodeValueDto(selectedCard.cardID, (int)selectedCard.grade + 1);

                    RequestDto<CodeValueDto> requestDto = new RequestDto<CodeValueDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    LoadingIndicator.Show();
                    networkManager.RankUp(requestDto, (response) =>
                    {
                        LoadingIndicator.Hide();
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            GameStorage.PlayerStorage.UpdateItem(response.data.items);
                            GameStorage.MyCardStorage.AddCard(response.data.sonCards,true);
                            this.OpenCardGradeUpResultPopup();
                        }
                    });
                }
            });
        }

        void OpenCardGradeUpResultPopup()
        {
            CardGradeUpResultPopup.Params param = new CardGradeUpResultPopup.Params();

            param.Code = 106;

            param.cardParam = ViewController.GetLargeCardView(this.selectedCard);
            param.resultGrade = (int)this.selectedCard.grade;
            param.ratioDesc = string.Format(LocaleController.GetSystemLocale(381), this.selectedCard.GetGradeRatio(this.selectedCard.grade - 1), this.selectedCard.GradeRatio);
            param.rewardDesc = LocaleController.GetSystemLocale(377); //string.Format("{0}★ 카드 스킬, 보상 해금", (int)this.selectedCard.grade);
            param.rewardDesc2 = LocaleController.GetSystemLocale(40710);

            var popup = Popup.Load("CardGradeUpResultPopup", param, (popup, result) =>
            {
                this.myCardView.MyCardSelectView.ChangeView(MyCardSelectView.ViewState.LevelUp, true);
                this.myCardView.MyCardSelectView.RefreshSelectCard(this.GetSelectCardParam());
                this.myCardView.MyCardSelectView.MyCardSelectLevelView.Refresh(this.GetMyCardSelectLevelView());
                
                this.OpenPopupStorePopup(() => { });
            });
        }


        CardGradeUpPopup.Params GetCardGradeUpPopupParam()
        {
            CardGradeUpPopup.Params param = new CardGradeUpPopup.Params();

            param.Code = 105;

            param.itemPath = TextureController.GetTexturePath(this.selectedCard.CardData.GetItemProductionByStarUpItem().GetItemResourceByIconImage());

            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            param.yesBtnLocaleCode = data[3].DesLocale;
            param.noBtnLocaleCode = data[2].DesLocale;

            int itemCount = GameStorage.PlayerStorage.GetPlayerItemCount(this.selectedCard.CardData.StarUpItem);

            param.isAvaliable = itemCount >= this.selectedCard.GetGradeStarUpItemCnt(this.selectedCard.grade);
            
            param.leftGrade = (int)this.selectedCard.grade;
            param.rightGrade = param.leftGrade + 1;

            param.ratioDesc = string.Format(LocaleController.GetSystemLocale(381), this.selectedCard.GradeRatio, this.selectedCard.NextGradeRatio);
            param.rewardDesc = LocaleController.GetSystemLocale(377);
            param.rewardDesc2 = LocaleController.GetSystemLocale(40710);

            param.countTitle = LocaleController.GetSystemLocale(612);
            param.countMaxValue = "/" + this.selectedCard.GetGradeStarUpItemCnt(this.selectedCard.grade).ToString();
            param.countValue = itemCount.ToString();

            return param;
        }


        public void OnSelectCardHelp(GameObject go)
        {
            HelpPopup.Params param = new HelpPopup.Params();

            param.Code = 61;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
            param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());

            
            var popup = Popup.Load("HelpPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }

        public void OnSelectCardEnjoy(GameObject go)
        {
            LoadingIndicator.Show();

            GameStorage.EnjoyCardType = EnjoyCardType.Mine;

            UnityEngine.SceneManagement.SceneManager.sceneUnloaded += OnSceneUnloaded;
            StartCoroutine(LoadScene());
        }

        public void OnSceneUnloaded(UnityEngine.SceneManagement.Scene current)
        {
            UnityEngine.SceneManagement.SceneManager.sceneUnloaded -= OnSceneUnloaded;

            this.gameObject.SetActive(true);
        }
        public IEnumerator LoadScene()
        {
            yield return null;

            AsyncOperation asyncLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(12, UnityEngine.SceneManagement.LoadSceneMode.Additive);

            do
            {
                yield return null;
            }
            while (!asyncLoad.isDone);

            LoadingIndicator.Hide();
            this.gameObject.SetActive(false);
        }

        public void OnSelectCardMessage(GameObject go)
        {
            CardMessageInputPopup.Params param = new CardMessageInputPopup.Params();

            param.Code = 67;

            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            param.contextLocaleCode = data[0].DesLocale;
            param.sideContextLocaleCode = data[2].DesLocale;
            param.placeholderText = LocaleController.GetSystemLocale(data[1].GetSystemLocaleByDesLocale());
            param.backMessage = (String.IsNullOrEmpty(this.selectedCard.Message)) ? string.Empty : this.selectedCard.Message;
            param.noBtnLocaleCode = data[3].DesLocale;
            param.yesBtnLocaleCode = data[4].DesLocale;

            param.LimitCount = 32;

            Action<CardMessageInputPopup, string> action = (inputPopup, str) =>
            {

            };

            param.tryConfirmCallback = (pop, message) =>
            {
                var networkManager = GameScene.Instance.NetworkManager;

                CardMessageDto dto = new CardMessageDto(selectedCard.cardID, message);

                RequestDto<CardMessageDto> requestDto = new RequestDto<CardMessageDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                LoadingIndicator.Show();
                networkManager.SetMessage(requestDto, (response) =>
                {
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        LoadingIndicator.Hide();

                        selectedCard.Message = message;
                        pop.OnTriggerOk();
                        Toast.Active(LocaleController.GetSystemLocale(77), 0.8f);
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        // 예외 처리 필요. 
                        // 팝업을 띄우던가

                        if ((ResponseCode)response.code == ResponseCode.GamePlayerNicknameNotAvailableWord)
                        {
                            pop.Hide();
                            ViewController.OpenConfirmPopup(68, (isOk) =>
                            {
                                pop.Show();
                            });
                        }
                    }
                });
            };

            param.confirmCallback = action;

            var popup = Popup.Load("CardMessageInputPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }

        public void OnSelectCardLevelHelp(GameObject go)
        {
            HelpPopup.Params param = new HelpPopup.Params();

            param.Code = 118;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
            param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());


            var popup = Popup.Load("HelpPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }
        public void OnSelectCardRhythmInfoHelp(GameObject go)
        {
            HelpPopup.Params param = new HelpPopup.Params();

            param.Code = 132;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
            param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());


            var popup = Popup.Load("HelpPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }
        
        public void OnSelectCardPuzzleInfoHelp(GameObject go)
        {
            HelpPopup.Params param = new HelpPopup.Params();

            param.Code = 133;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
            param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());


            var popup = Popup.Load("HelpPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }

        public void OnSelectCardVoice(GameObject go)
        {
            if (this.selectedCard.CardData.CardVoiceBundleSet != 0)
            {
                GameScene.Instance.AudioController.PlayVoice(this.selectedCard.CardData.CardVoiceBundleSet);
            }
        }

        public void OnSelectCardLevelUp(GameObject go)
        {
            this.myCardView.MyCardSelectView.ChangeView(MyCardSelectView.ViewState.LevelUp);

            this.myCardView.MyCardSelectView.MyCardSelectLevelView.Refresh(GetMyCardSelectLevelView());
        }
        public void OnSelectCardSkill(GameObject go)
        {
            this.myCardView.MyCardSelectView.ChangeView(MyCardSelectView.ViewState.Skill);

            this.myCardView.MyCardSelectView.MyCardSelectSkillView.Refresh(GetMyCardSelectSkillView());
        }
        public void OnSelectCardReward(GameObject go)
        {
            this.myCardView.MyCardSelectView.ChangeView(MyCardSelectView.ViewState.Reward);

            this.myCardView.MyCardSelectView.MyCardSelectRewardView.Refresh(this.GetMyCardSelectRewardView());
        }
        
        public void OnSelectCardPuzzleInfo(GameObject go)
        {
            this.myCardView.MyCardSelectView.ChangeTopInfoView(MyCardSelectView.TopInfoState.Puzzle);
        }
        
        public void OnSelectCardRhythmInfo(GameObject go)
        {
            this.myCardView.MyCardSelectView.ChangeTopInfoView(MyCardSelectView.TopInfoState.Rhythm);
        }
        
        ////////////////////////////////////////////////////////////////////////////////////  임시.

        public class LevelItem
        {
            public int code;
            public int count;

            public LevelItem(int code, int count)
            {
                this.code = code;
                this.count = count;
            }
        }

        /*List<LevelItem> levelItems = new List<LevelItem>()
        {
              new LevelItem(50001, 10),
              new LevelItem(50002, 10),
              new LevelItem(50003, 10),
              new LevelItem(50004, 10),
              new LevelItem(50005, 10),
              new LevelItem(50006, 10),
              new LevelItem(50007, 10),
              new LevelItem(50008, 10),
              new LevelItem(50009, 10),
              new LevelItem(50010, 10),
              new LevelItem(50011, 10),
              new LevelItem(50012, 10),
              new LevelItem(50013, 10),
              new LevelItem(50014, 10),
        };*/

        int preExp = 0;

        ////////////////////////////////////////////////////////////////////////////////////
        public void LevelItemInit()
        {
            this.isMaxExp = false;
            this.isOverExp = false;
            this.preExp = 0;
            this.useLevelItem.Clear();
        }

        public void OnSelectCardLevelPlusItem(GameObject go)
        {
            var data = this.selectedCard.ArtistLevelUpInfoData;

            int index = int.Parse(go.name);

            //   data[index].
            useLevelItem.Find(x => x.code == data[index].LevelUpItem).count += 1;
            //  levelItems[index].use += 1;

            preExp += SBDataSheet.Instance.CardLvUpItemInfoSon[data[index].GetItemProductionByLevelUpItem().ConnectCode].Exp;

            if (this.selectedCard.Exp + preExp >= SBDataSheet.Instance.CardExpSon.Values.Last().CumExp)
            {
                isMaxExp = true;

                if (this.selectedCard.Exp + preExp > SBDataSheet.Instance.CardExpSon.Values.Last().CumExp)
                {
                    isOverExp = true;
                }
            }
            else
            {
                isMaxExp = false;
                isOverExp = false;
            }

            // 이것도 임시임. 따로 게이지만 Refresh 하도록 해야 소비가 적음.
            this.myCardView.MyCardSelectView.RefreshSelectCard(this.GetSelectCardParam(), isCardRefresh:false);
            this.myCardView.MyCardSelectView.MyCardSelectLevelView.Refresh(this.GetMyCardSelectLevelView());
        }

        bool isMaxExp = false;
        bool isOverExp = false;

        public void OnSelectCardLevelMinusItem(GameObject go)
        {
            var data = this.selectedCard.ArtistLevelUpInfoData;

            int index = int.Parse(go.name);
            useLevelItem.Find(x => x.code == data[index].LevelUpItem).count -= 1;

            preExp -= SBDataSheet.Instance.CardLvUpItemInfoSon[data[index].GetItemProductionByLevelUpItem().ConnectCode].Exp;

            if (this.selectedCard.Exp + preExp >= SBDataSheet.Instance.CardExpSon.Values.Last().CumExp)
            {
                isMaxExp = true;

                if (this.selectedCard.Exp + preExp > SBDataSheet.Instance.CardExpSon.Values.Last().CumExp)
                {
                    isOverExp = true;
                }
            }
            else
            {
                isMaxExp = false;
                isOverExp = false;
            }

            // 이것도 임시임. 따로 게이지만 Refresh 하도록 해야 소비가 적음.
            this.myCardView.MyCardSelectView.RefreshSelectCard(this.GetSelectCardParam(), isCardRefresh: false);
            this.myCardView.MyCardSelectView.MyCardSelectLevelView.Refresh(this.GetMyCardSelectLevelView());
        }




        public void OnSelectCardAutoExp(GameObject go)
        {
            var myGoldAmount = (int)GameStorage.PlayerStorage.Gold;

            SBDebug.Log("OnSelectCardAutoExp");

            var data = this.selectedCard.ArtistLevelUpInfoData;

            data.Sort((l, r) =>
            {
                return (l.UpdateIndex - r.UpdateIndex);
            });

            // max 값이면 리턴.
            if (this.selectedCard.Exp + preExp >= SBDataSheet.Instance.CardExpSon.Values.Last().CumExp)
            {
                return;
            }

            var myItem = GameStorage.PlayerStorage.PlayerItem;

            //이전 선택정보를 날려준다.
            foreach (VariationItemDto itemDto in useLevelItem) { itemDto.count = 0; }
            preExp = 0;
            
            for (int i = 0; i < data.Count; i++)
            {
                // max 값이면 리턴.
                if (this.selectedCard.Exp + preExp >= SBDataSheet.Instance.CardExpSon.Values.Last().CumExp)
                {
                    break;
                }

                if (myItem.ContainsKey(data[i].LevelUpItem))
                {
                    // var levelItem = levelItems.Find(x => x.code == data[i].LevelUpItem);
                    
                    int tokenCost = data[i].UseItemValue;
                    int maxAvailableTokenAmount = (int)(myGoldAmount / tokenCost);
                    if (maxAvailableTokenAmount > myItem[data[i].LevelUpItem].value)
                    {
                        maxAvailableTokenAmount = (int)myItem[data[i].LevelUpItem].value;
                    }

                    for (int j = 1; j <= maxAvailableTokenAmount; j++)
                    {
                        useLevelItem.Find(x => x.code == data[i].LevelUpItem).count += 1;

                        preExp += SBDataSheet.Instance.CardLvUpItemInfoSon[data[i].GetItemProductionByLevelUpItem().ConnectCode].Exp;

                        if (this.selectedCard.Exp + preExp >= SBDataSheet.Instance.CardExpSon.Values.Last().CumExp)
                        {
                            isMaxExp = true;

                            if (this.selectedCard.Exp + preExp > SBDataSheet.Instance.CardExpSon.Values.Last().CumExp)
                            {
                                isOverExp = true;
                            }

                            break;
                        }
                        else
                        {
                            isMaxExp = false;
                            isOverExp = false;
                        }
                    }

                    myGoldAmount -= maxAvailableTokenAmount * tokenCost;
                }
            }

            // 이것도 임시임. 따로 게이지만 Refresh 하도록 해야 소비가 적음.
            this.myCardView.MyCardSelectView.RefreshSelectCard(this.GetSelectCardParam(), isCardRefresh: false);
            this.myCardView.MyCardSelectView.MyCardSelectLevelView.Refresh(this.GetMyCardSelectLevelView());
        }


        public void OnSelectCardTryLevelUp(GameObject go)
        {
            int price = 0;
            for (int i = 0; i < useLevelItem.Count; i++)
            {
                if (useLevelItem[i].count > 0)
                {
                    var levelUpInfodata = SBDataSheet.Instance.ArtistLevelUpInfoSon.Values.ToList().Find(x => x.LevelUpItem == useLevelItem[i].code);

                    price += levelUpInfodata.UseItemValue * (int)useLevelItem[i].count;
                }
            }

            if (GameStorage.PlayerStorage.Gold < price)
            {
                Toast.Active(LocaleController.GetSystemLocale(12201), 0.5f);
                return;
            }

            if (isOverExp)
            {
                ViewController.OpenYesNoPopup(112, (isOk) =>
                {
                    if (isOk)
                    {
                        TryLevelUpApi();
                    }
                });
            }
            else
            {
                TryLevelUpApi();
            }

            void TryLevelUpApi()
            {
                var networkManager = GameScene.Instance.NetworkManager;

                List<VariationItemDto> dtoItems = new List<VariationItemDto>();

                dtoItems = useLevelItem.FindAll(x => x.count > 0);

                CardLevelUpDto dto = new CardLevelUpDto(selectedCard.cardID, dtoItems.ToArray());

                RequestDto<CardLevelUpDto> requestDto = new RequestDto<CardLevelUpDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                LoadingIndicator.Show();
                networkManager.LevelUp(requestDto, (response) =>
                {
                    LoadingIndicator.Hide();
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        int preLevel = this.selectedCard.Level;
                        int preLevelSection = this.selectedCard.LevelSection;
                        int preScore = this.selectedCard.BlockRemoveScore;
                        int preMaxPartsCount = this.selectedCard.MaxPartsCount;

                        var cardItem = new MyCardStorage.CardItem(response.data.sonCards[0]);
                        int level = cardItem.Level;
                        int levelSection = cardItem.LevelSection;
                        int score = cardItem.BlockRemoveScore;
                        int maxPartsCount = cardItem.MaxPartsCount;

                        GameStorage.PlayerStorage.UpdateItem(response.data.items);
                        GameStorage.MyCardStorage.AddCard(response.data.sonCards,true);

                        this.LevelItemInit();

                        if (levelSection > preLevelSection)
                        {
                            CardLevelUpResultPopup.Params param = new CardLevelUpResultPopup.Params();

                            param.viewType = CardLevelUpResultPopup.ViewType.NoneStep;

                            param.previousLevel = string.Format("LV. {0}", preLevel);
                            param.previousSectionLevel = preLevelSection;
                            param.previousSectionLevelText = string.Format(LocaleController.GetSystemLocale(600), param.previousSectionLevel);

                            param.currentLevel = string.Format("LV. {0}", level);
                            param.currentSectionLevel = levelSection;
                            param.currentSectionLevelText = string.Format(LocaleController.GetSystemLocale(600), param.currentSectionLevel);

                            param.levelScoreDesc = string.Format(LocaleController.GetSystemLocale(371), (score - preScore).ConvertCommaString());
                            param.decoAreaCountDesc = string.Format(LocaleController.GetSystemLocale(372), maxPartsCount - preMaxPartsCount);

                            param.Code = 111;

                            var popup = Popup.Load("CardLevelUpResultPopup", param, (popup, result) =>
                            {
                                this.myCardView.MyCardSelectView.RefreshSelectCard(this.GetSelectCardParam());
                                this.myCardView.MyCardSelectView.MyCardSelectLevelView.Refresh(this.GetMyCardSelectLevelView());
                                
                                this.OpenPopupStorePopup(() => { });
                            });
                        }
                        else
                        {
                            CardLevelUpResultPopup.Params param = new CardLevelUpResultPopup.Params();

                            param.viewType = CardLevelUpResultPopup.ViewType.NoneStep;

                            param.previousLevel = string.Format("LV. {0}", preLevel);
                            param.currentLevel = string.Format("LV. {0}", level);
                            param.levelScoreDesc = string.Format(LocaleController.GetSystemLocale(371), (score - preScore).ConvertCommaString());

                            param.Code = 111;

                            var popup = Popup.Load("CardLevelUpResultPopup", param, (popup, result) =>
                            {
                                this.myCardView.MyCardSelectView.RefreshSelectCard(this.GetSelectCardParam());
                                this.myCardView.MyCardSelectView.MyCardSelectLevelView.Refresh(this.GetMyCardSelectLevelView());
                                
                                this.OpenPopupStorePopup(() => { });
                            });
                        }


                    }
                });
            }
        }


        void OnReceiveReward(GameObject go)
        {
            int index = int.Parse(go.name);

            Debug.Log("ReceiveReward = " + index);

            var networkManager = GameScene.Instance.NetworkManager;

            CodeValueDto dto = new CodeValueDto(selectedCard.cardID, index + 1);

            RequestDto<CodeValueDto> requestDto = new RequestDto<CodeValueDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();
            networkManager.RankUpReward(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    //GameHistory Ack 체크
                    HistoryDto dto = new HistoryDto("CardGradeRewardSon", selectedCard.cardID * 100 + index + 1);
                    RequestDto<HistoryDto> requestDto = new RequestDto<HistoryDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                    var networkManager = GameScene.Instance.NetworkManager;
                    networkManager.Ack(requestDto, ackResponse =>
                    {
                        if ((ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            LoadingIndicator.Hide();

                            this.selectedCard.ReceiveSkillReward((CardGradeType)(index + 1));
                            //  this.myCardView.MyCardSelectView.RefreshSelectCard(this.GetSelectCardParam(), false);
                            //  this.myCardView.MyCardMainView.Refresh(this.GetLeaderCardParam());
                            // this.myCardView.MyCardMainView.RefreshScroll();
                            this.myCardView.MyCardSelectView.MyCardSelectRewardView.Refresh(this.GetMyCardSelectRewardView());

                            ViewController.OpenRewardPopup(response.data, () =>
                            {
                                GameStorage.ItemStorage.GetReward(response.data);
                            });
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
        }
        
        List<VariationItemDto> useLevelItem = new List<VariationItemDto>();


        MyCardSelectLevelView.Params GetMyCardSelectLevelView()
        {
            MyCardSelectLevelView.Params param = new MyCardSelectLevelView.Params();

            param.itemParams = new List<MyCardLevelItemView.Params>();

            var data = this.selectedCard.ArtistLevelUpInfoData;

            data.Sort((l, r) =>
            {
                return (l.UpdateIndex - r.UpdateIndex);
            });

            var myItem = GameStorage.PlayerStorage.PlayerItem;

            for (int i = 0; i < data.Count; i++)
            {
                MyCardLevelItemView.Params itemParam = new MyCardLevelItemView.Params();

                itemParam.itemPath = TextureController.GetTexturePath(data[i].GetItemProductionByLevelUpItem().GetItemResourceByIconImage());


                LevelItem levelItem;
                VariationItemDto useItem;

                if (myItem.ContainsKey(data[i].LevelUpItem))
                {
                    levelItem = new LevelItem(data[i].LevelUpItem, (int)myItem[data[i].LevelUpItem].value);
                    itemParam.count = myItem[data[i].LevelUpItem].value.ConvertCommaString();
                }
                else
                {
                    levelItem = new LevelItem(data[i].LevelUpItem, 0);
                    itemParam.count = levelItem.count.ConvertCommaString();
                }


                if (useLevelItem.Exists(x => x.code == data[i].LevelUpItem))
                {
                    useItem = useLevelItem.Find(x => x.code == data[i].LevelUpItem);
                    itemParam.use = useItem.count.ConvertCommaString();
                }
                else
                {
                    useItem = new VariationItemDto(data[i].LevelUpItem, 0);
                    itemParam.count = levelItem.count.ConvertCommaString();

                    useLevelItem.Add(useItem);
                }

                itemParam.count = (levelItem.count - useItem.count).ConvertCommaString();

                if (levelItem.count - useItem.count < 1)
                {
                    itemParam.plusState = MyCardLevelItemView.State.NotAvaliable;
                }
                else
                {
                    itemParam.plusState = MyCardLevelItemView.State.Avaliable;
                }

                if (useItem.count == 0)
                {
                    itemParam.minusState = MyCardLevelItemMinusView.State.NotAvaliable;
                }
                else
                {
                    itemParam.minusState = MyCardLevelItemMinusView.State.Avaliable;
                }


                if (isMaxExp)
                {
                    itemParam.plusState = MyCardLevelItemView.State.Max;
                    //  itemParam.minusState = MyCardLevelItemMinusView.State.Avaliable;
                }

                param.itemParams.Add(itemParam);

            }

            int price = 0;
            param.isLevelUp = false;
            for (int i = 0; i < useLevelItem.Count; i++)
            {
                if (useLevelItem[i].count > 0)
                {
                    var levelUpInfodata = SBDataSheet.Instance.ArtistLevelUpInfoSon.Values.ToList().Find(x => x.LevelUpItem == useLevelItem[i].code);

                    price += levelUpInfodata.UseItemValue * (int)useLevelItem[i].count;

                    param.isLevelUp = true;
                }
            }

            if (GameStorage.PlayerStorage.Gold < price)
            {
                param.isNotEnough = true;
            }
            else
            {
                param.isNotEnough = false;
            }

            param.price = price.ConvertCommaString();


            return param;
        }


        MyCardSelectSkillView.Params GetMyCardSelectSkillView()
        {
            MyCardSelectSkillView.Params param = new MyCardSelectSkillView.Params();

            param.itemParams = new List<MyCardSkillView.Param>();

            for (int i = 0; i < GameStorage.MyCardStorage.GradeMaxValue; i++)
            {
                MyCardSkillView.Param skillParam = new MyCardSkillView.Param();

                skillParam.skillPath = this.selectedCard.GetSkillIconPath((CardGradeType)(i + 1));
                skillParam.skillTitle = string.Format("{0}★", i + 1);
                skillParam.skillDescTitle = string.Format(LocaleController.GetSystemLocale(606), (i + 1));
                skillParam.skillDesc = this.selectedCard.GetSkillLocale((CardGradeType)(i + 1));
                skillParam.isSelected = false;
                if (i < (int)this.selectedCard.grade - 1)
                {
                    skillParam.skillState = MyCardSkillView.SkillState.Previous;
                    //  skillParam.skillTitle = LocaleController.GetSystemLocale(75);
                }
                else if (i == (int)this.selectedCard.grade - 1)
                {
                    skillParam.skillState = MyCardSkillView.SkillState.Current;
                    skillParam.isSelected = true;
                    //    skillParam.skillTitle = LocaleController.GetSystemLocale(50);
                }
                else
                {
                    skillParam.skillState = MyCardSkillView.SkillState.Next;
                    //    skillParam.skillTitle = LocaleController.GetSystemLocale(52);
                }

                param.itemParams.Add(skillParam);
            }

            return param;
        }

        MyCardSelectRewardView.Params GetMyCardSelectRewardView()
        {
            MyCardSelectRewardView.Params param = new MyCardSelectRewardView.Params();

            param.itemParams = new List<MyCardRewardItemView.Params>();

            for (int i = 0; i < GameStorage.MyCardStorage.GradeMaxValue; i++)
            {
                MyCardRewardItemView.Params rewardParam = new MyCardRewardItemView.Params();
                rewardParam.receiveText = LocaleController.GetSystemLocale(183);
                rewardParam.rewardTitle = string.Format("{0}★", i + 1);

                rewardParam.rewardText = this.selectedCard.GetSkillRewardLocale((CardGradeType)(i + 1));
                rewardParam.rewardPath = this.selectedCard.GetSkillRewardPath((CardGradeType)(i + 1));
                rewardParam.rewardValue = this.selectedCard.GetSkillRewardValue((CardGradeType)(i + 1)).ConvertCommaString();
                rewardParam.isSelected = false;

                if (i == (int)this.selectedCard.grade - 1)
                {
                    rewardParam.isSelected = true;
                }
                else
                {
                    rewardParam.isSelected = false;
                }

                if (i > (int)this.selectedCard.grade - 1)
                {
                    rewardParam.rewardState = MyCardRewardItemView.RewardState.NotReceive;
                }
                else
                {
                    if (this.selectedCard.CheckSkillRewardState((CardGradeType)(i + 1)))
                    {
                        rewardParam.rewardState = MyCardRewardItemView.RewardState.Received;
                    }
                    else
                    {
                        rewardParam.rewardState = MyCardRewardItemView.RewardState.Receiveable;
                    }
                }

                param.itemParams.Add(rewardParam);
            }

            return param;
        }


        public void OnCardBookBack(GameObject go)
        {
            this.myCardView.MyCardMainView.gameObject.SetActive(true);
            this.myCardView.MyCardSelectView.gameObject.SetActive(false);
            this.myCardView.MyCardCardBookView.gameObject.SetActive(false);
            this.myCardView.MyCardDeckView.gameObject.SetActive(false);

            this.cardBookSelectedList.Clear();

            this.StateChange(STATE.Main,this.myCardView.MyCardMainView.State);
        }

        public void OnCardBookLobby(GameObject go)
        {
            LoadingIndicator.Show();
            SceneController.OpenScene(SceneController.Scene.SelectLobby, () => { });
        }

        public void OnCardBookHelp(GameObject go)
        {
            HelpPopup.Params param = new HelpPopup.Params();

            param.Code = 117;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
            param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());


            var popup = Popup.Load("HelpPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }


        public void OnCardBookMain(GameObject go)
        {
            this.myCardView.MyCardCardBookView.ChangeView(MyCardCardBookView.ViewState.CardBook);
        }
        public void OnCardBookTheme(GameObject go)
        {
            this.myCardView.MyCardCardBookView.ChangeView(MyCardCardBookView.ViewState.Theme);
        }

        public void OnDeckBack(GameObject go)
        {
            switch (myCardForcedState)
            {
                case ViewState.ClickCard:
                    this.OpenPuzzleLobby();
                    break;
                case ViewState.ClickRhythm:
                    this.OpenRhythmLobby();
                    break;
                case ViewState.ClickScoreCard:
                    this.OpenScoreLobby();
                    break;
                default:
                    this.myCardView.MyCardMainView.gameObject.SetActive(true);
                    this.myCardView.MyCardSelectView.gameObject.SetActive(false);
                    this.myCardView.MyCardCardBookView.gameObject.SetActive(false);
                    this.myCardView.MyCardDeckView.gameObject.SetActive(false);
                    this.myCardView.MyCardRhythmDeckView.gameObject.SetActive(false);
            
                    this.StateChange(STATE.Main,this.myCardView.MyCardMainView.State);
                    break;
            }
        }

        public void OpenPuzzleLobby()
        {
            SceneController.OpenScene(SceneController.Scene.PuzzleLobby,(() =>
            {
                // 초기 상태로 원복
                MyCardScene.myCardForcedState = MyCardScene.ViewState.ClickMenu;
            }));
        }

        public void OpenRhythmLobby()
        {
            SceneController.OpenScene(SceneController.Scene.RhythmLobby, (() =>
            {
                // 초기 상태로 원복
                MyCardScene.myCardForcedState = MyCardScene.ViewState.ClickMenu;                
            }));
        }
        
        public void OpenScoreLobby()
        {
            PuzzleLobbyScene.puzzleForcedState = PuzzleLobbyScene.ViewState.ClickScore;
            
            SceneController.OpenScene(SceneController.Scene.PuzzleLobby,(() =>
            {
                // 초기 상태로 원복
                MyCardScene.myCardForcedState = MyCardScene.ViewState.ClickMenu;
            }));
        }

        public void OnDeckLobby(GameObject go)
        {
            LoadingIndicator.Show();
            SceneController.OpenScene(SceneController.Scene.SelectLobby, () => { });
        }
        public void OnDeckHelp(GameObject go)
        {
            HelpPopup.Params param = new HelpPopup.Params();

            param.Code = 116;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
            param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());


            var popup = Popup.Load("HelpPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }

        public void OnDeckNormal(GameObject go)
        {
            this.myCardView.MyCardDeckView.ChangeView(MyCardDeckView.ViewState.Normal);
        }
        public void OnDeckBattle(GameObject go)
        {
            this.myCardView.MyCardDeckView.ChangeView(MyCardDeckView.ViewState.Battle);
        }
        public void OnRhythmDeckNormal(GameObject go)
        {
            this.myCardView.MyCardRhythmDeckView.ChangeView(MyCardRhythmDeckView.ViewState.Normal);
        }
        public void OnRhythmDeckBattle(GameObject go)
        {
            this.myCardView.MyCardRhythmDeckView.ChangeView(MyCardRhythmDeckView.ViewState.Battle);
        }

        public void OnMyCardSort(GameObject go)
        {
            MyCardSortPopup.Params param = new MyCardSortPopup.Params();

            param.Code = 107;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            param.yesBtnLocaleCode = data[5].DesLocale;

            param.itemParams = this.GetMyCardSortItemParam();

            var popup = Popup.Load("MyCardSortPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    var sortPopup = (MyCardSortPopup)popup;

                    GameStorage.MyCardSortType = (int)sortPopup.SelectedSortType;
                    ViewController.GetCardListSorting(GameStorage.MyCardStorage.MyCardMainCardResource, sortPopup.SelectedSortType, (OrderType)GameStorage.MyCardOrderType);

                    this.myCardView.MyCardMainView.MyCardMainCardView.RefreshSortText(this.GetSortText(sortPopup.SelectedSortType));
                    //    GameStorage.MyCardStorage.OnSortMyFilterCard(sortPopup.SelectedSortType);

                    this.MyCardMainSrollerSetData();
                }
                
                // GoodsView.ShowParam showParam = new GoodsView.ShowParam();
                // showParam.AddShowList(PaymentItem.DecoTicket);
                // showParam.AddShowList(PaymentItem.FreeDiamond);
                // showParam.AddShowList(PaymentItem.Gold);
                // GoodsView.Instance.Show(showParam);
            });
        }

        List<MyCardSortPopup.ItemParam> GetMyCardSortItemParam()
        {
            List<MyCardSortPopup.ItemParam> param = new List<MyCardSortPopup.ItemParam>();

            MyCardSortPopup.ItemParam item1 = new MyCardSortPopup.ItemParam();
            item1.title = LocaleController.GetSystemLocale(172);
            item1.type = SortType.Acquired;
            item1.isOn = GameStorage.MyCardSortType == (int)item1.type;
            param.Add(item1);

            MyCardSortPopup.ItemParam item2 = new MyCardSortPopup.ItemParam();
            item2.title = LocaleController.GetSystemLocale(173);
            item2.type = SortType.Update;
            item2.isOn = GameStorage.MyCardSortType == (int)item2.type; ;
            param.Add(item2);

            MyCardSortPopup.ItemParam item3 = new MyCardSortPopup.ItemParam();
            item3.title = LocaleController.GetSystemLocale(174);
            item3.type = SortType.Grade;
            item3.isOn = GameStorage.MyCardSortType == (int)item3.type; ;
            param.Add(item3);

            MyCardSortPopup.ItemParam item4 = new MyCardSortPopup.ItemParam();
            item4.title = LocaleController.GetSystemLocale(175);
            item4.type = SortType.Level;
            item4.isOn = GameStorage.MyCardSortType == (int)item4.type; ;
            param.Add(item4);

            MyCardSortPopup.ItemParam item5 = new MyCardSortPopup.ItemParam();
            item5.title = LocaleController.GetSystemLocale(176);
            item5.type = SortType.BattleModeScore;
            item5.isOn = GameStorage.MyCardSortType == (int)item5.type; ;
            param.Add(item5);

            return param;
        }

        void OnCard(GameObject go)
        {
            int index = int.Parse(go.name);

            switch ((STATE)this.State)
            {
                case STATE.Main:

                    this.SetMyCardSceneSelectedCard(GameStorage.MyCardStorage.MyCardMainCardResource[index]);

                    if (selectedCard.grade == CardGradeType.None)
                    {
                        return;
                    }

                    this.myCardView.MyCardMainView.gameObject.SetActive(false);
                    this.myCardView.MyCardSelectView.gameObject.SetActive(true);
                    this.myCardView.MyCardCardBookView.gameObject.SetActive(false);
                    this.myCardView.MyCardDeckView.gameObject.SetActive(false);

                    DotController.RemoveCard(this.selectedCard.cardID);
                    previousState = STATE.Main;
                                       
                    this.StateChange(STATE.SelectCard);
                    this.OnSelectCardVoice(go);

                    break;
            }
        }

        void OnCardBookCard(GameObject go)
        {
            int index = int.Parse(go.name);

            switch ((STATE)this.State)
            {
                case STATE.CardBook:

                    this.SetMyCardSceneSelectedCard(GameStorage.MyCardStorage.CardBookMainCardResource[index]);

                    /*if (selectedCard.grade == CardGradeType.None)
                    {
                        return;
                    }*/

                    this.myCardView.MyCardMainView.gameObject.SetActive(false);
                    this.myCardView.MyCardSelectView.gameObject.SetActive(true);
                    this.myCardView.MyCardCardBookView.gameObject.SetActive(false);
                    this.myCardView.MyCardDeckView.gameObject.SetActive(false);

                    DotController.RemoveCard(this.selectedCard.cardID);
                    previousState = STATE.CardBook;
                    this.StateChange(STATE.SelectCard);
                    break;
            }
        }

        public void OnCardBookFilter(GameObject go)
        {
            MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();

            param = ViewController.GetMyCardFilterParam(cardBookSelectedList);

            var popup = Popup.Load("MyCardFilterPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    var filterPopup = (MyCardFilterPopup)popup;

                    var param = filterPopup.GetParam();

                    GameStorage.MyCardStorage.SetCardBookMainCardResource(ViewController.GetFilterOrderCardItem(false, param.selectedList));
                    //      GameStorage.MyCardStorage.SetMySortCardDataList();

                    cardBookSelectedList = param.selectedList;
                    //   GameStorage.MyCardStorage.OnSortMyFilterCard((SortType)GameStorage.MyCardSortType);

                    this.myCardView.MyCardCardBookView.MyCardCardBookMainView.RefreshFilterIcon(this.CheckCardBookMainFilter());

                    this.CardBookMainScrollerSetData();
                    /*this.myCardView.MyCardMainView.MyCardMainCardView.SetData(cards.Count, (OrderType)GameStorage.MyCardOrderType, (cell, view, cellIndex, dataIndex) =>
                    {
                        // 해당 리스트, 배열의 아이템 인덱스 값.
                        int index = cell.Di + dataIndex;

                        return this.GetMyCardParam(index);
                    });*/
                }
            });
        }

        public void OnCardBookSort(GameObject go)
        {
            MyCardSortPopup.Params param = new MyCardSortPopup.Params();

            param.Code = 107;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            param.yesBtnLocaleCode = data[5].DesLocale;
            param.itemParams = this.GetMyCardSortItemParam();

            var popup = Popup.Load("MyCardSortPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    var sortPopup = (MyCardSortPopup)popup;

                    GameStorage.MyCardSortType = (int)sortPopup.SelectedSortType;
                    ViewController.GetCardListSorting(GameStorage.MyCardStorage.CardBookMainCardResource, sortPopup.SelectedSortType, (OrderType)GameStorage.MyCardOrderType);

                    //    GameStorage.MyCardStorage.OnSortMyFilterCard(sortPopup.SelectedSortType);
                    this.myCardView.MyCardCardBookView.MyCardCardBookMainView.RefreshSortText(this.GetSortText(sortPopup.SelectedSortType));

                    this.CardBookMainScrollerSetData();
                    /*this.myCardView.MyCardMainView.MyCardMainCardView.SetData(cards.Count, (OrderType)GameStorage.MyCardOrderType, (cell, view, cellIndex, dataIndex) =>
                    {
                        // 해당 리스트, 배열의 아이템 인덱스 값.
                        int index = cell.Di + dataIndex;

                        return this.GetMyCardParam(index);
                    });*/

                }
            });
        }



        public void OnCardBookOrder(SwitchToggle go)
        {
            GameStorage.MyCardOrderType = (go.ToggleIsOn) ? (int)OrderType.Asc : (int)OrderType.Desc;

            ViewController.GetCardListSorting(GameStorage.MyCardStorage.CardBookMainCardResource, (SortType)GameStorage.MyCardSortType, (OrderType)GameStorage.MyCardOrderType);

            //  GameStorage.MyCardStorage.OnSortMyFilterCard((SortType)GameStorage.MyCardSortType);

            this.CardBookMainScrollerSetData();
            /*this.myCardView.MyCardMainView.MyCardMainCardView.SetData(cards.Count, (OrderType)GameStorage.MyCardOrderType, (cell, view, cellIndex, dataIndex) =>
            {
                // 해당 리스트, 배열의 아이템 인덱스 값.
                int index = cell.Di + dataIndex;

                return this.GetMyCardParam(index);
            });*/
        }

        void SetMyCardSceneSelectedCard(MyCardStorage.CardItem card)
        {
            this.selectedCard = card;
            GameStorage.MyCardStorage.SetSelectedCard(selectedCard);
        }


        void OnThemeCard(MyCardCardBookThemeView.ThemeInfo info)
        {
            //    int index = int.Parse(go.name);

            SBDebug.Log("themeIndex = " + info.themeIndex);
            SBDebug.Log("cardIndex = " + info.cardIndex);

            switch ((STATE)this.State)
            {
                case STATE.CardBook:

                    this.SetMyCardSceneSelectedCard(GameStorage.ThemeStorage.ThemeSortList[info.themeIndex].CardItems[info.cardIndex]);
                    /* if (selectedCard.grade == CardGradeType.None)
                     {
                         return;
                     }*/

                    this.myCardView.MyCardMainView.gameObject.SetActive(false);
                    this.myCardView.MyCardSelectView.gameObject.SetActive(true);
                    this.myCardView.MyCardCardBookView.gameObject.SetActive(false);
                    this.myCardView.MyCardDeckView.gameObject.SetActive(false);

                    DotController.RemoveCard(this.selectedCard.cardID);
                    previousState = STATE.CardBook;
                    this.StateChange(STATE.SelectCard);

                    break;
            }
        }

        void OnThemeReward(int dataIndex)
        {
            // int index = int.Parse(go.name);

            SBDebug.Log("Index = " + dataIndex);

            ThemeRewardPopup.Params param = new ThemeRewardPopup.Params();

            param.Code = 109;

            var data = GameStorage.ThemeStorage.ThemeSortList[dataIndex];

            param.itemPath = TextureController.GetTexturePath(SBDataSheet.Instance.IDCardInfoSon[data.ThemeData.GetItemProductionByItem().ConnectCode].GetIDCardResourceSonByImage());
            param.itemName = LocaleController.GetLocale(data.ThemeData.GetItemProductionByItem().GetItemLocaleByNameLocale());

            var popup = Popup.Load("ThemeRewardPopup", param, (popup, result) =>
            {
            });
        }

        void OnThemeReceive(int dataIndex)
        {
            // int index = int.Parse(go.name);

            SBDebug.Log("Index = " + dataIndex);

            var networkManager = GameScene.Instance.NetworkManager;
      
            CodeDto dto = new CodeDto(GameStorage.ThemeStorage.ThemeSortList[dataIndex].ThemeData.Code);

            RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();
            networkManager.ThemeReward(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    LoadingIndicator.Hide();

                    ViewController.OpenRewardPopup(response.data, () =>
                    {
                        GameStorage.ItemStorage.GetReward(response.data);
                    });

                    GameStorage.ThemeStorage.AddThemeRewardList(GameStorage.ThemeStorage.ThemeSortList[dataIndex].ThemeData.Code);

                    this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.RefreshScroll();
                }
                else
                {
                    LoadingIndicator.Hide();
                    // 예외 처리 필요. 
                    // 팝업을 띄우던가
                }
            });

        }



        void OnThemeFilter(GameObject go)
        {
            MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();

            param.Code = 108;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;


            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            param.yesBtnLocaleCode = data[4].DesLocale;

            param.datas = new EnhancedUI.SmallList<Data>();

            int themeCount = GameStorage.ThemeStorage.ThemeCount;

            List<string> themeDataList = new List<string>();
            for (int i = 0; i < themeCount; i++)
            {
                string str = LocaleController.GetLocale(GameStorage.ThemeStorage.ThemeInfoDisplayList[i].ThemeData.GetThemeLocaleSonByNameLocle());
                themeDataList.Add(str);
            }

            List<int> themeSelectedList = new List<int>();


            if (this.themeSelectedList.ContainsKey(FilterType.Theme))
            {
                themeSelectedList = this.themeSelectedList[FilterType.Theme];
            }

            param.datas = new SmallList<Data>();
            param.datas = ViewController.AddSmallList(param.datas, MyCardFilterPopup.RowType.Row2, LocaleController.GetSystemLocale(609), FilterType.Theme, themeDataList, themeSelectedList);

            param.selectedList = new Dictionary<FilterType, List<int>>();
            param.selectedList.Add(FilterType.Theme, new List<int>(themeSelectedList.ToArray()));

            var popup = Popup.Load("MyCardFilterPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    var filterPopup = (MyCardFilterPopup)popup;

                    var param = filterPopup.GetParam();

                    this.themeSelectedList = param.selectedList;
                    GameStorage.ThemeStorage.SetSortThemeList(ViewController.GetFilterOrderThemeItem(this.themeSelectedList));

                    this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.RefreshFilterIcon(this.CheckCardBookThemeFilter());

                    this.CardBookThemeScrollerSetData();
                }
            });
        }

        void OnThemeSort(GameObject go)
        {
            MyCardSortPopup.Params param = new MyCardSortPopup.Params();

            param.Code = 107;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            param.yesBtnLocaleCode = data[5].DesLocale;
            param.itemParams = new List<MyCardSortPopup.ItemParam>();

            MyCardSortPopup.ItemParam item1 = new MyCardSortPopup.ItemParam();
            item1.title = LocaleController.GetSystemLocale(601);
            item1.type = SortType.Complete;
            item1.isOn = GameStorage.MyCardThemeSortType == (int)item1.type;
            param.itemParams.Add(item1);

            MyCardSortPopup.ItemParam item2 = new MyCardSortPopup.ItemParam();
            item2.title = LocaleController.GetSystemLocale(173);
            item2.type = SortType.Update;
            item2.isOn = GameStorage.MyCardThemeSortType == (int)item2.type; ;
            param.itemParams.Add(item2);

            var popup = Popup.Load("MyCardSortPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    var sortPopup = (MyCardSortPopup)popup;

                    GameStorage.MyCardThemeSortType = (int)sortPopup.SelectedSortType;

                    this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.RefreshSortText(this.GetSortText(sortPopup.SelectedSortType));

                    GameStorage.ThemeStorage.SetSortThemeList(ViewController.GetFilterOrderThemeItem(this.themeSelectedList));
                    this.CardBookThemeScrollerSetData();
                }
            });
        }

        void OnThemeOrder(SwitchToggle go)
        {
            GameStorage.MyCardThemeOrderType = (go.ToggleIsOn) ? (int)OrderType.Asc : (int)OrderType.Desc;

            GameStorage.ThemeStorage.SetSortThemeList(ViewController.GetFilterOrderThemeItem(this.themeSelectedList));
            this.CardBookThemeScrollerSetData();
        }

        void OnNormalDeckEquip(GameObject go)
        {
            MyCardSelectPopup.Params param = new MyCardSelectPopup.Params();

            param.Code = 110;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

            param.type = MyCardSelectPopup.PopupType.NoramlMode;

            param.noneText = LocaleController.GetSystemLocale(511);
            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            param.yesBtnLocaleCode = data[1].DesLocale;
            var popup = Popup.Load("MyCardSelectPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    var selectPopup = (MyCardSelectPopup)popup;

                    List<CardDelegateDto> delegateDto = new List<CardDelegateDto>();

                    List<MyCardStorage.CardItem> leader = new List<MyCardStorage.CardItem>(3)
                    {
                         null, null, null
                    };

                    bool isAllNull = true;
                    for (int i = 0; i < selectPopup.normalLeaderList.Count; i++)
                    {
                        if (selectPopup.normalLeaderList[i] != null)
                        {
                            MyCardStorage.CardItem card = selectPopup.normalLeaderList[i];

                            CardDelegateDto dtd = new CardDelegateDto(card.cardID, i + 1);

                            delegateDto.Add(dtd);

                            leader[i] = card;

                            isAllNull = false;
                        }
                        else
                        {
                            leader[i] = null;
                        }
                    }

                    if (GameStorage.MyCardStorage.GetLeaderCardCount() == 0 && isAllNull)
                    {
                        return;
                    }

                    CardDelegateListDto listDto = new CardDelegateListDto(delegateDto.ToArray());

                    var networkManager = GameScene.Instance.NetworkManager;

                    CardDelegateListDto dtoList = listDto;

                    List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
                    for (int i = 0; i < dtoList.list.Length; i++)
                    {
                        CodeIndexDto valueDto = new CodeIndexDto(dtoList.list[i].code, dtoList.list[i].index);
                        valueDtoList.Add(valueDto);
                    }
                    SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.NORMAL_CARD_DECK, EquipKind.SON_CARD, valueDtoList.ToArray());

                    RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    LoadingIndicator.Show();
                    networkManager.Equip(requestDto, (response) =>
                    {
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            LoadingIndicator.Hide();

                            GameStorage.MyCardStorage.SetLeaderCard(leader);

                            Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);
                            
                            this.myCardView.MyCardDeckView.MyCardDeckNormalView.Refresh(this.GetNormalLeaderCardParam());
                        }
                        else
                        {
                            LoadingIndicator.Hide();
                            // 예외 처리 필요. 
                            // 팝업을 띄우던가
                        }
                    });
                }
            });
        }

        void OnBattleDeckEquip(GameObject go,bool isRhythm=false)
        {
            MyCardSelectPopup.Params param = new MyCardSelectPopup.Params();

            param.Code = 110;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

            param.type = MyCardSelectPopup.PopupType.BattleMode;
            param.artistCount = 6; // 임시임.

            param.noneText = LocaleController.GetSystemLocale(511);
            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            param.yesBtnLocaleCode = data[1].DesLocale;
            var popup = Popup.Load("MyCardSelectPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    var selectPopup = (MyCardSelectPopup)popup;

                    List<CardDelegateDto> delegateDto = new List<CardDelegateDto>();

                    List<MyCardStorage.CardItem> leader = new List<MyCardStorage.CardItem>();
                    for (int i = 0; i < param.artistCount; i++)
                    {
                        leader.Add(null);
                    }

                    bool isAllNull = true;
                    for (int i = 0; i < selectPopup.battleLeaderList.Count; i++)
                    {
                        if (selectPopup.battleLeaderList[i] != null)
                        {
                            MyCardStorage.CardItem card = selectPopup.battleLeaderList[i];

                            CardDelegateDto dtd = new CardDelegateDto(card.cardID, i + 1);

                            delegateDto.Add(dtd);

                            leader[i] = card;

                            isAllNull = false;
                        }
                        else
                        {
                            leader[i] = null;
                        }
                    }

                    if (GameStorage.MyCardStorage.GetLeaderCardCount() == 0 && isAllNull)
                    {
                        return;
                    }


                    CardDelegateListDto listDto = new CardDelegateListDto(delegateDto.ToArray());

                    var networkManager = GameScene.Instance.NetworkManager;

                    CardDelegateListDto dtoList = listDto;

                    List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
                    for (int i = 0; i < dtoList.list.Length; i++)
                    {
                        CodeIndexDto valueDto = new CodeIndexDto(dtoList.list[i].code, dtoList.list[i].index);
                        valueDtoList.Add(valueDto);
                    }
                    SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.SCORE_CARD_DECK, EquipKind.SON_CARD, valueDtoList.ToArray());

                    RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    LoadingIndicator.Show();
                    networkManager.Equip(requestDto, (response) =>
                    {
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            LoadingIndicator.Hide();

                            GameStorage.MyCardStorage.SetBattleLeaderCard(leader);

                            Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);
                            
                            this.myCardView.MyCardDeckView.MyCardDeckBattleView.Refresh(this.GetBattleLeaderCardParam());
                        }
                        else
                        {
                            LoadingIndicator.Hide();
                            // 예외 처리 필요. 
                            // 팝업을 띄우던가
                        }
                    });
                    /*for (int i = 0; i < selectPopup.battleLeaderList.Count; i++)
                    {
                        if (selectPopup.battleLeaderList[i] != null)
                        {
                            MyCardStorage.CardItem card = selectPopup.battleLeaderList[i];

                            leader[i] = card;
                        }
                        else
                        {
                            leader[i] = null;
                        }
                    }*/
                }
            });
        }

        void OnRhythmDeckEquip(GameObject go)
        {
            MyCardSelectPopup.Params param = new MyCardSelectPopup.Params();

            param.Code = 110;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

            param.type = MyCardSelectPopup.PopupType.RhythmMode;

            param.noneText = LocaleController.GetSystemLocale(511);
            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            param.yesBtnLocaleCode = data[1].DesLocale;
            var popup = Popup.Load("MyCardSelectPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    var selectPopup = (MyCardSelectPopup)popup;

                    List<CardDelegateDto> delegateDto = new List<CardDelegateDto>();

                    List<MyCardStorage.CardItem> leader = new List<MyCardStorage.CardItem>(6)
                    {
                         null, null, null,
                         null, null, null
                    };

                    bool isAllNull = true;
                    for (int i = 0; i < selectPopup.rhythmLeaderList.Count; i++)
                    {
                        if (selectPopup.rhythmLeaderList[i] != null)
                        {
                            MyCardStorage.CardItem card = selectPopup.rhythmLeaderList[i];

                            CardDelegateDto dtd = new CardDelegateDto(card.cardID, i + 1);

                            delegateDto.Add(dtd);

                            leader[i] = card;

                            isAllNull = false;
                        }
                        else
                        {
                            leader[i] = null;
                        }
                    }

                    if (GameStorage.MyCardStorage.GetRhythmLeaderCardCount() == 0 && isAllNull)
                    {
                        return;
                    }

                    CardDelegateListDto listDto = new CardDelegateListDto(delegateDto.ToArray());

                    var networkManager = GameScene.Instance.NetworkManager;

                    CardDelegateListDto dtoList = listDto;

                    List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
                    for (int i = 0; i < dtoList.list.Length; i++)
                    {
                        CodeIndexDto valueDto = new CodeIndexDto(dtoList.list[i].code, dtoList.list[i].index);
                        valueDtoList.Add(valueDto);
                    }
                    SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.RHYTHM_CARD_DECK, EquipKind.SON_CARD, valueDtoList.ToArray());

                    RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    LoadingIndicator.Show();
                    networkManager.Equip(requestDto, (response) =>
                    {
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            LoadingIndicator.Hide();

                            GameStorage.MyCardStorage.SetRhythmLeaderCard(leader);

                            Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);
                            
                            this.myCardView.MyCardRhythmDeckView.MyCardRhythmDeckNormalView.Refresh(this.GetRhythmLeaderCardParam());
                        }
                        else
                        {
                            LoadingIndicator.Hide();
                            // 예외 처리 필요. 
                            // 팝업을 띄우던가
                        }
                    });
                }
            });
        }
        

        void OnNormalDeckCard(GameObject go)
        {
            int index = int.Parse(go.name);

            switch ((STATE)this.State)
            {
                case STATE.Deck:

                    this.SetMyCardSceneSelectedCard(GameStorage.MyCardStorage.LeaderCards[index - 1]);

                    if (selectedCard.grade == CardGradeType.None)
                    {
                        return;
                    }

                    this.myCardView.MyCardMainView.gameObject.SetActive(false);
                    this.myCardView.MyCardSelectView.gameObject.SetActive(true);
                    this.myCardView.MyCardCardBookView.gameObject.SetActive(false);
                    this.myCardView.MyCardDeckView.gameObject.SetActive(false);
                    this.myCardView.MyCardRhythmDeckView.gameObject.SetActive(false);

                    DotController.RemoveCard(this.selectedCard.cardID);
                    previousState = STATE.Deck;
                    this.StateChange(STATE.SelectCard);

                    break;
            }
        }
        
        public void OnEmpty(GameObject go)
        {
            MyCardSelectPopup.Params param = new MyCardSelectPopup.Params();

            param.Code = 113;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

            param.type = MyCardSelectPopup.PopupType.Decoration;
            param.decoCard = this.selectedDecoCard;
            
            param.noneText = LocaleController.GetSystemLocale(511);
            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            param.yesBtnLocaleCode = data[1].DesLocale;
            var popup = Popup.Load("MyCardSelectPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    var selectPopup = (MyCardSelectPopup)popup;

                    if (selectPopup.decoCard != null)
                    {
                        MyCardStorage.CardItem card = selectPopup.decoCard;

                        this.selectedDecoCard = card;

                        this.SetMyCardSceneSelectedCard(card);

                        if (this.selectedDecoCard.Raw.parts==null || this.selectedDecoCard.Raw.parts.Length == 0 )
                        {
                            this.myCardView.MyCardMainView.MyCardMainDecorationView.ChangeState(MyCardMainDecorationView.State.SelectCard_Base,this.GetDecorateParam());
                        }
                        else
                        {
                            this.myCardView.MyCardMainView.MyCardMainDecorationView.ChangeState(MyCardMainDecorationView.State.SelectCard_Other,this.GetDecorateParam());
                        }
                    }
                    else
                    {
                        this.selectedDecoCard = null;
                        
                        this.myCardView.MyCardMainView.MyCardMainDecorationView.ChangeState(MyCardMainDecorationView.State.Init);
                    }

                }
            });
        }
        
        MyCardMainDecorationView.Params GetDecorateParam(bool isPartsRefresh = true)
        {
            MyCardMainDecorationView.Params param = new MyCardMainDecorationView.Params();
            
            param.selectedDecoCard = GetLargeCardParam(this.selectedDecoCard);

            if (this.selectedDecoCard != null)
            {
                param.namePath = TextureController.GetTexturePath(this.selectedDecoCard.CardData.GetArtistInfoSonByArtistCode().GetArtistResourceSonByNameImage());

                param.themeText = LocaleController.GetLocale(this.selectedDecoCard.ThemeData.GetThemeLocaleSonByNameLocle());
                param.memberText = selectedCard.Name;

                param.levelTitle = "LV.";
                param.levelText = string.Format("{0}/{1}", this.selectedDecoCard.Level, SBDataSheet.Instance.CardExpSon.Values.Last().CardLv);
                param.levelSection = this.selectedDecoCard.LevelSection;

                // CardExpSon data = new CardExpSon();
                int level = this.selectedDecoCard.Level;

                // 현재 preExp 에 맞는 레벨 데이터 찾기.
                var expData = SBDataSheet.Instance.CardExpSon[this.selectedDecoCard.Level];
                param.gaugeValue = (float)((float)(this.selectedDecoCard.Exp + preExp - expData.CumExp) / (float)expData.NeedExp);


                param.decoTitle = string.Format(LocaleController.GetSystemLocale(605), this.selectedDecoCard.LevelSection);
                param.decoText = this.selectedDecoCard.PartOpenCount.ToString();

                param.scoreModeTitle = LocaleController.GetSystemLocale(154);

                param.bonusTitle = LocaleController.GetSystemLocale(356);
                param.bonusScore = this.selectedDecoCard.DecoScore.ConvertCommaString();

                param.grade = this.selectedDecoCard.grade;

                param.equipPartsCode =
                    (this.selectedCard.Raw.parts != null && this.selectedDecoCard.Raw.parts.Length != 0)
                        ? this.selectedDecoCard.Raw.parts[0].code
                        : 0;
                 
                switch (this.selectedDecoCard.grade)
                {
                    case CardGradeType.None:
                    case CardGradeType.Rank1:
                        param.frameText = LocaleController.GetFrameLocale(4000001);
                        break;
                    case CardGradeType.Rank2:
                        param.frameText = LocaleController.GetFrameLocale(4000002);
                        break;
                    case CardGradeType.Rank3:
                        param.frameText = LocaleController.GetFrameLocale(4000003);
                        break;
                    case CardGradeType.Rank4:
                        param.frameText = LocaleController.GetFrameLocale(4000004);
                        break;
                }
            }
            return param;
        }
        
        void OnNormalDeckAutoEquip(GameObject go)
        {
            if (GameStorage.MyCardStorage.MyCardCount == 0)
            {
                Toast.Active(LocaleController.GetSystemLocale(20), 0.5f);
                return;
            }

            GameStorage.MyCardStorage.PreAutoEuqip();

            if (GameStorage.MyCardStorage.IsSameLeaderCards(1))
            {
                Toast.Active(LocaleController.GetSystemLocale(40712), 0.5f);
                return;
            }

            var networkManager = GameScene.Instance.NetworkManager;

            var delegateList = GameStorage.MyCardStorage.GetCurrnetDelegateListDto();
            List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
            for (int i = 0; i < delegateList.list.Length; i++)
            {
                CodeIndexDto valueDto = new CodeIndexDto(delegateList.list[i].code, delegateList.list[i].index);
                valueDtoList.Add(valueDto);
            }
            SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.NORMAL_CARD_DECK, EquipKind.NORMAL_CARD, valueDtoList.ToArray());

            RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();

            networkManager.Equip(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    LoadingIndicator.Hide();

                    GameStorage.MyCardStorage.AutoEquip();

                    Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);
                    
                    this.myCardView.MyCardDeckView.MyCardDeckNormalView.Refresh(this.GetNormalLeaderCardParam());
                    
                }
                else
                {
                    LoadingIndicator.Hide();
                    // 예외 처리 필요. 
                    // 팝업을 띄우던가
                }
            });
        }

        void OnNormalDeckRelease(GameObject go,bool isRhythm=false)
        {
            if (GameStorage.MyCardStorage.GetLeaderCardCount() == 0)
            {
                return;
            }

            var networkManager = GameScene.Instance.NetworkManager;

            CardDelegateListDto listDto = GameStorage.MyCardStorage.AllReleaseDelegateListDto();

            List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
            for (int i = 0; i < listDto.list.Length; i++)
            {
                CodeIndexDto valueDto = new CodeIndexDto(listDto.list[i].code, listDto.list[i].index);
                valueDtoList.Add(valueDto);
            }
            SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.NORMAL_CARD_DECK, EquipKind.NORMAL_CARD, valueDtoList.ToArray());

            RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();

            networkManager.Equip(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    GameStorage.MyCardStorage.ReleaseAllLeader();
                    LoadingIndicator.Hide();

                    Toast.Active(LocaleController.GetSystemLocale(17), 0.8f);
                    
                    this.myCardView.MyCardDeckView.MyCardDeckNormalView.Refresh(this.GetNormalLeaderCardParam());
                }
                else
                {
                    LoadingIndicator.Hide();
                    // 예외 처리 필요. 
                    // 팝업을 띄우던가
                }
            });
        }
        
        void OnRhythmDeckAutoEquip(GameObject go)
        {
            if (GameStorage.MyCardStorage.MyCardCount == 0)
            {
                Toast.Active(LocaleController.GetSystemLocale(20), 0.5f);
                return;
            }

            GameStorage.MyCardStorage.PreAutoRhythmEquip();

            if (GameStorage.MyCardStorage.IsSameLeaderCards(3))
            {
                Toast.Active(LocaleController.GetSystemLocale(40712), 0.5f);
                return;
            }

            var networkManager = GameScene.Instance.NetworkManager;

            var delegateList = GameStorage.MyCardStorage.GetRhythmCurrentDelegateListDto();
            List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
            for (int i = 0; i < delegateList.list.Length; i++)
            {
                CodeIndexDto valueDto = new CodeIndexDto(delegateList.list[i].code, delegateList.list[i].index);
                valueDtoList.Add(valueDto);
            }
            SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.RHYTHM_CARD_DECK, EquipKind.SON_CARD, valueDtoList.ToArray());

            RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();

            networkManager.Equip(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    LoadingIndicator.Hide();

                    GameStorage.MyCardStorage.AutoRhythmEquip();

                    Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);
                    
                    this.myCardView.MyCardRhythmDeckView.MyCardRhythmDeckNormalView.Refresh(this.GetRhythmLeaderCardParam());
                    
                }
                else
                {
                    LoadingIndicator.Hide();
                    // 예외 처리 필요. 
                    // 팝업을 띄우던가
                }
            });
        }

        void OnRhythmDeckRelease(GameObject go)
        {
            if (GameStorage.MyCardStorage.GetRhythmLeaderCardCount() == 0)
            {
                return;
            }

            var networkManager = GameScene.Instance.NetworkManager;

            CardDelegateListDto listDto = GameStorage.MyCardStorage.AllReleaseRhythmDelegateListDto();

            List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
            for (int i = 0; i < listDto.list.Length; i++)
            {
                CodeIndexDto valueDto = new CodeIndexDto(listDto.list[i].code, listDto.list[i].index);
                valueDtoList.Add(valueDto);
            }
            SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.RHYTHM_CARD_DECK, EquipKind.SON_CARD, valueDtoList.ToArray());

            RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();

            networkManager.Equip(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    GameStorage.MyCardStorage.ReleaseAllRhythmLeader();
                    LoadingIndicator.Hide();

                    Toast.Active(LocaleController.GetSystemLocale(17), 0.8f);
                    
                    this.myCardView.MyCardRhythmDeckView.MyCardRhythmDeckNormalView.Refresh(this.GetRhythmLeaderCardParam());
                }
                else
                {
                    LoadingIndicator.Hide();
                    // 예외 처리 필요. 
                    // 팝업을 띄우던가
                }
            });
        }

        void OnBattleDeckCard(GameObject go)
        {
            int index = int.Parse(go.name);

            switch ((STATE)this.State)
            {
                case STATE.Deck:

                    this.SetMyCardSceneSelectedCard(GameStorage.MyCardStorage.BattleLeaderCards[index - 1]);

                    if (selectedCard.grade == CardGradeType.None)
                    {
                        return;
                    }

                    this.myCardView.MyCardMainView.gameObject.SetActive(false);
                    this.myCardView.MyCardSelectView.gameObject.SetActive(true);
                    this.myCardView.MyCardCardBookView.gameObject.SetActive(false);
                    this.myCardView.MyCardDeckView.gameObject.SetActive(false);
                    this.myCardView.MyCardRhythmDeckView.gameObject.SetActive(false);

                    DotController.RemoveCard(this.selectedCard.cardID);
                    previousState = STATE.Deck;
                    this.StateChange(STATE.SelectCard);

                    break;
            }
        }



        void OnBattleDeckAutoEquip(GameObject go)
        {
            if (GameStorage.MyCardStorage.MyCardCount == 0)
            {
                Toast.Active(LocaleController.GetSystemLocale(20), 0.5f);
                return;
            }

            GameStorage.MyCardStorage.PreAutoBattleEuqip();

            if (GameStorage.MyCardStorage.IsSameLeaderCards(2))
            {
                Toast.Active(LocaleController.GetSystemLocale(40712), 0.5f);
                return;
            }
        
            var networkManager = GameScene.Instance.NetworkManager;

            var delegateList = GameStorage.MyCardStorage.GetCurrnetBattleDelegateListDto();
            List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
            for (int i = 0; i < delegateList.list.Length; i++)
            {
                CodeIndexDto valueDto = new CodeIndexDto(delegateList.list[i].code, delegateList.list[i].index);
                valueDtoList.Add(valueDto);
            }
            SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.SCORE_CARD_DECK, EquipKind.SON_CARD, valueDtoList.ToArray());

            RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();

            networkManager.Equip(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    LoadingIndicator.Hide();

                    GameStorage.MyCardStorage.AutoBattleEquip();

                    Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);

                    this.myCardView.MyCardDeckView.MyCardDeckBattleView.Refresh(this.GetBattleLeaderCardParam());
                }
                else
                {
                    LoadingIndicator.Hide();
                    // 예외 처리 필요. 
                    // 팝업을 띄우던가
                }
            });


            /*GameStorage.MyCardStorage.PreAutoBattleEuqip();

            GameStorage.MyCardStorage.AutoBattleEquip();


            // 임시임.
            string list = string.Empty;

            for (int i = 0; i < GameStorage.MyCardStorage.BattleLeaderCards.Count; i++)
            {
                if (GameStorage.MyCardStorage.BattleLeaderCards[i] != null)
                {
                    if (string.IsNullOrEmpty(list))
                    {
                        list += string.Format("{0}", GameStorage.MyCardStorage.BattleLeaderCards[i].cardID);
                    }
                    else
                    {
                        list += string.Format("&{0}", GameStorage.MyCardStorage.BattleLeaderCards[i].cardID);
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(list))
                    {
                        list += string.Format("{0}", "0");
                    }
                    else
                    {
                        list += string.Format("&{0}", "0");
                    }
                }
            }

            // 임시 여기까지.

            Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);

            this.myCardView.MyCardDeckView.MyCardDeckBattleView.Refresh(this.GetBattleLeaderCardParam());*/

        }

        void OnBattleDeckRelease(GameObject go)
        {
            if (GameStorage.MyCardStorage.GetBattleLeaderCardCount() == 0)
            {
                return;
            }

            var networkManager = GameScene.Instance.NetworkManager;

            CardDelegateListDto listDto = GameStorage.MyCardStorage.AllReleaseBattleDelegateListDto();

            List<CodeIndexDto> valueDtoList = new List<CodeIndexDto>();
            for (int i = 0; i < listDto.list.Length; i++)
            {
                CodeIndexDto valueDto = new CodeIndexDto(listDto.list[i].code, listDto.list[i].index);
                valueDtoList.Add(valueDto);
            }
            SonPlayerEquipDto dto = new SonPlayerEquipDto(true, EquipType.SCORE_CARD_DECK, EquipKind.SON_CARD, valueDtoList.ToArray());

            RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();

            networkManager.Equip(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    GameStorage.MyCardStorage.ReleaseAllBattleLeader();
                    LoadingIndicator.Hide();

                    Toast.Active(LocaleController.GetSystemLocale(17), 0.8f);

                    this.myCardView.MyCardDeckView.MyCardDeckBattleView.Refresh(this.GetBattleLeaderCardParam());
                }
                else
                {
                    LoadingIndicator.Hide();
                    // 예외 처리 필요. 
                    // 팝업을 띄우던가
                }
            });
        }

        void OnBattleDeckBonusScore(GameObject go)
        {
            this.myCardView.MyCardDeckView.MyCardDeckBattleView.ChangeView(MyCardDeckBattleView.ViewState.BonusScore);
        }

        void OnBattleDeckBlockScore(GameObject go)
        {
            this.myCardView.MyCardDeckView.MyCardDeckBattleView.ChangeView(MyCardDeckBattleView.ViewState.BlockScore);
        }

        private int ActiveAutoEquipToast(int equipCount)
        {
            var code = 0;

            if (GameStorage.MyCardStorage.MyCardCount == 0) code = 20;
            else if (equipCount == -1) code = 40712;
            
            return code;
        }


        public void OnMyCardFilter(GameObject go)
        {
            MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();

            param = ViewController.GetMyCardFilterParam(myCardSelectedList);

            var popup = Popup.Load("MyCardFilterPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    var filterPopup = (MyCardFilterPopup)popup;

                    var param = filterPopup.GetParam();

                    GameStorage.MyCardStorage.SetMyCardMainCardResource(ViewController.GetFilterOrderCardItem(true, param.selectedList));
                    //      GameStorage.MyCardStorage.SetMySortCardDataList();
                    myCardSelectedList = param.selectedList;

                    this.myCardView.MyCardMainView.MyCardMainCardView.RefreshFilterIcon(this.CheckMyCardMainFilter());
                    //   ViewController.SetMyCardMainFilterData(param.selectedList);
                    //   GameStorage.MyCardStorage.OnSortMyFilterCard((SortType)GameStorage.MyCardSortType);

                    this.MyCardMainSrollerSetData();
                }
                
                // GoodsView.ShowParam showParam = new GoodsView.ShowParam();
                // showParam.AddShowList(PaymentItem.DecoTicket);
                // showParam.AddShowList(PaymentItem.FreeDiamond);
                // showParam.AddShowList(PaymentItem.Gold);
                // GoodsView.Instance.Show(showParam);
            });
        }

        bool CheckMyCardMainFilter()
        {
            foreach (var list in this.myCardSelectedList)
            {
                if (list.Value.Count > 0)
                {
                    return true;
                }
            }

            return false;
        }

        bool CheckCardBookMainFilter()
        {
            foreach (var list in this.cardBookSelectedList)
            {
                if (list.Value.Count > 0)
                {
                    return true;
                }
            }

            return false;
        }

        bool CheckCardBookThemeFilter()
        {
            foreach (var list in this.themeSelectedList)
            {
                if (list.Value.Count > 0)
                {
                    return true;
                }
            }

            return false;
        }

        string GetSortText(SortType type)
        {
            string sortText = string.Empty;

            switch (type)
            {
                case SortType.Acquired:
                    sortText = LocaleController.GetSystemLocale(172);
                    break;

                case SortType.Update:
                    sortText = LocaleController.GetSystemLocale(173);
                    break;

                case SortType.Grade:
                    sortText = LocaleController.GetSystemLocale(174);
                    break;

                case SortType.Level:
                    sortText = LocaleController.GetSystemLocale(175);
                    break;

                case SortType.BattleModeScore:
                    sortText = LocaleController.GetSystemLocale(176);
                    break;

                case SortType.Complete:
                    sortText = LocaleController.GetSystemLocale(601);
                    break;
            }

            return sortText;
        }

        public void CardBookMainScrollerSetData()
        {
            var cards = GameStorage.MyCardStorage.CardBookMainCardResource;
            this.myCardView.MyCardCardBookView.MyCardCardBookMainView.SetData(cards.Count, (OrderType)GameStorage.MyCardOrderType, (cell, view, cellIndex, dataIndex) =>
            {
                // 해당 리스트, 배열의 아이템 인덱스 값.
                int index = cell.Di + dataIndex;

                return this.GetAllCardParam(index);
            });
        }
        
        public void CardBookThemeScrollerSetData()
        {
            var themeList = GameStorage.ThemeStorage.ThemeSortList;
            this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.SetData(themeList.Count, (OrderType)GameStorage.MyCardThemeOrderType, (cell, cellIndex, dataIndex) =>
            {
                // 해당 리스트, 배열의 아이템 인덱스 값.
                //  int index = cell.Di + dataIndex;
                return this.GetMyCardThemeCellViewParam(dataIndex);
            }, (dataIndex) =>
            {
                return GameStorage.ThemeStorage.ThemeSortList[dataIndex].CardItems.Count;
            });
        }


        public void MyCardMainSrollerSetData()
        {
            var cards = GameStorage.MyCardStorage.MyCardMainCardResource;
            this.myCardView.MyCardMainView.MyCardMainCardView.SetData(cards.Count, (OrderType)GameStorage.MyCardOrderType, (cell, view, cellIndex, dataIndex) =>
            {
                // 해당 리스트, 배열의 아이템 인덱스 값.
                int index = cell.Di + dataIndex;

                return this.GetMyCardParam(index);
            });
        }

        public void OnMyCardOrder(SwitchToggle go)
        {
            GameStorage.MyCardOrderType = (go.ToggleIsOn) ? (int)OrderType.Asc : (int)OrderType.Desc;

            ViewController.GetCardListSorting(GameStorage.MyCardStorage.MyCardMainCardResource, (SortType)GameStorage.MyCardSortType, (OrderType)GameStorage.MyCardOrderType);

            //  GameStorage.MyCardStorage.OnSortMyFilterCard((SortType)GameStorage.MyCardSortType);

            this.MyCardMainSrollerSetData();
        }
        
        void OnDecoItemProbability()
        {
            DecoPackageProbabilityPopup.Params param = new DecoPackageProbabilityPopup.Params();


            param.Code = 64;

            var localeData = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();

            //param.contextLocaleCode = localeData.;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

            int setPercentage = GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.SetProbability;

            param.setProbabilityTitle = LocaleController.GetSystemLocale(603); //string.Format(LocaleController.GetSystemLocale(localeData[0].GetSystemLocaleByDesLocale()), setPercentage);
            param.setProbabilityValue = string.Format("{0}%", setPercentage);//string.Format(LocaleController.GetSystemLocale(localeData[0].GetSystemLocaleByDesLocale()), setPercentage);
            param.setNameText = LocaleController.GetSystemLocale(13202); //LocaleController.GetLocale(GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.GetProductLocaleByNameLocale());
            param.setProbabilityText = LocaleController.GetSystemLocale(localeData[2].GetSystemLocaleByDesLocale());

            //var decoCount = GameStorage.StoreStorage.CardFrameGachaDisplayList.Count;

            var data = SBDataSheet.Instance.GetCardFramePackageSonListByBundle(GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.PackageCode);

            // 가챠 세트 가중치 총합.
            int allProbability = 0;

            List<CardFrameBundleSon> allPartData = new List<CardFrameBundleSon>();

            for (int i = 0; i < data.Count; i++)
            {
                allProbability += data[i].Probability;
                var partData = SBDataSheet.Instance.GetCardFrameBundleSonListByBundle(data[i].FrameSetCode);

                for (int j = 0; j < partData.Count; j++)
                {
                    allPartData.Add(partData[j]);
                }
            }

            param.setItemsParam = new List<PackageSetProbabilityView.Param>();
            for (int i = 0; i < data.Count; i++)
            {
                var frameBundleCode = data[i].GetCardFrameSetSonByFrameSetCode().FrameBundle;

                PackageSetProbabilityView.Param item = new PackageSetProbabilityView.Param();
                item.index = i;
                item.setName = LocaleController.GetLocale(SBDataSheet.Instance.CardFrameLocale[frameBundleCode]);
                item.probability = string.Format("{0:0.##}%", Truncate(((double)setPercentage / (double)allProbability) * (double)data[i].Probability));

                param.setItemsParam.Add(item);
            }


            int randomPercentage = GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.RandomProbability;
            param.partsProbabilityTitle = LocaleController.GetSystemLocale(604);// string.Format(LocaleController.GetSystemLocale(localeData[3].GetSystemLocaleByDesLocale()), randomPercentage);
            param.partsProbabilityValue = string.Format("{0}%", randomPercentage);// string.Format(LocaleController.GetSystemLocale(localeData[3].GetSystemLocaleByDesLocale()), randomPercentage);
            param.partsTypeText = LocaleController.GetSystemLocale(localeData[4].GetSystemLocaleByDesLocale());
            param.partsNameText = LocaleController.GetSystemLocale(localeData[5].GetSystemLocaleByDesLocale());
            param.partsProbabilityText = LocaleController.GetSystemLocale(localeData[6].GetSystemLocaleByDesLocale());

            allPartData.Sort((l, r) =>
            {
                return (SBDataSheet.Instance.CardPartsInfoSon[l.PartsType].OrderIndex > SBDataSheet.Instance.CardPartsInfoSon[r.PartsType].OrderIndex) ? 1 : (SBDataSheet.Instance.CardPartsInfoSon[l.PartsType].OrderIndex < SBDataSheet.Instance.CardPartsInfoSon[r.PartsType].OrderIndex) ? -1 : l.Code.CompareTo(r.Code);
            });

            param.partItemsParam = new List<PackageProbabilityView.Param>();
            for (int i = 0; i < allPartData.Count; i++)
            {
                PackageProbabilityView.Param item = new PackageProbabilityView.Param();
                item.index = i;
                item.partsType = LocaleController.GetLocale(allPartData[i].GetCardPartsInfoSonByPartsType().GetCardProfileLocaleByName());
                item.partsName = LocaleController.GetLocale(allPartData[i].GetCardFramePartsSonByPartsCode().GetCardFrameLocaleByNameLocale());

                int percentage = 0;

                int partCount = 0;
                foreach (CardFramePackageSon package in SBDataSheet.Instance.CardFramePackageSon.Values)
                {
                    if (package.FrameSetCode == allPartData[i].Bundle)
                    {
                        percentage = package.Probability;
                        partCount = SBDataSheet.Instance.GetCardFrameBundleSonListByBundle(package.FrameSetCode).Count;
                        break;
                    }
                }

                item.probability = string.Format("{0:0.##}%", Truncate(((double)randomPercentage / (double)allProbability) * ((double)percentage) / (double)partCount));

                param.partItemsParam.Add(item);
            }

            var popup = Popup.Load("DecoPackageProbabilityPopup", param, (popup, result) =>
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


        private void StateChange(STATE to, MyCardMainView.ViewState From = MyCardMainView.ViewState.MyCard)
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

                    GameStorage.MyCardStorage.CheckFutureCard();

                    ((MyCardView)this.mainSceneView).Refresh();
                    
                    this.StateChange(STATE.Main);

                    break;

                case STATE.Main:
                    DotController.LoadFrame();
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);
                    GameStorage.MyCardStorage.SetMyCardMainCardResource(ViewController.GetFilterOrderCardItem(true, myCardSelectedList));
                    ViewController.GetCardListSorting(GameStorage.MyCardStorage.MyCardMainCardResource, (SortType)GameStorage.MyCardSortType, (OrderType)GameStorage.MyCardOrderType);

                    this.MyCardMainSrollerSetData();

                    var decoCount = GameStorage.StoreStorage.CardFrameGachaDisplayList.Count;
                    this.myCardView.RefreshTop((STATE)this.State);

                    GameScene.Instance.RefreshMenuUI(false);
                    //GameScene.Instance.InActiveGoodsView();

                    if (GameStorage.MyCardForcedView == MyCardMainView.ViewState.Decoration)
                    {
                        this.myCardView.MyCardMainView.ChangeView(MyCardMainView.ViewState.Decoration, true);

                        if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(56))
                        {
                            GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(56, () =>
                            {
                                Debug.Log("56 Video Finished");
                            });
                        }
                        else
                        {

                        }
                        // MoveEffect.MoveYEffect(MoveEffect.MOVETYPE.GOODS, GameScene.Instance.GoodsView.gameObject, 1360.0f, 960f);
                    }
                    else if (GameStorage.MyCardForcedView == MyCardMainView.ViewState.Deck)
                    {
                        this.OnDeck(null);
                    }
                    else
                    {
                        this.myCardView.MyCardMainView.ChangeView(From, true);
                    }
                    break;

                case STATE.SelectCard:
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.GoldDial);

                    this.myCardView.MyCardSelectView.RefreshSelectCard(this.GetSelectCardParam());

                    this.myCardView.MyCardSelectView.MyCardSelectLevelView.Refresh(this.GetMyCardSelectLevelView());
                    this.myCardView.MyCardSelectView.MyCardSelectSkillView.Refresh(this.GetMyCardSelectSkillView());
                    this.myCardView.MyCardSelectView.MyCardSelectRewardView.Refresh(this.GetMyCardSelectRewardView());

                    this.myCardView.MyCardSelectView.MyCardSelectDecorationView.RefreshDecoItemState(!this.selectedCard.CardData.IsFullPartsCard);

                    var count = GameStorage.StoreStorage.CardFrameGachaDisplayList.Count;

                    this.myCardView.MyCardSelectView.MyCardSelectDecorationView.SetData(count, 1030, (cell, dataIndex) =>
                    {
                        return this.GetDecorateSetParam(dataIndex);
                    }, (cell, dataIndex) =>
                    {
                        OnDecoItemProbability();
                    }, (cell, dataIndex) =>
                    {
                        OnDecoItemDetail();
                    }, (dataIndex) =>
                    {
                        selectedDecoPackageIndex = dataIndex;
                    });

                    this.myCardView.RefreshTop((STATE)this.State);
                    GameScene.Instance.RefreshMenuUI(false);

                    if (this.myCardView.MyCardSelectView.CardViewState == MyCardSelectView.CardState.Enable)
                    {
                        this.myCardView.MyCardSelectView.ChangeView(MyCardSelectView.ViewState.LevelUp, true);
                    }
                    else
                    {
                        this.myCardView.MyCardSelectView.ChangeView(MyCardSelectView.ViewState.Skill, true);
                    }

                    if (this.selectedCard.grade > CardGradeType.None)
                    {
                        if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(55))
                        {
                            GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(55, () =>
                            {
                                Debug.Log("55 Video Finished");
                            });
                        }
                        else
                        {

                        }
                    }
                    
                    // MoveEffect.MoveYEffect(MoveEffect.MOVETYPE.GOODS, GameScene.Instance.GoodsView.gameObject, 1360.0f, 960f);
                    // GameScene.Instance.InActiveGoodsView();
                    break;



                case STATE.CardBook:

                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);

                    GameStorage.MyCardStorage.SetCardBookMainCardResource(ViewController.GetFilterOrderCardItem(false, cardBookSelectedList));
                    ViewController.GetCardListSorting(GameStorage.MyCardStorage.CardBookMainCardResource, (SortType)GameStorage.MyCardSortType, (OrderType)GameStorage.MyCardOrderType);
                    var cards = GameStorage.MyCardStorage.CardBookMainCardResource;

                    string countText = string.Format("{0}/{1}", GameStorage.MyCardStorage.MyCardCount, GameStorage.MyCardStorage.AllCardCount);
                    this.myCardView.MyCardCardBookView.MyCardCardBookMainView.RefreshAllCount(countText);
                    this.CardBookMainScrollerSetData();
                    //  this.myCardView.MyCardMainView.MyCardMainDecorationView.OnRefresh(this.GetDecorateParam());
                    //   this.RefreshFrameGachaValue();


                    //     var cardResources = GameStorage.MyCardStorage.CardResources;

                    string themeCountText = string.Format("{0}/{1}", GameStorage.ThemeStorage.ThemeAchieveCount, GameStorage.ThemeStorage.ThemeCount);
                    this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.RefreshAllCount(themeCountText);
                    GameStorage.ThemeStorage.SetSortThemeList(ViewController.GetFilterOrderThemeItem(this.themeSelectedList));
                    this.CardBookThemeScrollerSetData();
                    /*this.myCardView.MyCardCardBookView.MyCardCardBookThemeView.SetData(count, (OrderType)GameStorage.MyCardOrderType, (cell, view, cellIndex, dataIndex) =>
                    {
                        // 해당 리스트, 배열의 아이템 인덱스 값.
                        int index = cell.Di + dataIndex;

                        return this.GetAllCardParam(index);
                    });*/

                    this.myCardView.RefreshTop((STATE)this.State);

                    this.myCardView.MyCardCardBookView.ChangeView(MyCardCardBookView.ViewState.CardBook, true);

                    //   GameScene.Instance.RefreshMenuUI(false);
                    // GameScene.Instance.InActiveGoodsView();

                    break;


                case STATE.Deck:

                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);

                    this.myCardView.MyCardDeckView.MyCardDeckNormalView.Refresh(GetNormalLeaderCardParam());
                    this.myCardView.MyCardDeckView.MyCardDeckBattleView.Refresh(GetBattleLeaderCardParam());

                 //   this.myCardView.MyCardDeckView.ChangeView(MyCardDeckView.ViewState.Normal, true);
                    

                    this.myCardView.RefreshTop((STATE)this.State);

                    if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(57))
                    {
                        GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(57, () =>
                        {
                            Debug.Log("57 Video Finished");
                        });
                    }
                    else
                    {

                    }

                    //GameScene.Instance.InActiveGoodsView();

                    CoroutineTaskManager.AddTask(this.PlayTutorial(0.2f, 8));
                    break;
                
                case STATE.RhythmDeck:

                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);

                    this.myCardView.MyCardRhythmDeckView.MyCardRhythmDeckNormalView.Refresh(GetRhythmLeaderCardParam());

                    this.myCardView.RefreshTop((STATE)this.State);

                    if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(57))
                    {
                        GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(57, () =>
                        {
                            Debug.Log("57 Video Finished");
                        });
                    }
                    break;
            }
        }
        
        IEnumerator PlayTutorial(float waitSec, int tutorialCode)
        {
            yield return new WaitForSeconds(waitSec);
            GameScene.Instance.TutorialManager.PlayTutorial(tutorialCode);
        }

        MyCardDeckNormalView.Param GetNormalLeaderCardParam()
        {
            MyCardDeckNormalView.Param param = new MyCardDeckNormalView.Param();

            List<MyCardMainLeaderView.Param> cardParams = new List<MyCardMainLeaderView.Param>();
            for (int i = 0; i < 3; i++)
            {
                MyCardMainLeaderView.Param leader = new MyCardMainLeaderView.Param();

                var cards = GameStorage.MyCardStorage.LeaderCards;

                if (i < cards.Count)
                {
                    if (cards[i] != null)
                    {
                        leader.isEquip = true;
                        leader.grade = cards[i].grade;
                        leader.cardParam = this.GetSmallCardParam(cards[i]);
                        leader.skillIcon = cards[i].GetSkillIconPath(cards[i].grade);
                        leader.level = string.Format("{0}/{1}", cards[i].Level, SBDataSheet.Instance.CardExpSon.Values.Last().CardLv);
                    }
                    else
                    {
                        leader.isEquip = false;
                    }
                }
                else
                {
                    leader.isEquip = false;
                }

                cardParams.Add(leader);
            }

            param.items = cardParams;


            return param;
        }

        MyCardDeckBattleView.Param GetBattleLeaderCardParam()
        {
            MyCardDeckBattleView.Param param = new MyCardDeckBattleView.Param();

            List<MyCardMainLeaderView.Param> cardParams = new List<MyCardMainLeaderView.Param>();
            
            // 8바꿔야함.
            for (int i = 0; i < 6; i++)
            {
                MyCardMainLeaderView.Param leader = new MyCardMainLeaderView.Param();

                var cards = GameStorage.MyCardStorage.BattleLeaderCards;

                leader.index = (i + 1).ToString();

                if (i < cards.Count)
                {
                    if (cards[i] != null)
                    {
                        leader.isEquip = true;
                        leader.grade = cards[i].grade;
                        leader.cardParam = this.GetSmallCardParam(cards[i]);
                        leader.skillIcon = cards[i].GetSkillIconPath(cards[i].grade);
                        leader.level = string.Format("{0}/{1}", cards[i].Level, SBDataSheet.Instance.CardExpSon.Values.Last().CardLv);                        
                    }
                    else
                    {
                        leader.isEquip = false;
                    }
                }
                else
                {
                    leader.isEquip = false;
                }

                cardParams.Add(leader);
            }

            param.items = cardParams;


            param.scoreModeTitle = LocaleController.GetSystemLocale(154);
            param.blockScoreTitle = LocaleController.GetSystemLocale(155);

            var totalDecoScore = GameStorage.MyCardStorage.BattleLeaderCardTotalDecoScore;

            param.cardDecoTitle = LocaleController.GetSystemLocale(157);
            param.cardDecoScore = totalDecoScore.ConvertCommaString();

            param.themeTitle = LocaleController.GetSystemLocale(156);

            var totalThemeScore = GameStorage.MyCardStorage.BattleLeaderCardTotalThemeScore;

            param.themeScore = totalThemeScore.ConvertCommaString();

            param.totalTitle = LocaleController.GetSystemLocale(158);
            param.totalScore = (totalDecoScore + totalThemeScore).ConvertCommaString();

            var totalLevelScore = GameStorage.MyCardStorage.BattleLeaderCardTotalLevelScore;            

            param.levelUpScoreTitle = LocaleController.GetSystemLocale(351);
            param.levelUpScore = totalLevelScore.ConvertCommaString(1);

            var totalrate = GameStorage.MyCardStorage.BattleLeaderCardTotalRate;
            param.levelUpScoreRate = totalrate.ToString();

            return param;
        }

        MyCardRhythmDeckNormalView.Param GetRhythmLeaderCardParam()
        {
            MyCardRhythmDeckNormalView.Param param = new MyCardRhythmDeckNormalView.Param();

            List<MyCardMainLeaderView.Param> cardParams = new List<MyCardMainLeaderView.Param>();
            for (int i = 0; i < 6; i++)
            {
                MyCardMainLeaderView.Param leader = new MyCardMainLeaderView.Param();

                var cards = GameStorage.MyCardStorage.RhythmLeaderCards;
                
                leader.index = (i + 1).ToString();

                if (i < cards.Count)
                {
                    if (cards[i] != null)
                    {
                        leader.isEquip = true;
                        leader.grade = cards[i].grade;
                        leader.cardParam = this.GetSmallCardParam(cards[i]);
                        //leader.skillIcon = cards[i].GetSkillIconPath(cards[i].grade);
                        leader.level = string.Format("<color=#FCFF1F>{0}</color>/{1}", cards[i].Level, SBDataSheet.Instance.CardExpSon.Values.Last().CardLv);
                    }
                    else
                    {
                        leader.isEquip = false;
                    }
                }
                else
                {
                    leader.isEquip = false;
                }

                cardParams.Add(leader);
            }

            param.items = cardParams;
            
            param.shieldText = LocaleController.GetSystemLocale(40103);
            param.criticalText = LocaleController.GetSystemLocale(40105);
            param.noteLevelText = LocaleController.GetSystemLocale(40107);
            
            var lifeDecrease = GameStorage.MyCardStorage.RhythmLeaderCardsLifeDecreasePercent;
            var decreaseScoreLocale = LocaleController.GetSystemLocale(40104);
            param.shieldScoreText = decreaseScoreLocale.Replace("{s}", lifeDecrease.ToString());

            var cardCritical = GameStorage.MyCardStorage.RhythmLeaderCardsAllCriticalPercent;
            var plusScoreLocale = LocaleController.GetSystemLocale(40106);
            param.criticalScoreText = plusScoreLocale.Replace("{c}", cardCritical.ToString());

            var cardBonus = GameStorage.MyCardStorage.RhythmLeaderCardsAllBonusScore;
            var totalLevelLocale = LocaleController.GetSystemLocale(40108);
            param.noteLevelScoreText = totalLevelLocale.Replace("{v}", cardBonus.ToString());
            
            return param;
        }
        
        MyCardSelectView.Params GetSelectCardParam()
        {
            MyCardSelectView.Params param = new MyCardSelectView.Params();

            var dataList = SBDataSheet.Instance.CardExpSon.Values.ToList();
            CardExpSon data = new CardExpSon();
            int level = this.selectedCard.Level;
            if (this.selectedCard != null)
            {
                //  var dic = SBDataSheet.Instance.CardExpSon.Values;

                // 현재 preExp 에 맞는 레벨 데이터 찾기.


                for (int i = 1; i < dataList.Count; i++)
                {
                    if (this.selectedCard.Exp + preExp < dataList[i].CumExp)
                    {
                        // 현재 카드 레벨.
                        data = dataList[i - 1];
                        level = dataList[i - 1].CardLv;
                        break;
                    }
                }

                if (this.selectedCard.Exp + preExp >= SBDataSheet.Instance.CardExpSon.Values.Last().CumExp)
                {
                    isMaxExp = true;
                }
                else
                {
                    isMaxExp = false;
                }

                float maxValue = data.NeedExp;

                if (preExp > 0)
                {
                    param.exp = string.Format("<color=#51FDFF>{0}/{1}</color>", (this.selectedCard.Exp + preExp - data.CumExp).ConvertCommaString(), maxValue.ConvertCommaString());
                }
                else
                {
                    param.exp = string.Format("<color=#FFFFFF>{0}/{1}</color>", (this.selectedCard.Exp + preExp - data.CumExp).ConvertCommaString(), maxValue.ConvertCommaString());
                }
                param.gaugeValue = (float)((float)(this.selectedCard.Exp + preExp - data.CumExp) / maxValue);

                if (isMaxExp)
                {
                    level = dataList.Last().CardLv;
                    param.exp = string.Format("MAX");
                    param.gaugeValue = 1.0f;
                }

                /*for (int i = 0; i < dataList.Count; i++)
                {
                    if (this.selectedCard.Exp + preExp < dataList[i].CumExp)
                    {
                        level = i + 1;
                        break;
                    }
                }

                float value = (level == 1) ? this.selectedCard.Exp + preExp : this.selectedCard.Exp + preExp - dataList[level - 2].CumExp;

                param.exp = string.Format("{0}/{1}", value.ConvertCommaString(), (level == 1) ? dataList[level - 1].CumExp : dataList[level - 1].CumExp - dataList[level - 2].CumExp);
                param.gaugeValue = (float)((float)value / (float)((level == 1) ? dataList[level - 1].CumExp : dataList[level - 1].CumExp - dataList[level - 2].CumExp));
                */


                /*    if (level == 1)
                {
                    float maxValue = dataList.Find(x => x.CardLv == (level)).NeedExp;
                    float value = this.selectedCard.Exp + preExp;
                    param.exp = string.Format("{0}/{1}", value, maxValue);
                    param.gaugeValue = (float)(value / maxValue);
                }
                else
                {
                    float maxValue = dataList.Find(x => x.CardLv == (level + 1)).NeedExp;
                    SBDebug.Log("value = " +( this.selectedCard.Exp + preExp - dataList.Find(x => x.CardLv == (level - 1)).NeedExp).ToString());
                    SBDebug.Log("maxValue = " + maxValue.ToString());

                    param.exp = string.Format("{0}/{1}", this.selectedCard.Exp + preExp - dataList.Find(x => x.CardLv == (level - 1)).NeedExp, maxValue);
                    param.gaugeValue = (float)((this.selectedCard.Exp + preExp - dataList.Find(x => x.CardLv == (level - 1)).NeedExp) / maxValue);

                }*/

                param.isUesExp = false;
                for (int i = 0; i < useLevelItem.Count; i++)
                {
                    if (useLevelItem[i].count > 0)
                    {
                        param.isUesExp = true;
                        break;
                    }
                }

                //   param.level = level.ToString();
                ////////////////////////////
                param.grade = this.selectedCard.grade;

                param.isFullPartsCard = this.selectedCard.CardData.IsFullPartsCard;
                param.isVoice = this.selectedCard.CardData.CardVoiceUse;

                param.levelSection = this.selectedCard.LevelSection;
                param.levelUplevelSection = this.selectedCard.LevelUpLevelSection(level);

                int itemCount = GameStorage.PlayerStorage.GetPlayerItemCount(this.selectedCard.CardData.StarUpItem);
                param.isAvaliableGradeUp = (int)this.selectedCard.grade < GameStorage.MyCardStorage.GradeMaxValue && 
                                           (itemCount >= this.selectedCard.GetGradeStarUpItemCnt(this.selectedCard.grade));

                param.artistNamePath = TextureController.GetTexturePath(this.selectedCard.CardData.GetArtistInfoSonByArtistCode().GetArtistResourceSonByNameImage());

                param.cardParam = GetLargeCardParam(this.selectedCard);

                param.themeText = LocaleController.GetLocale(this.selectedCard.ThemeData.GetThemeLocaleSonByNameLocle());
                param.artistText = LocaleController.GetLocale(this.selectedCard.ArtistData.GetArtistLocaleSonByNameLocle());

                param.levelTitle = "LV.";
                param.levelText = (!param.isUesExp) ? string.Format("<color=#FFFFFF>{0}</color>/{1}", level, SBDataSheet.Instance.CardExpSon.Values.Last().CardLv) :
                                                                        string.Format("<color=#51FDFF>{0}</color>/{1}", level, SBDataSheet.Instance.CardExpSon.Values.Last().CardLv);

                param.levelSectionText = (this.selectedCard.LevelUpLevelSection(level) <= this.selectedCard.LevelSection) ? string.Format(LocaleController.GetSystemLocale(600), this.selectedCard.LevelSection) : string.Format("<color=#E89B15>"+ LocaleController.GetSystemLocale(600) + "</color>", this.selectedCard.LevelUpLevelSection(level));

                param.isGradeUpPlus = (int)this.selectedCard.grade < GameStorage.MyCardStorage.MaxRankCount;

                param.scoreModeTitle = LocaleController.GetSystemLocale(350);
                param.levelScoreTitle = LocaleController.GetSystemLocale(351);
                param.lvScoreRate = string.Format(LocaleController.GetSystemLocale(40804), selectedCard.LvScoreRate);
                param.levelScore = (!param.isUesExp) ? string.Format("+{0}", this.selectedCard.LevelUpBlockRemoveScore(level).ConvertCommaString()) :
                                                                          string.Format("<color=#51FDFF>+{0}</color>", this.selectedCard.LevelUpBlockRemoveScore(level).ConvertCommaString());
                param.gradeValueTitle = string.Format(LocaleController.GetSystemLocale(352), (int)this.selectedCard.grade);
                param.gradeValue = string.Format("X{0}", this.selectedCard.GradeRatio.ConvertCommaString(1));

                param.totalTitle = LocaleController.GetSystemLocale(353);
                param.totalScore = (!param.isUesExp) ? string.Format("+{0}</color>", ((double)this.selectedCard.LevelUpBlockRemoveScore(level) * this.selectedCard.GradeRatio).ConvertCommaString(1)) :
                                                                          string.Format("<color=#51FDFF>+{0}</color>", ((double)this.selectedCard.LevelUpBlockRemoveScore(level) * this.selectedCard.GradeRatio).ConvertCommaString(1));



                param.scoreModeBonusTitle = LocaleController.GetSystemLocale(355);
                param.decoBonusTitle = LocaleController.GetSystemLocale(356);
                param.decoBonusScore = this.selectedCard.DecoScore.ConvertCommaString();

                param.gaugeParam = new ExpGaugeView.Params();

                param.upgradeText = LocaleController.GetSystemLocale(48);
                param.upgradeRewardText = LocaleController.GetSystemLocale(49);

                param.decoButtonText = LocaleController.GetSystemLocale(55);
                param.equipButtonText = LocaleController.GetSystemLocale(56);
                param.releaseButtonText = LocaleController.GetSystemLocale(57);
                
                param.puzzleTapText = LocaleController.GetSystemLocale(40600);
                param.rhythmTapText = LocaleController.GetSystemLocale(40601);
                
                if (this.selectedCard.grade != CardGradeType.None)
                {
                    var shieldPercent = this.selectedCard.GetShieldRatio();
                    param.shieldText = LocaleController.GetSystemLocale(40103);
                
                    var shield = LocaleController.GetSystemLocale(40104);
                    param.shieldScoreText = shield.Replace("{s}", shieldPercent.ToString());

                    var levelPerNoteScore = this.selectedCard.GetLevelNoteScore(level);
                    var levelPerNoteScoreStr = string.Format("<color=#51FDFF>+{0}</color>", levelPerNoteScore.ToString());
                    
                    param.noteLevelText = LocaleController.GetSystemLocale(40107);
                
                    var noteScore = LocaleController.GetSystemLocale(40108);
                    param.noteLevelScoreText = (!param.isUesExp)
                        ? noteScore.Replace("{v}", levelPerNoteScore.ToString())
                        : noteScore.Replace("{v}", levelPerNoteScoreStr.ToString());
                    
                    
                    // param.gradeText = this.selectedCard.GradeText;

                    /*int currentExp = this.selectedCard.Exp;
                    int maxExp = 0;// SBDataSheet.Instance.CardGradeSon[(int)this.selectedCard.grade].;

                    if (this.selectedCard.grade == GameStorage.MyCardStorage.HighestGrade)
                    {
                        param.gaugeParam.status = ExpGaugeView.ExpStatus.Max;
                    }
                    else if (currentExp >= maxExp)
                    {
                        param.gaugeParam.status = ExpGaugeView.ExpStatus.Over;
                    }
                    else
                    {
                        param.gaugeParam.status = ExpGaugeView.ExpStatus.Basic;
                    }

                    param.gaugeParam.expString = string.Format("{0}/{1}", currentExp, maxExp);
                    param.gaugeParam.expFillValue = (float)currentExp / (float)maxExp;*/
                }
                else
                {
                    param.gradeText = string.Empty;
                }

                param.skillParams = new List<MyCardSkillView.Param>();

                /* for (int i = 0; i < SBDataSheet.Instance.CardGradeSon.Values.Count; i++)
                 {
                     MyCardSkillView.Param skillParam = new MyCardSkillView.Param();

                     skillParam.skillPath = this.selectedCard.GetSkillIconPath((CardGradeType)(i + 1));
                     skillParam.skillDesc = this.selectedCard.GetSkillLocale((CardGradeType)(i + 1));

                     if (i < (int)this.selectedCard.grade - 1)
                     {
                         skillParam.skillState = MyCardSkillView.SkillState.Previous;
                         skillParam.skillTitle = LocaleController.GetSystemLocale(75); // "이전 등급 스킬";
                    //     skillParam.rewardTitle = LocaleController.GetSystemLocale(76); //  "이전 등급 보상";
                     }
                     else if (i == (int)this.selectedCard.grade - 1)
                     {
                         skillParam.skillState = MyCardSkillView.SkillState.Current;
                         skillParam.skillTitle = LocaleController.GetSystemLocale(50);
                  //       skillParam.rewardTitle = LocaleController.GetSystemLocale(51);
                     }
                     else
                     {
                         skillParam.skillState = MyCardSkillView.SkillState.Next;
                         skillParam.skillTitle = LocaleController.GetSystemLocale(52);
                     //    skillParam.rewardTitle = LocaleController.GetSystemLocale(53);
                     }

                    skillParam.rewardPath = this.selectedCard.GetSkillRewardPath((CardGradeType)(i + 1));
                     skillParam.rewardType = this.selectedCard.GetSkillRewardLocale((CardGradeType)(i + 1));
                     skillParam.rewardValue = this.selectedCard.GetSkillRewardValue((CardGradeType)(i + 1)).ConvertCommaString();

                     if (i > (int)this.selectedCard.grade - 1)
                     {
                         skillParam.rewardState = MyCardSkillView.RewardState.Next;
                     }
                     else
                     {
                         if (this.selectedCard.CheckSkillRewardState((CardGradeType)(i + 1)))
                         {
                             skillParam.rewardState = MyCardSkillView.RewardState.Received;
                         }
                         else
                         {
                             skillParam.rewardState = MyCardSkillView.RewardState.Receiveable;
                         }
                     }

                     ///skillParam.rewardText = LocaleController.GetSystemLocale(54);
                    // param.skillParams.Add(skillParam);
                 }*/

                bool isEquip = false;
                for (int i = 0; i < GameStorage.MyCardStorage.LeaderCards.Count; i++)
                {
                    if (GameStorage.MyCardStorage.LeaderCards[i] == this.selectedCard)
                    {
                        isEquip = true;
                    }
                }

                //   param.isRedDot = GameStorage.StoreStorage.IsFrameGachaRedDot();

                param.isEquip = isEquip;

                param.isAllEquip = () =>
                {
                    return GameStorage.MyCardStorage.IsAllEquip();
                };



                if (this.selectedCard.grade == CardGradeType.None)
                {
                    param.cardState = MyCardSelectView.CardState.Disable;
                }
                else
                {
                    param.cardState = MyCardSelectView.CardState.Enable;
                }

            }

            return param;
        }

        MyCardRowCellView.Params GetMyCardParam(int dataIndex)
        {
            MyCardRowCellView.Params param = new MyCardRowCellView.Params();

            var Cards = GameStorage.MyCardStorage.MyCardMainCardResource;

            if (dataIndex >= Cards.Count)
            {
                param.cardParam = null;
            }
            else
            {
                CardSmallView.Params card = ViewController.GetSmallCardView(Cards[dataIndex]);

                param.grade = Cards[dataIndex].grade;

                param.cardParam = card;

                param.infoType = MyCardRowCellView.InfoType.Level;

                param.levelText = string.Format("{0}/{1}", Cards[dataIndex].Level, SBDataSheet.Instance.CardExpSon.Values.Last().CardLv);

                param.isNew = Cards[dataIndex].IsRedDot;

                int itemCount = GameStorage.PlayerStorage.GetPlayerItemCount(Cards[dataIndex].CardData.StarUpItem);

                param.isRed = (int)Cards[dataIndex].grade < GameStorage.MyCardStorage.GradeMaxValue && 
                              (itemCount >= Cards[dataIndex].GetGradeStarUpItemCnt(Cards[dataIndex].grade));
                
                /*param.expParam = new ExpGaugeView.Params();

                int currentExp = Cards[dataIndex].Exp;
                int maxExp = SBDataSheet.Instance.CardGrade[(int)Cards[dataIndex].grade].NeedExp;

                // 임의로 골드 설정. GameConfig 같은곳에서 가져와야함.
                if (Cards[dataIndex].grade == GameStorage.MyCardStorage.HighestGrade)
                {
                    param.expParam.status = ExpGaugeView.ExpStatus.Max;
                }
                else if (currentExp >= maxExp)
                {
                    param.expParam.status = ExpGaugeView.ExpStatus.Over;
                }
                else
                {
                    param.expParam.status = ExpGaugeView.ExpStatus.Basic;
                }

                param.expParam.expString = string.Format("{0}/{1}", currentExp, maxExp);
                param.expParam.expFillValue = (float)currentExp / (float)maxExp;

                param.isRedDot = Cards[dataIndex].IsRedDot;

                switch ((STATE)this.State)
                {
                    case STATE.Main:
                        param.showSkillIcon = false;
                        param.isEquip = false;
                        break;
                }*/

            }

            return param;
        }
        
        MyCardRowCellView.Params GetAllCardParam(int dataIndex)
        {
            MyCardRowCellView.Params param = new MyCardRowCellView.Params();

            var Cards = GameStorage.MyCardStorage.CardBookMainCardResource;

            if (dataIndex >= Cards.Count)
            {
                param.cardParam = null;
            }
            else
            {
                CardSmallView.Params card = ViewController.GetSmallCardView(Cards[dataIndex]);

                param.grade = Cards[dataIndex].grade;

                param.cardParam = card;

                param.nameText = Cards[dataIndex].CardName; // "에이티즈 종호";
                param.infoType = MyCardRowCellView.InfoType.Name;

                if (Cards[dataIndex].grade == CardGradeType.None)
                {
                    // param.notText = LocaleController.GetSystemLocale(47);
                }
                else
                {

                    /* param.expParam = new ExpGaugeView.Params();

                     int currentExp = Cards[dataIndex].Exp;
                     int maxExp = SBDataSheet.Instance.CardGrade[(int)Cards[dataIndex].grade].NeedExp;

                     // 임의로 골드 설정. GameConfig 같은곳에서 가져와야함.
                     if (Cards[dataIndex].grade == GameStorage.MyCardStorage.HighestGrade)
                     {
                         param.expParam.status = ExpGaugeView.ExpStatus.Max;
                     }
                     else if (currentExp >= maxExp)
                     {
                         param.expParam.status = ExpGaugeView.ExpStatus.Over;
                     }
                     else
                     {
                         param.expParam.status = ExpGaugeView.ExpStatus.Basic;
                     }

                     param.expParam.expString = string.Format("{0}/{1}", currentExp, maxExp);
                     param.expParam.expFillValue = (float)currentExp / (float)maxExp;

                     param.isRedDot = Cards[dataIndex].IsRedDot;

                     switch ((STATE)this.State)
                     {
                         case STATE.Main:
                             param.showSkillIcon = false;
                             param.isEquip = false;
                             break;
                     }*/
                }
            }

            return param;
        }

        MyCardThemeCellView.Params GetMyCardThemeCellViewParam(int dataIndex)
        {
            MyCardThemeCellView.Params param = new MyCardThemeCellView.Params();

            param.themeTitle = LocaleController.GetLocale(GameStorage.ThemeStorage.ThemeSortList[dataIndex].ThemeData.GetThemeLocaleSonByNameLocle());
            param.themeInfoSon = GameStorage.ThemeStorage.ThemeSortList[dataIndex].ThemeData;
            
            if (GameStorage.ThemeStorage.ThemeSortList[dataIndex].ThemeData.RewardBool)
            {
                // 보상 여부에 따른 추가 코드 필요.
                if (GameStorage.ThemeStorage.ThemeSortList[dataIndex].IsAchieve)
                {
                    if (GameStorage.ThemeStorage.ThemeSortList[dataIndex].isRewardReceived)
                    {
                        param.state = MyCardThemeCellView.RewardState.Received;
                    }
                    else
                    {
                        param.state = MyCardThemeCellView.RewardState.Avaliable;
                    }
                }
                else
                {
                    param.state = MyCardThemeCellView.RewardState.NotAvaliable;
                }
            }
            else
            {
                param.state = MyCardThemeCellView.RewardState.None;
            }

            param.items = new List<MyCardRowCellView.Params>();

            for (int i = 0; i < GameStorage.ThemeStorage.ThemeSortList[dataIndex].CardItems.Count; i++)
            {
                MyCardRowCellView.Params itemParam = GetCardBookThemeCardParam(dataIndex, i);
                param.items.Add(itemParam);
            }

            return param;
        }

        MyCardRowCellView.Params GetCardBookThemeCardParam(int themeIndex, int cardIndex)
        {
            MyCardRowCellView.Params param = new MyCardRowCellView.Params();

            var cards = GameStorage.ThemeStorage.ThemeSortList[themeIndex].CardItems;
            var card = GameStorage.ThemeStorage.ThemeSortList[themeIndex].CardItems[cardIndex];

            if (cardIndex >= cards.Count)
            {
                param.cardParam = null;
            }
            else
            {
                CardSmallView.Params cardParam = ViewController.GetSmallCardView(cards[cardIndex]);

                param.grade = cards[cardIndex].grade;

                param.cardParam = cardParam;

                // param.nameText = cards[cardIndex].CardName; // "에이티즈 종호";
                param.infoType = MyCardRowCellView.InfoType.None;
            }

            /*
            var Cards = GameStorage.MyCardStorage.CardBookMainCardResource;

            if (dataIndex >= Cards.Count)
            {
                param.cardParam = null;
            }
            else
            {
                CardSmallView.Params card = ViewController.GetSmallCardView(Cards[dataIndex]);

                param.grade = Cards[dataIndex].grade;

                param.cardParam = card;

                param.nameText = Cards[dataIndex].CardName; // "에이티즈 종호";
                param.infoType = MyCardRowCellView.InfoType.Name;

                if (Cards[dataIndex].grade == CardGradeType.None)
                {
                    // param.notText = LocaleController.GetSystemLocale(47);
                }
                else
                {


                }
            }*/

            return param;
        }
        
        PackageScrollCellView.Params GetDecorateSetParam(int dataIndex)
        {
            PackageScrollCellView.Params param = new PackageScrollCellView.Params();

            var data = GameStorage.StoreStorage.CardFrameGachaDisplayList[dataIndex];

            param.background = data.ProductMainImagePath;
            param.isSelected = () =>
            {
                return (dataIndex == selectedDecoPackageIndex);
            };
            param.isRedDot = data.IsRedDot;

            param.endTime = data.SellEndAt;
            param.timeFunc = () => { return SBTime.Instance.ServerTime; };

            param.probabilityText = LocaleController.GetSystemLocale(13207);
            param.detailText = LocaleController.GetSystemLocale(611);
            return param;
        }
        CardSmallView.Params GetSmallCardParam(MyCardStorage.CardItem card)
        {
            CardSmallView.Params param = new CardSmallView.Params();

            if (card != null)
                param = ViewController.GetSmallCardView(card);

            return param;
        }
        
        CardLargeView.Params GetLargeCardParam(MyCardStorage.CardItem card)
        {
            CardLargeView.Params param = new CardLargeView.Params();

            if (card != null)
            {
                param = ViewController.GetLargeCardView(card);

                return param;
            }
            else
            {
                return null;
            }

        }
        
        void OnDecoItemDetail()
        {
            DecoPackageInfoPopup.Params param = this.GetDecoPackageInfo();

            param.Code = 63;

            var popup = Popup.Load("DecoPackageInfoPopup", param, (popup, result) =>
            {
                this.selectedDecoPackageItem = 0;

                if (result.isOnOk)
                {

                }                
            }, (pop) =>
            {

                DecoPackageInfoPopup popup = pop as DecoPackageInfoPopup;

                popup.BindEvent(DecoPackageInfoPopup.EVENT.Left, (e, arg) => { this.OnClickDecoLeft(popup); });
                popup.BindEvent(DecoPackageInfoPopup.EVENT.Right, (e, arg) => { this.OnClickDecoRight(popup); });

            });
        }

        void OnClickDecoLeft(DecoPackageInfoPopup popup)
        {
            selectedDecoPackageItem = selectedDecoPackageItem - 1;
            popup.OnRefresh(GetDecoPackageInfo());
        }

        void OnClickDecoRight(DecoPackageInfoPopup popup)
        {
            selectedDecoPackageItem = selectedDecoPackageItem + 1;
            popup.OnRefresh(GetDecoPackageInfo());
        }

        DecoPackageInfoPopup.Params GetDecoPackageInfo()
        {

            var data = SBDataSheet.Instance.GetCardFramePackageSonListByBundle(GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.PackageCode);

            DecoPackageInfoPopup.Params param = new DecoPackageInfoPopup.Params();

            param.Code = 63;

            int allCount = data.Count;

            param.card = new CardLargeView.Params();

            var frameBundleCode = data[selectedDecoPackageItem].GetCardFrameSetSonByFrameSetCode().FrameBundle;
            
            param.card.borderPath = GameStorage.MyCardStorage.GetPartsPath(frameBundleCode, CardPartsType.Frame, MyCardStorage.SizeType.Large);

            param.packageName = LocaleController.GetLocale(SBDataSheet.Instance.CardFrameLocale[frameBundleCode]);

            param.itemParams = new List<DecoPackageInfoItemView.Param>();

            for (int i = 0; i < 8; i++)
            {
                DecoPackageInfoItemView.Param itemParam = new DecoPackageInfoItemView.Param();

                itemParam.itemPath = GameStorage.MyCardStorage.GetPartsIconPathByBundleId(frameBundleCode, (CardPartsType)(i + 1));
                var cardFrames = SBDataSheet.Instance.GetCardFrameBundleSonListByBundle(frameBundleCode);

                //배경 카드 프레임.
                var cardFrame = cardFrames.Find(x => x.PartsType == i + 1);
                itemParam.itemName = LocaleController.GetLocale(cardFrame.GetCardFramePartsSonByPartsCode().GetCardFrameLocaleByNameLocale());

                param.itemParams.Add(itemParam);
            }

            param.isLeft = (selectedDecoPackageItem != 0);
            param.isRight = (selectedDecoPackageItem != (allCount - 1));

            return param;
        }


        void OnDecoArea(GameObject go)
        {
            DecoAreaPopup.Params param = this.GetDecoAreaParam(false);

            param.Code = 66;

            var popup = Popup.Load("DecoAreaPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }

        void OnDecoEnjoy(GameObject go)
        {
            LoadingIndicator.Show();

            GameStorage.MyCardStorage.SetDecoCard(this.selectedDecoCard);
            GameStorage.EnjoyCardType = EnjoyCardType.MineDeco;

            UnityEngine.SceneManagement.SceneManager.sceneUnloaded += OnSceneUnloaded;
            StartCoroutine(LoadScene());
        }
        
        void OnDecoSelectCard(GameObject go)
        {
            this.SetMyCardSceneSelectedCard(this.selectedDecoCard);

            if (selectedCard.grade == CardGradeType.None)
            {
                return;
            }

            this.myCardView.MyCardMainView.gameObject.SetActive(false);
            this.myCardView.MyCardSelectView.gameObject.SetActive(true);
            this.myCardView.MyCardCardBookView.gameObject.SetActive(false);
            this.myCardView.MyCardDeckView.gameObject.SetActive(false);

            this.myCardView.MyCardMainView.ChangeView(MyCardMainView.ViewState.MyCard, true);

            DotController.RemoveCard(this.selectedCard.cardID);
            previousState = STATE.Main;
            this.StateChange(STATE.SelectCard);
        }


        DecoAreaPopup.Params GetDecoAreaParam(bool isSelectCard)
        {
            DecoAreaPopup.Params param = new DecoAreaPopup.Params();

            param.Code = 66;

            var localeData = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();

            var card = (isSelectCard) ? this.selectedCard : this.selectedDecoCard;

            // param.contextLocaleCode = localeData[0].DesLocale;

            param.grade = card.grade;
            //  param.gradeText = this.selectedDecoCard.GradeText;

            param.levelSection = card.LevelSection;
            param.levelSectionText = string.Format(LocaleController.GetSystemLocale(600), card.LevelSection);
            param.descText = (card.CardData.IsFullPartsCard) ? LocaleController.GetSystemLocale(368) : LocaleController.GetSystemLocale(localeData[8].GetSystemLocaleByDesLocale());

            param.parts = new List<DecoAreaItemView.Param>();

            int partsCount = SBDataSheet.Instance.CardPartsInfoSon.Values.Count;

            for (int i = 0; i < partsCount; i++)
            {
                DecoAreaItemView.Param itemParam = new DecoAreaItemView.Param();

                int partCount = (card.CardData.IsFullPartsCard) ? SBDataSheet.Instance.CardPartsInfoSon.Values.Count : card.MaxPartsCount;

                if (i < partCount)
                {
                    CardPartsInfoSon info = GameStorage.MyCardStorage.GetCardPartsInfoByIndex(i + 1);

                    var partType = (CardPartsType)info.Code;

                    if (card.GetPartEquip(partType))
                    {
                        itemParam.state = DecoAreaItemView.State.Equip;
                        itemParam.title = LocaleController.GetLocale(info.GetCardProfileLocaleByName());

                        itemParam.itemPath = GameStorage.MyCardStorage.GetPartsIconPathByCode(card.GetPartPackageId(partType), partType);

                        itemParam.itemName = LocaleController.GetLocale(SBDataSheet.Instance.CardFramePartsSon[card.GetPartPackageId(partType)].GetCardFrameLocaleByNameLocale());
                    }
                    else
                    {
                        itemParam.state = DecoAreaItemView.State.On;
                        itemParam.title = LocaleController.GetLocale(info.GetCardProfileLocaleByName());

                        itemParam.itemName = LocaleController.GetSystemLocale(78);
                    }
                }
                else
                {
                    itemParam.state = DecoAreaItemView.State.Off;
                }

                param.parts.Add(itemParam);

            }

            return param;
        }


        #region Frame
        // 프레임 프레임
        // 프레임 프레임
        public void OnDeco(GameObject go)
        {
            YesNoPopup.Params popup = new YesNoPopup.Params();
            popup.Code = 39;
            var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

            popup.dummyContext =
                (this.selectedDecoCard.Raw.parts!=null && this.selectedDecoCard.Raw.parts.Length != 0 && this.selectedDecoCard.Raw.parts[0].code != 1)
                    ? LocaleController.GetSystemLocale(15010)
                    : LocaleController.GetSystemLocale(15009);
            popup.noBtnLocaleCode = data[1].DesLocale;
            popup.yesBtnLocaleCode = data[2].DesLocale;
            
            Popup.Load("System/YesNoPopup_Card", popup, (popup1, result1) =>
            {
                if (result1.isOnOk)
                {
                    // 서버 통신 후 
                    var networkManager = GameScene.Instance.NetworkManager;

                    CardPartDto dto = new CardPartDto(selectedDecoCard.cardID,this.myCardView.MyCardMainView.MyCardMainDecorationView.selectFrameCode, 
                        GameStorage.PlayerStorage.GetFrameCount(this.myCardView.MyCardMainView.MyCardMainDecorationView.selectFrameCode));

                    RequestDto<CardPartDto> requestDto = new RequestDto<CardPartDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    LoadingIndicator.Show();
                    networkManager.SetPart(requestDto, (response) =>
                    {
                        LoadingIndicator.Hide();
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            GameStorage.MyCardStorage.AddCard(response.data.card);
                            GameStorage.ItemStorage.GetReward(response.data.item);
                            
                            GameStorage.PlayerStorage.AddMyFrame();
                            
                            this.SetFrame();
                            
                            this.FrameScrollerSetData();
                            
                            this.myCardView.MyCardMainView.MyCardMainDecorationView.ChangeState(MyCardMainDecorationView.State.SelectCard_Other,GetDecorateParam());
                            
                        }
                    });
                }
            });
        }

        public void OpenResetPopup()
        {
            YesNoPopup.Params popup = new YesNoPopup.Params();

            popup.Code = 39;
            var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();
            
            popup.dummyContext = LocaleController.GetSystemLocale(15008);
            popup.noBtnLocaleCode = data[1].DesLocale;
            popup.yesBtnLocaleCode = data[2].DesLocale;

            Popup.Load("System/YesNoPopup_Card", popup, (popup1, result1) =>
            {
                if (result1.isOnOk)
                {
                    // 서버 통신 후 
                    var networkManager = GameScene.Instance.NetworkManager;
                    
                    CardPartDto dto = new CardPartDto(selectedDecoCard.cardID,0, 0);

                    RequestDto<CardPartDto> requestDto = new RequestDto<CardPartDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    LoadingIndicator.Show();
                    networkManager.SetPart(requestDto, (response) =>
                    {
                        LoadingIndicator.Hide();
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            GameStorage.MyCardStorage.AddCard(response.data.card);
                            GameStorage.ItemStorage.GetReward(response.data.item);
                            
                            this.SetFrame();
                            
                            this.FrameScrollerSetData();
                            
                            this.myCardView.MyCardMainView.MyCardMainDecorationView.ChangeState(MyCardMainDecorationView.State.SelectCard_Base,GetDecorateParam());
                        }
                    });
                }
            });
        }
        
        public void OnReset(GameObject go)
        {
            switch ( this.myCardView.MyCardMainView.MyCardMainDecorationView.state)
            {
                case MyCardMainDecorationView.State.SelectCard_Other:
                    OpenResetPopup();
                    break;
                case MyCardMainDecorationView.State.SelectCard_Base_Preview:
                    this.myCardView.MyCardMainView.MyCardMainDecorationView.ChangeState(MyCardMainDecorationView.State.SelectCard_Base,this.GetDecorateParam());
                    break;
                case MyCardMainDecorationView.State.SelectCard_Other_Preview:
                    this.myCardView.MyCardMainView.MyCardMainDecorationView.ChangeState(MyCardMainDecorationView.State.SelectCard_Other,this.GetDecorateParam());
                    break;
            }
        }
        public void OnDropDown(TMP_Dropdown select)
        {
            switch (select.value)
            {
                case 0:
                    GameStorage.MyFrameSortType = (int)FrameSortType.Word;
                    RefreshDropDown(select);
                    break;
                case 1:
                    GameStorage.MyFrameSortType = (int)FrameSortType.Acquired;
                    RefreshDropDown(select);
                    break;
                case 2:
                    GameStorage.MyFrameSortType = (int)FrameSortType.Count;
                    RefreshDropDown(select);
                    break;
            }
        }

        private void RefreshDropDown(TMP_Dropdown select)
        {
            this.myCardView.MyCardMainView.MyCardMainDecorationView.SetDropDownText(select);
            
            this.FrameScrollerSetData();
        }
        
        public void OnMyBorderOrder(SwitchToggle go)
        {
            GameStorage.MyFrameOrderType = (go.ToggleIsOn) ? (int)OrderType.Asc : (int)OrderType.Desc;
            
            this.FrameScrollerSetData();
        }
        
        public void OnBorderDrawer(GameObject go)
        {
            if (this.selectedDecoCard == null)
            {
                string txt = LocaleController.GetSystemLocale(15004);
                Toast.Active(txt, 0.8f);
                return;
            }
            isOpen = !this.clickBorder;

            var id = clickBorder ? 2 : 1;
            
            CommonProcessController.PlayOneShotEffectSound("Card", id);
            
            this.myCardView.SetTopButton(this.clickBorder);
            this.myCardView.MyCardMainView.RefreshDot(false);
            this.myCardView.MyCardMainView.MyCardMainDecorationView.RefreshInventory(this.clickBorder,this.widthOffset);
            
            this.clickBorder = !this.clickBorder;
            if (!this.clickBorder)
            {
                DotController.RemoveFrameList();
            }
        }
        
        public void FrameScrollerSetData()
        {
            ViewController.GetFrameListSorting(this.selectFrame, (FrameSortType)GameStorage.MyFrameSortType, (OrderType)GameStorage.MyFrameOrderType);

            this.myCardView.MyCardMainView.MyCardMainDecorationView.SetData((cell, view, cellIndex, dataIndex) =>
            {
                // 해당 리스트, 배열의 아이템 인덱스 값.
                int index = cell.Num + dataIndex;

                return this.GetAllBorderParam(index);
            });
        }
        
        MyCardBorderRowCellView.Params GetAllBorderParam(int dataIndex)
        {
            if (dataIndex >= selectFrame.Count || selectFrame[dataIndex].Raw.value == 0) return null;
            
            MyCardBorderRowCellView.Params param = new();

            param.code = selectFrame[dataIndex].FrameData.Code;
            param.frameShieldRatio = selectFrame[dataIndex].FrameData.FrameShieldRatio;
            param.name= LocaleController.GetLocale(selectFrame[dataIndex].FrameData.GetCardFrameLocaleByNameLocale());
            param.resourceAddress = selectFrame[dataIndex].FrameData.GetCardFrameResourceByResource().ImageAddress;
            param.iconImageAddress = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, 
                 AssetPathController.PATH_FOLDER_ASSETS + selectFrame[dataIndex].FrameData.GetCardFrameResourceByResource().ImageAddress);
            
            param.frameBounsScore = selectFrame[dataIndex].FrameData.FrameBonusScore;
            
            param.count = selectFrame[dataIndex].Raw.value;
            param.updateAt = selectFrame[dataIndex].Raw.updatedAt;

            // 프레임 쪽 레드닷
            param.isRedDot = DotController.ContainsFrame(param.code);
            
            return param;
        }
        
        private void SetFrame()
        {
            this.selectFrame = GameStorage.PlayerStorage.myFrame;
        }

        // 프레임 프레임
        // 프레임 프레임
        #endregion
        

        protected override void OnClose()
        {
            //GameStorage.MyCardStorage.ClearFilterSelectedList();
            this.RemoveMainViewEvents();
        }
    }
}
