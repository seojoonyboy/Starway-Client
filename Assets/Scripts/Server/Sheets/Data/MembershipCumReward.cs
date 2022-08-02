using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class MembershipCumReward
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 CumMonth;
		public Int32 CumReward;
		public Int32 RewardValue;

		public ItemProduction GetItemProductionByCumReward()
		{
			if (CumReward == default) return null;
			return SBDataSheet.Instance.ItemProduction[CumReward];
		}
	}
}
