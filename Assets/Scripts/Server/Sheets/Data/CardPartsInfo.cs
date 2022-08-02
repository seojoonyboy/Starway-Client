using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardPartsInfo
	{
		public Int32 Code;
		public Int32 Name;
		public Int32 OrderIndex;
		public Int32 Grade;

		public CardProfileLocale GetCardProfileLocaleByName()
		{
			if (Name == default) return null;
			return SBDataSheet.Instance.CardProfileLocale[Name];
		}
		public CardGrade GetCardGradeByGrade()
		{
			if (Grade == default) return null;
			return SBDataSheet.Instance.CardGrade[Grade];
		}
	}
}
