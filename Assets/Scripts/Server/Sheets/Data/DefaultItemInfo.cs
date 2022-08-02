using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class DefaultItemInfo
	{
		public Int32 Code;
		public Int32 TargetItem;
		public Int32 DefaultValue;

		public ItemProduction GetItemProductionByTargetItem()
		{
			if (TargetItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[TargetItem];
		}
	}
}
