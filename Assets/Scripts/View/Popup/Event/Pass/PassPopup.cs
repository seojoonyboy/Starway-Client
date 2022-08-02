using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.Foundation;
using EnhancedScrollerDemos.FlickSnap;
using EnhancedUI.EnhancedScroller;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PassPopup : Popup, IEnhancedScrollerDelegate
{
    private List<PassItemView.Params> _data;
    public float cellViewSize;
    
    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;

    [SerializeField] private TextMeshProUGUI eventTermHeaderText, eventTermValueText;     //이벤트 진행 기간
    [SerializeField] private TextMeshProUGUI remainTimeValueText;    //남은 시간

    [SerializeField] private Slider topGauge;
    [SerializeField] private TextMeshProUGUI topGaugeValueText;
    [SerializeField] private TextMeshProUGUI topGaugeLevelValueText;
    
    //이미지 관련
    [SerializeField] private Image topBg;                   //최상단 헤더 이미지
    [SerializeField] private Image innerBg;
    [SerializeField] private Image innerHeaderBg1;          //게이지 있는 영역 헤더 이미지
    [SerializeField] private Image innerHeaderBg2;          //무료 & 프리미엄 헤더 이미지
    [SerializeField] private Image topGaugeHeaderIcon;

    [SerializeField] private Button premiumAlreadyActivatedButton;
    [SerializeField] private Button waitPurchaseButton;
    
    [SerializeField] private PassDescriptionModal descriptionModal;
    
    public Texture2D goldInfiniteTexture;
    public new class Params : Popup.Params
    {
        public string headerText = string.Empty;

        public int passCode;
        public PassDto passDto;
        public PassInfo passInfo;
        public int currentPassLevel;
        
        public List<PassReward> passReward;
    }
    
    public Func<DateTime> timeFunc;
    public DateTime endTime;

    public override void OnOpen()
    {
        base.OnOpen();
        
        Params pB = this.paramBuffer as Params;
        this.timeFunc = () => { return SBTime.Instance.ServerTime; };
        this.endTime = pB.passInfo.DT_EndAt;
        
        this.scroller.Delegate = this;
        
        this.LoadData(pB);
        this.InitTextures(pB.passInfo);
        this.InitEventTime(pB.passInfo);
        this.InitGauge(pB.passDto, pB.passInfo);
        this.TogglePremiumButton();
        
        {
            string infiniteGoldPath = this.GetInfiniteGoldAreaTextureFilePath(pB.passInfo);
            WWWFile.DownloadPath downloadPath =
                new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, infiniteGoldPath);
            
            TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
            {
                this.goldInfiniteTexture = texture;
            });
        }
    }

    
    private void LoadData(Params p)
    {
        _data = new List<PassItemView.Params>();
        
        string focusedItemBgResAddress = string.Empty;
        
        var rewards = p.passReward;
        for (int i = 0; i < rewards.Count; i++)
        {
            PassItemView.Params item = new PassItemView.Params();
            item.itemIndex = i;
            item.focusedTextureFilePath = this.GetItemFocusedFilePath(p.passInfo);
            
            if (p.passDto.rewards == null) item.passRewardDto = null;
            else
            {
                if(p.passDto.rewards.Length - 1 >= i)
                    item.passRewardDto = p.passDto.rewards[i];
                else
                {
                    item.passRewardDto = null;
                }
            }
            
            item.passReward = p.passReward[i];
            item.passPopup = this;
            item.passCode = p.passCode;
            item.lastIndex = p.passReward.Count - 1;
            item.onClickGoldReceive = this.OnClickGoldReceiveButton;
            item.currentPassLevel = p.currentPassLevel;
            
            _data.Add(item);

            var verticalLayoutGroup = this.scroller.Container.GetComponent<VerticalLayoutGroup>();
            if (verticalLayoutGroup != null)
            {
                verticalLayoutGroup.padding.bottom = 200;
                SBDebug.Log("!!!!");
            }
        }
        
        //골드 획득 영역
        PassItemView.Params lastItem = new PassItemView.Params();
        lastItem.passPopup = this;
        lastItem.passCode = p.passCode;
        lastItem.itemIndex = p.passReward.Count;
        lastItem.lastIndex = p.passReward.Count - 1;
        _data.Add(lastItem);
    }

    private void OnClickGoldReceiveButton()
    {
        //TODO. 골드 획득 요청
    }

    private void InitEventTime(PassInfo passInfo)
    {
        //이벤트 기간 표시
        DateTime startAt = passInfo.DT_StartAt;
        DateTime endAt = passInfo.DT_EndAt;

        StringBuilder sb = new StringBuilder();
        sb
            .Append(startAt.ToString("yyyy.MM.dd"))
            .Append(" ~ ")
            .Append(endAt.ToString("yyyy.MM.dd"));

        this.eventTermValueText.text = sb.ToString();
        
        //이벤트 남은 시간 표시
        
        
        var signal = new CancellableSignal(() =>
        {
            return this == null;
        });

        TimerParam timerParam = new TimerParam();
        timerParam.endTime = this.endTime;
        timerParam.timeFunc = this.timeFunc;
        CoroutineTaskManager.AddTask(this.RemainTimeTask(signal, timerParam));
    }

    private string GetItemFocusedFilePath(PassInfo passInfo)
    {
        int eventResourceCode = passInfo.Middle3Res;
        string address = string.Empty;

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        if (playerStorage.Locale == "ko")
        {
            address = SBDataSheet.Instance.EventResource[eventResourceCode].KoKRAddress;
        }
        else
        {
            address = SBDataSheet.Instance.EventResource[eventResourceCode].EnUSAddress;
        }

        return AssetPathController.PATH_FOLDER_ASSETS + address;
    }

    private string GetInfiniteGoldAreaTextureFilePath(PassInfo passInfo)
    {
        int eventResourceCode = passInfo.GoldBonusRes;
        string address = string.Empty;

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        if (playerStorage.Locale == "ko")
        {
            address = SBDataSheet.Instance.EventResource[eventResourceCode].KoKRAddress;
        }
        else
        {
            address = SBDataSheet.Instance.EventResource[eventResourceCode].EnUSAddress;
        }

        return AssetPathController.PATH_FOLDER_ASSETS + address;
    }

    private void InitGauge(PassDto passDto, PassInfo passInfo)
    {
        int totalExp = passInfo.ExpPerLev;
        int currentExp = passDto.exp;

        float ratio = (float)currentExp / totalExp;
        this.topGauge.value = ratio;

        StringBuilder sb = new StringBuilder();
        sb
            .Append(currentExp)
            .Append("/")
            .Append(totalExp);

        this.topGaugeValueText.text = sb.ToString();
        this.topGaugeLevelValueText.text = passDto.level.ToString();
    }

    private void TogglePremiumButton()
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        bool isPremium = playerStorage.PlayerDto.pass.isPremium;    //프리미엄 구독중인가?
        if (isPremium)
        {
            this.premiumAlreadyActivatedButton.gameObject.SetActive(true);
            this.waitPurchaseButton.gameObject.SetActive(false);
        }
        else
        {
            this.premiumAlreadyActivatedButton.gameObject.SetActive(false);
            this.waitPurchaseButton.gameObject.SetActive(true);
        }
    }
    
    private void InitTextures(PassInfo passInfo)
    {
        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        
        //패스 아이콘 이미지
        {
            int iconResCode = passInfo.IconRes;
            string iconResAddress = string.Empty;
            if (playerStorage.Locale == "ko")
                iconResAddress = SBDataSheet.Instance.EventResource[iconResCode].KoKRAddress;
            else
                iconResAddress = SBDataSheet.Instance.EventResource[iconResCode].EnUSAddress;

            string iconFilePath = AssetPathController.PATH_FOLDER_ASSETS + iconResAddress;

            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, 
                String.Empty, 
                iconFilePath
            );
        
            TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
            {
                this.topGaugeHeaderIcon.sprite = Sprite.Create(
                    texture, 
                    new Rect(0, 0, texture.width, texture.height), 
                    new Vector2(0.5f, 0.5f), 100.0f
                );
            });
        }

        //배너 이미지
        {
            int bannerImageCode = passInfo.TopRes;
            string bannerImageAddress = String.Empty;
            if (playerStorage.Locale == "ko")
            {
                bannerImageAddress = SBDataSheet.Instance.EventResource[bannerImageCode].KoKRAddress;
            }
            else
            {
                bannerImageAddress = SBDataSheet.Instance.EventResource[bannerImageCode].EnUSAddress;
            }

            string bannerImageFilePath = AssetPathController.PATH_FOLDER_ASSETS + bannerImageAddress;
        
            WWWFile.DownloadPath bannerDownloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, 
                String.Empty, 
                bannerImageFilePath
            );
        
            TextureController.GetTexture(bannerDownloadPath, false, (isSuccess, texture) =>
            {
                this.topBg.sprite = Sprite.Create(
                    texture, 
                    new Rect(0, 0, texture.width, texture.height), 
                    new Vector2(0.5f, 0.5f), 100.0f
                );
                
                this.topBg.SetNativeSize();
            });
        }

        //패스 보상 영역 이미지
        {
            int middle1Res = passInfo.Middle1Res;
            string middle1ResAddress = String.Empty;
            
            if (playerStorage.Locale == "ko")
            {
                middle1ResAddress = SBDataSheet.Instance.EventResource[middle1Res].KoKRAddress;
            }
            else
            {
                middle1ResAddress = SBDataSheet.Instance.EventResource[middle1Res].EnUSAddress;
            }

            string middle1ResFilePath = AssetPathController.PATH_FOLDER_ASSETS + middle1ResAddress;
            
            WWWFile.DownloadPath middle1ResDownloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, 
                String.Empty, 
                middle1ResFilePath
            );
            
            TextureController.GetTexture(middle1ResDownloadPath, false, (isSuccess, texture) =>
            {
                this.innerHeaderBg1.sprite = Sprite.Create(
                    texture, 
                    new Rect(0, 0, texture.width, texture.height), 
                    new Vector2(0.5f, 0.5f), 100.0f
                );
                
                this.innerHeaderBg1.SetNativeSize();
            });
        }

        {
            int middle2Res = passInfo.Middle2Res;
            string middle2ResAddress = String.Empty;
            
            if (playerStorage.Locale == "ko")
            {
                middle2ResAddress = SBDataSheet.Instance.EventResource[middle2Res].KoKRAddress;
            }
            else
            {
                middle2ResAddress = SBDataSheet.Instance.EventResource[middle2Res].EnUSAddress;
            }

            string middle2ResFilePath = AssetPathController.PATH_FOLDER_ASSETS + middle2ResAddress;
            
            WWWFile.DownloadPath middle2ResDownloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, 
                String.Empty, 
                middle2ResFilePath
            );
            
            TextureController.GetTexture(middle2ResDownloadPath, false, (isSuccess, texture) =>
            {
                this.innerHeaderBg2.sprite = Sprite.Create(
                    texture, 
                    new Rect(0, 0, texture.width, texture.height), 
                    new Vector2(0.5f, 0.5f), 100.0f
                );
                
                this.innerHeaderBg2.SetNativeSize();
            });
        }

        //스크롤 영역 배경
        {
            int middle4Res = passInfo.Middle4Res;
            string middle4ResAddress = String.Empty;
            
            if (playerStorage.Locale == "ko")
            {
                middle4ResAddress = SBDataSheet.Instance.EventResource[middle4Res].KoKRAddress;
            }
            else
            {
                middle4ResAddress = SBDataSheet.Instance.EventResource[middle4Res].EnUSAddress;
            }

            string middle4ResFilePath = AssetPathController.PATH_FOLDER_ASSETS + middle4ResAddress;
            
            WWWFile.DownloadPath middle4ResDownloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, 
                String.Empty, 
                middle4ResFilePath
            );
            
            TextureController.GetTexture(middle4ResDownloadPath, false, (isSuccess, texture) =>
            {
                this.innerBg.sprite = Sprite.Create(
                    texture, 
                    new Rect(0, 0, texture.width, texture.height), 
                    new Vector2(0.5f, 0.5f), 100.0f
                );
                
                //this.innerBg.SetNativeSize();
            });
        }
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return this._data.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return this.cellViewSize;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        PassItemView cellView = scroller.GetCellView(cellViewPrefab) as PassItemView;
        
        cellView.name = "Cell " + dataIndex.ToString();
        cellView.SetData(_data[dataIndex]);
        
        return cellView;
    }

    public class TimerParam
    {
        public Func<DateTime> timeFunc;
        public DateTime endTime;
    }

    IEnumerator RemainTimeTask(CancellableSignal signal, TimerParam param)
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
    }
    
    void UpdateSeasonRemainingTime(TimeSpan time)
    {
        if (time.Days >= 1)
        {
            this.remainTimeValueText.text = string.Format("{0}일 {1}시간 {2}분 {3}초", time.Days, time.Hours, time.Minutes, time.Seconds);
        }
        else if (time.Hours >= 1)
        {
            this.remainTimeValueText.text = string.Format("{0}시간 {1}분 {2}초", time.Hours, time.Minutes, time.Seconds);
        }
        else
        {
            if (time.Minutes >= 1)
            {
                this.remainTimeValueText.text = string.Format("{0}분 {1}초", time.Minutes, time.Seconds);
            }
            else
            {
                this.remainTimeValueText.text = string.Format("{0}초 남음", time.Seconds);
            }
        }
    }

    public void OnOpenRewardDescriptionModal(List<ItemBox> itemBoxes)
    {
        CoroutineTaskManager.AddTask(_Open(itemBoxes));

        IEnumerator _Open(List<ItemBox> _itemBoxes)
        {
            PassDescriptionModal.Params modalParam = new PassDescriptionModal.Params();
            modalParam.rewardItems = new List<PassDescriptionModal.Item>();
        
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            
            foreach (ItemBox itemBox in _itemBoxes)
            {
                bool isFinished = false;
                
                int iconImageCode = SBDataSheet.Instance.ItemProduction[itemBox.ItemProduction].IconImage;
                string iconImageResAddress = String.Empty;
                if (playerStorage.Locale == "ko")
                {
                    iconImageResAddress = SBDataSheet.Instance.ItemResource[iconImageCode].KoKRAddress;
                }
                else
                {
                    iconImageResAddress = SBDataSheet.Instance.ItemResource[iconImageCode].EnUSAddress;
                }

                string iconFilePath = AssetPathController.PATH_FOLDER_ASSETS + iconImageResAddress;
                WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                    WWWFile.TYPE.Bytes, 
                    String.Empty, 
                    iconFilePath
                );
        
                TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
                {
                    modalParam.rewardItems.Add(
                        new PassDescriptionModal.Item(texture, itemBox.ItemQuantity)
                    );

                    isFinished = true;
                });

                yield return new WaitUntil(() => isFinished);
            }
        
            this.descriptionModal.OnOpen(modalParam);
        }
    }

    public void OnOpenRewardDescriptionModal(int itemCode, int amount)
    {
        CoroutineTaskManager.AddTask(_Open(itemCode, amount));
        
        IEnumerator _Open(int itemCode, int amount)
        {
            PassDescriptionModal.Params modalParam = new PassDescriptionModal.Params();
            modalParam.rewardItems = new List<PassDescriptionModal.Item>();
        
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        
            int iconImageCode = SBDataSheet.Instance.ItemProduction[itemCode].IconImage;
            string iconImageResAddress = String.Empty;
            if (playerStorage.Locale == "ko")
            {
                iconImageResAddress = SBDataSheet.Instance.ItemResource[iconImageCode].KoKRAddress;
            }
            else
            {
                iconImageResAddress = SBDataSheet.Instance.ItemResource[iconImageCode].EnUSAddress;
            }

            string iconFilePath = AssetPathController.PATH_FOLDER_ASSETS + iconImageResAddress;
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, 
                String.Empty, 
                iconFilePath
            );

            bool isFinished = false;
        
            TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
            {
                modalParam.rewardItems.Add(
                    new PassDescriptionModal.Item(texture, amount)
                );
            
                isFinished = true;
            });

            yield return new WaitUntil(() => isFinished);
            this.descriptionModal.OnOpen(modalParam);
        }
    }

    public void OnClickToBuyPremiumPass()
    {
        var item = GameStorage.StoreStorage.RecommendStoreDisplayList[2];
        
        PassBuyPopup.Params passBuyPopup = new PassBuyPopup.Params();
        passBuyPopup.Code = 76;
        
        var passLocaleData = SBDataSheet.Instance.PopupInfo[passBuyPopup.Code].GetPopUpLocale();

        passBuyPopup.isCloseBtnNeed = true;

        passBuyPopup.imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[passBuyPopup.Code].GetSystemResourceByDesImage());

        passBuyPopup.timeFunc = () =>
        {
            return SBTime.Instance.ServerTime;
        };
        
        passBuyPopup.data = item;

        passBuyPopup.endTime = item.SellEndAt;
        
        string sku = string.Empty;

        sku = item.Sku;

#if UNITY_EDITOR
        passBuyPopup.price = "￦ " + item.StoreData.InAppPriceKo.ConvertCommaString();
#else
        passBuyPopup.price = (PurchaseController.GetProductInfo(item.Sku) != null) ? PurchaseController.GetProductInfo(sku).CurrencyString : "￦ " + item.StoreData.InAppPriceKo.ConvertCommaString();
#endif
        passBuyPopup.isBuyAvaliable = (GameStorage.PlayerStorage.GetRecommendStoreCounting(item.Code).total == 0);
        passBuyPopup.alreadyActiveText = "활성화 완료";
        passBuyPopup.infomationText = LocaleController.GetSystemLocale(205);// "[청약철회 규정] 구매일로부터 7일이 지났거나 사용 시 청약철회가 불가능합니다. 개봉 / 확률형 아이템은 개봉 즉시 사용한 것으로 간주합니다. 미성년자가 법정 대리인의 동의 없이 결제한 경우, 약관에 의거해 결제를 취소할 수 있습니다. 패키지에 포함된 무제한 아이템은 구매 즉시 사용이 시작됩니다. 판매 가격은 부가세 10 % 가 포함된 가격입니다.";
        
        Popup.Load("PassBuyPopup", passBuyPopup, (pop, result) =>
        {
            if (result.isOnOk)
            {
                //팝업 ReOpen
                this.ReOpenPopup();
            }
            else { }
        });
        
        //test code
        //팝업 ReOpen
        // this.result = new Result();
        // this.result.args = true;
        // base.OnTriggerX();
        //end test code
    }

    public void ReOpenPopup()
    {
        this.result = new Result();
        this.result.args = true;
        base.OnTriggerX();
    }

    public void RefreshForce()
    {
        Params pB = this.paramBuffer as Params;
        CodeDto codeDto = new CodeDto(pB.passCode);
        
        ushort stageChangeRequestCount = 0;
        string timeHash = SBString.GetHash(SBTime.Instance.ServerTime.ToString());
        RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(
            0, 
            codeDto, 
            Guid.NewGuid().ToString(), 
            timeHash
        );
        
        GamePass.GetPass(requestDto, (responseDto) =>
        {
            if (responseDto.code == (int)ResponseCode.OK)
            {
                var passInfo = SBDataSheet.Instance.PassInfo[pB.passCode];
                
                pB.passInfo = passInfo;
                pB.passDto = responseDto.data;
                if(passInfo != null)
                    pB.passReward = SBDataSheet.Instance.GetPassRewardListByBundle(passInfo.Code);
                
                this.LoadData(pB);
                this.scroller.ReloadData();
            }
        });
    }
}
