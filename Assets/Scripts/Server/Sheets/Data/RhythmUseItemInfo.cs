using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmUseItemInfo
	{
		public Int32 Code;
		public Int32 RythmUseItem;
		public Int32 RythmUseItemCnt;
		public Int32 RythmUseItemMax;
		public Int32 RythmChargedTime;
		public Int32 RythmChargedUseItem;
		public Int32 RythmChargedUseItemCnt;
		public Int32 RythmChargedItemCnt;

		public ItemProduction GetItemProductionByRythmUseItem()
		{
			if (RythmUseItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[RythmUseItem];
		}
		public ItemProduction GetItemProductionByRythmChargedUseItem()
		{
			if (RythmChargedUseItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[RythmChargedUseItem];
		}
	}
}
