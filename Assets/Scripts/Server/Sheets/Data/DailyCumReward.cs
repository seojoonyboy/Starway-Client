using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class DailyCumReward
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 ItemLocation;
		public Int32 Item;
		public Int32 Value;
		public Int32 DailyCumCount;
		public Int32 RewardBoxRes;
		public Int32 RewardBoxOpenRes;

		public ItemProduction GetItemProductionByItem()
		{
			if (Item == default) return null;
			return SBDataSheet.Instance.ItemProduction[Item];
		}
		public EventResource GetEventResourceByRewardBoxRes()
		{
			if (RewardBoxRes == default) return null;
			return SBDataSheet.Instance.EventResource[RewardBoxRes];
		}
		public EventResource GetEventResourceByRewardBoxOpenRes()
		{
			if (RewardBoxOpenRes == default) return null;
			return SBDataSheet.Instance.EventResource[RewardBoxOpenRes];
		}
	}
}
