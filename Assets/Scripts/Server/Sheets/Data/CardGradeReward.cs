using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardGradeReward
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 GradeType;
		public Int32 Item;
		public Int32 Value;

		public CardGrade GetCardGradeByGradeType()
		{
			if (GradeType == default) return null;
			return SBDataSheet.Instance.CardGrade[GradeType];
		}
		public ItemProduction GetItemProductionByItem()
		{
			if (Item == default) return null;
			return SBDataSheet.Instance.ItemProduction[Item];
		}
	}
}
