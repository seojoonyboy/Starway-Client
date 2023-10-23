using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardGradeSon
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 Grade;
		public Double GradeRatio;
		public Int32 SkillRange;
		public Int32 DefaultCardPower;
		public Int32 LvUpPower;
		public Int32 StarUpItemCnt;

		public CardExtraResource GetCardExtraResourceBySkillRange()
		{
			if (SkillRange == default) return null;
			return SBDataSheet.Instance.CardExtraResource[SkillRange];
		}
	}
}
