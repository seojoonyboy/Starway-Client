using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class FrameGachaPrice
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 LockCount;
		public Int32 PricePriority;
		public Int32 PriceItem;
		public Int32 Value;

		public ItemProduction GetItemProductionByPriceItem()
		{
			if (PriceItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[PriceItem];
		}
	}
}
