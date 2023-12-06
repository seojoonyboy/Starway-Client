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
		public Int32 Bundle;
		public Int32 RhythmRankingCount;
		public Boolean RhythmRankingUse;
		public Boolean RhythmRankingRewardUse;
		public Int32 RhythmRankingStart;
		public Int32 RhythmRankingEnd;
		public Int32 RhythmRankingResetType;
		public Int32 RhythmRankingResetDay;
		public String RhythmRankingResetTime;
		public UInt64 RhythmRankingStartAt;
		public DateTime DT_RhythmRankingStartAt
		{
			get { return SBTime.Instance.ecma262ToServerTime(RhythmRankingStartAt); }
		}
		public UInt64 RhythmRankingEndAt;
		public DateTime DT_RhythmRankingEndAt
		{
			get { return SBTime.Instance.ecma262ToServerTime(RhythmRankingEndAt); }
		}
		public Int32 RhythmRankingResetLocale;
		public Int32 RhythmRankingReward;
		public Int32 RhythmRankingRewardMailTitle;
		public Int32 RhythmRankingRewardMailText;
		public String MailDeleteAt;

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
		public ExtraLocale GetExtraLocaleByRhythmRankingRewardMailTitle()
		{
			if (RhythmRankingRewardMailTitle == default) return null;
			return SBDataSheet.Instance.ExtraLocale[RhythmRankingRewardMailTitle];
		}
		public ExtraLocale GetExtraLocaleByRhythmRankingRewardMailText()
		{
			if (RhythmRankingRewardMailText == default) return null;
			return SBDataSheet.Instance.ExtraLocale[RhythmRankingRewardMailText];
		}
	}
}
