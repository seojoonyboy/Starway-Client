using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardSkill
	{
		public Int32 Code;
		public Int32 Type;
		public String Cells;
		public Int32 RandomSize;
		public Int32 DesLocale;
		public Int32 IconImage;

		public CardProfileLocale GetCardProfileLocaleByDesLocale()
		{
			if (DesLocale == default) return null;
			return SBDataSheet.Instance.CardProfileLocale[DesLocale];
		}
		public CardExtraResource GetCardExtraResourceByIconImage()
		{
			if (IconImage == default) return null;
			return SBDataSheet.Instance.CardExtraResource[IconImage];
		}
	}
}
