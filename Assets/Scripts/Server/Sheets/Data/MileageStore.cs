using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class MileageStore
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 OrderIndex;
		public Int32 GoodsImage;
		public Int32 ProvideItem;
		public Int32 ProvideItemValue;
		public Int32 CurrencyItem;
		public Int32 GoodsPrice;
		public Int32 BuyLimit;

		public StoreResource GetStoreResourceByGoodsImage()
		{
			if (GoodsImage == default) return null;
			return SBDataSheet.Instance.StoreResource[GoodsImage];
		}
		public ItemProduction GetItemProductionByProvideItem()
		{
			if (ProvideItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[ProvideItem];
		}
		public ItemProduction GetItemProductionByCurrencyItem()
		{
			if (CurrencyItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[CurrencyItem];
		}
	}
}
