using System.Collections;
using System.Collections.Generic;
using EnhancedUI.EnhancedScroller;
using Snowballs.Client.Foundation;
using Snowballs.Client.Model;
using Snowballs.Client.Type;
using Snowballs.Client.View;
using Snowballs.Util;
using TMPro;
using UnityEngine;

public class RecommendStoreListPopup : Popup, IEnhancedScrollerDelegate
{
    [Header("Recommend Package Prefab")] [SerializeField]
    private RecommendCellView packagePrefab;
    
    [SerializeField] 
    private EnhancedScroller scroller;

    private readonly float packagePrefabHeight = 333f;
    private List<StoreStorage.RecommendStoreData> packageList;
    
    private RecommendCellView.OnGetParamDelegate onGetParamDelegate;
    
    private RecommendCellView.OnClickDelegate onClickDelegate;
    private RecommendCellView.OnDetailDelegate onDetailDelegate;
    
    public new class Params : Popup.Params
    {
        public List<StoreStorage.RecommendStoreData> packageList;
    }

    public override void OnOpen()
    {
        base.OnOpen();
        
        var pB = this.paramBuffer as RecommendStoreListPopup.Params;
        this.SetData(pB.packageList);
        
        this.scroller.Delegate = this;
        
        this.headerText.text = LocaleController.GetSystemLocale(40080);
    }

    public override void Close()
    {
        base.Close();
    }
    
    private void SetData(List<StoreStorage.RecommendStoreData> packageList)
    {
        this.packageList = packageList;
        this.scroller.ReloadData();
    }

    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        if (this.packageList == null) return 0;
        return this.packageList.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return this.packagePrefabHeight;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        RecommendCellView cellView = scroller.GetCellView(packagePrefab) as RecommendCellView;
        
        cellView.name = "Cell " + dataIndex.ToString();
        cellView.dataIndex = dataIndex;
        cellView.cellIndex = cellIndex;
        cellView.SetData(OnGetParamDelegate, OnClickPackageDelegate, OnClickPackageDetailDelegate);
        
        return cellView;
    }

    private void OnClickPackageDetailDelegate(RecommendCellView view, int dataindex)
    {
        this.OnTriggerOk();
    }

    private void OnClickPackageDelegate(RecommendCellView view, int dataindex)
    {
        this.OnTriggerOk();
    }

    private RecommendCellView.Params OnGetParamDelegate(RecommendCellView view, int dataindex)
    {
        RecommendCellView.Params param = new RecommendCellView.Params();

        if (GameStorage.StoreStorage.RecommendStoreDisplayList.Count == dataindex)
        {
            param.productType = RecommendProductType.None;
            param.revoke = LocaleController.GetSystemLocale(205); //"[청약철회 규정] 구매일로부터 7일이 지났거나 사용 시 청약철회가 불가능합니다. 개봉/확률형 아이템은 개봉 즉시 사용한 것으로 간주합니다. 미성년자가 법정 대리인의 동의 없이 결제한 경우, 약관에 의거해 결제를 취소할 수 있습니다. 패키지에 포함된 무제한 아이템은 구매 즉시 사용이 시작됩니다. 판매 가격은 부가세 10%가 포함된 가격입니다.";
            return param;
        }

        var item = GameStorage.StoreStorage.RecommendStoreDisplayList[dataindex];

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

    //private string dummyLocaleButtonText = "상점으로";
    private string dummyLocaleButtonText = "";// LocaleController.GetSystemLocale(40415);  이렇게 바로 할당 금지...;;
    
    PackageItemView.Params GetPackageParam(StoreStorage.RecommendStoreData data)
    {
        PackageItemView.Params param = new PackageItemView.Params();

        param.background = data.ProductImagePath;
        param.endTime = data.SellEndAt;
        param.timeFunc = () => { return SBTime.Instance.ServerTime; };      

        param.background = data.ProductImagePath;
        param.payment = (data.InAppBool) ? 0 : (PaymentItem)data.CurrencyItem;

        param.price = string.Empty;

        dummyLocaleButtonText = LocaleController.GetSystemLocale(40415);

        if (data.InAppBool)
        {
            if (PurchaseController.GetProductInfo(data.Sku) != null)
            {
                // param.price = PurchaseController.GetProductInfo(data.Sku).CurrencyString;
                param.price = this.dummyLocaleButtonText;
            }
            else
            {
                // param.price = "￦ " + data.StoreData.InAppPriceKo.ConvertCommaString();
                param.price = this.dummyLocaleButtonText;
            }
        }
        else
        {
            // param.price = data.GoodsPrice.ConvertCommaString();
            param.price = this.dummyLocaleButtonText;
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

    PassPackageItemView.Params GetPassParam(StoreStorage.RecommendStoreData data)
    {
        PassPackageItemView.Params param = new PassPackageItemView.Params();

        param.background = data.ProductImagePath;
        param.endTime = data.SellEndAt;
        param.timeFunc = () => { return SBTime.Instance.ServerTime; };

        param.isBuy = (GameStorage.PlayerStorage.GetRecommendStoreCounting(data.Code).total == 0);

        dummyLocaleButtonText = LocaleController.GetSystemLocale(40415);

        if (param.isBuy)
        {
            // param.buttonText = LocaleController.GetSystemLocale(202);// "활성화";
            param.buttonText = this.dummyLocaleButtonText;
        }
        else
        {
            // param.buttonText = LocaleController.GetSystemLocale(81); // "활성화 완료";
            param.buttonText = this.dummyLocaleButtonText;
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
}
