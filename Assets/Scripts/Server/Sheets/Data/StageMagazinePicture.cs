using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class StageMagazinePicture
	{
		public Int32 Code;
		public Int32 Group;
		public Int32 OpenLevel;
		public Int32 DesMinLevel;
		public Int32 OrderIndex;
		public Int32 LargeImage;
		public Int32 SmallImage;

		public StageMagazineInfo GetStageMagazineInfoByGroup()
		{
			if (Group == default) return null;
			return SBDataSheet.Instance.StageMagazineInfo[Group];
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
