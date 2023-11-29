using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class StagePurchaseInfo
	{
		public Int32 Code;
		public Int32 AppearFlag;
		public Int32 PriceItem;
		public Int32 PriceValue;
		public Int32 ProvideItem;
		public Int32 ProvideValue;
		public Int32 ProvideType;
		public Int32 UseItem;
		public Int32 UseItemValue;

		public ItemProduction GetItemProductionByPriceItem()
		{
			if (PriceItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[PriceItem];
		}
		public ItemProduction GetItemProductionByProvideItem()
		{
			if (ProvideItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[ProvideItem];
		}
		public ItemProduction GetItemProductionByUseItem()
		{
			if (UseItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[UseItem];
		}
	}
}
