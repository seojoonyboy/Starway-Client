using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CollectingEventInfo
	{
		public Int32 Code;
		public Int32 NameLocale;
		public Int32 DesLocale1;
		public Int32 DesLocale2;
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
		public Int32 PopUpID;
		public Int32 CollectBlockID;
		public Int32 MaxLev;
		public Int32 LevReward;
		public Int32 BGRes;
		public Int32 BarRes;
		public Int32 LevCheckRes1;
		public Int32 LevCheckRes2;
		public Int32 LevCheckRes3;

		public EventLocale GetEventLocaleByNameLocale()
		{
			if (NameLocale == default) return null;
			return SBDataSheet.Instance.EventLocale[NameLocale];
		}
		public EventLocale GetEventLocaleByDesLocale1()
		{
			if (DesLocale1 == default) return null;
			return SBDataSheet.Instance.EventLocale[DesLocale1];
		}
		public EventLocale GetEventLocaleByDesLocale2()
		{
			if (DesLocale2 == default) return null;
			return SBDataSheet.Instance.EventLocale[DesLocale2];
		}
		public List<CollectingEventReward> GetLevReward()
		{
			if (LevReward == default) return null;
			return SBDataSheet.Instance.GetCollectingEventRewardListByBundle(LevReward);
		}
		public EventResource GetEventResourceByBGRes()
		{
			if (BGRes == default) return null;
			return SBDataSheet.Instance.EventResource[BGRes];
		}
		public EventResource GetEventResourceByBarRes()
		{
			if (BarRes == default) return null;
			return SBDataSheet.Instance.EventResource[BarRes];
		}
		public EventResource GetEventResourceByLevCheckRes1()
		{
			if (LevCheckRes1 == default) return null;
			return SBDataSheet.Instance.EventResource[LevCheckRes1];
		}
		public EventResource GetEventResourceByLevCheckRes2()
		{
			if (LevCheckRes2 == default) return null;
			return SBDataSheet.Instance.EventResource[LevCheckRes2];
		}
		public EventResource GetEventResourceByLevCheckRes3()
		{
			if (LevCheckRes3 == default) return null;
			return SBDataSheet.Instance.EventResource[LevCheckRes3];
		}
	}
}
