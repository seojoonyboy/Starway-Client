using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class PackageBundle
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 Item;
		public Int32 Quantity;
		public Int32 ProvideType;

		public ItemProduction GetItemProductionByItem()
		{
			if (Item == default) return null;
			return SBDataSheet.Instance.ItemProduction[Item];
		}
	}
}
