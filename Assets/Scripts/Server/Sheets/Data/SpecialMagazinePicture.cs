using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class SpecialMagazinePicture
	{
		public Int32 Code;
		public Int32 Group;
		public Int32 OrderIndex;
		public Int32 ConditionLocale;
		public Int32 OpenMagazineItem;
		public Int32 LargeImage;
		public Int32 SmallImage;

		public SpecialMagazineInfo GetSpecialMagazineInfoByGroup()
		{
			if (Group == default) return null;
			return SBDataSheet.Instance.SpecialMagazineInfo[Group];
		}
		public MagazineLocale GetMagazineLocaleByConditionLocale()
		{
			if (ConditionLocale == default) return null;
			return SBDataSheet.Instance.MagazineLocale[ConditionLocale];
		}
		public ItemProduction GetItemProductionByOpenMagazineItem()
		{
			if (OpenMagazineItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[OpenMagazineItem];
		}
		public MagazineResource GetMagazineResourceByLargeImage()
		{
			if (LargeImage == default) return null;
			return SBDataSheet.Instance.MagazineResource[LargeImage];
		}
		public MagazineResource GetMagazineResourceBySmallImage()
		{
			if (SmallImage == default) return null;
			return SBDataSheet.Instance.MagazineResource[SmallImage];
		}
	}
}
