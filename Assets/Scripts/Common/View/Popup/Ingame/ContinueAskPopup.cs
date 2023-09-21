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
using Random = UnityEngine.Random;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.Foundation;
using Snowballs.Network.Dto;
using com.snowballs.SWHJ.type;
using NaughtyAttributes;

public class ContinueAskPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("이어하기 할 때 나타나는 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("Pass폴더의 item 프리팹을 이용합니다. 같이 수정 해 주셔야 됩니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private TextMeshProUGUI resumeButtonHeaderText;
    [SerializeField] private TextMeshProUGUI resumeButtonPriceText;     //이어하기 버튼 가격 텍스트

    [SerializeField] private TextMeshProUGUI remainTimeText;
    [SerializeField] private TextMeshProUGUI goodsPriceText;

    [SerializeField] private RawImage mainImage;
    [SerializeField] private RawImage packageBanner;
    [SerializeField] private Image buttonIconImage;

    [SerializeField] private PackageItemView packageItem;

    [SerializeField] private TMP_Text revokeText;

    [SerializeField] private GameObject blockPanel;
    [SerializeField] private SpriteMulti paymentSprites;
    
    public new class Params : Popup.Params
    {
        public int currencyItemCode;
        
        public StoreStorage.RecommendStoreData recommendStoreData;
        public PackageItemView.Params packageParam;

        public Int32? headerLocaleCode;
        public Int32? buttonLocaleCode;
        public Int32? contextLocaleCode;
        
        public int currentRetryCount = 0;

        public WWWFile.DownloadPath imagePath;

        public Texture2D[] missionIcons;

        public string revokeText;
    }

    public override void OnOpen()
    {
        this.viewMode = GoodsView.ViewMode.HeartGoldDia;
        
        base.OnOpen();
        GameScene.Instance.GoodsView.gameObject.SetActive(true);

        Params pB = (Params)this.paramBuffer;
        
        this.revokeText.text = pB.revokeText;

        this.mainImage.SetTexture(pB.imagePath);

        if (pB.currentRetryCount == 0)
        {
            this.resumeButtonPriceText.text = SBDataSheet.Instance
                .StagePurchaseInfo[1]
                .PriceValue.ToString();
            //    this.LoadStoreData(27, pB.currentRetryCount);
        }
        else if (pB.currentRetryCount == 1)
        {
            this.resumeButtonPriceText.text = SBDataSheet.Instance
                .StagePurchaseInfo[2]
                .PriceValue.ToString();
            //    this.LoadStoreData(28, pB.currentRetryCount);
        }
        else
        {
            this.resumeButtonPriceText.text = SBDataSheet.Instance
                .StagePurchaseInfo[3]
                .PriceValue.ToString();
            //    this.LoadStoreData(29, pB.currentRetryCount);
        }

        if (pB.recommendStoreData != null)
        {
            this.packageItem.gameObject.SetActive(true);
            this.packageItem.Refresh(pB.packageParam);
            
            this.buttonIconImage.sprite = this.paymentSprites.GetSprite((int)pB.currencyItemCode);
        }
        else
        {
            this.packageItem.gameObject.SetActive(false);
        }


        this.SetMainUI(pB.currentRetryCount);
    }

    public override void OnTriggerOk()
    {
        this.blockPanel.SetActive(true);
        base.OnTriggerOk();
    }

    private void SetMainUI(int retryCount)
    {
        //버튼 로케일 적용
        var pB = this.paramBuffer as Params;
        if (pB.buttonLocaleCode.HasValue)
        {
            this.resumeButtonHeaderText.text = this.GetSystemLocale(pB.buttonLocaleCode.Value);
        }

        //cotext 로케일 적용
        if (pB.contextLocaleCode.HasValue)
        {
            this.context.text = this.GetSystemLocale(pB.contextLocaleCode.Value);
            if (String.IsNullOrEmpty(this.context.text))
                this.context.text = LocaleController.GetSystemLocale(12042);
        }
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







    private void LoadStoreData(int popupType, int retryCount)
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
            if (targetPackageData.Count == 0) return;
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
        byte[] bytes = File.ReadAllBytes(AssetPathController.PATH_FOLDER_ASSETS + address);
        if ((address != string.Empty))
        {
            Texture2D texture2D = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture2D.LoadImage(bytes);
            this.packageBanner.texture = texture2D;
        }
    }

    public class PackageInfo
    {
        public RecommendStore recommendStoreData;
        public PackagePopUp packagePopupData;
    }
}