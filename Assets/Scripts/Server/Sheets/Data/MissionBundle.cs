using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class MissionBundle
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 OrderIndex;
		public Int32 MissionCondition;
		public Int64 MissionCount;
		public Boolean AccumulatedBool;
		public Int32 Reward;
		public Int32 Quantity;

		public MissionCondition GetMissionConditionByMissionCondition()
		{
			if (MissionCondition == default) return null;
			return SBDataSheet.Instance.MissionCondition[MissionCondition];
		}
		public ItemProduction GetItemProductionByReward()
		{
			if (Reward == default) return null;
			return SBDataSheet.Instance.ItemProduction[Reward];
		}
	}
}
