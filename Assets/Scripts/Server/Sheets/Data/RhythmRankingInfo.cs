using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmRankingInfo
	{
		public Int32 Code;
		public Int32 RhythmSongRankingList;
		public Boolean RhythmRankingUse;
		public Int32 RhythmRankingStart;
		public Int32 RhythmRankingEnd;
		public Boolean RhythmRankingMonthlyReset;
		public Boolean RhythmRankingWeeklyReset;
		public Boolean RhythmRankingDailyReset;
		public Int32 RhythmRankingResetDay;
		public String RhythmRankingResetTime;
		public UInt64 StartAt;
		public DateTime DT_StartAt
		{
			get { return SBTime.Instance.ecma262ToServerTime(StartAt); }
		}
		public UInt64 EndAt;
		public DateTime DT_EndAt
		{
			get { return SBTime.Instance.ecma262ToServerTime(EndAt); }
		}
		public Int32 RhythmRankingResetLocale;
		public Int32 RhythmRankingReward;

		public RhythmSongList GetRhythmSongListByRhythmSongRankingList()
		{
			if (RhythmSongRankingList == default) return null;
			return SBDataSheet.Instance.RhythmSongList[RhythmSongRankingList];
		}
		public SystemLocale GetSystemLocaleByRhythmRankingResetLocale()
		{
			if (RhythmRankingResetLocale == default) return null;
			return SBDataSheet.Instance.SystemLocale[RhythmRankingResetLocale];
		}
		public List<RhythmRankingReward> GetRhythmRankingReward()
		{
			if (RhythmRankingReward == default) return null;
			return SBDataSheet.Instance.GetRhythmRankingRewardListByBundle(RhythmRankingReward);
		}
	}
}
