using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class StageRewardInfo
	{
		public Int32 Code;
		public Int32 RewardItem;
		public Int32 ItemValue;

		public ItemProduction GetItemProductionByRewardItem()
		{
			if (RewardItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[RewardItem];
		}
	}
}
