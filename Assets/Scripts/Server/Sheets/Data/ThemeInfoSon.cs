using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ThemeInfoSon
	{
		public Int32 Code;
		public Int32 NameLocle;
		public Int32 ThemeSlot;
		public Int32 ThemeCardInfo;
		public Int32 ThemeBonusCount;
		public Boolean RewardBool;
		public Int32 Item;
		public Int32 Value;

		public ThemeLocaleSon GetThemeLocaleSonByNameLocle()
		{
			if (NameLocle == default) return null;
			return SBDataSheet.Instance.ThemeLocaleSon[NameLocle];
		}
		public List<CardInfoSon> GetThemeCardInfo()
		{
			if (ThemeCardInfo == default) return null;
			return SBDataSheet.Instance.GetCardInfoSonListByThemeCode(ThemeCardInfo);
		}
		public List<ThemeBonusSon> GetThemeBonusCount()
		{
			if (ThemeBonusCount == default) return null;
			return SBDataSheet.Instance.GetThemeBonusSonListByBundle(ThemeBonusCount);
		}
		public ItemProduction GetItemProductionByItem()
		{
			if (Item == default) return null;
			return SBDataSheet.Instance.ItemProduction[Item];
		}
	}
}
