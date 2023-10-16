using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class TutorialRewardBundle
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 TutorialRewardItem;
		public Int32 ItemCount;

		public ItemProduction GetItemProductionByTutorialRewardItem()
		{
			if (TutorialRewardItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[TutorialRewardItem];
		}
	}
}
