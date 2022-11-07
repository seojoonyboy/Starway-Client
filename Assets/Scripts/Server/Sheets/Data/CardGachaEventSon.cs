using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardGachaEventSon
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 OrderIndex;
		public Int32 Countitem;
		public Int32 Value;
		public Int32 RewardType;
		public Int32 GachaEventLocale;

		public ItemProduction GetItemProductionByCountitem()
		{
			if (Countitem == default) return null;
			return SBDataSheet.Instance.ItemProduction[Countitem];
		}
		public ProductLocale GetProductLocaleByGachaEventLocale()
		{
			if (GachaEventLocale == default) return null;
			return SBDataSheet.Instance.ProductLocale[GachaEventLocale];
		}
	}
}
