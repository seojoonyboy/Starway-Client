using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ActiveItemInfo
	{
		public Int32 Code;
		public Int32 InfiniteTargetType;
		public Int32 MinValue;
		public Int32 MaxValue;

		public ItemProduction GetItemProductionByInfiniteTargetType()
		{
			if (InfiniteTargetType == default) return null;
			return SBDataSheet.Instance.ItemProduction[InfiniteTargetType];
		}
	}
}
