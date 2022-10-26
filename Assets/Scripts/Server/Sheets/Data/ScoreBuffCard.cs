using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ScoreBuffCard
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 BuffTheme;

		public ThemeInfo GetThemeInfoByBuffTheme()
		{
			if (BuffTheme == default) return null;
			return SBDataSheet.Instance.ThemeInfo[BuffTheme];
		}
	}
}
