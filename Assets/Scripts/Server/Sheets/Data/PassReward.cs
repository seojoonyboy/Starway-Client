using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class PassReward
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 PassLevel;
		public Int32 NormalReward;
		public Int32 NormalRewardValue;
		public Int32 PremiumReward;
		public Int32 PremiumRewardValue;

		public ItemProduction GetItemProductionByNormalReward()
		{
			if (NormalReward == default) return null;
			return SBDataSheet.Instance.ItemProduction[NormalReward];
		}
		public ItemProduction GetItemProductionByPremiumReward()
		{
			if (PremiumReward == default) return null;
			return SBDataSheet.Instance.ItemProduction[PremiumReward];
		}
	}
}
