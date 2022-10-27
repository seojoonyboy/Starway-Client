using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class Advertisement
	{
		public Int32 Code;
		public Int32 DayValue;
		public Int32 Item;
		public Int32 Quantity;
		public Int32 Image;
		public Int32 FreeGacha;
		public Int32 FreeGachaSon;

		public ItemProduction GetItemProductionByItem()
		{
			if (Item == default) return null;
			return SBDataSheet.Instance.ItemProduction[Item];
		}
		public SystemResource GetSystemResourceByImage()
		{
			if (Image == default) return null;
			return SBDataSheet.Instance.SystemResource[Image];
		}
		public CardGacha GetCardGachaByFreeGacha()
		{
			if (FreeGacha == default) return null;
			return SBDataSheet.Instance.CardGacha[FreeGacha];
		}
		public CardGachaSon GetCardGachaSonByFreeGachaSon()
		{
			if (FreeGachaSon == default) return null;
			return SBDataSheet.Instance.CardGachaSon[FreeGachaSon];
		}
	}
}
