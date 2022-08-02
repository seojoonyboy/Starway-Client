using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ItemBox
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 ItemProduction;
		public Int32 ItemQuantity;

		public ItemProduction GetItemProductionByItemProduction()
		{
			if (ItemProduction == default) return null;
			return SBDataSheet.Instance.ItemProduction[ItemProduction];
		}
	}
}
