using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ScoreBuffCardSon
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 BuffTheme;

		public ThemeInfoSon GetThemeInfoSonByBuffTheme()
		{
			if (BuffTheme == default) return null;
			return SBDataSheet.Instance.ThemeInfoSon[BuffTheme];
		}
	}
}
