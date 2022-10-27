using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardInfo2
	{
		public Int32 Code;
		public Int32 ArtistCode;
		public Int32 ThemeCode;
		public Int32 UpdateIndex;
		public Int32 Image;
		public Int32 CardSkillSet;
		public Int32 SkillBlockIcon;
		public Int32 GradeRatio;
		public Int32 DefaultCardPower;
		public Int32 LvUpPower;
		public Boolean IsFullPartsCard;
		public Int32 FullPartsCardFrame;
		public Int32 GradeRewardBundle;
		public Int32 CardItem;
		public Int32 StarUpItem;
		public UInt64 CardOpen;
		public DateTime DT_CardOpen
		{
			get { return SBTime.Instance.ecma262ToServerTime(CardOpen); }
		}

		public ArtistInfo GetArtistInfoByArtistCode()
		{
			if (ArtistCode == default) return null;
			return SBDataSheet.Instance.ArtistInfo[ArtistCode];
		}
		public ThemeInfo GetThemeInfoByThemeCode()
		{
			if (ThemeCode == default) return null;
			return SBDataSheet.Instance.ThemeInfo[ThemeCode];
		}
		public CardResource GetCardResourceByImage()
		{
			if (Image == default) return null;
			return SBDataSheet.Instance.CardResource[Image];
		}
		public List<CardSkillSet> GetCardSkillSet()
		{
			if (CardSkillSet == default) return null;
			return SBDataSheet.Instance.GetCardSkillSetListByBundle(CardSkillSet);
		}
		public ProfileResource GetProfileResourceBySkillBlockIcon()
		{
			if (SkillBlockIcon == default) return null;
			return SBDataSheet.Instance.ProfileResource[SkillBlockIcon];
		}
		public List<CardGrade2> GetGradeRatio()
		{
			if (GradeRatio == default) return null;
			return SBDataSheet.Instance.GetCardGrade2ListByBundle(GradeRatio);
		}
		public CardFrameSet GetCardFrameSetByFullPartsCardFrame()
		{
			if (FullPartsCardFrame == default) return null;
			return SBDataSheet.Instance.CardFrameSet[FullPartsCardFrame];
		}
		public List<CardGradeReward2> GetGradeRewardBundle()
		{
			if (GradeRewardBundle == default) return null;
			return SBDataSheet.Instance.GetCardGradeReward2ListByBundle(GradeRewardBundle);
		}
		public ItemProduction GetItemProductionByCardItem()
		{
			if (CardItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[CardItem];
		}
		public ItemProduction GetItemProductionByStarUpItem()
		{
			if (StarUpItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[StarUpItem];
		}
	}
}
