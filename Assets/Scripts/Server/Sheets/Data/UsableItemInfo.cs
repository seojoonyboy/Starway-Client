using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class UsableItemInfo
	{
		public Int32 Code;
		public Int32 MinValue;
		public Int32 MaxValue;
		public Int32 TimeChargeInfo;

		public TimeChargeItemInfo GetTimeChargeItemInfoByTimeChargeInfo()
		{
			if (TimeChargeInfo == default) return null;
			return SBDataSheet.Instance.TimeChargeItemInfo[TimeChargeInfo];
		}
	}
}
