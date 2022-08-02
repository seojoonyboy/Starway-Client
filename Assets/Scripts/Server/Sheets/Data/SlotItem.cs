using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class SlotItem
	{
		public Int32 Code;
		public Int32 SkillEffect;
		public Int32 IconImage;

		public CardSkill GetCardSkillBySkillEffect()
		{
			if (SkillEffect == default) return null;
			return SBDataSheet.Instance.CardSkill[SkillEffect];
		}
		public ItemResource GetItemResourceByIconImage()
		{
			if (IconImage == default) return null;
			return SBDataSheet.Instance.ItemResource[IconImage];
		}
	}
}
