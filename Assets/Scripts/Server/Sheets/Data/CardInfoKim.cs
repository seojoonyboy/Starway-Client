using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardInfoKim
	{
		public Int32 Code;
		public Int32 ArtistCode;
		public Int32 CardRank;
		public Int32 ThemeCode;
		public Int32 UpdateIndex;
		public Int32 Image;
		public Int32 CardSkillSet;
		public Int32 SkillBlockIcon;
		public Int32 GradeRatio;
		public Int32 DefaultCardPower;
		public Int32 LvUpPower;
		public Int32 GradeRewardItem;
		public Int32 GradeRewardItemCnt;
		public Int32 CardItem;
		public Int32 StarUpItem;
		public Int32 StarUpItemCnt;
		public UInt64 CardOpen;
		public DateTime DT_CardOpen
		{
			get { return SBTime.Instance.ecma262ToServerTime(CardOpen); }
		}
		public Boolean IsFullPartsCard;
		public Int32 FullPartsCardFrame;

		public ArtistInfoSon GetArtistInfoSonByArtistCode()
		{
			if (ArtistCode == default) return null;
			return SBDataSheet.Instance.ArtistInfoSon[ArtistCode];
		}
		public ThemeInfoSon GetThemeInfoSonByThemeCode()
		{
			if (ThemeCode == default) return null;
			return SBDataSheet.Instance.ThemeInfoSon[ThemeCode];
		}
		public CardResource GetCardResourceByImage()
		{
			if (Image == default) return null;
			return SBDataSheet.Instance.CardResource[Image];
		}
		public List<CardSkillSetSon> GetCardSkillSet()
		{
			if (CardSkillSet == default) return null;
			return SBDataSheet.Instance.GetCardSkillSetSonListByBundle(CardSkillSet);
		}
		public ProfileResource GetProfileResourceBySkillBlockIcon()
		{
			if (SkillBlockIcon == default) return null;
			return SBDataSheet.Instance.ProfileResource[SkillBlockIcon];
		}
		public List<CardGradeSon> GetGradeRatio()
		{
			if (GradeRatio == default) return null;
			return SBDataSheet.Instance.GetCardGradeSonListByBundle(GradeRatio);
		}
		public ItemProduction GetItemProductionByGradeRewardItem()
		{
			if (GradeRewardItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[GradeRewardItem];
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
		public CardFrameSetSon GetCardFrameSetSonByFullPartsCardFrame()
		{
			if (FullPartsCardFrame == default) return null;
			return SBDataSheet.Instance.CardFrameSetSon[FullPartsCardFrame];
		}
	}
}
