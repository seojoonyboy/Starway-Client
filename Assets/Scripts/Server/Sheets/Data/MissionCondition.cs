using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class MissionCondition
	{
		public Int32 Code;
		public Int32 MissionTypeCode;
		public Boolean CompleteBool;
		public Int32 TypeConnectCode;
		public Int32 BundleType;
		public Int32 MissionBundle;
		public Int32 MissionLocale;
		public Int32 Missionicon;

		public MissionType GetMissionTypeByMissionTypeCode()
		{
			if (MissionTypeCode == default) return null;
			return SBDataSheet.Instance.MissionType[MissionTypeCode];
		}
		public List<MissionConditionBundle> GetMissionBundle()
		{
			if (MissionBundle == default) return null;
			return SBDataSheet.Instance.GetMissionConditionBundleListByBundle(MissionBundle);
		}
		public MissionLocale GetMissionLocaleByMissionLocale()
		{
			if (MissionLocale == default) return null;
			return SBDataSheet.Instance.MissionLocale[MissionLocale];
		}
		public MissionResource GetMissionResourceByMissionicon()
		{
			if (Missionicon == default) return null;
			return SBDataSheet.Instance.MissionResource[Missionicon];
		}
	}
}
