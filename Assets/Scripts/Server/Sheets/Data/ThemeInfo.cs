using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ThemeInfo
	{
		public Int32 Code;
		public Int32 NameLocle;
		public Int32 ThemeSlot;
		public Int32 ThemeBonusCount;

		public ThemeLocale GetThemeLocaleByNameLocle()
		{
			if (NameLocle == default) return null;
			return SBDataSheet.Instance.ThemeLocale[NameLocle];
		}
		public List<ThemeBonus> GetThemeBonusCount()
		{
			if (ThemeBonusCount == default) return null;
			return SBDataSheet.Instance.GetThemeBonusListByBundle(ThemeBonusCount);
		}
	}
}
