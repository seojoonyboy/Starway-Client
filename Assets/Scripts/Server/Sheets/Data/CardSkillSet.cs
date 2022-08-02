using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardSkillSet
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 GradeType;
		public Int32 SkillType;
		public String SkillEffect;

		public CardGrade GetCardGradeByGradeType()
		{
			if (GradeType == default) return null;
			return SBDataSheet.Instance.CardGrade[GradeType];
		}
		public CardSkill GetCardSkillBySkillType()
		{
			if (SkillType == default) return null;
			return SBDataSheet.Instance.CardSkill[SkillType];
		}
	}
}
