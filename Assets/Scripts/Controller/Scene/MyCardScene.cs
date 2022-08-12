using UnityEngine;
using com.snowballs.SWHJ.client.view;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using System;
using com.snowballs.SWHJ.Foundation;
using System.Collections;
using Snowballs.Sheets;
using com.snowballs.SWHJ.type;
using Snowballs.Util;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets.Data;
using System.Linq;
using com.snowballs.SWHJ.Ext.Event;

namespace com.snowballs.SWHJ.presenter
{
    public class MyCardScene : Scene
    {
        [SerializeField] private ResolutionControllerBase resolutionController;
        MyCardView myCardView;

        public enum STATE
        {
            None = 0,
            ResizingCanvas = 1,  //runtime 캔버스 해상도 대응
            ResizingCanvasFinished = 2,
            
            // 기본 메인화면.
            Main = 3,

            // 리더 선택화면.
            SelectLeader = 5,

            // 카드 선택화면.
            SelectCard = 6,

            // 꾸미기 화면.
            Decoration = 7,

        }

        // 현재 선택된 카드 정보.
        MyCardStorage.CardItem selectedCard;

        // 현재 선택된 꾸미기 패키지 ID.
        int selectedDecoPackageIndex = 0;

        private void Awake()
        {
            this.myCardView = (MyCardView)this.mainSceneView;

            SceneController.SetSceneInstance(this);

            this.StateChange(STATE.ResizingCanvas);

            Application.targetFrameRate = 60;
        }

        private void Start()
        {
            this.BindMainViewEvents();
        }

        private void BindMainViewEvents()
        {
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.Help, (evt, arg) => { this.OnHelp((GameObject)arg); });
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.OrderShow, (evt, arg) => { this.OnOrderListShow((GameObject)arg); });
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.OrderHide, (evt, arg) => { this.OnOrderListHide((GameObject)arg); });

            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.Item, (evt, arg) => { this.OnCard((GameObject)arg); });
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.ReleaseAll, (evt, arg) => { this.OnReleaseAll((GameObject)arg); });
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.AutoEquip, (evt, arg) => { this.OnAutoEquip((GameObject)arg); });
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.SelectLeaderClose, (evt, arg) => { this.OnSelectLeaderClose((GameObject)arg); });

            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.UpdateAsc, (evt, arg) => { this.OnOrderUpdateAsc((GameObject)arg); });
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.UpdateDesc, (evt, arg) => { this.OnOrderUpdateDesc((GameObject)arg); });
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.GradeAsc, (evt, arg) => { this.OnOrderGradeAsc((GameObject)arg); });
            this.myCardView.MyCardMainView.BindEvent(MyCardMainView.EVENT.GradeDesc, (evt, arg) => { this.OnOrderGradeDesc((GameObject)arg); });

            for (int i = 0; i < this.myCardView.MyCardMainView.LeaderCards.Count; i++)
            {
                this.myCardView.MyCardMainView.LeaderCards[i].BindEvent(MyCardMainLeaderView.EVENT.Equip, (evt, arg) => { this.OnLeaderEquip((GameObject)arg); });
                this.myCardView.MyCardMainView.LeaderCards[i].BindEvent(MyCardMainLeaderView.EVENT.Card, (evt, arg) => { this.OnLeaderCard((GameObject)arg); });
            }

            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Back, (evt, arg) => { this.OnSelectCardBack((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Equip, (evt, arg) => { this.OnSelectCardEquip((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Release, (evt, arg) => { this.OnSelectCardRelease((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Help, (evt, arg) => { this.OnSelectCardHelp((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Enjoy, (evt, arg) => { this.OnSelectCardEnjoy((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Message, (evt, arg) => { this.OnSelectCardMessage((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Decorate, (evt, arg) => { this.OnSelectCardDecorating((GameObject)arg); });
            this.myCardView.MyCardSelectView.BindEvent(MyCardSelectView.EVENT.Upgrade, (evt, arg) => { this.OnSelectCardUpgrade((GameObject)arg); });

            for (int i = 0; i < this.myCardView.MyCardSelectView.Skills.Count; i++)
            {
                this.myCardView.MyCardSelectView.Skills[i].BindEvent(MyCardSkillView.EVENT.Receive, (evt, arg) => { this.OnReceiveReward((GameObject)arg); });
            }

            this.myCardView.MyCardDecorateView.BindEvent(MyCardDecorateView.EVENT.Back, (evt, arg) => { this.OnDecoBack((GameObject)arg); });
            this.myCardView.MyCardDecorateView.BindEvent(MyCardDecorateView.EVENT.MyCard, (evt, arg) => { this.OnDecoMyCard((GameObject)arg); });
            this.myCardView.MyCardDecorateView.BindEvent(MyCardDecorateView.EVENT.Lobby, (evt, arg) => { this.OnDecoLobby((GameObject)arg); });
            this.myCardView.MyCardDecorateView.BindEvent(MyCardDecorateView.EVENT.ItemDetail, (evt, arg) => { this.OnDecoItemDetail((GameObject)arg); });
            this.myCardView.MyCardDecorateView.BindEvent(MyCardDecorateView.EVENT.ItemProbability, (evt, arg) => { this.OnDecoItemProbability((GameObject)arg); });
            this.myCardView.MyCardDecorateView.BindEvent(MyCardDecorateView.EVENT.Help, (evt, arg) => { this.OnDecoHelp((GameObject)arg); });
            this.myCardView.MyCardDecorateView.BindEvent(MyCardDecorateView.EVENT.Decoration, (evt, arg) => { this.OnDecoTry((GameObject)arg); });
            this.myCardView.MyCardDecorateView.BindEvent(MyCardDecorateView.EVENT.Area, (evt, arg) => { this.OnDecoArea((GameObject)arg); });
            this.myCardView.MyCardDecorateView.BindEvent(MyCardDecorateView.EVENT.Enjoy, (evt, arg) => { this.OnSelectCardEnjoy((GameObject)arg); });



            for (int i = 0; i < this.myCardView.MyCardDecorateView.Parts.Count; i++)
            {
                this.myCardView.MyCardDecorateView.Parts[i].BindEvent(MyCardPartStatusView.EVENT.Lock, (evt, arg) => { this.OnPartLock((GameObject)arg); });
                this.myCardView.MyCardDecorateView.Parts[i].BindEvent(MyCardPartStatusView.EVENT.UnLock, (evt, arg) => { this.OnPartUnLock((GameObject)arg); });
            }
        }


        private void RemoveMainViewEvents()
        {
            this.myCardView.RemoveEvent(MyCardMainView.EVENT.Item);

            this.myCardView.RemoveEvent(MyCardMainView.EVENT.OrderShow);
            this.myCardView.RemoveEvent(MyCardMainView.EVENT.OrderHide);

            this.myCardView.MyCardMainView.RemoveEvent(MyCardMainView.EVENT.Item);
            this.myCardView.MyCardMainView.RemoveEvent(MyCardMainView.EVENT.ReleaseAll);
            this.myCardView.MyCardMainView.RemoveEvent(MyCardMainView.EVENT.AutoEquip);
            this.myCardView.MyCardMainView.RemoveEvent(MyCardMainView.EVENT.SelectLeaderClose);

            this.myCardView.MyCardMainView.RemoveEvent(MyCardMainView.EVENT.UpdateAsc);
            this.myCardView.MyCardMainView.RemoveEvent(MyCardMainView.EVENT.UpdateDesc);
            this.myCardView.MyCardMainView.RemoveEvent(MyCardMainView.EVENT.GradeAsc);
            this.myCardView.MyCardMainView.RemoveEvent(MyCardMainView.EVENT.GradeDesc);

            for (int i = 0; i < this.myCardView.MyCardMainView.LeaderCards.Count; i++)
            {
                this.myCardView.MyCardMainView.LeaderCards[i].RemoveEvent(MyCardMainLeaderView.EVENT.Equip);
                this.myCardView.MyCardMainView.LeaderCards[i].RemoveEvent(MyCardMainLeaderView.EVENT.Card);
            }

            this.myCardView.MyCardSelectView.RemoveEvent(MyCardSelectView.EVENT.Back);
            this.myCardView.MyCardSelectView.RemoveEvent(MyCardSelectView.EVENT.Equip);
            this.myCardView.MyCardSelectView.RemoveEvent(MyCardSelectView.EVENT.Release);
            this.myCardView.MyCardSelectView.RemoveEvent(MyCardSelectView.EVENT.Help);
            this.myCardView.MyCardSelectView.RemoveEvent(MyCardSelectView.EVENT.Enjoy);
            this.myCardView.MyCardSelectView.RemoveEvent(MyCardSelectView.EVENT.Message);
            this.myCardView.MyCardSelectView.RemoveEvent(MyCardSelectView.EVENT.Decorate);
            this.myCardView.MyCardSelectView.RemoveEvent(MyCardSelectView.EVENT.Upgrade);

            for (int i = 0; i < this.myCardView.MyCardSelectView.Skills.Count; i++)
            {
                this.myCardView.MyCardSelectView.Skills[i].RemoveEvent(MyCardSkillView.EVENT.Receive);
            }

            this.myCardView.MyCardDecorateView.RemoveEvent(MyCardDecorateView.EVENT.Back);
            this.myCardView.MyCardDecorateView.RemoveEvent(MyCardDecorateView.EVENT.MyCard);
            this.myCardView.MyCardDecorateView.RemoveEvent(MyCardDecorateView.EVENT.Lobby);
            this.myCardView.MyCardDecorateView.RemoveEvent(MyCardDecorateView.EVENT.ItemDetail);
            this.myCardView.MyCardDecorateView.RemoveEvent(MyCardDecorateView.EVENT.ItemProbability);
            this.myCardView.MyCardDecorateView.RemoveEvent(MyCardDecorateView.EVENT.Help);
            this.myCardView.MyCardDecorateView.RemoveEvent(MyCardDecorateView.EVENT.Decoration);
            this.myCardView.MyCardDecorateView.RemoveEvent(MyCardDecorateView.EVENT.Area);

            for (int i = 0; i < this.myCardView.MyCardDecorateView.Parts.Count; i++)
            {
                this.myCardView.MyCardDecorateView.Parts[i].RemoveEvent(MyCardPartStatusView.EVENT.Lock);
                this.myCardView.MyCardDecorateView.Parts[i].RemoveEvent(MyCardPartStatusView.EVENT.UnLock);
            }
        }

        protected override void OnBack()
        {
            switch ((STATE)this.State)
            {
                case STATE.Main:
                    LoadingIndicator.Show();
                    SceneController.OpenScene(SceneController.Scene.Lobby, () => { });
                    break;

                case STATE.SelectLeader:
                    this.OnSelectLeaderClose(null);
                    break;

                case STATE.SelectCard:
                    this.OnSelectCardBack(null);
                    break;

                case STATE.Decoration:
                    this.OnDecoBack(null);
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
                   
                    GameStorage.MyCardStorage.CheckFutureCard();

                    ((MyCardView)this.mainSceneView).Refresh();
                    ((MyCardView)this.mainSceneView).MyCardMainView.Refresh(this.GetLeaderCardParam());

                    string mainTopText = LocaleController.GetSystemLocale(40);
                    string leaderopText = LocaleController.GetSystemLocale(40); //<<---- 바꿔야함.

                    ((MyCardView)this.mainSceneView).SetTopText(mainTopText, leaderopText);

                    string releaseText = LocaleController.GetSystemLocale(41);
                    string equipText = LocaleController.GetSystemLocale(42);

                    ((MyCardView)this.mainSceneView).MyCardMainView.SetButtonText(releaseText, equipText);


                    var cards = GameStorage.MyCardStorage.MyCardrResources;

                    //정렬한다.
                    switch((MyCardMainView.OrderType)GameStorage.MyCardOrderType)
                    {
                        case MyCardMainView.OrderType.UpdateAsc:
                            GameStorage.MyCardStorage.OnOrderUpdateAsc();
                            this.myCardView.MyCardMainView.RefreshOderText(MyCardMainView.OrderType.UpdateAsc);
                            break;

                        case MyCardMainView.OrderType.UpdateDesc:
                            GameStorage.MyCardStorage.OnOrderUpdateDesc();
                            this.myCardView.MyCardMainView.RefreshOderText(MyCardMainView.OrderType.UpdateDesc);
                            break;

                        case MyCardMainView.OrderType.GradeAsc:
                            GameStorage.MyCardStorage.OnOrderGradeAsc();
                            this.myCardView.MyCardMainView.RefreshOderText(MyCardMainView.OrderType.GradeAsc);
                            break;

                        case MyCardMainView.OrderType.GradeDesc:
                            GameStorage.MyCardStorage.OnOrderGradeDesc();
                            this.myCardView.MyCardMainView.RefreshOderText(MyCardMainView.OrderType.GradeDesc);
                            break;
                    }

                    this.myCardView.MyCardMainView.SetData(cards.Count, (cell, view, cellIndex, dataIndex) =>
                    {
                        // 해당 리스트, 배열의 아이템 인덱스 값.
                        int index = cell.Di + dataIndex;

                        return this.GetCardParam(index);
                    });
                    
                    //SB_TUTORIAL 내카드 첫 진입시 -> 튜토리얼 재생
                    if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(54))
                    {
                        GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(54, () =>
                        {
                            Debug.Log("53 Video Finished");
                            CommonProcessController.PlayVoice(AudioController.VoiceBundle.EntryMyCard);
                            this.SetState(STATE.Main);
                        });
                    }
                    else
                    {
                        CommonProcessController.PlayVoice(AudioController.VoiceBundle.EntryMyCard);
                        this.SetState(STATE.Main);
                    }
                    break;
                
                case STATE.Main:
                    this.myCardView.RefreshTop((STATE)this.State);

                    this.myCardView.MyCardMainView.Refresh(this.GetLeaderCardParam());

                    this.myCardView.MyCardMainView.Main();
                    this.myCardView.MyCardMainView.RefreshScroll();
                    GameScene.Instance.RefreshMenuUI(true);
                    GameScene.Instance.InActiveGoodsView();
                    break;


                case STATE.SelectLeader:
                    this.myCardView.RefreshTop((STATE)this.State);

                    this.myCardView.MyCardMainView.SelectLeader();
                    this.myCardView.MyCardMainView.RefreshScroll();
                    GameScene.Instance.InActiveGoodsView();
                    break;


                case STATE.SelectCard:

                    //SB_TUTORIAL 내카드 상세보기 첫 진입시 -> 튜토리얼 재생
                    if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(55))
                    {
                        GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(55, () =>
                        {
                            Debug.Log("55 Video Finished");
                        });
                    }
                    
                    this.myCardView.MyCardSelectView.RefreshSelectCard(this.GetSelectCardParam());

                    this.myCardView.RefreshTop((STATE)this.State);
                    GameScene.Instance.RefreshMenuUI(false);
                    GameScene.Instance.InActiveGoodsView();
                    break;

                case STATE.Decoration:
                    this.myCardView.RefreshTop((STATE)this.State);

                    GameScene.Instance.GoodsView.OnGoldDecoMode();
                    
                    this.myCardView.MyCardMainView.gameObject.SetActive(false);
                    this.myCardView.MyCardSelectView.gameObject.SetActive(false);
                    this.myCardView.MyCardDecorateView.gameObject.SetActive(true);
                    this.myCardView.MyCardDecorateView.Refresh();

                    var decoCount = GameStorage.StoreStorage.CardFrameGachaDisplayList.Count;

                    this.myCardView.MyCardDecorateView.SetData(decoCount, 436f, (cell, dataIndex) =>
                    {
                        return this.GetDecorateSetParam(dataIndex);
                    }, (cell, dataIndex) =>
                    {    
                        this.selectedDecoPackageIndex = dataIndex;
                        DotController.AddPackage(GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].Code);
                        this.myCardView.MyCardDecorateView.ReSize();

                        this.myCardView.MyCardDecorateView.OnRefreshSelectItem(this.GetDecoratePackageItemParam(this.myCardView.MyCardDecorateView.GetParam()));
                        this.RefreshFrameGachaValue();
                        this.myCardView.MyCardDecorateView.RefreshItem();
                    });

                    this.myCardView.MyCardDecorateView.OnRefresh(this.GetDecorateParam());
                    this.RefreshFrameGachaValue();
                    break;
            }
        }

        PackageScrollCellView.Params GetDecorateSetParam(int dataIndex)
        {
            PackageScrollCellView.Params param = new PackageScrollCellView.Params();

            var data = GameStorage.StoreStorage.CardFrameGachaDisplayList[dataIndex];

            param.background = data.ProductBannerImagePath;
            param.isSelected = () =>
            {
                return (dataIndex == selectedDecoPackageIndex);
            };

            param.isRedDot = data.IsRedDot;

            param.endTime = data.SellEndAt;
            param.timeFunc = () => { return SBTime.Instance.ServerTime; };

            return param;
        }

        // 현재 설정된 파츠 Lock 정보.
        List<MyCardPartStatusView.PartStatus> partStatus;

        MyCardDecorateView.Params GetDecorateParam()
        {
            MyCardDecorateView.Params param = new MyCardDecorateView.Params();

            param.selectedPackagePath = GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].ProductMainImagePath;

            param.decorationCard = GetLargeCardParam(this.selectedCard);
            param.currentCard = GetLargeCardParam(this.selectedCard);

            // param.isFullSet = CheckSelectCardFullSet();
            // param.fullSetDesc = "풀세트 완료!";

            // param.decoTitle = "카드 꾸미기";
           // param.decoDesc = "다양한 파츠를 장착하기 위해 카드를 꾸며보세요!";

            param.detailButtonText = LocaleController.GetSystemLocale(58);
            param.probabilityButtonText = LocaleController.GetSystemLocale(59);
            param.decoAreaButtonText = LocaleController.GetSystemLocale(60);

            param.decoButtonText = LocaleController.GetSystemLocale(73);

         //   param.currentCardText = "현재 내 카드";
            param.grade = this.selectedCard.grade;
            param.gradeText = this.selectedCard.GradeText;

            param.partParams = new List<MyCardPartStatusView.Param>();

            partStatus = new List<MyCardPartStatusView.PartStatus>();

            for (int i = 0; i < 8; i++)
            {
                MyCardPartStatusView.Param item = new MyCardPartStatusView.Param();

                item.needText = LocaleController.GetSystemLocale(80);
                item.partLockText = LocaleController.GetSystemLocale(69);// "파츠 고정";

                switch (i)
                {
                    // 테두리.
                    case 0:
                        item.partsType = CardPartsType.Border;
                        item.status = (GameStorage.MyCardStorage.IsPartOpen(this.selectedCard.grade, item.partsType)) ? MyCardPartStatusView.PartStatus.On : MyCardPartStatusView.PartStatus.Off;
                        item.partName = LocaleController.GetSystemLocale(61);
                        item.openGradeText = LocaleController.GetLocale(SBDataSheet.Instance.CardGrade[SBDataSheet.Instance.CardPartsInfo[(int)item.partsType].GetCardGradeByGrade().Code].GetCardProfileLocaleByNameLocle());
                        break;

                    // 배경.
                    case 1:
                        item.partsType = CardPartsType.Background;
                        item.status = (GameStorage.MyCardStorage.IsPartOpen(this.selectedCard.grade, item.partsType)) ? MyCardPartStatusView.PartStatus.On : MyCardPartStatusView.PartStatus.Off;
                        item.partName = LocaleController.GetSystemLocale(62);
                        item.openGradeText = LocaleController.GetLocale(SBDataSheet.Instance.CardGrade[SBDataSheet.Instance.CardPartsInfo[(int)item.partsType].GetCardGradeByGrade().Code].GetCardProfileLocaleByNameLocle());
                        break;

                    // 왼쪽 상단.
                    case 2:
                        item.partsType = CardPartsType.UpperLeft;
                        item.status = (GameStorage.MyCardStorage.IsPartOpen(this.selectedCard.grade, item.partsType)) ? MyCardPartStatusView.PartStatus.On : MyCardPartStatusView.PartStatus.Off;
                        item.partName = LocaleController.GetSystemLocale(63);
                        item.openGradeText = LocaleController.GetLocale(SBDataSheet.Instance.CardGrade[SBDataSheet.Instance.CardPartsInfo[(int)item.partsType].GetCardGradeByGrade().Code].GetCardProfileLocaleByNameLocle());
                        break;

                    // 오른쪽 상단.
                    case 3:
                        item.partsType = CardPartsType.UpperRight;
                        item.status = (GameStorage.MyCardStorage.IsPartOpen(this.selectedCard.grade, item.partsType)) ? MyCardPartStatusView.PartStatus.On : MyCardPartStatusView.PartStatus.Off;
                        item.partName = LocaleController.GetSystemLocale(64);
                        item.openGradeText = LocaleController.GetLocale(SBDataSheet.Instance.CardGrade[SBDataSheet.Instance.CardPartsInfo[(int)item.partsType].GetCardGradeByGrade().Code].GetCardProfileLocaleByNameLocle());
                        break;

                    // 왼쪽 하단.
                    case 4:
                        item.partsType = CardPartsType.BottomLeft;
                        item.status = (GameStorage.MyCardStorage.IsPartOpen(this.selectedCard.grade, item.partsType)) ? MyCardPartStatusView.PartStatus.On : MyCardPartStatusView.PartStatus.Off;
                        item.partName = LocaleController.GetSystemLocale(65);
                        item.openGradeText = LocaleController.GetLocale(SBDataSheet.Instance.CardGrade[SBDataSheet.Instance.CardPartsInfo[(int)item.partsType].GetCardGradeByGrade().Code].GetCardProfileLocaleByNameLocle());
                        break;

                    // 오른쪽 하단.
                    case 5:
                        item.partsType = CardPartsType.BottomRight;
                        item.status = (GameStorage.MyCardStorage.IsPartOpen(this.selectedCard.grade, item.partsType)) ? MyCardPartStatusView.PartStatus.On : MyCardPartStatusView.PartStatus.Off;
                        item.partName = LocaleController.GetSystemLocale(66);
                        item.openGradeText = LocaleController.GetLocale(SBDataSheet.Instance.CardGrade[SBDataSheet.Instance.CardPartsInfo[(int)item.partsType].GetCardGradeByGrade().Code].GetCardProfileLocaleByNameLocle());
                        break;

                    // 장식.
                    case 6:
                        item.partsType = CardPartsType.Decoration;
                        item.status = (GameStorage.MyCardStorage.IsPartOpen(this.selectedCard.grade, item.partsType)) ? MyCardPartStatusView.PartStatus.On : MyCardPartStatusView.PartStatus.Off;
                        item.partName = LocaleController.GetSystemLocale(67);
                        item.openGradeText = LocaleController.GetLocale(SBDataSheet.Instance.CardGrade[SBDataSheet.Instance.CardPartsInfo[(int)item.partsType].GetCardGradeByGrade().Code].GetCardProfileLocaleByNameLocle());
                        break;

                    // 내부 효과.
                    case 7:
                        item.partsType = CardPartsType.Effect;
                        item.status = (GameStorage.MyCardStorage.IsPartOpen(this.selectedCard.grade, item.partsType)) ? MyCardPartStatusView.PartStatus.On : MyCardPartStatusView.PartStatus.Off;
                        item.partName = LocaleController.GetSystemLocale(68);
                        item.openGradeText = LocaleController.GetLocale(SBDataSheet.Instance.CardGrade[SBDataSheet.Instance.CardPartsInfo[(int)item.partsType].GetCardGradeByGrade().Code].GetCardProfileLocaleByNameLocle());
                        break;
                }

                partStatus.Add(item.status);

                param.partParams.Add(item);
            }

            param.decoPayValue = GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.GetPrice().Find(x => x.PriceItem == (int)PaymentItem.Gold && x.LockCount == CheckLockCount()).Value.ConvertCommaString();
            param.decoTicketValue = GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.GetPrice().Find(x => x.PriceItem == (int)PaymentItem.DecoTicket && x.LockCount == CheckLockCount()).Value.ConvertCommaString();

            return param;
        }

        MyCardDecorateView.Params GetDecoratePackageItemParam(MyCardDecorateView.Params param)
        {
            param.selectedPackagePath = GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].ProductMainImagePath;

            return param;
        }

        MyCardRowCellView.Params GetCardParam(int dataIndex)
        {
            MyCardRowCellView.Params param = new MyCardRowCellView.Params();

            var Cards = GameStorage.MyCardStorage.MyCardrResources;

            if (dataIndex >= Cards.Count)
            {
                param.cardParam = null;
            }
            else
            {
                CardSmallView.Params card = ViewController.GetSmallCardView(Cards[dataIndex]);

                param.grade = Cards[dataIndex].grade;

                param.cardParam = card;
                if (Cards[dataIndex].grade == CardGradeType.None)
                {
                    param.notText = LocaleController.GetSystemLocale(47);
                }
                else
                {
                    param.expParam = new ExpGaugeView.Params();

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

                        case STATE.SelectLeader:
                            param.showSkillIcon = true;
                            param.skillIcon = Cards[dataIndex].GetSkillIconPath(Cards[dataIndex].grade);
                            param.isEquip = false;

                            // 임의 설정.
                            var cards = GameStorage.MyCardStorage.LeaderCards;
                            for (int i = 0; i < cards.Count; i++)
                            {
                                if (cards[i] != null)
                                {
                                    if (cards[i] == Cards[dataIndex])
                                    {
                                        param.isEquip = true;
                                        param.equipIndex = i;
                                    }
                                }
                            }
                            break;
                    }
                }
            }

            return param;
        }


        List<MyCardMainLeaderView.Param> GetLeaderCardParam()
        {
            List<MyCardMainLeaderView.Param> param = new List<MyCardMainLeaderView.Param>();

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

                param.Add(leader);
            }

            return param;
        }

        CardSmallView.Params GetSmallCardParam(MyCardStorage.CardItem card)
        {
            CardSmallView.Params param = ViewController.GetSmallCardView(card);
            return param;
        }


        CardLargeView.Params GetLargeCardParam(MyCardStorage.CardItem card)
        {
            CardLargeView.Params param = ViewController.GetLargeCardView(card);
            return param;
        }

        MyCardSelectView.Params GetSelectCardParam()
        {
            MyCardSelectView.Params param = new MyCardSelectView.Params();

            if (this.selectedCard != null)
            {
                param.grade = this.selectedCard.grade;
                param.gradeText = this.selectedCard.GradeText;

                param.cardParam = GetLargeCardParam(this.selectedCard);

                param.name = LocaleController.GetLocale(this.selectedCard.CardData.GetCardProfileLocaleByNameLocale());

                param.gaugeParam = new ExpGaugeView.Params();

                param.upgradeText = LocaleController.GetSystemLocale(48);
                param.upgradeRewardText = LocaleController.GetSystemLocale(49);

                param.decoButtonText = LocaleController.GetSystemLocale(55);
                param.equipButtonText = LocaleController.GetSystemLocale(56);
                param.releaseButtonText = LocaleController.GetSystemLocale(57);

                int currentExp = this.selectedCard.Exp;
                int maxExp = SBDataSheet.Instance.CardGrade[(int)this.selectedCard.grade].NeedExp;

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
                param.gaugeParam.expFillValue = (float)currentExp / (float)maxExp;

                param.skillParams = new List<MyCardSkillView.Param>();

                for (int i = 0; i < SBDataSheet.Instance.CardGrade.Values.Count; i++)
                {
                    MyCardSkillView.Param skillParam = new MyCardSkillView.Param();

                    skillParam.skillPath = this.selectedCard.GetSkillIconPath((CardGradeType)(i + 1));
                    skillParam.skillDesc = this.selectedCard.GetSkillLocale((CardGradeType)(i + 1));

                    if (i < (int)this.selectedCard.grade - 1)
                    {
                        skillParam.skillState = MyCardSkillView.SkillState.Previous;
                        skillParam.skillTitle = LocaleController.GetSystemLocale(75); // "이전 등급 스킬";
                        skillParam.rewardTitle = LocaleController.GetSystemLocale(76); //  "이전 등급 보상";
                    }
                    else if (i == (int)this.selectedCard.grade - 1)
                    {
                        skillParam.skillState = MyCardSkillView.SkillState.Current;
                        skillParam.skillTitle = LocaleController.GetSystemLocale(50);
                        skillParam.rewardTitle = LocaleController.GetSystemLocale(51);
                    }
                    else
                    {
                        skillParam.skillState = MyCardSkillView.SkillState.Next;
                        skillParam.skillTitle = LocaleController.GetSystemLocale(52);
                        skillParam.rewardTitle = LocaleController.GetSystemLocale(53);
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
                        if (this.selectedCard.CheckSkillRewardState((CardGradeType)(i+1)))
                        {
                            skillParam.rewardState = MyCardSkillView.RewardState.Received;
                        }
                        else
                        {
                            skillParam.rewardState = MyCardSkillView.RewardState.Receiveable;
                        }
                    }

                    skillParam.rewardText = LocaleController.GetSystemLocale(54);
                    param.skillParams.Add(skillParam);
                }

                bool isEquip = false;
                for (int i = 0; i < GameStorage.MyCardStorage.LeaderCards.Count; i++)
                {
                    if (GameStorage.MyCardStorage.LeaderCards[i] == this.selectedCard)
                    {
                        isEquip = true;
                    }
                }

                param.isRedDot = GameStorage.StoreStorage.IsFrameGachaRedDot();

                param.isEquip = isEquip;

                param.isAllEquip = () =>
                {
                    return GameStorage.MyCardStorage.IsAllEquip();
                };
            }

            return param;
        }


        void OnCard(GameObject go)
        {
            int index = int.Parse(go.name);

            switch ((STATE)this.State)
            {
                case STATE.Main:

                    selectedCard = GameStorage.MyCardStorage.MyCardrResources[index];
                    GameStorage.MyCardStorage.SetSelectedCard(selectedCard);

                    if (selectedCard.grade == CardGradeType.None)
                    {
                        return;
                    }

                    this.myCardView.MyCardMainView.gameObject.SetActive(false);
                    this.myCardView.MyCardSelectView.gameObject.SetActive(true);

                    DotController.RemoveCard(this.selectedCard.cardID);
                    this.StateChange(STATE.SelectCard);

                    break;

                case STATE.SelectLeader:

                    var cards = GameStorage.MyCardStorage.MyCardrResources;

                    if (cards[index].grade == CardGradeType.None)
                    {
                        return;
                    }

                    bool isEquip = false;
                    for (int i = 0; i < GameStorage.MyCardStorage.LeaderCards.Count; i++)
                    {
                        if (GameStorage.MyCardStorage.LeaderCards[i] == cards[index])
                        {
                            isEquip = true;
                        }
                    }

                    if (!isEquip)
                    {
                        // 비어있는곳이 없으면.
                        if (GameStorage.MyCardStorage.GetLeaderCardEmptyIndex() == -1)
                        {
                            return;
                        }
                        else
                        {

                            GameStorage.MyCardStorage.PreSetLeaderCard(cards[index]);

                            var networkManager = GameScene.Instance.NetworkManager;

                            CardDelegateListDto dtoList = GameStorage.MyCardStorage.GetCurrnetDelegateListDto();

                            RequestDto<CardDelegateListDto> requestDto = new RequestDto<CardDelegateListDto>(0, dtoList, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                            LoadingIndicator.Show();
                            networkManager.SetDelegate(requestDto, (response) =>
                            {
                                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                                {
                                    LoadingIndicator.Hide();

                                    GameStorage.MyCardStorage.SetLeaderCard(cards[index]);

                                    Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);

                                    this.myCardView.MyCardMainView.Refresh(this.GetLeaderCardParam());
                                    this.myCardView.MyCardMainView.RefreshScroll();
                                }
                                else
                                {
                                    LoadingIndicator.Hide();
                                    // 예외 처리 필요. 
                                    // 팝업을 띄우던가
                                }
                            });
                        }
                    }
                    else
                    {
                        GameStorage.MyCardStorage.PreReleaseLeaderCard(cards[index]);

                        var networkManager = GameScene.Instance.NetworkManager;

                        CardDelegateListDto dtoList = (GameStorage.MyCardStorage.GetLeaderCardCount() == 1) ? GameStorage.MyCardStorage.AllReleaseDelegateListDto() : GameStorage.MyCardStorage.GetCurrnetDelegateListDto();

                        RequestDto<CardDelegateListDto> requestDto = new RequestDto<CardDelegateListDto>(0, dtoList, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                        LoadingIndicator.Show();
                        networkManager.SetDelegate(requestDto, (response) =>
                        {
                            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                            {
                                LoadingIndicator.Hide();

                                GameStorage.MyCardStorage.ReleaseLeaderCard(cards[index]);

                                Toast.Active(LocaleController.GetSystemLocale(17), 0.8f);

                                this.myCardView.MyCardMainView.Refresh(this.GetLeaderCardParam());
                                this.myCardView.MyCardMainView.RefreshScroll();
                            }
                            else
                            {
                                LoadingIndicator.Hide();
                                // 예외 처리 필요. 
                                // 팝업을 띄우던가
                            }
                        });
                    }

                    break;
            }
        }


        void OnHelp(GameObject go)
        {
            HelpPopup.Params param = new HelpPopup.Params();

            param.Code = 60;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
            param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());
            

            var popup = Popup.Load("HelpPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }

        void OnSelectCardHelp(GameObject go)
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

        void OnOrderListShow(GameObject go)
        {
            this.myCardView.MyCardMainView.ShowOrderList();
        }

        void OnOrderListHide(GameObject go)
        {
            this.myCardView.MyCardMainView.HideOrderList();
        }

        void OnLeaderEquip(GameObject go)
        {
            int index = int.Parse(go.name);

            this.StateChange(STATE.SelectLeader);
        }

        void OnLeaderCard(GameObject go)
        {
            int index = int.Parse(go.name);

            var card = GameStorage.MyCardStorage.LeaderCards[index];

            if (card != null)
            {
                selectedCard = card;
                GameStorage.MyCardStorage.SetSelectedCard(selectedCard);

                if (selectedCard.grade == CardGradeType.None)
                {
                    return;
                }

                DotController.RemoveCard(this.selectedCard.cardID);
                this.StateChange(STATE.SelectCard);
                this.myCardView.MyCardMainView.gameObject.SetActive(false);
                this.myCardView.MyCardSelectView.gameObject.SetActive(true);
            }
        }

        void OnSelectLeaderClose(GameObject go)
        {
            this.StateChange(STATE.Main);
        }

        void OnOrderUpdateAsc(GameObject go)
        {
            GameStorage.MyCardStorage.OnOrderUpdateAsc();

            this.myCardView.MyCardMainView.RefreshOderText(MyCardMainView.OrderType.UpdateAsc);

            GameStorage.MyCardOrderType = (int)MyCardMainView.OrderType.UpdateAsc;

            this.myCardView.MyCardMainView.HideOrderList();


            this.myCardView.MyCardMainView.RefreshScroll();
        }

        void OnOrderUpdateDesc(GameObject go)
        {
            GameStorage.MyCardStorage.OnOrderUpdateDesc();

            this.myCardView.MyCardMainView.RefreshOderText(MyCardMainView.OrderType.UpdateDesc);

            GameStorage.MyCardOrderType = (int)MyCardMainView.OrderType.UpdateDesc;

            this.myCardView.MyCardMainView.HideOrderList();

            this.myCardView.MyCardMainView.RefreshScroll();
        }

        void OnOrderGradeAsc(GameObject go)
        {
            GameStorage.MyCardStorage.OnOrderGradeAsc();
            this.myCardView.MyCardMainView.RefreshOderText(MyCardMainView.OrderType.GradeAsc);

            GameStorage.MyCardOrderType = (int)MyCardMainView.OrderType.GradeAsc;
            this.myCardView.MyCardMainView.HideOrderList();

            this.myCardView.MyCardMainView.RefreshScroll();
        }

        void OnOrderGradeDesc(GameObject go)
        {
            GameStorage.MyCardStorage.OnOrderGradeDesc();
            this.myCardView.MyCardMainView.RefreshOderText(MyCardMainView.OrderType.GradeDesc);

            GameStorage.MyCardOrderType = (int)MyCardMainView.OrderType.GradeDesc;

            this.myCardView.MyCardMainView.HideOrderList();

            this.myCardView.MyCardMainView.RefreshScroll();
        }

        void OnReleaseAll(GameObject go)
        {
            if (GameStorage.MyCardStorage.GetLeaderCardCount() == 0)
            {
                return;
            }

            var networkManager = GameScene.Instance.NetworkManager;

            CardDelegateListDto dto = GameStorage.MyCardStorage.AllReleaseDelegateListDto();

            RequestDto<CardDelegateListDto> requestDto = new RequestDto<CardDelegateListDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();
            networkManager.SetDelegate(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    GameStorage.MyCardStorage.ReleaseAllLeader();
                    LoadingIndicator.Hide();

                    Toast.Active(LocaleController.GetSystemLocale(17), 0.8f);

                    this.myCardView.MyCardMainView.Refresh(this.GetLeaderCardParam());
                }
                else
                {
                    LoadingIndicator.Hide();
                    // 예외 처리 필요. 
                    // 팝업을 띄우던가
                }
            });
        }

        void OnAutoEquip(GameObject go)
        {
            if (GameStorage.MyCardStorage.GetLeaderCardEmptyIndex() == -1 || GameStorage.MyCardStorage.MyCardCount == 0)
                return;

            GameStorage.MyCardStorage.PreAutoEuqip();

            var networkManager = GameScene.Instance.NetworkManager;

            CardDelegateListDto dto = GameStorage.MyCardStorage.GetCurrnetDelegateListDto();

            RequestDto<CardDelegateListDto> requestDto = new RequestDto<CardDelegateListDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();
            networkManager.SetDelegate(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    LoadingIndicator.Hide();

                    GameStorage.MyCardStorage.AutoEuqip();

                    Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);

                    this.myCardView.MyCardMainView.Refresh(this.GetLeaderCardParam());
                }
                else
                {
                    LoadingIndicator.Hide();
                    // 예외 처리 필요. 
                    // 팝업을 띄우던가
                }
            });
        }

        void OnSelectCardBack(GameObject go)
        {
            this.myCardView.MyCardMainView.gameObject.SetActive(true);
            this.myCardView.MyCardSelectView.gameObject.SetActive(false);
            this.StateChange(STATE.Main);
        }

        void OnSelectCardEquip(GameObject go)
        {
            GameStorage.MyCardStorage.PreSetLeaderCard(this.selectedCard);

            var networkManager = GameScene.Instance.NetworkManager;

            CardDelegateListDto dtoList = GameStorage.MyCardStorage.GetCurrnetDelegateListDto();

            RequestDto<CardDelegateListDto> requestDto = new RequestDto<CardDelegateListDto>(0, dtoList, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();
            networkManager.SetDelegate(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    LoadingIndicator.Hide();

                    GameStorage.MyCardStorage.SetLeaderCard(this.selectedCard);

                    Toast.Active(LocaleController.GetSystemLocale(16), 0.8f);

                    this.myCardView.MyCardMainView.Refresh(this.GetLeaderCardParam());
                    this.myCardView.MyCardMainView.RefreshScroll();
                    this.myCardView.MyCardSelectView.RefreshSelectCard(this.GetSelectCardParam(), false);
                }
                else
                {
                    LoadingIndicator.Hide();
                    // 예외 처리 필요. 
                    // 팝업을 띄우던가
                }
            });
        }

        void OnSelectCardRelease(GameObject go)
        {
            GameStorage.MyCardStorage.PreReleaseLeaderCard(this.selectedCard);

            var networkManager = GameScene.Instance.NetworkManager;

            CardDelegateListDto dtoList = (GameStorage.MyCardStorage.GetLeaderCardCount() == 1) ? GameStorage.MyCardStorage.AllReleaseDelegateListDto() : GameStorage.MyCardStorage.GetCurrnetDelegateListDto();

            RequestDto<CardDelegateListDto> requestDto = new RequestDto<CardDelegateListDto>(0, dtoList, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();
            networkManager.SetDelegate(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    LoadingIndicator.Hide();

                    GameStorage.MyCardStorage.ReleaseLeaderCard(this.selectedCard);

                    Toast.Active(LocaleController.GetSystemLocale(17), 0.8f);

                    this.myCardView.MyCardMainView.Refresh(this.GetLeaderCardParam());
                    this.myCardView.MyCardMainView.RefreshScroll();
                    this.myCardView.MyCardSelectView.RefreshSelectCard(this.GetSelectCardParam(), false);
                }
                else
                {
                    LoadingIndicator.Hide();
                    // 예외 처리 필요. 
                    // 팝업을 띄우던가
                }
            });
        }

        void OnSelectCardEnjoy(GameObject go)
        {
            LoadingIndicator.Show();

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

            AsyncOperation asyncLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(10, UnityEngine.SceneManagement.LoadSceneMode.Additive);

            do
            {
                yield return null;
            }
            while (!asyncLoad.isDone);

            LoadingIndicator.Hide();
            this.gameObject.SetActive(false);
        }

        void OnSelectCardDecorating(GameObject go)
        {
            this.StateChange(STATE.Decoration);

            //SB_TUTORIAL 카드 꾸미기 첫 진입시 -> 튜토리얼 재생
            if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(56))
            {
                GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(56, () =>
                {
                    Debug.Log("56 Video Finished");
                    CommonProcessController.PlayVoice(AudioController.VoiceBundle.EntryDeco);
                });
            }
            else CommonProcessController.PlayVoice(AudioController.VoiceBundle.EntryDeco);
        }

        void OnSelectCardMessage(GameObject go)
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

        void OnSelectCardUpgrade(GameObject go)
        {
            var networkManager = GameScene.Instance.NetworkManager;

            CardUpgradeDto dto = new CardUpgradeDto(selectedCard.cardID, (int)selectedCard.grade + 1);

            RequestDto<CardUpgradeDto> requestDto = new RequestDto<CardUpgradeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();
            networkManager.Upgrade(requestDto, (response) =>
             {
                 if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                 {
                     LoadingIndicator.Hide();

                     // 그레이드 올려야함.
                     selectedCard.SetUpgradeCard(selectedCard.grade + 1);

                     //씬 뷰 리프레시.
                     this.myCardView.MyCardSelectView.RefreshSelectCard(this.GetSelectCardParam());

                     // 이후 완료됐으면 
                     GradeUpPopup.Params param = new GradeUpPopup.Params();

                     param.Code = 62;

                     var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();

                     param.contextLocaleCode = data[0].DesLocale;

                     param.grade = this.selectedCard.grade;
                     param.gradeText = this.selectedCard.GradeText;

                     param.title = LocaleController.GetSystemLocale(data[0].GetSystemLocaleByDesLocale());
                     param.skillTite = LocaleController.GetSystemLocale(data[1].GetSystemLocaleByDesLocale());

                     param.skillIconPath = selectedCard.GetSkillIconPath(selectedCard.grade);
                     param.skillDesc = selectedCard.GetSkillLocale(selectedCard.grade);
                     param.rewardIconPath = selectedCard.GetSkillRewardPath(selectedCard.grade);
                     param.rewardDesc = string.Format("{0} x{1}", selectedCard.GetSkillRewardLocale(selectedCard.grade), selectedCard.GetSkillRewardValue(selectedCard.grade));

                     param.slotDesc = string.Format(LocaleController.GetSystemLocale(data[3].GetSystemLocaleByDesLocale()) + "\n" + LocaleController.GetSystemLocale(data[4].GetSystemLocaleByDesLocale()), selectedCard.MaxPartsCount);

                     param.confirmButtonText = LocaleController.GetSystemLocale(data[5].GetSystemLocaleByDesLocale());

                     CommonProcessController.PlayVoice(AudioController.VoiceBundle.CardUpgrade);

                     var popup = Popup.Load("GradeUpPopup", param, (popup, result) =>
                     {
                         if (result.isOnOk)
                         {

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


        void OnReceiveReward(GameObject go)
        {
            int index = int.Parse(go.name);

            Debug.Log("ReceiveReward = " + index);


            var networkManager = GameScene.Instance.NetworkManager;

            CardUpgradeDto dto = new CardUpgradeDto(selectedCard.cardID, index + 1);

            RequestDto<CardUpgradeDto> requestDto = new RequestDto<CardUpgradeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();
            networkManager.UpgradeReward(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    //GameHistory Ack 체크
                    HistoryDto dto = new HistoryDto("CardGradeReward", selectedCard.cardID * 100 + index + 1);
                    RequestDto<HistoryDto> requestDto = new RequestDto<HistoryDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                    GameHistory.Ack(requestDto, ackResponse =>
                    {
                        if ((ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            LoadingIndicator.Hide();

                            this.selectedCard.ReceiveSkillReward((CardGradeType)(index + 1));
                            this.myCardView.MyCardSelectView.RefreshSelectCard(this.GetSelectCardParam(), false);
                            this.myCardView.MyCardMainView.Refresh(this.GetLeaderCardParam());
                            this.myCardView.MyCardMainView.RefreshScroll();

                            // 얻은 상품을 셋팅한다.
                            GameStorage.ItemStorage.GetReward(response.data);

                            // 얻은 상품을 보여준다.
                            List<VariationItemDto> items = response.data.acquiredItems.ToList();
                            ViewController.OpenRewardPopup(items, () =>
                            {
               
                            });

                            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                            playerStorage.UpdatePlayerInfo();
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



        void OnDecoBack(GameObject go)
        {
            this.myCardView.MyCardMainView.gameObject.SetActive(false);
            this.myCardView.MyCardSelectView.gameObject.SetActive(true);
            this.myCardView.MyCardDecorateView.gameObject.SetActive(false);

            this.StateChange(STATE.SelectCard);
        }

        void OnDecoMyCard(GameObject go)
        {
            this.myCardView.MyCardMainView.gameObject.SetActive(true);
            this.myCardView.MyCardSelectView.gameObject.SetActive(false);
            this.myCardView.MyCardDecorateView.gameObject.SetActive(false);

            this.StateChange(STATE.Main);
        }

        void OnDecoLobby(GameObject go)
        {
            LoadingIndicator.Show();
            SceneController.OpenScene(SceneController.Scene.Lobby, () => { });
        }

        void OnDecoItemDetail(GameObject go)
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

        DecoPackageInfoPopup.Params GetDecoPackageInfo()
        {

            var data = SBDataSheet.Instance.GetCardFramePackageListByBundle(GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].Code);

            DecoPackageInfoPopup.Params param = new DecoPackageInfoPopup.Params();

            param.Code = 63;

            int allCount = data.Count;

            param.card = new CardLargeView.Params();

            var frameBundleCode = data[selectedDecoPackageItem].GetCardFrameSetByFrameSetCode().FrameBundle;

            param.card.backgroundPath = GameStorage.MyCardStorage.GetPartsPath(frameBundleCode, CardPartsType.Background, MyCardStorage.SizeType.Large);
            param.card.LTPath = GameStorage.MyCardStorage.GetPartsPath(frameBundleCode, CardPartsType.UpperLeft, MyCardStorage.SizeType.Large);
            param.card.RTPath = GameStorage.MyCardStorage.GetPartsPath(frameBundleCode, CardPartsType.UpperRight, MyCardStorage.SizeType.Large);
            param.card.LBPath = GameStorage.MyCardStorage.GetPartsPath(frameBundleCode, CardPartsType.BottomLeft, MyCardStorage.SizeType.Large);
            param.card.RBPath = GameStorage.MyCardStorage.GetPartsPath(frameBundleCode, CardPartsType.BottomRight, MyCardStorage.SizeType.Large);
            param.card.decorationPath = GameStorage.MyCardStorage.GetPartsPath(frameBundleCode, CardPartsType.Decoration, MyCardStorage.SizeType.Large);
            param.card.borderPath = GameStorage.MyCardStorage.GetPartsPath(frameBundleCode, CardPartsType.Border, MyCardStorage.SizeType.Large);
            param.card.effectPath = GameStorage.MyCardStorage.GetPartsEffectPath(frameBundleCode);
            param.card.texturePaths = GameStorage.MyCardStorage.GetPartsEffectTexturePath(frameBundleCode);

            param.packageName = LocaleController.GetLocale(SBDataSheet.Instance.CardFrameLocale[frameBundleCode]);

            param.itemParams = new List<DecoPackageInfoItemView.Param>();

            for (int i = 0; i < 8; i++)
            {
                DecoPackageInfoItemView.Param itemParam = new DecoPackageInfoItemView.Param();

                itemParam.itemPath = GameStorage.MyCardStorage.GetPartsIconPathByBundleId(frameBundleCode, (CardPartsType)(i + 1));
                var cardFrames = SBDataSheet.Instance.GetCardFrameBundleListByBundle(frameBundleCode);

                //배경 카드 프레임.
                var cardFrame = cardFrames.Find(x => x.PartsType == i + 1);
                itemParam.itemName = LocaleController.GetLocale(cardFrame.GetCardFramePartsByPartsCode().GetCardFrameLocaleByNameLocale());

                param.itemParams.Add(itemParam);
            }

            param.isLeft = (selectedDecoPackageItem != 0);
            param.isRight = (selectedDecoPackageItem != (allCount - 1));

            return param;
        }

        int selectedDecoPackageItem = 0;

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

        void OnDecoItemProbability(GameObject go)
        {
            DecoPackageProbabilityPopup.Params param = new DecoPackageProbabilityPopup.Params();


            param.Code = 64;

            var localeData = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();

            //param.contextLocaleCode = localeData.;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

            int setPercentage = GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.SetProbability;

            param.setProbabilityValue = string.Format(LocaleController.GetSystemLocale(localeData[0].GetSystemLocaleByDesLocale()), setPercentage);
            param.setNameText = LocaleController.GetSystemLocale(13202); //LocaleController.GetLocale(GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.GetProductLocaleByNameLocale());
            param.setProbabilityText = LocaleController.GetSystemLocale(localeData[2].GetSystemLocaleByDesLocale());

            //var decoCount = GameStorage.StoreStorage.CardFrameGachaDisplayList.Count;

            var data = SBDataSheet.Instance.GetCardFramePackageListByBundle(GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].Code);

            // 가챠 세트 가중치 총합.
            int allProbability = 0;

            List<CardFrameBundle> allPartData = new List<CardFrameBundle>();

            for (int i = 0; i < data.Count; i++)
            {
                allProbability += data[i].Probability;
                var partData = SBDataSheet.Instance.GetCardFrameBundleListByBundle(data[i].FrameSetCode);
                
                for(int j = 0; j < partData.Count; j++)
                {
                    allPartData.Add(partData[j]);
                }
            }

            param.setItemsParam = new List<PackageSetProbabilityView.Param>();
            for (int i = 0; i < data.Count; i++)
            {
                var frameBundleCode = data[i].GetCardFrameSetByFrameSetCode().FrameBundle;

                PackageSetProbabilityView.Param item = new PackageSetProbabilityView.Param();
                item.index = i;
                item.setName = LocaleController.GetLocale(SBDataSheet.Instance.CardFrameLocale[frameBundleCode]);
                item.probability = string.Format("{0:0.##}%", Truncate(((double)setPercentage / (double)allProbability) * (double)data[i].Probability));

                param.setItemsParam.Add(item);
            }


            int randomPercentage = GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.RandomProbability;

            param.partsProbabilityValue = string.Format(LocaleController.GetSystemLocale(localeData[3].GetSystemLocaleByDesLocale()), randomPercentage);
            param.partsTypeText = LocaleController.GetSystemLocale(localeData[4].GetSystemLocaleByDesLocale());
            param.partsNameText = LocaleController.GetSystemLocale(localeData[5].GetSystemLocaleByDesLocale());
            param.partsProbabilityText = LocaleController.GetSystemLocale(localeData[6].GetSystemLocaleByDesLocale());

            allPartData.Sort((l, r) =>
            {
                return (SBDataSheet.Instance.CardPartsInfo[l.PartsType].OrderIndex > SBDataSheet.Instance.CardPartsInfo[r.PartsType].OrderIndex) ? 1 : (SBDataSheet.Instance.CardPartsInfo[l.PartsType].OrderIndex < SBDataSheet.Instance.CardPartsInfo[r.PartsType].OrderIndex)? -1 : l.Code.CompareTo(r.Code);
            });

            param.partItemsParam = new List<PackageProbabilityView.Param>();
            for (int i = 0; i < allPartData.Count; i++)
            {
                PackageProbabilityView.Param item = new PackageProbabilityView.Param();
                item.index = i;
                item.partsType = LocaleController.GetLocale(allPartData[i].GetCardPartsInfoByPartsType().GetCardProfileLocaleByName());
                item.partsName = LocaleController.GetLocale(allPartData[i].GetCardFramePartsByPartsCode().GetCardFrameLocaleByNameLocale());

                int percentage = 0;

                int partCount = 0;
                foreach(CardFramePackage package in SBDataSheet.Instance.CardFramePackage.Values)
                {
                    if(package.FrameSetCode == allPartData[i].Bundle)
                    {
                        percentage = package.Probability;
                        partCount = SBDataSheet.Instance.GetCardFrameBundleListByBundle(package.FrameSetCode).Count;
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

        void OnDecoHelp(GameObject go)
        {
            HelpPopup.Params param = new HelpPopup.Params();

            param.Code = 65;
            param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
            param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());

            var popup = Popup.Load("HelpPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }

        void OnDecoTry(GameObject go)
        {
            int frameGachaCode = GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].Code;
            int selectedCardCode = this.selectedCard.cardID;

            List<int> locks = new List<int>();

            for(int i = 0; i < partStatus.Count; i++)
            {
                if(partStatus[i] == MyCardPartStatusView.PartStatus.Lock)
                {
                    CardPartsInfo info = GameStorage.MyCardStorage.GetCardPartsInfoByIndex(i + 1);
                    locks.Add(info.Code);
                }
            }

            PaymentItem currencyItem = PaymentItem.None;

            //구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량
            int beforeCurrency = 0;
            int price = 0;

            int goldPrice = GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.GetPrice().Find(x => x.PriceItem == (int)PaymentItem.Gold && x.LockCount == CheckLockCount()).Value;
            int ticketPrice = GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.GetPrice().Find(x => x.PriceItem == (int)PaymentItem.DecoTicket && x.LockCount == CheckLockCount()).Value;

            currencyItem = (GameStorage.Instance.GetStorage<PlayerStorage>().DecoTicket >= ticketPrice) ? PaymentItem.DecoTicket : PaymentItem.Gold;
            beforeCurrency = (currencyItem == PaymentItem.DecoTicket) ? GameStorage.PlayerStorage.DecoTicket : (int)GameStorage.PlayerStorage.Gold;
            price = (currencyItem == PaymentItem.DecoTicket) ? ticketPrice : goldPrice;

            // 재화 부족.
            if (currencyItem == PaymentItem.Gold)
            {
                if (GameStorage.PlayerStorage.Gold < price)
                {
                    ViewController.OpenNotEnoughPopup(88, (isOk) =>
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
                GachaPartsBuyDto dto = new GachaPartsBuyDto(frameGachaCode, selectedCardCode, locks.ToArray(), (int)currencyItem, beforeCurrency);

                RequestDto<GachaPartsBuyDto> requestDto = new RequestDto<GachaPartsBuyDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                LoadingIndicator.Show();
                GameScene.Instance.LockBackButton();
                var networkManager = GameScene.Instance.NetworkManager;
                networkManager.PartsGacha(requestDto, (gachaResponse) =>
                {
                    if ((ResponseCode)gachaResponse.code == ResponseCode.OK)
                    {
                        LoadingIndicator.Hide();

                        // 재화 소비.
                        GameStorage.PlayerStorage.ConsumeGoods(currencyItem, price);

                        CommonProcessController.TrackEvent("Deco", "try_deco", frameGachaCode.ToString(), value: 1);

                        if (currencyItem == PaymentItem.Gold)
                        {
                            CommonProcessController.TrackEvent("Economy", "use_gold", "try_deco", frameGachaCode.ToString(), price);
                        }

                        // 카드 셋팅.
                        GameStorage.MyCardStorage.AddCard(gachaResponse.data.card);

                        this.RefreshFrameGachaValue();

                        GameScene.Instance.ShowBlack();
                        this.myCardView.MyCardDecorateView.OnRefreshDecoCard(this.GetDecorateCardParam(this.myCardView.MyCardDecorateView.GetParam()), () =>
                        {
                            GameScene.Instance.UnLockBackButton();
                            GameScene.Instance.HideBlack();

                            if (this.selectedCard.IsFullSet)
                            {
                                int bundleId = SBDataSheet.Instance.CardFrameBundle[this.selectedCard.GetPartPackageId(CardPartsType.Background)].Bundle;
                                string setName = LocaleController.GetLocale(SBDataSheet.Instance.CardFrameLocale[bundleId]);
                                this.myCardView.MyCardDecorateView.ShowFullSetEffect(setName, "풀세트 완성!");
                            }
                        });
                    }
                });
            };


            if (GameStorage.FrameGachaTodayDate == SBTime.Instance.ServerTime.ToString("yyyyMMdd"))
            {
                apiAction();
            }
            else
            {
                TodayCheckPopup.Params popup = new TodayCheckPopup.Params();
                popup.Code = (currencyItem == PaymentItem.Gold) ? 86 : 87;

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
                            GameStorage.FrameGachaTodayDate = SBTime.Instance.ServerTime.ToString("yyyyMMdd");
                        }

                        apiAction();
                    }
                });
            }
        }

        void OnDecoArea(GameObject go)
        {
            DecoAreaPopup.Params param = this.GetDecoAreaParam();

            param.Code = 66;

            var popup = Popup.Load("DecoAreaPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }

        DecoAreaPopup.Params GetDecoAreaParam()
        {
            DecoAreaPopup.Params param = new DecoAreaPopup.Params();

            param.Code = 66;

            var localeData = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();

           // param.contextLocaleCode = localeData[0].DesLocale;

            param.grade = this.selectedCard.grade;
            param.gradeText = this.selectedCard.GradeText;

            param.descText = LocaleController.GetSystemLocale(localeData[8].GetSystemLocaleByDesLocale());

            param.parts = new List<DecoAreaItemView.Param>();

            int partsCount = 8;

            for (int i = 0; i < partsCount; i++)
            {
                DecoAreaItemView.Param itemParam = new DecoAreaItemView.Param();

                if (i < this.selectedCard.MaxPartsCount)
                {
                    CardPartsInfo info = GameStorage.MyCardStorage.GetCardPartsInfoByIndex(i + 1);

                    var partType = (CardPartsType)info.Code;

                    if (this.selectedCard.GetPartEquip(partType))
                    {
                        itemParam.state = DecoAreaItemView.State.Equip;
                        itemParam.title = LocaleController.GetLocale(info.GetCardProfileLocaleByName());

                        itemParam.itemPath = GameStorage.MyCardStorage.GetPartsIconPathByCode(this.selectedCard.GetPartPackageId(partType), partType);

                        itemParam.itemName = LocaleController.GetLocale(SBDataSheet.Instance.CardFrameParts[this.selectedCard.GetPartPackageId(partType)].GetCardFrameLocaleByNameLocale());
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
        
        MyCardDecorateView.Params GetDecorateCardParam(MyCardDecorateView.Params param)
        {
            param.decorationCard = new CardLargeView.Params();

            param.decorationCard = ViewController.GetLargeCardView(selectedCard);


            return param;
        }
        void OnPartLock(GameObject go)
        {
            int index = int.Parse(go.name);

            if (CheckUnLockCount() > 1)
            {
                this.partStatus[index] = MyCardPartStatusView.PartStatus.Lock;
                this.myCardView.MyCardDecorateView.Parts[index].ChangeStatus(MyCardPartStatusView.PartStatus.Lock);

                this.myCardView.MyCardDecorateView.ShowEffect(index);

                this.RefreshFrameGachaValue();
            }
            else
            {
                Toast.Active(LocaleController.GetSystemLocale(79), 0.8f);
            }
        }

        void OnPartUnLock(GameObject go)
        {
            int index = int.Parse(go.name);

            this.partStatus[index] = MyCardPartStatusView.PartStatus.On;
            this.myCardView.MyCardDecorateView.Parts[index].ChangeStatus(MyCardPartStatusView.PartStatus.On);

            this.RefreshFrameGachaValue();
        }

        void RefreshFrameGachaValue()
        {
            int goldPrice = GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.GetPrice().Find(x => x.PriceItem == (int)PaymentItem.Gold && x.LockCount == CheckLockCount()).Value;
            int ticketPrice = GameStorage.StoreStorage.CardFrameGachaDisplayList[selectedDecoPackageIndex].StoreData.GetPrice().Find(x => x.PriceItem == (int)PaymentItem.DecoTicket && x.LockCount == CheckLockCount()).Value;

            MyCardDecorateView.DecoPaymentType type = (GameStorage.Instance.GetStorage<PlayerStorage>().DecoTicket >= ticketPrice) ? MyCardDecorateView.DecoPaymentType.DecoTicket : MyCardDecorateView.DecoPaymentType.Gold;

            this.myCardView.MyCardDecorateView.OnRefreshGachaPrice(goldPrice.ConvertCommaString(), ticketPrice.ConvertCommaString(), type);
        }

        int CheckLockCount()
        {
            int partLockCount = 0;
            for (int i = 0; i < partStatus.Count; i++)
            {
                if (partStatus[i] == MyCardPartStatusView.PartStatus.Lock)
                {
                    partLockCount++;
                }
            }
            return partLockCount;
        }

        int CheckUnLockCount()
        {
            int partUnLockCount = 0;
            for (int i = 0; i < partStatus.Count; i++)
            {
                if (partStatus[i] == MyCardPartStatusView.PartStatus.On)
                {
                    partUnLockCount++;
                }
            }
            return partUnLockCount;
        }

        protected override void OnClose()
        {
            UnityEngine.SceneManagement.SceneManager.sceneUnloaded -= OnSceneUnloaded;

            this.RemoveMainViewEvents();
        }
    }
}
