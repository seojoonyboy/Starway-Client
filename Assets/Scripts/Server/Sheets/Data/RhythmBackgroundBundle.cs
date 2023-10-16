using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmBackgroundBundle
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 PlayBackgroundType;
		public Int32 RhythmPlayBackgound;

		public RhythmBackgroundType GetRhythmBackgroundTypeByPlayBackgroundType()
		{
			if (PlayBackgroundType == default) return null;
			return SBDataSheet.Instance.RhythmBackgroundType[PlayBackgroundType];
		}
		public RhythmPlayBackgoundResource GetRhythmPlayBackgoundResourceByRhythmPlayBackgound()
		{
			if (RhythmPlayBackgound == default) return null;
			return SBDataSheet.Instance.RhythmPlayBackgoundResource[RhythmPlayBackgound];
		}
	}
}
