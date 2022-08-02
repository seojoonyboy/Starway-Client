using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class DailyBonusInfo
	{
		public Int32 Code;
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
		public Boolean RepeatBool;
		public Int32 DesLocale;
		public Int32 CumRewardDesLocale;
		public Int32 BGRes;
		public Int32 CardFrontRes;
		public Int32 CardBackRes;
		public Int32 DailyReward;
		public Int32 DailyCumReward;

		public EventLocale GetEventLocaleByDesLocale()
		{
			if (DesLocale == default) return null;
			return SBDataSheet.Instance.EventLocale[DesLocale];
		}
		public EventLocale GetEventLocaleByCumRewardDesLocale()
		{
			if (CumRewardDesLocale == default) return null;
			return SBDataSheet.Instance.EventLocale[CumRewardDesLocale];
		}
		public EventResource GetEventResourceByBGRes()
		{
			if (BGRes == default) return null;
			return SBDataSheet.Instance.EventResource[BGRes];
		}
		public EventResource GetEventResourceByCardFrontRes()
		{
			if (CardFrontRes == default) return null;
			return SBDataSheet.Instance.EventResource[CardFrontRes];
		}
		public EventResource GetEventResourceByCardBackRes()
		{
			if (CardBackRes == default) return null;
			return SBDataSheet.Instance.EventResource[CardBackRes];
		}
		public List<DailyReward> GetDailyReward()
		{
			if (DailyReward == default) return null;
			return SBDataSheet.Instance.GetDailyRewardListByBundle(DailyReward);
		}
		public List<DailyCumReward> GetDailyCumReward()
		{
			if (DailyCumReward == default) return null;
			return SBDataSheet.Instance.GetDailyCumRewardListByBundle(DailyCumReward);
		}
	}
}
