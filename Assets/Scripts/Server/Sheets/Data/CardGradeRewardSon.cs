using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardGradeRewardSon
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 GradeType;
		public Int32 Item;
		public Int32 Value;

		public CardGradeSon GetCardGradeSonByGradeType()
		{
			if (GradeType == default) return null;
			return SBDataSheet.Instance.CardGradeSon[GradeType];
		}
		public ItemProduction GetItemProductionByItem()
		{
			if (Item == default) return null;
			return SBDataSheet.Instance.ItemProduction[Item];
		}
	}
}
