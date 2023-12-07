using System;
using System.Linq;
using System.Collections.Generic;

using UnityEngine;
using Random = UnityEngine.Random;
using EnhancedUI;

using Snowballs.Client.Model;
using Snowballs.Sheets;
using Snowballs.Client.Type;
using Snowballs.Client.View;
using Snowballs.Network.Dto;
using Snowballs.Client.Scene;
using Snowballs.Client.Controller;
using Snowballs.Client.Controller.IdCard;
using Snowballs.Client.Controller.Profile;
using Snowballs.Client.Foundation;
using Snowballs.Client.View.IdCard;
using Snowballs.Client.View.Profile;
using Snowballs.Util;
using Snowballs.Sheets.Data;

public static class ViewController
{

    public static CardSmallView.Params GetSmallCardView(MyCardStorage.CardItem cardItem)
    {
        var param = new CardSmallView.Params();

        param.artistPath = cardItem.GetArtistPath(MyCardStorage.SizeType.Small);
        
        // 추후에 GameStorage에서 바꿔야함
        param.borderPath = cardItem.GetFramePath(MyCardStorage.SizeType.Small);
        
        switch (cardItem.grade)
        {
            case CardGradeType.None:
            case CardGradeType.Rank1:
            case CardGradeType.Rank2:
                param.borderTextrue = Resources.Load("NewUI_StarWay/X.SelectCard/1",typeof(Texture2D)) as Texture2D;
                break;
            case CardGradeType.Rank3:
                param.borderTextrue = Resources.Load("NewUI_StarWay/X.SelectCard/1_3",typeof(Texture2D)) as Texture2D;
                break;
            case CardGradeType.Rank4:
                param.borderTextrue = Resources.Load("NewUI_StarWay/X.SelectCard/1_4",typeof(Texture2D)) as Texture2D;
                break;
        }
        
        return param;
    }



    public static CardLargeView.Params GetLargeCardView(MyCardStorage.CardItem cardItem)
    {
        var param = new CardLargeView.Params();

        param.artistPath = cardItem.GetArtistPath(MyCardStorage.SizeType.Large);
        
        // 추후에 GameStorage에서 바꿔야함
        param.borderPath = cardItem.GetFramePath(MyCardStorage.SizeType.Large);

        switch (cardItem.grade)
        {
            case CardGradeType.None:
            case CardGradeType.Rank1:
            case CardGradeType.Rank2:
                param.borderTextrue = Resources.Load("NewUI_StarWay/X.SelectCard/1",typeof(Texture2D)) as Texture2D;
                break;
            case CardGradeType.Rank3:
                param.borderTextrue = Resources.Load("NewUI_StarWay/X.SelectCard/1_3",typeof(Texture2D)) as Texture2D;
                break;
            case CardGradeType.Rank4:
                param.borderTextrue = Resources.Load("NewUI_StarWay/X.SelectCard/1_4",typeof(Texture2D)) as Texture2D;
                break;
        }
        
        return param;
    }


    public static PackageItemView.Params GetPackageParam(StoreStorage.RecommendStoreData data)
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
                param.price = "₩ " + data.StoreData.InAppPriceKo.ConvertCommaString();
            }
        }
        else
        {
            param.price = data.GoodsPrice.ConvertCommaString();
        }

        param.isDetailPopup = data.StoreData.PopUpBool;

        param.isSoldOut = false;
        param.soldOutText = "구매완료";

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


    public static List<ShopGoodsItemView.Param> GetShopGoldParam()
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

    public static List<ShopGoodsItemView.Param> GetShopDiamondParam()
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
                itemParam.bannerImage = data.GoodsBannerImagePath;

                itemParam.payment = PaymentItem.None;

                string sku = string.Empty;

#if UNITY_ANDROID
                sku = data.StoreData.GoogleSku;
#elif UNITY_IOS
                sku = data.StoreData.AppleSku;
#endif
                itemParam.price = (PurchaseController.GetProductInfo(sku) != null) ? PurchaseController.GetProductInfo(sku).CurrencyString : "₩ " + data.InAppPriceKo.ConvertCommaString();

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


    public static SmallList<Data> AddSmallList(SmallList<Data> data, MyCardFilterPopup.RowType type, string header, FilterType filter, List<string> dataList, List<int> dataListSelect, int toogleGruop = 0)
    {
        int value = 0;

        switch (type)
        {
            case MyCardFilterPopup.RowType.Row2:
                value = 2;
                break;

            case MyCardFilterPopup.RowType.Row3:
                value = 3;
                break;
        }

        data.Add(new HeaderData() { title = header });

        int count = (int)Math.Ceiling((double)dataList.Count / (double)value);

        switch (type)
        {
            case MyCardFilterPopup.RowType.Row3:
                for (int i = 0; i < count; i++)
                {
                    int di = value * i;

                    if (i < count - 1)
                    {
                        data.Add(new Row3Data()
                        {
                            index1 = di,
                            text1 = dataList[di],
                            isOn1 = dataListSelect.Contains(di),
                            type1 = filter,
                            toggleGroup1 = toogleGruop,
                            index2 = di + 1,
                            text2 = dataList[di + 1],
                            isOn2 = dataListSelect.Contains(di + 1),
                            type2 = filter,
                            toggleGroup2 = toogleGruop,
                            index3 = di + 2,
                            text3 = dataList[di + 2],
                            isOn3 = dataListSelect.Contains(di + 2),
                            type3 = filter,
                            toggleGroup3 = toogleGruop
                        });
                    }
                    else
                    {
                        if (dataList.Count % value == 1)
                        {
                            data.Add(new Row3Data() { index1 = di, text1 = dataList[di], isOn1 = dataListSelect.Contains(di), type1 = filter, toggleGroup1 = toogleGruop, });
                        }
                        else if (dataList.Count % value == 2)
                        {
                            data.Add(new Row3Data()
                            {
                                index1 = di,
                                text1 = dataList[di],
                                isOn1 = dataListSelect.Contains(di),
                                type1 = filter,
                                toggleGroup1 = toogleGruop,
                                index2 = di + 1,
                                text2 = dataList[di + 1],
                                isOn2 = dataListSelect.Contains(di + 1),
                                type2 = filter,
                                toggleGroup2 = toogleGruop
                            });
                        }
                        else
                        {
                            data.Add(new Row3Data()
                            {
                                index1 = di,
                                text1 = dataList[di],
                                isOn1 = dataListSelect.Contains(di),
                                type1 = filter,
                                toggleGroup1 = toogleGruop,
                                index2 = di + 1,
                                text2 = dataList[di + 1],
                                isOn2 = dataListSelect.Contains(di + 1),
                                type2 = filter,
                                toggleGroup2 = toogleGruop,
                                index3 = di + 2,
                                text3 = dataList[di + 2],
                                isOn3 = dataListSelect.Contains(di + 2),
                                type3 = filter,
                                toggleGroup3 = toogleGruop,
                            });
                        }
                    }
                }
                break;

            case MyCardFilterPopup.RowType.Row2:
                for (int i = 0; i < count; i++)
                {
                    int di = value * i;

                    if (i < count - 1)
                    {
                        data.Add(new Row2Data()
                        {
                            index1 = di,
                            text1 = dataList[di],
                            isOn1 = dataListSelect.Contains(di),
                            type1 = filter,
                            toggleGroup1 = toogleGruop,
                            index2 = di + 1,
                            text2 = dataList[di + 1],
                            isOn2 = dataListSelect.Contains(di + 1),
                            type2 = filter,
                            toggleGroup2 = toogleGruop,
                        });
                    }
                    else
                    {
                        if (dataList.Count % value == 1)
                        {
                            data.Add(new Row2Data() { index1 = di, text1 = dataList[di], isOn1 = dataListSelect.Contains(di), type1 = filter, toggleGroup1 = toogleGruop, });
                        }
                        else
                        {
                            data.Add(new Row2Data()
                            {
                                index1 = di,
                                text1 = dataList[di],
                                isOn1 = dataListSelect.Contains(di),
                                type1 = filter,
                                toggleGroup1 = toogleGruop,
                                index2 = di + 1,
                                text2 = dataList[di + 1],
                                isOn2 = dataListSelect.Contains(di + 1),
                                type2 = filter,
                                toggleGroup2 = toogleGruop,
                            });
                        }
                    }
                }
                break;
        }

        data.Add(new FooterData());

        return data;
    }


    public static MyCardFilterPopup.Params GetMyCardFilterParam(Dictionary<FilterType, List<int>> selectedList = null)
    {
        MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();
        param.Code = 108;
        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
        param.yesBtnLocaleCode = data[4].DesLocale;

        param.datas = new EnhancedUI.SmallList<Data>();

        int gradeCount = GameStorage.MyCardStorage.GradeMaxValue;
        //int levelSectionCount = SBDataSheet.Instance.CardLvGradeSon.Values.Count;
        int memeberCount = GameStorage.ArtistStorage.DisplayArtistCount;
        int themeCount = GameStorage.ThemeStorage.ThemeCount;

        List<string> gradeDataList = new List<string>();
        for (int i = 0; i < gradeCount; i++)
        {
            string str = string.Format("{0}★", i + 1);
            gradeDataList.Add(str);
        }

        // List<string> levelSectionDataList = new List<string>();
        // for (int i = 0; i < levelSectionCount; i++)
        // {
        //     string str = LocaleController.GetLocale(SBDataSheet.Instance.CardLvGradeSon[i + 1].GetCardProfileLocaleByLocale());  //string.Format("{0}단계", i + 1);
        //     levelSectionDataList.Add(str);
        // }

        // 멤버 On/Off 처리 추가 해야함!!!!!!!!!!!!!!!!!

        List<string> memberDataList = new List<string>();
        for (int i = 0; i < memeberCount; i++)
        {
            string str = LocaleController.GetLocale(GameStorage.ArtistStorage.ArtistInfoDisplayList[i].ArtisData.GetArtistLocaleSonByNameLocle()); // string.Format("멤버 {0}", i + 1);
            memberDataList.Add(str);
        }

        List<string> themeDataList = new List<string>();
        for (int i = 0; i < themeCount; i++)
        {
            string str = LocaleController.GetLocale(GameStorage.ThemeStorage.ThemeInfoDisplayList[i].ThemeData.GetThemeLocaleSonByNameLocle());// string.Format("THE WOLRD EP. {0}", i + 1);
            themeDataList.Add(str);
        }

        List<int> gradeSelectedList = new List<int>();
        //List<int> levelSelectedList = new List<int>();
        // List<int> memberSelectedList = new List<int>();
        List<int> themeSelectedList = new List<int>();

        /*if (!isPopup)
        {
            gradeSelectedList = GameStorage.MyCardStorage.GradeSelectedList;
            levelSelectedList = GameStorage.MyCardStorage.LevelSelectedList;
            memberSelectedList = GameStorage.MyCardStorage.MemberSelectedList;
            themeSelectedList = GameStorage.MyCardStorage.ThemeSelectedList;
        }
        else
        {
            foreach (var list in selectedList)
            {
                switch (list.Key)
                {
                    case FilterType.Grade:

                        gradeSelectedList = list.Value;

                        break;

                    case FilterType.Level:

                        levelSelectedList = list.Value;

                        break;

                    case FilterType.Member:

                        memberSelectedList = list.Value;

                        break;

                    case FilterType.Theme:

                        themeSelectedList = list.Value;

                        break;
                }
            }
        }*/

        foreach (var list in selectedList)
        {
            switch (list.Key)
            {
                case FilterType.Grade:

                    gradeSelectedList = list.Value;

                    break;

                // case FilterType.Level:
                //
                //     levelSelectedList = list.Value;
                //
                //     break;

                case FilterType.Member:

                    // memberSelectedList = list.Value;

                    break;

                case FilterType.Theme:

                    themeSelectedList = list.Value;

                    break;
            }
        }


        param.datas = new SmallList<Data>();
        param.datas = ViewController.AddSmallList(param.datas, MyCardFilterPopup.RowType.Row3, LocaleController.GetSystemLocale(390), FilterType.Grade, gradeDataList, gradeSelectedList);
        //param.datas = ViewController.AddSmallList(param.datas, MyCardFilterPopup.RowType.Row3, LocaleController.GetSystemLocale(391), FilterType.Level, levelSectionDataList, levelSelectedList);
        // param.datas = ViewController.AddSmallList(param.datas, MyCardFilterPopup.RowType.Row3, LocaleController.GetSystemLocale(392), FilterType.Member, memberDataList, memberSelectedList);
        param.datas = ViewController.AddSmallList(param.datas, MyCardFilterPopup.RowType.Row2, LocaleController.GetSystemLocale(393), FilterType.Theme, themeDataList, themeSelectedList);


        param.selectedList = new Dictionary<FilterType, List<int>>();
        param.selectedList.Add(FilterType.Grade, new List<int>(gradeSelectedList.ToArray()));
        //param.selectedList.Add(FilterType.Level, new List<int>(levelSelectedList.ToArray()));
        // param.selectedList.Add(FilterType.Member, new List<int>(memberSelectedList.ToArray()));
        param.selectedList.Add(FilterType.Theme, new List<int>(themeSelectedList.ToArray()));

        return param;
    }

    public static MyCardFilterPopup.Params GetMyProfileFilterParam(Dictionary<FilterType, List<int>> selectedList = null)
    {
        MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();
        param.Code = 124;
        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

        param.datas = new EnhancedUI.SmallList<Data>();

        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
        param.yesBtnLocaleCode = 636;

        int gradeCount = 2;
        //int memeberCount = GameStorage.ArtistStorage.DisplayArtistCount;


        List<string> gradeDataList = new List<string>();
        for (int i = 0; i < gradeCount; i++)
        {
            string str;
            if (i == 0)
            {
                str = LocaleController.GetSystemLocale(632);
            }
            else
            {
                str = LocaleController.GetSystemLocale(633);
            }

            gradeDataList.Add(str);
        }

        // 멤버 On/Off 처리 추가 해야함!!!!!!!!!!!!!!!!!.
        // List<string> memberDataList = new List<string>();
        // for (int i = 0; i < memeberCount; i++)
        // {
        //     string str = LocaleController.GetLocale(GameStorage.ArtistStorage.ArtistInfoDisplayList[i].ArtisData.GetArtistLocaleSonByNameLocle());
        //     memberDataList.Add(str);
        // }

        List<int> gradeSelectedList = new List<int>();
        //List<int> memberSelectedList = new List<int>();

        foreach (var list in selectedList)
        {
            switch (list.Key)
            {
                case FilterType.Grade:

                    gradeSelectedList = list.Value;

                    break;

                case FilterType.Member:

                    //memberSelectedList = list.Value;

                    break;
            }
        }


        param.datas = new SmallList<Data>();
        param.datas = ViewController.AddSmallList(param.datas, MyCardFilterPopup.RowType.Row2, LocaleController.GetSystemLocale(631), FilterType.Grade, gradeDataList, gradeSelectedList,1);
        //param.datas = ViewController.AddSmallList(param.datas, MyCardFilterPopup.RowType.Row3, LocaleController.GetSystemLocale(634), FilterType.Member, memberDataList, memberSelectedList);

        param.selectedList = new Dictionary<FilterType, List<int>>();
        param.selectedList.Add(FilterType.Grade, new List<int>(gradeSelectedList.ToArray()));
        //param.selectedList.Add(FilterType.Member, new List<int>(memberSelectedList.ToArray()));

        return param;
    }

    public static MyCardFilterPopup.Params GetBusinessFilterParam(Dictionary<FilterType, List<int>> selectedList = null)
    {
        MyCardFilterPopup.Params param = new MyCardFilterPopup.Params();
        param.Code = 125;
        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

        param.datas = new EnhancedUI.SmallList<Data>();

        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
        param.yesBtnLocaleCode = 645;

        int gradeCount = 2;

        List<string> gradeDataList = new List<string>();
        for (int i = 0; i < gradeCount; i++)
        {
            string str;
            if (i == 0)
            {
                str = LocaleController.GetSystemLocale(642);
            }
            else
            {
                str = LocaleController.GetSystemLocale(643);
            }
            gradeDataList.Add(str);
        }

        List<int> gradeSelectedList = new List<int>();

        foreach (var list in selectedList)
        {
            switch (list.Key)
            {
                case FilterType.Grade:

                    gradeSelectedList = list.Value;

                    break;
            }
        }


        param.datas = new SmallList<Data>();
        param.datas = ViewController.AddSmallList(param.datas, MyCardFilterPopup.RowType.Row2, LocaleController.GetSystemLocale(641), FilterType.Grade, gradeDataList, gradeSelectedList,1);


        param.selectedList = new Dictionary<FilterType, List<int>>();
        param.selectedList.Add(FilterType.Grade, new List<int>(gradeSelectedList.ToArray()));

        return param;
    }

    /*public static void SetMyCardMainFilterData(Dictionary<FilterType, List<int>> selectedList)
    {
        foreach (var list in selectedList)
        {
            switch (list.Key)
            {
                case FilterType.Grade:

                    GameStorage.MyCardStorage.GradeSelectedList = list.Value;

                    break;

                case FilterType.Level:

                    GameStorage.MyCardStorage.LevelSelectedList = list.Value;

                    break;

                case FilterType.Member:

                    GameStorage.MyCardStorage.MemberSelectedList = list.Value;

                    break;

                case FilterType.Theme:

                    GameStorage.MyCardStorage.ThemeSelectedList = list.Value;

                    break;
            }
        }
    }*/

    public static List<MyCardStorage.CardItem> GetFilterOrderCardItem(bool isHave, Dictionary<FilterType, List<int>> selectedList)
    {
        List<MyCardStorage.CardItem> cardItems = new List<MyCardStorage.CardItem>();

        var enumerator = GameStorage.MyCardStorage.MyCardDictionary.GetEnumerator();
        while (enumerator.MoveNext())
        {
            try
            {
                var cardItem = enumerator.Current.Value;

                // 가지고 있는것들만 리스트 만들때.
                if (SBTime.Instance.ServerTime >= cardItem.CardData.DT_CardOpen)
                {
                    if (isHave)
                    {
                        if (cardItem.grade > CardGradeType.None)
                        {
                            cardItems.Add(cardItem);
                        }
                    }
                    else
                    {
                        cardItems.Add(cardItem);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning(e);
            }
        }

        foreach (var list in selectedList)
        {
            GameStorage.MyCardStorage.CardListFilterling(ref cardItems, list.Key, list.Value);
            GameStorage.MyCardStorage.CardListSorting(ref cardItems, (SortType)GameStorage.MyCardSortType, (OrderType)GameStorage.MyCardOrderType);
        }

        return cardItems;
    }


    public static List<ThemeStorage.ThemeInfoData> GetFilterOrderThemeItem(Dictionary<FilterType, List<int>> selectedList)
    {
        List<ThemeStorage.ThemeInfoData> themeItems = new List<ThemeStorage.ThemeInfoData>();

        var enumerator = GameStorage.ThemeStorage.ThemeInfoMap.GetEnumerator();
        while (enumerator.MoveNext())
        {
            try
            {
                var themeItem = enumerator.Current.Value;

                if (themeItem.CardItems != null && themeItem.CardItems.Count > 0)
                {
                    themeItems.Add(themeItem);
                }

            }
            catch (Exception e)
            {
                Debug.LogWarning(e);
            }
        }

        foreach (var list in selectedList)
        {
            GameStorage.ThemeStorage.ThemeListFilterling(ref themeItems, list.Key, list.Value);
        }

        GameStorage.ThemeStorage.ThemeListSorting(ref themeItems, (SortType)GameStorage.MyCardThemeSortType, (OrderType)GameStorage.MyCardThemeOrderType);

        return themeItems;
    }

    public static void GetCardListSorting(List<MyCardStorage.CardItem> list, SortType sortType, OrderType orderType)
    {
        GameStorage.MyCardStorage.CardListSorting(ref list, sortType, orderType);
    }
    public static void GetFrameListSorting(List<PlayerStorage.FrameItem> list, FrameSortType sortType, OrderType orderType)
    {
        GameStorage.PlayerStorage.FrameListSorting(ref list, sortType, orderType);
    }
    
    public static void GetMusicListSorting(List<RhythmGameStorage.SongData> list, SongSortType sortType, OrderType orderType)
    {
        GameStorage.RhythmGameStorage.SongListSorting(ref list, sortType, orderType);
    }


    public static void SetEnjoyCard(SonCardDto card)
    {
        MyCardStorage.CardItem cardItem = new MyCardStorage.CardItem(card);
        GameStorage.MyCardStorage.SetEnjoyCard(cardItem);
    }

    public static void OpenAvailableRecommendPackageListPopup(Action onClose = null)
    {
        List<StoreStorage.RecommendStoreData> displayRecommendStoreList = GameStorage.StoreStorage.RecommendStoreDisplayList;
        RecommendStoreListPopup.Params p = new RecommendStoreListPopup.Params();
        p.packageList = displayRecommendStoreList;

        Popup.Load("Store/RecommendStoreListPopup", p, (popup, result) =>
        {
            if (result.isOnOk)
            {
                LoadingIndicator.Show();
                GameStorage.ShopPageType = ShopPageType.Recommend;
                SceneController.OpenScene(SceneController.Scene.Shop, () =>
                {
                    LoadingIndicator.Hide();
                });   
            }
            onClose?.Invoke();
        });
    }


    public static void OpenRecommendPackagePopup(int code)
    {
        if (!GameStorage.StoreStorage.RecommendStoreMap.ContainsKey(code))
        {
            // 추천상품에 들어있지 않은 코드. return 해서 해당 버튼을 지우거나한다.
            return;
        }

        var item = GameStorage.StoreStorage.RecommendStoreMap[code];

        var now = SBTime.Instance.ServerTime;
        if (!item.IsDisplayed(now))
        {
            // 판매중인 시간이 아님. return 해서 해당 버튼을 지우거나한다.
            return;
        }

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
            if (PurchaseController.GetProductInfo(item.Sku) != null)
            {
                detailPopup.price = PurchaseController.GetProductInfo(item.Sku).CurrencyString;
            }
            else
            {
                detailPopup.price = "₩ " + item.StoreData.InAppPriceKo.ConvertCommaString();
            }
        }
        else
        {
            detailPopup.price = item.GoodsPrice.ConvertCommaString();
        }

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

        if (item.InAppBool)
        {
            detailPopup.infomationText = LocaleController.GetSystemLocale(205);
        }

        detailPopup.soldOutText = LocaleController.GetSystemLocale(212);

        Popup.Load("PackageBuyPopup", detailPopup, (pop, result) =>
        {
            if (result.isOnOk)
            {
                // 상품 구매 완료.
                //  return 해서 구매가능 카운트가 0이면 해당 버튼을 지우거나한다.
            }
            else
            {

            }
        });

    }


    public static void OpenBirthDatePopup(Action<bool> callbak = null)
    {
        BirthDateInputPopup.Params param = new BirthDateInputPopup.Params();

        param.Code = 73;

        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
        param.contextLocaleCode = data[0].DesLocale;
        param.sideContextLocaleCode = data[1].DesLocale;
        param.placeholderText = "";// LocaleController.GetSystemLocale(data[1].GetSystemLocaleByDesLocale());
        param.noBtnLocaleCode = data[2].DesLocale;
        param.yesBtnLocaleCode = data[3].DesLocale;

        param.LimitCount = 8;

        Action<BirthDateInputPopup, string> action = (inputPopup, str) =>
        {

        };

        param.tryConfirmCallback = (pop, message) =>
        {
            DateTime birthDate;

            if (DateTime.TryParseExact(message, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out birthDate))
            {
                if (birthDate.Year < 1900)
                {
                    pop.Hide();
                    ViewController.OpenConfirmPopup(74, (isOk) =>
                    {
                        pop.Show();
                    });
                }
                else if (birthDate >= SBTime.Instance.ServerTime)
                {
                    pop.Hide();
                    ViewController.OpenConfirmPopup(74, (isOk) =>
                    {
                        pop.Show();
                    });
                }
                else
                {
                    GameStorage.SetBirthDate = SBTime.Instance.ServerTime;
                    SBDebug.Log("birthDate = " + birthDate);
                    pop.OnTriggerOk();
                }
            }
            else
            {
                pop.Hide();
                ViewController.OpenConfirmPopup(74, (isOk) =>
                {
                    pop.Show();
                });
            }
        };

        param.confirmCallback = action;

        var popup = Popup.Load("BirthDateInputPopup", param, (popup, result) =>
        {
            callbak(result.isOnOk);
        });
    }



    public static void OpenBuyHeartPopup(Action callback = null, bool needMoveToShopScene = false)
    {
        BuyHeartPopup.Params popup = new BuyHeartPopup.Params();

        //GameScene 상단 하트 + 버튼을 통한 접근시 팝업코드가 다르다.
        if (!needMoveToShopScene) popup.Code = 31;
        else popup.Code = 16;

        var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

        popup.contextLocaleCode = data[0].DesLocale;
        popup.heartPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[popup.Code].GetSystemResourceByDesImage());
        popup.buyButtonText = LocaleController.GetSystemLocale(data[1].DesLocale);

        popup.data = SBDataSheet.Instance.StagePurchaseInfo[4];
        popup.price = SBDataSheet.Instance.StagePurchaseInfo[4].PriceValue.ConvertCommaString();

        int itemProductionCode = SBDataSheet.Instance.StagePurchaseInfo[4].PriceItem;
        int itemResourceCode = SBDataSheet.Instance.ItemProduction[itemProductionCode].IconImage;
        ItemResource itemResource = SBDataSheet.Instance.ItemResource[itemResourceCode];
        popup.buttonIconPath = TextureController.GetTexturePath(itemResource);

        var recommendStoreDataPool = GameStorage.StoreStorage.GetRecommendStorePackagesByPopupCode(popup.Code);

        if (recommendStoreDataPool.Count > 0)
        {
            int rndIndex = Random.Range(0, recommendStoreDataPool.Count);
            var recommendData = recommendStoreDataPool[rndIndex];

            if (recommendData != null)
            {
                popup.recommendStoreData = recommendData;
                popup.packageParam = ViewController.GetPackageParam(recommendData);
            }
            else
            {
                popup.packageParam = null;
            }
        }

        popup.revokeText = LocaleController.GetSystemLocale(26);
        popup.needMoveToShopScene = needMoveToShopScene;


        Popup.Load("BuyHeartPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback();
        });
    }

    public static void OpenCloverBuyPopup(Action<bool> callback = null)
    {
        BuyCloverPopup.Params popup = new BuyCloverPopup.Params();

        popup.Code = 100;

        var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

        popup.contextLocaleCode = data[0].DesLocale;
        popup.cloverPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[popup.Code].GetSystemResourceByDesImage());
        popup.buyButtonText = LocaleController.GetSystemLocale(data[1].DesLocale);

        popup.data = SBDataSheet.Instance.StagePurchaseInfo[9];
        popup.price = SBDataSheet.Instance.StagePurchaseInfo[9].PriceValue.ConvertCommaString();

        int itemProductionCode = SBDataSheet.Instance.StagePurchaseInfo[9].PriceItem;
        int itemResourceCode = SBDataSheet.Instance.ItemProduction[itemProductionCode].IconImage;
        ItemResource itemResource = SBDataSheet.Instance.ItemResource[itemResourceCode];
        popup.buttonIconPath = TextureController.GetTexturePath(itemResource);

        var recommendStoreDataPool = GameStorage.StoreStorage.GetRecommendStorePackagesByPopupCode(popup.Code);

        if (recommendStoreDataPool.Count > 0)
        {
            int rndIndex = Random.Range(0, recommendStoreDataPool.Count);
            var recommendData = recommendStoreDataPool[rndIndex];

            if (recommendData != null)
            {
                popup.recommendStoreData = recommendData;
                popup.packageParam = ViewController.GetPackageParam(recommendData);
            }
            else
            {
                popup.packageParam = null;
            }
        }

        popup.revokeText = LocaleController.GetSystemLocale(26);

        Popup.Load("BuyCloverPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }

    public static void OpenRhythmTicketBuyPopup(Action<bool> callback = null)
    {
        BuyRhythmTicketPopup.Params popup = new BuyRhythmTicketPopup.Params();

        popup.Code = 130;

        var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

        popup.contextLocaleCode = data[0].DesLocale;
        popup.rhythmTicketPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[popup.Code].GetSystemResourceByDesImage());
        popup.buyButtonText = LocaleController.GetSystemLocale(data[1].DesLocale);

        popup.data = SBDataSheet.Instance.StagePurchaseInfo[10];
        popup.price = SBDataSheet.Instance.StagePurchaseInfo[10].PriceValue.ConvertCommaString();

        int itemProductionCode = SBDataSheet.Instance.StagePurchaseInfo[10].PriceItem;
        int itemResourceCode = SBDataSheet.Instance.ItemProduction[itemProductionCode].IconImage;
        ItemResource itemResource = SBDataSheet.Instance.ItemResource[itemResourceCode];
        popup.buttonIconPath = TextureController.GetTexturePath(itemResource);

        var recommendStoreDataPool = GameStorage.StoreStorage.GetRecommendStorePackagesByPopupCode(popup.Code);

        if (recommendStoreDataPool.Count > 0)
        {
            int rndIndex = Random.Range(0, recommendStoreDataPool.Count);
            var recommendData = recommendStoreDataPool[rndIndex];

            if (recommendData != null)
            {
                popup.recommendStoreData = recommendData;
                popup.packageParam = ViewController.GetPackageParam(recommendData);
            }
            else
            {
                popup.packageParam = null;
            }
        }

        popup.revokeText = LocaleController.GetSystemLocale(26);

        Popup.Load("BuyRhythmTicketPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }

    public static void OpenBuyGoldPopup(Action<bool> callback = null)
    {
        BuyGoldPopup.Params popup = new BuyGoldPopup.Params();
        popup.Code = 34;

        var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

        // popup.contextLocaleCode = data[0].DesLocale;
        popup.imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[popup.Code].GetSystemResourceByDesImage());

        popup.goldSoreDataParams = GameStorage.StoreStorage.GoldStoreDisplayList;
        popup.goldviewParams = ViewController.GetShopGoldParam();

        var recommendData = GameStorage.StoreStorage.GetRecommendProductData(RecommendInPopupType.BuyGold);

        popup.revokeText = LocaleController.GetSystemLocale(26);

        if (recommendData != null)
        {
            popup.recommendStoreData = recommendData;
            popup.packageParam = ViewController.GetPackageParam(recommendData);
        }
        else
        {
            popup.packageParam = null;
        }

        Popup.Load("BuyGoldPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }

    public static void OpenBuyDiamondPopup(Action<bool> callback = null)
    {
        BuyDiamondListPopup.Params popup = new BuyDiamondListPopup.Params();
        popup.Code = 102;

        var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

        popup.diamondStoreDataList = GameStorage.StoreStorage.DiamondStoreDisplayList;
        popup.diamondViewParams = ViewController.GetShopDiamondParam();

        popup.revokeText = LocaleController.GetSystemLocale(26);
        popup.packageParam = null;

        Popup.Load("BuyDiamondListPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }

    public static void OpenBuyUnlimitedPopup(PaymentItem item, Action<bool> callback = null)
    {
        BuyUnlimitedPopup.Params popup = new BuyUnlimitedPopup.Params();

        RecommendInPopupType recommendInPopupType = RecommendInPopupType.BuySlotItem1;

        switch (item)
        {
            case PaymentItem.SlotItem1:
                popup.Code = 35;
                popup.data = SBDataSheet.Instance.StagePurchaseInfo[5];
                popup.price = SBDataSheet.Instance.StagePurchaseInfo[5].PriceValue.ConvertCommaString();
                recommendInPopupType = RecommendInPopupType.BuySlotItem1;
                break;

            case PaymentItem.SlotItem2:
                popup.Code = 36;
                popup.data = SBDataSheet.Instance.StagePurchaseInfo[6];
                popup.price = SBDataSheet.Instance.StagePurchaseInfo[6].PriceValue.ConvertCommaString();
                recommendInPopupType = RecommendInPopupType.BuySlotItem2;
                break;

            case PaymentItem.SlotItem3:
                popup.Code = 37;
                popup.data = SBDataSheet.Instance.StagePurchaseInfo[7];
                popup.price = SBDataSheet.Instance.StagePurchaseInfo[7].PriceValue.ConvertCommaString();
                recommendInPopupType = RecommendInPopupType.BuySlotItem3;
                break;
        }

        var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

        popup.contextLocaleCode = data[0].DesLocale;
        popup.itemPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[popup.Code].GetSystemResourceByDesImage());

        int itemProductionCode = popup.data.PriceItem;
        int itemResourceCode = SBDataSheet.Instance.ItemProduction[itemProductionCode].IconImage;
        ItemResource itemResource = SBDataSheet.Instance.ItemResource[itemResourceCode];
        popup.buttonIconPath = TextureController.GetTexturePath(itemResource);

        popup.buyButtonText = LocaleController.GetSystemLocale(data[1].DesLocale);

        popup.revokeText = LocaleController.GetSystemLocale(26);

        // 수정해야함.
        var recommendDataPool = GameStorage.StoreStorage.GetRecommendStorePackagesByPopupCode(popup.Code);

        if (recommendDataPool.Count > 0)
        {
            int rndIndex = Random.Range(0, recommendDataPool.Count);
            StoreStorage.RecommendStoreData recommendData = recommendDataPool[rndIndex];
            if (recommendData != null)
            {
                popup.recommendStoreData = recommendData;
                popup.packageParam = ViewController.GetPackageParam(recommendData);
            }
            else { popup.packageParam = null; }
        }
        else { popup.packageParam = null; }

        Popup.Load("BuyUnlimitedPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }

    public static void OpenRewardPopup(string headerText, AcquiredItemDto rewards, Action callback = null, bool isSkipCard = false)
    {
        ViewController.OpenRewardPopup(rewards, callback, isSkipCard, headerText);
    }

    public static void OpenTestRewardPopup()
    {
        VariationItemDto[] dummyItemDto = { new(10035, 1) };
        AcquiredItemDto dummyAcquiredItemDto = new AcquiredItemDto(dummyItemDto, null);
        dummyAcquiredItemDto.sonCards = new[]
        {
            new SonCardDto(
                34, 
                0, 
                1, 
                1, 
                new int[0], 
                new PartDto[0], 
                String.Empty,
                "A00000048",
                "2023-07-11T02:47:30.000Z"
            )
        };
        
        OpenRewardPopup(dummyAcquiredItemDto);
    }

    public static void OpenTestMagazinePopup()
    {
        // 로비 처음 들어올때 체크해서 있으면 띄우는 형식으로 구현하면 됨.
        MagazineReceivePopup.Params param = new MagazineReceivePopup.Params();
        param.Code = 51;

        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
        var magazineData = SBDataSheet.Instance.SpecialMagazineInfo[1];

        param.dummyContext = string.Format(LocaleController.GetMagazineLocale(9999), LocaleController.GetLocale(magazineData.GetMagazineLocaleByTitleLocale()));
        param.yesBtnLocaleCode = data[1].DesLocale;

        param.imagePath = TextureController.GetTexturePath(magazineData.GetMagazineResourceByCoverImage());

        CommonProcessController.PlayVoice(AudioController.VoiceBundle.GetMagazine);

        string playerPrefsString = string.Format("SpecialMagazine_{0}", magazineData.Code);

        PlayerPrefs.SetString(playerPrefsString, "1");

        Popup.Load("Album/MagazineReceivePopup", param, (pop, result) =>
        {
            if(GameStorage.MagazineStorage.SpecialMagazineRewards.Count > 0)
                GameStorage.MagazineStorage.SpecialMagazinePopupCodes.RemoveAt(0);
        });
    }
    
    // 추후에 서버에서 어떠한 방식으로 오는지에 따라 수정 필요.!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    public static void OpenRewardPopup(AcquiredItemDto rewards, Action callback = null, bool isSkipCard = false, string headerText = null)
    {
        // 카드가 있을경우 카드 먼저 보여준다.
        if (rewards.sonCards != null && rewards.sonCards.Length > 0 && !isSkipCard)
        {
            ViewController.OpenCardRewardPopup(rewards, () =>
            {
                List<VariationItemDto> items = rewards.acquiredItems.ToList();

                // 카드는 보여줄필요 없으니까 빼준다.
                var showItems = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.CardSon);

                if (showItems == null || showItems.Count == 0)
                {
                    if (callback != null) callback();
                }
                else
                {
                    ViewController.OpenRewardPopup(showItems, () =>
                    {
                        ViewController.CheckSpecialMagazinePicture(showItems);
                        ViewController.OpenPicturePopup(rewards, () =>
                        {
                            if (callback != null) callback();
                        });
                    }, headerText);
                }
            });
        }
        else
        {
            List<VariationItemDto> items = rewards.acquiredItems.ToList();

            // 카드는 보여줄필요 없으니까 빼준다.
            var showItems = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.CardSon);

            if(isSkipCard)
                showItems = showItems.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.LevelUpItem);

            ViewController.OpenRewardPopup(showItems, () =>
            {
                ViewController.CheckSpecialMagazinePicture(showItems);
                ViewController.OpenPicturePopup(rewards, () =>
                {
                    if (callback != null) callback();
                });
            }, headerText);
        }
    }



    public static void OpenStarRewardPopup(AcquiredItemDto rewards, Action callback = null, bool isSkipCard = false, string headerText = null)
    {
        // 카드가 있을경우 카드 먼저 보여준다.
        if (rewards.sonCards != null && rewards.sonCards.Length > 0 && !isSkipCard)
        {
            ViewController.OpenCardRewardPopup(rewards, () =>
            {
                List<VariationItemDto> items = rewards.acquiredItems.ToList();

                // 카드는 보여줄필요 없으니까 빼준다.
                var showItems = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.CardSon);

                if (showItems == null || showItems.Count == 0)
                {
                    if (callback != null) callback();
                }
                else
                {
                    ViewController.OpenStarRewardPopup(showItems, () =>
                    {
                        ViewController.CheckSpecialMagazinePicture(showItems);
                        ViewController.OpenPicturePopup(rewards, () =>
                        {
                            if (callback != null) callback();
                        });
                    }, headerText);
                }
            });
        }
        else
        {
            List<VariationItemDto> items = rewards.acquiredItems.ToList();

            // 카드는 보여줄필요 없으니까 빼준다.
            var showItems = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.CardSon);

            if (isSkipCard)
                showItems = showItems.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.LevelUpItem);

            ViewController.OpenStarRewardPopup(showItems, () =>
            {
                ViewController.CheckSpecialMagazinePicture(showItems);
                ViewController.OpenPicturePopup(rewards, () =>
                {
                    if (callback != null) callback();
                });
            }, headerText);
        }
    }





    public static void CheckSpecialMagazinePicture(List<VariationItemDto> items)
    {
        var pictures = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType == ItemDataItemType.SpecialMagazinePicture);
        GameStorage.MagazineStorage.SpecialMagazineRewards.Clear();
        for (int i = 0; i < pictures.Count; i++)
        {
            var pictureCode = SBDataSheet.Instance.ItemProduction[pictures[i].code].ConnectCode;
            GameStorage.MagazineStorage.SpecialMagazineRewards.Add(pictureCode);

            DotController.AddSpecialPicture(pictureCode);
        }
    }

    private static void OpenRewardPopup(List<VariationItemDto> items, Action callback = null, string headerText = null)
    {
        items = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.SpecialMagazinePicture);
        items = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.ItemBox);
        items = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.ItemRandomBox);
        items = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.WishPoint);

        if (items != null && items.Count > 0)
        {
            OpenPageRewardPopup(items, Mathf.CeilToInt((float)items.Count / 8f), 1, () =>
            {
                if (callback != null) callback();
            }, headerText);
        }
        else
        {
            if (callback != null) callback();
        }
    }

    private static void OpenPageRewardPopup(List<VariationItemDto> items, int maxPage, int currentPage, Action callback = null, string headerText = null)
    {
        RewardReceivePopup.Params param = new RewardReceivePopup.Params();
        param.Code = 38;
        param.dummyYesBtnContext = LocaleController.GetSystemLocale(12041);

        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
        //param.contextLocaleCode = data[0].DesLocale;
        param.dummyHeaderText = headerText != null ? headerText : LocaleController.GetSystemLocale(12040);

        param.sideContextLocaleCode = data[1].DesLocale;

        if(maxPage > 1)
        {
            param.isPage = true;
            param.pageText = string.Format("{0} / {1}", currentPage, maxPage);
        }
        
        param.rewardParams = new List<RewardItemView.Param>();

        int itemCount = items.Count;
        //  8 =리워드 팝업에 보여지는 MaxCount.
        if (items.Count > 8)
        {
            itemCount = 8;
        }

        for (int i = 0; i < itemCount; i++)
        {
            if ((ItemDataItemType)SBDataSheet.Instance.ItemProduction[items[i].code].ItemType == ItemDataItemType.ItemBox
                || (ItemDataItemType)SBDataSheet.Instance.ItemProduction[items[i].code].ItemType == ItemDataItemType.ItemRandomBox)
            {
                continue;
            }

            RewardItemView.Param item = new RewardItemView.Param();

            item.itemCode = items[i].code;
            item.itemPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemProduction[items[i].code].GetItemResourceByIconImage());
            item.itemName = LocaleController.GetLocale(SBDataSheet.Instance.ItemProduction[items[i].code].GetItemLocaleByNameLocale());
            item.count = items[i].count.ConvertCommaString();

            param.rewardParams.Add(item);
        }

        RewardReceivePopup rewardPopup = Popup.Load("RewardReceivePopup", param, (popup, result) =>
        {
            for (int i = 0; i < itemCount; i++)
            {
                items.RemoveAt(0);
            }

            if (items.Count > 0)
            {
                OpenPageRewardPopup(items, maxPage, currentPage + 1, callback, headerText);
            }
            else
            {
                if (callback != null) callback();
            }

        }) as RewardReceivePopup;
    }

    private static void OpenStarRewardPopup(List<VariationItemDto> items, Action callback = null, string headerText = null)
    {
        items = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.SpecialMagazinePicture);
        items = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.ItemBox);
        items = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.ItemRandomBox);
        items = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType != ItemDataItemType.WishPoint);

        if (items != null && items.Count > 0)
        {
            StarBoxRewardReceivePopup.Params param = new StarBoxRewardReceivePopup.Params();
            param.Code = 38;
            param.dummyYesBtnContext = LocaleController.GetSystemLocale(12041);

            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            //param.contextLocaleCode = data[0].DesLocale;
            param.dummyHeaderText = LocaleController.GetSystemLocale(12040);
            param.sideContextLocaleCode = data[1].DesLocale;
            param.dummyContext = LocaleController.GetSystemLocale(15021);

            param.rewardParams = new List<RewardItemView.Param>();


            List<VariationItemDto> duplicateList = new List<VariationItemDto>();

            for (int i = 0; i < items.Count; i++)
            {
                if ((ItemDataItemType)SBDataSheet.Instance.ItemProduction[items[i].code].ItemType == ItemDataItemType.ItemBox
                  || (ItemDataItemType)SBDataSheet.Instance.ItemProduction[items[i].code].ItemType == ItemDataItemType.ItemRandomBox)
                {
                    continue;
                }

                // 중복 코드가 존재하면.
                if(duplicateList.Exists(x => x.code == items[i].code))
                {
                    var existsItem = duplicateList.Find(x => x.code == items[i].code);

                    existsItem.count += items[i].count;
                }
                else
                {
                    duplicateList.Add(items[i]);
                }
            }

            for (int i = 0; i < duplicateList.Count; i++)
            {
                if ((ItemDataItemType)SBDataSheet.Instance.ItemProduction[duplicateList[i].code].ItemType == ItemDataItemType.ItemBox
                    || (ItemDataItemType)SBDataSheet.Instance.ItemProduction[duplicateList[i].code].ItemType == ItemDataItemType.ItemRandomBox)
                {
                    continue;
                }

                RewardItemView.Param item = new RewardItemView.Param();

                item.itemCode = duplicateList[i].code;
                item.itemPath = TextureController.GetTexturePath(SBDataSheet.Instance.ItemProduction[duplicateList[i].code].GetItemResourceByIconImage());
                item.itemName = LocaleController.GetLocale(SBDataSheet.Instance.ItemProduction[duplicateList[i].code].GetItemLocaleByNameLocale());
                item.count = duplicateList[i].count.ConvertCommaString();

                param.rewardParams.Add(item);
            }

            StarBoxRewardReceivePopup rewardPopup = Popup.Load("StarBoxRewardReceivePopup", param, (popup, result) =>
            {
                if (callback != null) callback();
            }) as StarBoxRewardReceivePopup;

            //if (!string.IsNullOrEmpty(headerText))
            //{
            //    rewardPopup.UpdateContext(param.dummyHeaderText);
            //}
        }
        else
        {
            if (callback != null) callback();
        }
    }



    private static void OpenCardRewardPopup(AcquiredItemDto rewards, Action callback = null)
    {
        CardReceivePopup.Params param = new CardReceivePopup.Params();
        param.Code = 38;

        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
        param.contextLocaleCode = data[0].DesLocale;
        param.sideContextLocaleCode = data[1].DesLocale;

        param.rewardParams = new List<CardRewardItemView.Param>();

        List<SonCardDto> cards = rewards.sonCards.ToList();

        List<VariationItemDto> items = rewards.acquiredItems.ToList();

        // 카드만 보여줘야하니깐 카드 아이템만 뽑아냄.
        var cardItems = items.FindAll(x => (ItemDataItemType)SBDataSheet.Instance.ItemProduction[x.code].ItemType == ItemDataItemType.CardSon);

        Dictionary<int, int> cardGetList = new Dictionary<int, int>();

        for (int i = 0; i < cards.Count; i++)
        {
            /*if ((ItemDataItemType)SBDataSheet.Instance.ItemProduction[cards[i].code].ItemType == ItemDataItemType.ItemBox
                || (ItemDataItemType)SBDataSheet.Instance.ItemProduction[cards[i].code].ItemType == ItemDataItemType.ItemRandomBox)
            {
                continue;
            }*/

            var rewardCardData = GameStorage.MyCardStorage.MyCardDictionary[cards[i].code];

            CardRewardItemView.Param cardItem = new CardRewardItemView.Param();

           // GachaPopup.GachaItemParam cardItem = new GachaPopup.GachaItemParam();
            cardItem.itemType = ItemDataItemType.CardSon;

        //    var cardData = rewardCardData.carSBDataSheet.Instance.CardInfoSon[acquiredItem.ConnectCode];
            SonCardDto dto = new SonCardDto(rewardCardData.CardData.Code, 0, 0, 0, null, null, "", "", "");
            var card = new MyCardStorage.CardItem(dto);

            cardItem.cardParam = ViewController.GetLargeCardView(card);

            cardItem.artistNamePath = TextureController.GetTexturePath(card.ArtistData.GetArtistResourceSonByNameImage());
            cardItem.itemName = card.CardName;
            
            int plusValue = (cardGetList.ContainsKey(rewardCardData.CardData.Code)) ? cardGetList[rewardCardData.CardData.Code] : 0;
            int playerItemCount = GameStorage.PlayerStorage.GetPlayerItemCount(rewardCardData.CardData.StarUpItem);

            var grade = (CardGradeType)((int)GameStorage.MyCardStorage.MyCardDictionary[rewardCardData.CardData.Code].grade);

            var toReachGradeCnt = GameStorage.MyCardStorage.MyCardDictionary[rewardCardData.CardData.Code].GetTotalRankUpItemToReachGrade(grade);
                        
            if (toReachGradeCnt + playerItemCount + plusValue >= GameStorage.MyCardStorage.MyCardDictionary[rewardCardData.CardData.Code].GetTotalRankUpItemCnt())
            {
                cardItem.openType = GachaPopup.CardGachaOpenType.Max;
                cardItem.count = string.Format("x{0}", SBDataSheet.Instance.GameConfig[15].integerValue);
            }
                        
            else if (grade + toReachGradeCnt + playerItemCount + plusValue > 0)
            {
                cardItem.openType = GachaPopup.CardGachaOpenType.Duplication;
                cardItem.itemPath = TextureController.GetTexturePath(rewardCardData.CardData.GetItemProductionByStarUpItem().GetItemResourceByIconImage());
                cardItem.count = string.Format("x{0}", cardItems[i].count);
                cardItem.isNew = false;
            }
            else
            {
                cardItem.openType = GachaPopup.CardGachaOpenType.Normal;
                cardItem.isNew = true;
            }

            //param.itemParams.Add(cardItem);
            param.rewardParams.Add(cardItem);

            if (cardGetList.ContainsKey(rewardCardData.CardData.Code))
            {
                cardGetList[rewardCardData.CardData.Code] += 1;
            }
            else
            {
                cardGetList.Add(rewardCardData.CardData.Code, 1);
            }


            /*item.artistPath = rewardCardData.GetArtistPath(MyCardStorage.SizeType.Large);
            item.grade = (CardGradeType)cards[i].grade;
            item.title = "이름표시추가예정";// LocaleController.GetLocale(rewardCardData.CardData.GetCardProfileLocaleByNameLocale());
            item.isNew = rewardCardData.grade == CardGradeType.None;
            item.isMaxGrade = (CardGradeType)cards[i].grade == GameStorage.MyCardStorage.HighestGrade;

            item.getCount = cards[i].exp - rewardCardData.Raw.exp;

            item.maxCount = SBDataSheet.Instance.CardGrade[cards[i].grade].NeedExp;

            int current = (rewardCardData.grade == CardGradeType.None) ? 0 : SBDataSheet.Instance.CardGrade[(int)rewardCardData.grade].CumExp;

            item.currentCount = cards[i].exp - current;

            if (item.grade == GameStorage.MyCardStorage.HighestGrade)
            {
                item.isMileage = true;

                for (int j = 0; j < cardItems.Count; j++)
                {
                    if (cards[i].code == SBDataSheet.Instance.ItemProduction[cardItems[j].code].ConnectCode)
                    {
                        item.mileageCount = (int)cardItems[j].count;
                    }
                }
            }
            else
            {
                int max = SBDataSheet.Instance.CardGrade[(int)GameStorage.MyCardStorage.HighestGrade].CumExp - SBDataSheet.Instance.CardGrade[cards[i].grade].CumExp;

                // Max 상태.
                if (item.getCount == 0)
                {
                    item.isMileage = true;

                    for (int j = 0; j < cardItems.Count; j++)
                    {
                        if (cards[i].code == SBDataSheet.Instance.ItemProduction[cardItems[j].code].ConnectCode)
                        {
                            item.mileageCount = (int)cardItems[j].count;
                        }
                    }
                }
                else if (item.currentCount >= max && item.getCount > 0)
                {
                    for (int j = 0; j < cardItems.Count; j++)
                    {
                        if (cards[i].code == SBDataSheet.Instance.ItemProduction[cardItems[j].code].ConnectCode)
                        {
                            if ((int)cardItems[j].count - item.getCount != 0)
                            {
                                item.isMileage = true;
                                item.mileageCount = (int)cardItems[j].count - item.getCount;
                            }
                        }
                    }
                }
            }*/

            //param.rewardParams.Add(item);
        }

        var rewardPopup = Popup.Load("CardReceivePopup", param, (popup, result) =>
        {
            if (callback != null) callback();
        });
    }

    private static void OpenPicturePopup(AcquiredItemDto rewards, Action callback = null)
    {
        if (GameStorage.MagazineStorage.SpecialMagazineRewards.Count == 0)
        {
            if (callback != null)
                callback();

            return;
        }

        // 로비 처음 들어올때 체크해서 있으면 띄우는 형식으로 구현하면 됨.
        PictureReceivePopup.Params param = new PictureReceivePopup.Params();
        param.Code = 52;

        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
        var pictureData = SBDataSheet.Instance.SpecialMagazinePicture[GameStorage.MagazineStorage.SpecialMagazineRewards[0]];

        param.dummyContext = string.Format(LocaleController.GetMagazineLocale(9998), LocaleController.GetLocale(pictureData.GetItemProductionByOpenMagazineItem().GetItemLocaleByNameLocale()));
        param.yesBtnLocaleCode = data[1].DesLocale;
        param.noBtnLocaleCode = data[2].DesLocale;
        param.dummyHeaderText = LocaleController.GetSystemLocale(12040);

        param.imagePath = TextureController.GetTexturePath(pictureData.GetMagazineResourceBySmallImage());

        param.Enjoy = (pop) =>
        {
            // 일반과 이벤트 처리 필요.
            GameStorage.MagazinePageType = MagazineType.Special;

            List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

            var path = TextureController.GetTexturePath(pictureData.GetMagazineResourceByLargeImage());

            pathList.Add(path);

            LoadingIndicator.Show();
            TextureController.PreloadTexture(pathList, (result) =>
            {
                GameStorage.MagazineStorage.SpecialMagazineRewards.RemoveAt(0);

                GameStorage.ItemStorage.GetReward(rewards);

                GameStorage.SelectedMagazineCode = pictureData.Group;

                var pictures = GameStorage.MagazineStorage.SpecialPictureListByOrderIndex(pictureData.Group);

                List<SpecialMagazinePicture> OpenSpecialPictureList = new List<SpecialMagazinePicture>();

                for (int i = 0; i < pictures.Count; i++)
                {
                    if (GameStorage.MagazineStorage.CheckSpecialMagazinePicture(pictures[i].Code))
                    {
                        OpenSpecialPictureList.Add(pictures[i]);
                    }
                }

                for (int i = 0; i < OpenSpecialPictureList.Count; i++)
                {
                    if (OpenSpecialPictureList[i].Code == pictureData.Code)
                    {
                        GameStorage.SelectedPictureDataIndex = i;
                        break;
                    }
                }

                // pop.Close();
                PopupRoot.Instance.CloseForcedAllPopup();

                SceneController.OpenScene(SceneController.Scene.ArtBook, () =>
                {
                    LoadingIndicator.Hide();
                });
            });
        };

        Popup.Load("Album/PictureReceivePopup", param, (pop, result) =>
        {
            if (result.isOnOk)
            {
                GameStorage.MagazineStorage.SpecialMagazineRewards.RemoveAt(0);
                ViewController.OpenPicturePopup(rewards, callback);
            }
        });
    }

    public static void OpenNotEnoughPopup(int popupCode, Action<bool> callback = null)
    {
        NotEnoughPopup.Params popup = new NotEnoughPopup.Params();
        popup.Code = popupCode;

        var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

        popup.contextLocaleCode = data[0].DesLocale;
        popup.yesBtnLocaleCode = data[1].DesLocale;
        popup.isCloseBtnNeed = true;

        popup.iconPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[popup.Code].GetSystemResourceByDesImage());

        Popup.Load("System/NotEnoughPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }

    public static void OpenNotEnoughPopup(
        int popupCode,
        RecommendInPopupType recommendInPopupType,
        Action<bool> callback = null)
    {
        NotEnoughPopup.Params popup = new NotEnoughPopup.Params();
        popup.Code = popupCode;

        var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

        popup.contextLocaleCode = data[0].DesLocale;
        popup.yesBtnLocaleCode = data[1].DesLocale;
        popup.isCloseBtnNeed = true;

        popup.recommendStoreData = GameStorage.StoreStorage.GetRecommendProductData(recommendInPopupType);
        var recommendData = GameStorage.StoreStorage.GetRecommendProductData(recommendInPopupType);
        //popup.packageParam = ViewController.GetPackageParam(recommendData);
        popup.packageParam = ViewController.GetPackageParam(popup.recommendStoreData);

        popup.iconPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[popup.Code].GetSystemResourceByDesImage());

        Popup.Load("System/NotEnoughPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }


    public static Popup OpenYesNoPopup(int popupCode, Action<bool> callback = null)
    {
        YesNoPopup.Params popupParams = new YesNoPopup.Params();
        popupParams.Code = popupCode;

        var data = SBDataSheet.Instance.PopupInfo[popupParams.Code].GetPopUpLocale();

        popupParams.contextLocaleCode = data[0].DesLocale;
        popupParams.noBtnLocaleCode = data[1].DesLocale;
        popupParams.yesBtnLocaleCode = data[2].DesLocale;

        popupParams.isCloseBtnNeed = true;

        var popup = Popup.Load("System/YesNoPopup", popupParams, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });

        return popup;
    }

    public static void OpenBuyConfirmPopup(Action<bool> callback = null)
    {
        YesNoPopup.Params popup = new YesNoPopup.Params();
        popup.Code = 39;

        var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

        popup.contextLocaleCode = data[0].DesLocale;
        popup.noBtnLocaleCode = data[1].DesLocale;
        popup.yesBtnLocaleCode = data[2].DesLocale;

        popup.isCloseBtnNeed = true;

        Popup.Load("System/YesNoPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }

    public static void OpenApiRetryPopup(Action<bool> callback = null)
    {
        YesNoPopup.Params popup = new YesNoPopup.Params();
        popup.Code = 39;

        var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

        popup.contextLocaleCode = data[0].DesLocale;
        popup.noBtnLocaleCode = data[1].DesLocale;
        popup.yesBtnLocaleCode = data[2].DesLocale;

        popup.isCloseBtnNeed = false;

        Popup.Load("System/YesNoPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }


    public static void OpenApiErrorPopup(int errorCode, Action<bool> callback = null)
    {
        ConfirmPopup.Params popup = new ConfirmPopup.Params();

        if (SBDataSheet.Instance.SystemLocale == null)
        {
            popup.dummyHeaderText = LocaleController.GetBuiltInLocale(6);

            string locale = LocaleController.GetBuiltInLocale(12);
            popup.dummyContext = (locale.Contains("{0}")) ? string.Format(locale, errorCode) : locale;

            popup.dummyYesBtnContext = LocaleController.GetBuiltInLocale(9);
        }
        else
        {
            popup.Code = 91;

            var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

            popup.contextLocaleCode = data[0].DesLocale;
            popup.contextArgs = new string[] { errorCode.ToString() };
            popup.yesBtnLocaleCode = data[1].DesLocale;
        }

        popup.isCloseBtnNeed = false;

        Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }

    public static void OpenApiErrorPopup(
        int errorCode, 
        int headerCode, 
        int contextCode, 
        int buttonCode, 
        Action<bool> callback = null)
    {
        ConfirmPopup.Params popup = new ConfirmPopup.Params();

        popup.dummyHeaderText = "Error Code ";
        popup.dummyContext = errorCode.ToString();
        popup.dummyYesBtnContext = LocaleController.GetBuiltInLocale(7);
        popup.isCloseBtnNeed = false;

        Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }

    public static void OpenApiErrorPopup2(int errorCode, Action<bool> callback = null)
    {
        ConfirmPopup.Params popup = new ConfirmPopup.Params();

        if (SBDataSheet.Instance.SystemLocale == null)
        {
            popup.dummyHeaderText = LocaleController.GetBuiltInLocale(6) + ".";

            string locale = LocaleController.GetBuiltInLocale(12);
            popup.dummyContext = (locale.Contains("{0}")) ? string.Format(locale, errorCode) : locale;

            popup.dummyYesBtnContext = LocaleController.GetBuiltInLocale(9);
        }
        else
        {
            popup.Code = 91;

            var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

            popup.contextLocaleCode = data[0].DesLocale;
            popup.contextArgs = new string[] { errorCode.ToString() };
            popup.yesBtnLocaleCode = data[1].DesLocale;
        }

        popup.isCloseBtnNeed = false;

        Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }

    public static void OpenRestartGamePopup(int errorCode, Action<bool> callback = null)
    {
        ConfirmPopup.Params popup = new ConfirmPopup.Params();

        if (SBDataSheet.Instance.SystemLocale == null)
        {
            popup.dummyHeaderText = LocaleController.GetBuiltInLocale(6);
            string locale = LocaleController.GetBuiltInLocale(13);
            popup.dummyContext = (locale.Contains("{0}")) ? string.Format(locale, errorCode) : locale;

            popup.dummyYesBtnContext = LocaleController.GetBuiltInLocale(7);
        }
        else
        {
            popup.Code = 92;

            var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

            popup.contextLocaleCode = data[0].DesLocale;
            popup.contextArgs = new string[] { errorCode.ToString() };
            popup.yesBtnLocaleCode = data[1].DesLocale;
        }

        popup.isCloseBtnNeed = false;

        Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }



    public static void OpenWebView(string url, Action closeCallback)
    {
        GameScene.Instance.OpenWebView(url, closeCallback);
    }

    public static void OpenApplicationUpdatePopup(Action<bool> callback = null)
    {
        ConfirmPopup.Params popup = new ConfirmPopup.Params();

        popup.dummyHeaderText = LocaleController.GetBuiltInLocale(16);
        popup.dummyContext = LocaleController.GetBuiltInLocale(10);

        popup.dummyYesBtnContext = LocaleController.GetBuiltInLocale(7);

        popup.isCloseBtnNeed = false;

        Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }

    public static void OpenConfirmPopup(int code, Action<bool> callback = null)
    {
        ConfirmPopup.Params popup = new ConfirmPopup.Params();

        popup.Code = code;

        var data = SBDataSheet.Instance.PopupInfo[popup.Code].GetPopUpLocale();

        popup.contextLocaleCode = data[0].DesLocale;
        popup.yesBtnLocaleCode = data[1].DesLocale;

        popup.isCloseBtnNeed = false;

        Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }


    public static void OpenConfirmPopup(string title, string message, Action<bool> callback = null)
    {
        ConfirmPopup.Params popup = new ConfirmPopup.Params();

        popup.dummyHeaderText = title;
        popup.dummyContext = message;

        popup.dummyYesBtnContext = LocaleController.GetBuiltInLocale(7);

        popup.isCloseBtnNeed = false;

        Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }


    public static void OpenAppGuardKillPopup(Action<bool> callback = null)
    {
        ConfirmPopup.Params popup = new ConfirmPopup.Params();

        popup.dummyHeaderText = LocaleController.GetBuiltInLocale(6);
        popup.dummyContext = LocaleController.GetBuiltInLocale(14);
        popup.dummyYesBtnContext = LocaleController.GetBuiltInLocale(7);
        popup.isCloseBtnNeed = false;

        Popup.Load("System/ConfirmPopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }


    public static void OpenFullImagePopup(WWWFile.DownloadPath path, Action<bool> callback = null)
    {
        FullImagePopup.Params popup = new FullImagePopup.Params();

        //popup.Code = 1;

        popup.imagePath = path;

        Popup.Load("FullImagePopup", popup, (pop, result) =>
        {
            if (callback != null)
                callback(result.isOnOk);
        });
    }

    public static void OpenNetworkUnAvailablePopup()
    {
        Popup.Params p = new Popup.Params();

        p.dummyHeaderText = LocaleController.GetBuiltInLocale(6);

        string locale = LocaleController.GetBuiltInLocale(12);

        p.dummyContext = (locale.Contains("{0}")) ? string.Format(locale, (int)ClientErrorType.NotNetworkConnection) : locale;
        p.dummyYesBtnContext = LocaleController.GetBuiltInLocale(7);

        Popup.Load("Network/NetworkUnAvailablePopup", p, ((popup, result) =>
        {
            GameScene.Instance.OnRestart();
        }));
    }

    public static void ButtonImageSetting(Popup.ManageParams data)
    {
        switch (data.isEquipped, data.isLocked)
        {
            case (true, true):
                break;
            case (true, false):
                data.esc.SetActive(false);
                data.equip.SetActive(false);
                data.equipLock.SetActive(false);
                break;
            case (false, true):
                data.equip.SetActive(false);
                data.equipLock.SetActive(true);
                data.equipLock.GetComponent<UnityEngine.UI.Button>().interactable = false;
                break;
            case (false, false):
                data.equip.SetActive(true);
                break;
        }
    }

    public static object LoadParam(myinfoType Type, object Data,object beforeData)
    {
        switch (Type)
        {
            case myinfoType.Profile:
                var param = (Data as ProfileManagePopup.Params);
                var _data = (beforeData as ProfileController.Params);

                param.profileCode = _data.profileCode;
                param.desLocale = _data.desLocale;
                param.profileIndex = _data.profileIndex;
                param.isLocked = _data.isLocked;
                param.isEquipped = _data.isEquipped;
                param.isExist = _data.isExist;
                param.path = _data.path;
                param.artistCode = _data.artistCode;

                switch (param.isEquipped, param.isLocked)
                {
                    case (true, true):
                        break;
                    case (true, false):
                        param.Code = 6;
                        param.contextLocaleCode = 10305;
                        param.contextArgs = new string[] { LocaleController.GetCardProfileLocale((int)param.desLocale) };
                        break;
                    case (false, true):
                        param.Code = 4;
                        param.contextLocaleCode = 10301;
                        param.contextArgs = new string[] { LocaleController.GetCardProfileLocale((int)param.desLocale) };
                        param.yesBtnLocaleCode = 10306;
                        param.noBtnLocaleCode = 10307;
                        param.sideContextLocaleCode = 10306;
                        break;
                    case (false, false):
                        param.Code = 5;
                        param.contextLocaleCode = 10303;
                        param.contextArgs = new string[] { LocaleController.GetCardProfileLocale((int)param.desLocale) };
                        param.yesBtnLocaleCode = 10306;
                        param.noBtnLocaleCode = 10307;
                        break;
                }
                return param;
            default:
                var idCardData = (Data as IdCardManagePopup.Params);
                var data = (beforeData as IdCardController.Params);

                idCardData.idCode = data.idCode;
                idCardData.desLocale = data.desLocale;
                idCardData.orderIndex = data.idIndex;
                idCardData.isLocked = data.isLocked;
                idCardData.isEquipped = data.isEquipped;
                idCardData.path = data.path;

                switch (idCardData.isEquipped, idCardData.isLocked)
                {
                    case (true, true):
                        break;
                    case (true, false):
                        idCardData.Code = 126;
                        idCardData.contextLocaleCode = 651;
                        idCardData.contextArgs = new string[] { LocaleController.GetIdCardLocale((int)idCardData.desLocale) };
                        break;
                    case (false, true):
                        idCardData.Code = 126;
                        idCardData.contextLocaleCode = 652;
                        idCardData.contextArgs = new string[] { LocaleController.GetIdCardLocale((int)idCardData.desLocale) };
                        idCardData.yesBtnLocaleCode = 654;
                        idCardData.noBtnLocaleCode = 653;
                        idCardData.sideContextLocaleCode = 654;
                        break;
                    case (false, false):
                        idCardData.Code = 126;
                        idCardData.contextLocaleCode = 651;
                        idCardData.contextArgs = new string[] { LocaleController.GetIdCardLocale((int)idCardData.desLocale) };
                        idCardData.yesBtnLocaleCode = 654;
                        idCardData.noBtnLocaleCode = 653;
                        break;
                }
                return idCardData;
        }
    }
}
