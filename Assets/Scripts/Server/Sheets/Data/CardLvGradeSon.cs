using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardLvGradeSon
	{
		public Int32 Code;
		public Int32 MinLv;
		public Int32 MaxLv;
		public Int32 Locale;

		public CardProfileLocale GetCardProfileLocaleByLocale()
		{
			if (Locale == default) return null;
			return SBDataSheet.Instance.CardProfileLocale[Locale];
		}
	}
}
