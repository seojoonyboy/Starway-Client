using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class MissionConditionBundle
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 MissionCondition;

		public MissionCondition GetMissionConditionByMissionCondition()
		{
			if (MissionCondition == default) return null;
			return SBDataSheet.Instance.MissionCondition[MissionCondition];
		}
	}
}
