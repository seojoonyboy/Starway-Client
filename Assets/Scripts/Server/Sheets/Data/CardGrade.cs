using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardGrade
	{
		public Int32 Code;
		public Int32 NameLocle;
		public Int32 NeedExp;
		public Int32 CumExp;
		public Int32 SkillRange;

		public CardProfileLocale GetCardProfileLocaleByNameLocle()
		{
			if (NameLocle == default) return null;
			return SBDataSheet.Instance.CardProfileLocale[NameLocle];
		}
		public CardExtraResource GetCardExtraResourceBySkillRange()
		{
			if (SkillRange == default) return null;
			return SBDataSheet.Instance.CardExtraResource[SkillRange];
		}
	}
}
