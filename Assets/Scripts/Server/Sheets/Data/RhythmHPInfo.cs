using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmHPInfo
	{
		public Int32 Code;
		public Int32 RhythmHPMin;
		public Int32 RhythmHPMax;
		public Int32 RhythmRestartItem;
		public Int32 RhythmRestartItemCnt;
		public Int32 RhythmContinueItem;
		public Int32 RhythmContinueItemCnt;

		public ItemProduction GetItemProductionByRhythmRestartItem()
		{
			if (RhythmRestartItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[RhythmRestartItem];
		}
		public ItemProduction GetItemProductionByRhythmContinueItem()
		{
			if (RhythmContinueItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[RhythmContinueItem];
		}
	}
}
