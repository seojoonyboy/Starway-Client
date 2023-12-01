using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class PassInfo
	{
		public Int32 Code;
		public Int32 NameLocale;
		public Int32 PremiumPassPackage;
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
		public Int32 ExpPerLev;
		public Int32 FailExpPerLev;
		public Int32 MaxLev;
		public Int32 LevReward;
		public Int32 GoldBonusReward;
		public Int32 GoldBonusRewardValue;
		public Int32 GoldBonusRewardMax;
		public Int32 OpenPopUpRes;
		public Int32 IconRes;
		public Int32 TopRes;
		public Int32 Middle1Res;
		public Int32 BarRes;
		public Int32 Middle2Res;
		public Int32 Middle3Res;
		public Int32 Middle4Res;
		public Int32 BottomRes;
		public Int32 GoldBonusRes;

		public EventLocale GetEventLocaleByNameLocale()
		{
			if (NameLocale == default) return null;
			return SBDataSheet.Instance.EventLocale[NameLocale];
		}
		public RecommendStore GetRecommendStoreByPremiumPassPackage()
		{
			if (PremiumPassPackage == default) return null;
			return SBDataSheet.Instance.RecommendStore[PremiumPassPackage];
		}
		public List<PassReward> GetLevReward()
		{
			if (LevReward == default) return null;
			return SBDataSheet.Instance.GetPassRewardListByBundle(LevReward);
		}
		public ItemProduction GetItemProductionByGoldBonusReward()
		{
			if (GoldBonusReward == default) return null;
			return SBDataSheet.Instance.ItemProduction[GoldBonusReward];
		}
		public EventResource GetEventResourceByOpenPopUpRes()
		{
			if (OpenPopUpRes == default) return null;
			return SBDataSheet.Instance.EventResource[OpenPopUpRes];
		}
		public EventResource GetEventResourceByIconRes()
		{
			if (IconRes == default) return null;
			return SBDataSheet.Instance.EventResource[IconRes];
		}
		public EventResource GetEventResourceByTopRes()
		{
			if (TopRes == default) return null;
			return SBDataSheet.Instance.EventResource[TopRes];
		}
		public EventResource GetEventResourceByMiddle1Res()
		{
			if (Middle1Res == default) return null;
			return SBDataSheet.Instance.EventResource[Middle1Res];
		}
		public EventResource GetEventResourceByBarRes()
		{
			if (BarRes == default) return null;
			return SBDataSheet.Instance.EventResource[BarRes];
		}
		public EventResource GetEventResourceByMiddle2Res()
		{
			if (Middle2Res == default) return null;
			return SBDataSheet.Instance.EventResource[Middle2Res];
		}
		public EventResource GetEventResourceByMiddle3Res()
		{
			if (Middle3Res == default) return null;
			return SBDataSheet.Instance.EventResource[Middle3Res];
		}
		public EventResource GetEventResourceByMiddle4Res()
		{
			if (Middle4Res == default) return null;
			return SBDataSheet.Instance.EventResource[Middle4Res];
		}
		public EventResource GetEventResourceByBottomRes()
		{
			if (BottomRes == default) return null;
			return SBDataSheet.Instance.EventResource[BottomRes];
		}
		public EventResource GetEventResourceByGoldBonusRes()
		{
			if (GoldBonusRes == default) return null;
			return SBDataSheet.Instance.EventResource[GoldBonusRes];
		}
	}
}
