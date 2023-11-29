using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmRankingReward
	{
		public Int32 Code;
		public Int32 MinRank;
		public Int32 RankMaxPer;
		public Int32 Bundle;
		public Int32 Item1;
		public Int32 Value1;
		public Int32 Item2;
		public Int32 Value2;
		public Int32 Item3;
		public Int32 Value3;

		public ItemProduction GetItemProductionByItem1()
		{
			if (Item1 == default) return null;
			return SBDataSheet.Instance.ItemProduction[Item1];
		}
		public ItemProduction GetItemProductionByItem2()
		{
			if (Item2 == default) return null;
			return SBDataSheet.Instance.ItemProduction[Item2];
		}
		public ItemProduction GetItemProductionByItem3()
		{
			if (Item3 == default) return null;
			return SBDataSheet.Instance.ItemProduction[Item3];
		}
	}
}
