using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class MissionInfo
	{
		public Int32 Code;
		public Int32 MissionType;
		public Int32 TitleLocale;
		public Int32 TitleImage;
		public Int32 Bundle;
		public Int32 ClearReward;
		public Int32 Quantity;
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
		public Int32 OrderIndex;
		public Int32 BannerResource;
		public Int32 HeaderResource;
		public Int32 BottomLocale;
		public Int32 HelpLocale;

		public MissionLocale GetMissionLocaleByTitleLocale()
		{
			if (TitleLocale == default) return null;
			return SBDataSheet.Instance.MissionLocale[TitleLocale];
		}
		public MissionResource GetMissionResourceByTitleImage()
		{
			if (TitleImage == default) return null;
			return SBDataSheet.Instance.MissionResource[TitleImage];
		}
		public List<MissionBundle> GetBundle()
		{
			if (Bundle == default) return null;
			return SBDataSheet.Instance.GetMissionBundleListByBundle(Bundle);
		}
		public ItemProduction GetItemProductionByClearReward()
		{
			if (ClearReward == default) return null;
			return SBDataSheet.Instance.ItemProduction[ClearReward];
		}
		public MissionResource GetMissionResourceByBannerResource()
		{
			if (BannerResource == default) return null;
			return SBDataSheet.Instance.MissionResource[BannerResource];
		}
		public MissionResource GetMissionResourceByHeaderResource()
		{
			if (HeaderResource == default) return null;
			return SBDataSheet.Instance.MissionResource[HeaderResource];
		}
		public MissionLocale GetMissionLocaleByBottomLocale()
		{
			if (BottomLocale == default) return null;
			return SBDataSheet.Instance.MissionLocale[BottomLocale];
		}
		public MissionLocale GetMissionLocaleByHelpLocale()
		{
			if (HelpLocale == default) return null;
			return SBDataSheet.Instance.MissionLocale[HelpLocale];
		}
	}
}
