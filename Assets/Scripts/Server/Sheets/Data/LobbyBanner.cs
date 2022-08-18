using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class LobbyBanner
	{
		public Int32 Code;
		public Int32 OrderIndex;
		public Int32 Image;
		public UInt64 StartAt;
		public DateTime DT_StartAt
		{
			get { return SBTime.Instance.ecma262ToServerTime(StartAt); }
		}
		public UInt64 EndAt;
		public DateTime DT_EndAt
		{
			get { return SBTime.Instance.ecma262ToServerTime(EndAt); }
		}
		public String URI;
		public Boolean LobbyBool;
		public Boolean EventPopBool;

		public BannerResource GetBannerResourceByImage()
		{
			if (Image == default) return null;
			return SBDataSheet.Instance.BannerResource[Image];
		}
	}
}
