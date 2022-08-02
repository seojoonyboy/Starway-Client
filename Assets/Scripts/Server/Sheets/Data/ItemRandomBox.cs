using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ItemRandomBox
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 ItemProduction;
		public Int32 MinQuantity;
		public Int32 MaxQuantity;
		public Int32 Probability;

		public ItemProduction GetItemProductionByItemProduction()
		{
			if (ItemProduction == default) return null;
			return SBDataSheet.Instance.ItemProduction[ItemProduction];
		}
	}
}
