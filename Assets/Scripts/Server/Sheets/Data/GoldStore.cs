using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class GoldStore
	{
		public Int32 Code;
		public Int32 OrderIndex;
		public Int32 GoodsImage;
		public Int32 GoodsBannerImage;
		public Int32 ProvideItem;
		public Int32 ProvideItemValue;
		public Int32 ProvideBonusItem;
		public Int32 BonusItemValue;
		public Int32 CurrencyItem;
		public Int32 GoodsPrice;
		public UInt64 SellStartAt;
		public DateTime DT_SellStartAt
		{
			get { return SBTime.Instance.ecma262ToServerTime(SellStartAt); }
		}
		public UInt64 SellEndAt;
		public DateTime DT_SellEndAt
		{
			get { return SBTime.Instance.ecma262ToServerTime(SellEndAt); }
		}

		public StoreResource GetStoreResourceByGoodsImage()
		{
			if (GoodsImage == default) return null;
			return SBDataSheet.Instance.StoreResource[GoodsImage];
		}
		public StoreResource GetStoreResourceByGoodsBannerImage()
		{
			if (GoodsBannerImage == default) return null;
			return SBDataSheet.Instance.StoreResource[GoodsBannerImage];
		}
		public ItemProduction GetItemProductionByProvideItem()
		{
			if (ProvideItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[ProvideItem];
		}
		public ItemProduction GetItemProductionByProvideBonusItem()
		{
			if (ProvideBonusItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[ProvideBonusItem];
		}
		public ItemProduction GetItemProductionByCurrencyItem()
		{
			if (CurrencyItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[CurrencyItem];
		}
	}
}
