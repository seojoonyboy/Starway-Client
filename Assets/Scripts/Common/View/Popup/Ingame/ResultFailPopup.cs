using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Artistar.Puzzle.Core;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using DG.Tweening;
using NaughtyAttributes;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;

using TMPro;
// using UnityEditor.SceneManagement;

public class ResultFailPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("일반 모드를 실패했을때 나타나는 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("해상도 대응이 되어있어서 Anchor는 물어보고 수정해주시기 바랍니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private TextMeshProUGUI remainTimeText;
    [SerializeField] private TextMeshProUGUI goodsPriceText;

    [SerializeField] private TextMeshProUGUI missionHeaderText;

    [SerializeField] private RawImage packageBanner;

    [SerializeField] private RawImage[] missionIcons;
    [SerializeField] private BoosterItemView[] boosterItemViews;

    [SerializeField] private PackageItemView packageItem;

    [SerializeField] private TMP_Text revokeText;
    [SerializeField] private GameObject blockPanel;

    public new class Params : Popup.Params
    {
        public StoreStorage.RecommendStoreData recommendStoreData;
        public PackageItemView.Params packageParam;

        public Texture2D[] missionIcons;
        public int[] missionAmounts;
        public InGameController inGameController;

        public string revokeText;
    }

    public override void OnOpen()
    {
        this.viewMode = GoodsView.ViewMode.HeartGoldDia;
        
        base.OnOpen();
        InGameController.isLocked = true;
        
        Params param = paramBuffer as Params;

        this.revokeText.text = param.revokeText;

        missionHeaderText.text = LocaleController.GetSystemLocale(320);

        GameScene.Instance.GoodsView.gameObject.SetActive(true);
        
        this.InitMissionIcons();
        // this.LoadStoreData(25);

        this.GetSlotItems();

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
    
    public void OnRefreshUnlimited()
    {
        this.GetSlotItems();
    }

    private void GetSlotItems()
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        int[] codes = new int[]
        {
            (int)PaymentItem.SlotItem1,
            (int)PaymentItem.SlotItem2,
            (int)PaymentItem.SlotItem3,
        };

        int[] amounts = new int[]
        {
            playerStorage.SlotItem1,
            playerStorage.SlotItem2,
            playerStorage.SlotItem3
        };

        for (int i = 0; i < this.boosterItemViews.Length; i++)
        {
            BoosterItemView.Params p = new BoosterItemView.Params();
            p.code = codes[i];
            p.amount = amounts[i];
            
            if(i == 0) p.mainIconPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemResource[5]);
            else if(i == 1) p.mainIconPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemResource[6]);
            else if(i == 2) p.mainIconPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemResource[7]);

            p.hideListPopup = new List<Popup>();
            p.hideListPopup.Add(this);
            
            p.refresh = () =>
            {
                OnRefreshUnlimited();
            };
            if (GameStorage.PlayerStorage.IsUnlimitedState((PaymentItem)p.code))
            {
                p.state = BoosterItemView.State.Unlimited;
                p.timeFunc = () =>
                {
                    return SBTime.Instance.ServerTime;
                };

                p.endTime = GameStorage.PlayerStorage.GetUnlimitedDateTime((PaymentItem)p.code);
            }
            else
            {
                if (p.amount > 0)
                {
                    p.state = BoosterItemView.State.Have;
                }
                else
                {
                    p.state = BoosterItemView.State.NotHave;
                }
            }

            this.boosterItemViews[i].OnRefresh(p);
        }
    }

    private void InitMissionIcons()
    {
        Params pB = paramBuffer as Params;
        var missionIcons = pB.missionIcons;
        for (int i = 0; i < missionIcons.Length; i++)
        {
            if (pB.missionAmounts[i] > 0)
            {
                this.missionIcons[i].transform.parent.gameObject.SetActive(true);
                this.missionIcons[i].texture = missionIcons[i];
                this.missionIcons[i].transform
                    .GetChild(0)
                    .GetComponent<TextMeshProUGUI>()
                    .text = pB.missionAmounts[i].ToString();
            }
        }
    }

    public override void OnTriggerOk()
    {
        CommonProcessController.PlayButtonSound();
        
        bool[] isSelected = new bool[3]{ false, false, false };
        for (int i = 0; i < this.boosterItemViews.Length; i++)
        {
            isSelected[i] = this.boosterItemViews[i].IsSelected;
        }

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

        this.result.args = isSelected;
        Transform from = GameScene.Instance.GoodsView.HeartIconPos;
        Transform to = this.confirmBtn.transform;
        
        var targetLevel = InGameController.selectedStageDto.level;
        var targetMode = InGameController.selectedStageDto.mode;
        
        //무제한 하트도 없고 하트도 부족한 상황
        ItemDto heartUnlimitedItem = GameStorage.Instance.GetStorage<PlayerStorage>()
            .GetHeartUnlimitedItems();
        if ((heartUnlimitedItem == null) && (playerStorage.Heart <= 0))
        {
            this.Hide();
            ViewController.OpenBuyHeartPopup(() => { this.Show(); });
        }
        //하트가 있는 상황
        else
        {
            this.blockPanel.SetActive(true);

            if (heartUnlimitedItem == null)
            {
                //보여주기용...(실제 갱신은 로비 돌아와서)
                
                CommonProcessController.TrackEvent("Economy", "use_heart", "FailPopup", value: 1);

                BroadcastTunnel<string, int>
                    .Notify("com.snowballs.SWHJ.AddActiveItem", (int)PaymentItem.Heart);
            }
            
            GoodsEffects goodsEffects = GameScene.Instance.GoodsEffects;
            goodsEffects.GoodsAnimate(
                1,
                TailEffectType.Heart,
                2.0f,
                from.position,
                to.position,
                () =>
                {
                    LoadingIndicator.Show();
                    
                    StageStartDto stageStartDto;
                    if (heartUnlimitedItem != null)
                    {
                        stageStartDto = new StageStartDto(
                            targetMode,
                            targetLevel,
                            StartKind.HEART_INFINITE,
                            (Int32)playerStorage.Heart
                        );
                        SBDebug.Log("인게임 이어하기 <color=red>무제한 하트 감지됨</color>");
                    }
                    else
                    {
                        stageStartDto = new StageStartDto(
                            targetMode,
                            targetLevel,
                            StartKind.HEART,
                            (Int32)playerStorage.Heart
                        );

                        SBDebug.Log("인게임 이어하기 <color=red>일반하트 사용</color>");
                    }

                    RequestDto<StageStartDto> requestDto = new RequestDto<StageStartDto>(
                        0,
                        stageStartDto,
                        Guid.NewGuid().ToString(),
                        SBTime.Instance.ISOServerTime
                    );

                    List<PaymentItem> paymentItems = new List<PaymentItem>();
                    List<StageItemDto> usedItems = new List<StageItemDto>();

                    //소비 할 재화 리스트
                    List<PaymentItem> consumePayment = new List<PaymentItem>();

                    for (int i = 0; i < boosterItemViews.Length; i++)
                    {
                        bool isSelected = boosterItemViews[i].IsSelected;
                        if (!isSelected) continue;

                        if (i == 0)
                        {
                            paymentItems.Add(PaymentItem.SlotItem1);

                            if (boosterItemViews[i].CountState == BoosterItemView.State.Unlimited)
                            {
                                var data = GameStorage.PlayerStorage.PlayerSubDto.items.ToList().Find(x => x.type == (int)ItemDataItemType.ActiveItem && x.connectCode == (int)ActiveItemType.SlotItem1);

                                if (data != null)
                                {
                                    StageItemDto dtd = new StageItemDto(data.code, true);
                                    usedItems.Add(dtd);
                                }
                                else
                                {
                                    var sheetItem = SBDataSheet.Instance.ItemProduction.Values.ToList().Find(x => x.ItemType == (int)ItemDataItemType.ActiveItem && x.ConnectCode == (int)ActiveItemType.SlotItem1);
                                    StageItemDto dtd = new StageItemDto(sheetItem.Code, true);
                                    usedItems.Add(dtd);
                                }
                            }
                            else if (boosterItemViews[i].CountState != BoosterItemView.State.Unlimited)
                            {
                                StageItemDto dtd = new StageItemDto((int)PaymentItem.SlotItem1, false);
                                usedItems.Add(dtd);

                                consumePayment.Add(PaymentItem.SlotItem1);
                            }

                        }
                        else if (i == 1)
                        {
                            paymentItems.Add(PaymentItem.SlotItem2);

                            if (boosterItemViews[i].CountState == BoosterItemView.State.Unlimited)
                            {
                                var data = GameStorage.PlayerStorage.PlayerSubDto.items.ToList().Find(x => x.type == (int)ItemDataItemType.ActiveItem && x.connectCode == (int)ActiveItemType.SlotItem2);

                                if (data != null)
                                {
                                    StageItemDto dtd = new StageItemDto(data.code, true);
                                    usedItems.Add(dtd);
                                }
                                else
                                {
                                    var sheetItem = SBDataSheet.Instance.ItemProduction.Values.ToList().Find(x => x.ItemType == (int)ItemDataItemType.ActiveItem && x.ConnectCode == (int)ActiveItemType.SlotItem2);
                                    StageItemDto dtd = new StageItemDto(sheetItem.Code, true);
                                    usedItems.Add(dtd);
                                }
                            }
                            else if (boosterItemViews[i].CountState != BoosterItemView.State.Unlimited)
                            {
                                StageItemDto dtd = new StageItemDto((int)PaymentItem.SlotItem2, false);
                                usedItems.Add(dtd);

                                consumePayment.Add(PaymentItem.SlotItem2);
                            }
                        }
                        else if (i == 2)
                        {
                            paymentItems.Add(PaymentItem.SlotItem3);

                            if (boosterItemViews[i].CountState == BoosterItemView.State.Unlimited)
                            {
                                var data = GameStorage.PlayerStorage.PlayerSubDto.items.ToList().Find(x => x.type == (int)ItemDataItemType.ActiveItem && x.connectCode == (int)ActiveItemType.SlotItem3);

                                if (data != null)
                                {
                                    StageItemDto dtd = new StageItemDto(data.code, true);
                                    usedItems.Add(dtd);
                                }
                                else
                                {
                                    var sheetItem = SBDataSheet.Instance.ItemProduction.Values.ToList().Find(x => x.ItemType == (int)ItemDataItemType.ActiveItem && x.ConnectCode == (int)ActiveItemType.SlotItem3);
                                    StageItemDto dtd = new StageItemDto(sheetItem.Code, true);
                                    usedItems.Add(dtd);
                                }
                            }
                            else if (boosterItemViews[i].CountState != BoosterItemView.State.Unlimited)
                            {
                                StageItemDto dtd = new StageItemDto((int)PaymentItem.SlotItem3, false);
                                usedItems.Add(dtd);

                                consumePayment.Add(PaymentItem.SlotItem3);
                            }
                        }
                    }
                    //사용할 부스터 아이템 목록을 Request 정보에 포함시킨다.
                    requestDto.data.items = usedItems.ToArray();


                    List<Int32> skillCodes = new List<Int32>();
                    List<MyCardStorage.CardItem> leaderCards = GameStorage.MyCardStorage.LeaderCards;
                    foreach (MyCardStorage.CardItem cardItem in leaderCards)
                    {
                        if (cardItem == null) continue;
                        skillCodes.Add(cardItem.cardID);
                    }
                    //장착할 스킬 카드 목록을 Request 정보에 포함시킨다.
                    requestDto.data.skillCards = skillCodes.ToArray();


                    //이전꺼 종료 처리하고...
                    Params pB = this.paramBuffer as Params;
                    pB.inGameController.SubmitNotScoreModeResult((isSuccess) =>
                    {
                        //새롭게 시작 요청을 한다.
                        GameStage.Start(requestDto, respDto =>
                        {
                            //프로토콜 response 값으로 하트를 갱신한다.
                            GameStorage.PlayerStorage.UpdateItem(respDto.data.item.items);
                            LoadingIndicator.Hide();
                            
                            if (respDto.code == (int)ResponseCode.OK)
                            {
                                InGameController.selectedStageNo = respDto.data.stageStartNo;
                                InGameController.selectedStageDto = respDto.data.stage;

                                GameStorage.PlayerStorage.StageClearGoldCount = 0;

                                CommonProcessController.TrackEvent("StagePlay", "try_stage", CommonProcessController.GetModeString(InGameController.selectedStageDto.mode), InGameController.selectedStageDto.level.ToString(), 1);

                                //모달을 닫는다.
                                this.result.needSound = false;
                                base.OnTriggerOk();
                            }
                            else
                            {
                                base.OnTriggerX();
                            }
                            
                            this.blockPanel.SetActive(false);
                        });
                    }, StageState.FAIL);
                }
            );
        }
    }

    public override void OnTriggerX()
    {
        Params pB = this.paramBuffer as Params;
        pB.inGameController.SubmitNotScoreModeResult((isSuccess) =>
        {
            base.OnTriggerX();
        }, StageState.CANCEL);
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
    
    private void LoadStoreData(int popupType)
    {
        try
        {
            List<PackageInfo> targetPackageData = new List<PackageInfo>();
            int targetBundleID = 1;
            
            //Bundle ID가 1로 지정되어 있는 Raw들을 RecommendStore에서 추려낸다.
            var result1 = SBDataSheet.Instance.RecommendStore
                .Values.ToList()
                .Where(x => x.AppearPopUp == targetBundleID)
                .ToList();
            
            foreach (RecommendStore recommendStore in result1)
            {
                //PopUpType이 전달받은 인자값과 동일한 값을 가진 Raw를 PackagePopup에서 찾는다.
                List<PackagePopUp> appearPopups = recommendStore.GetAppearPopUp();
                var targetPopup = appearPopups
                    .Find(x => (x.Bundle == targetBundleID) && (x.PopUpType == popupType));

                if (targetPopup != null)
                {
                    //대상 패키지 정보들을 묶어 리스트에 추가
                    PackageInfo packageInfo = new PackageInfo();
                    packageInfo.packagePopupData = targetPopup;
                    packageInfo.recommendStoreData = recommendStore;
                    targetPackageData.Add(packageInfo);
                }
            }
            
            //대상 패키지 리스트 중 무작위 1개 추출
            if(targetPackageData.Count == 0) return;
            int rndIndex = Random.Range(0, targetPackageData.Count - 1);
            var targetItem = targetPackageData[rndIndex];
            
            //UI에 반영하기
            this.SetPackageUI(targetItem);
        }
        catch (Exception ex)
        {
            Debug.Log("LoadStoreData Error : " + ex.Message);
        }
    }

    public class PackageInfo
    {
        public RecommendStore recommendStoreData;
        public PackagePopUp packagePopupData;
    }

    private void SetPackageUI(PackageInfo data)
    {
        //남은 시간 표시
        DateTime startTime = SBTime.Instance.ServerTime;
        DateTime sellEndAt = data.recommendStoreData.DT_SellEndAt;
        TimeSpan remainTime = sellEndAt.Subtract(startTime);
        this.remainTimeText.text = string.Format("{0:mm\\:ss}", remainTime);
        
        //상품 로케일 처리
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        string address = String.Empty;
        if (playerStorage.Locale == "ko")
        {
            this.goodsPriceText.text = data.recommendStoreData.InAppPriceKo + "₩";
            address = SBDataSheet.Instance.StoreResource[1].KoKRAddress;
        }
        else if (playerStorage.Locale == "en")
        {
            this.goodsPriceText.text = data.recommendStoreData.InAppPriceEn + "$";
            address = SBDataSheet.Instance.StoreResource[1].EnUSAddress;
        }
        else
        {
            this.goodsPriceText.text = "???";
        }
        
        //해당 배너 이미지 처리 [현재 실제 해당 이미지가 없어 임시 배너 이미지로 대체]
        string filePath = AssetPathController.PATH_FOLDER_ASSETS + address;
        WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
            WWWFile.TYPE.Bytes, String.Empty, filePath);
        TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
        {
            if(boolRes)
                this.packageBanner.texture =  texture;
        });
    }
}
