using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class TutorialStageInfo
	{
		public Int32 Code;
		public Boolean TutorialActive;
		public String TutorialPattenAddress;
		public String TutorialSongLink;
		public Int32 RhythmBackground;
		public Boolean TutorialRewardActive;
		public Int32 TutorialRewardItem;

		public List<RhythmBackgroundBundle> GetRhythmBackground()
		{
			if (RhythmBackground == default) return null;
			return SBDataSheet.Instance.GetRhythmBackgroundBundleListByBundle(RhythmBackground);
		}
		public List<ItemBox> GetTutorialRewardItem()
		{
			if (TutorialRewardItem == default) return null;
			return SBDataSheet.Instance.GetItemBoxListByBundle(TutorialRewardItem);
		}
	}
}
