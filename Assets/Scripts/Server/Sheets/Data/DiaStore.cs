using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class DiaStore
	{
		public Int32 Code;
		public Int32 OrderIndex;
		public Int32 GoodsImage;
		public Int32 GoodsBannerImage;
		public Int32 ProvideDia;
		public Int32 ProvideBonusItem;
		public Int32 BonusItemValue;
		public Boolean InAppBool;
		public Int32 InAppPriceKo;
		public Int32 InAppPriceEn;
		public String GoogleSku;
		public String AppleSku;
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
		public Int32 DiaEvent;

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
		public ItemProduction GetItemProductionByProvideBonusItem()
		{
			if (ProvideBonusItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[ProvideBonusItem];
		}
		public DiaEvent GetDiaEventByDiaEvent()
		{
			if (DiaEvent == default) return null;
			return SBDataSheet.Instance.DiaEvent[DiaEvent];
		}
	}
}
