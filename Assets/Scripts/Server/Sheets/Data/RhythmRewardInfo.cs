using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmRewardInfo
	{
		public Int32 Code;
		public Int32 RhythmModeType;
		public Int32 RhythmSongCode;
		public Int32 RhythmLevelCode;
		public Int32 RhythmRewardItem;
		public Int32 RhythmRewardLimited;
		public Int32 RhythmAllPerfectRewardItem;
		public Int32 RhythmAllPerfectRewardCnt;
		public Int32 RhythmAllPerfectRewardLimited;

		public GameModeType GetGameModeTypeByRhythmModeType()
		{
			if (RhythmModeType == default) return null;
			return SBDataSheet.Instance.GameModeType[RhythmModeType];
		}
		public RhythmSongList GetRhythmSongListByRhythmSongCode()
		{
			if (RhythmSongCode == default) return null;
			return SBDataSheet.Instance.RhythmSongList[RhythmSongCode];
		}
		public RhythmLevelType GetRhythmLevelTypeByRhythmLevelCode()
		{
			if (RhythmLevelCode == default) return null;
			return SBDataSheet.Instance.RhythmLevelType[RhythmLevelCode];
		}
		public ItemProduction GetItemProductionByRhythmRewardItem()
		{
			if (RhythmRewardItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[RhythmRewardItem];
		}
		public ItemProduction GetItemProductionByRhythmAllPerfectRewardItem()
		{
			if (RhythmAllPerfectRewardItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[RhythmAllPerfectRewardItem];
		}
	}
}
