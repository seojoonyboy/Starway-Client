using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ScoreModeInfoSon
	{
		public Int32 Code;
		public Int32 NameLocale;
		public Int32 ButtonImage;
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
		public UInt64 AdjustEndAt;
		public DateTime DT_AdjustEndAt
		{
			get { return SBTime.Instance.ecma262ToServerTime(AdjustEndAt); }
		}
		public Int32 BuffCard;
		public Double SeasonBuff;
		public Int32 SeasonStage;
		public Int32 SeasonReward;
		public Int32 TitleImage;
		public Int32 RewardBannerImage;
		public Int32 ResultImage;
		public Int32 FaleImage;
		public Int32 AllClearLocale;
		public Int32 AllClearReward;
		public Int32 Value;

		public EventLocale GetEventLocaleByNameLocale()
		{
			if (NameLocale == default) return null;
			return SBDataSheet.Instance.EventLocale[NameLocale];
		}
		public EventResource GetEventResourceByButtonImage()
		{
			if (ButtonImage == default) return null;
			return SBDataSheet.Instance.EventResource[ButtonImage];
		}
		public List<ScoreBuffCardSon> GetBuffCard()
		{
			if (BuffCard == default) return null;
			return SBDataSheet.Instance.GetScoreBuffCardSonListByBundle(BuffCard);
		}
		public List<ScoreModeStageSon> GetSeasonStage()
		{
			if (SeasonStage == default) return null;
			return SBDataSheet.Instance.GetScoreModeStageSonListByBundle(SeasonStage);
		}
		public List<ScoreRewardSon> GetSeasonReward()
		{
			if (SeasonReward == default) return null;
			return SBDataSheet.Instance.GetScoreRewardSonListByBundle(SeasonReward);
		}
		public EventResource GetEventResourceByTitleImage()
		{
			if (TitleImage == default) return null;
			return SBDataSheet.Instance.EventResource[TitleImage];
		}
		public EventResource GetEventResourceByRewardBannerImage()
		{
			if (RewardBannerImage == default) return null;
			return SBDataSheet.Instance.EventResource[RewardBannerImage];
		}
		public EventResource GetEventResourceByResultImage()
		{
			if (ResultImage == default) return null;
			return SBDataSheet.Instance.EventResource[ResultImage];
		}
		public List<ScoreModeFaleImageSon> GetFaleImage()
		{
			if (FaleImage == default) return null;
			return SBDataSheet.Instance.GetScoreModeFaleImageSonListByBundle(FaleImage);
		}
		public EventLocale GetEventLocaleByAllClearLocale()
		{
			if (AllClearLocale == default) return null;
			return SBDataSheet.Instance.EventLocale[AllClearLocale];
		}
		public ItemProduction GetItemProductionByAllClearReward()
		{
			if (AllClearReward == default) return null;
			return SBDataSheet.Instance.ItemProduction[AllClearReward];
		}
	}
}
