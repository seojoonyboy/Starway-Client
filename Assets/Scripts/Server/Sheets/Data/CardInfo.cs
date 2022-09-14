using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardInfo
	{
		public Int32 Code;
		public Int32 NameLocale;
		public Int32 UpdateIndex;
		public Int32 Image;
		public Int32 BackSign;
		public Int32 CardSkillSet;
		public Int32 SkillBlockIcon;
		public Boolean IsFullPartsCard;
		public Int32 FullPartsCardFrame;
		public Int32 GradeRewardBundle;
		public Int32 CardItem;
		public UInt64 CardOpen;
		public DateTime DT_CardOpen
		{
			get { return SBTime.Instance.ecma262ToServerTime(CardOpen); }
		}

		public CardProfileLocale GetCardProfileLocaleByNameLocale()
		{
			if (NameLocale == default) return null;
			return SBDataSheet.Instance.CardProfileLocale[NameLocale];
		}
		public CardResource GetCardResourceByImage()
		{
			if (Image == default) return null;
			return SBDataSheet.Instance.CardResource[Image];
		}
		public CardResource GetCardResourceByBackSign()
		{
			if (BackSign == default) return null;
			return SBDataSheet.Instance.CardResource[BackSign];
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
		public CardFrameSet GetCardFrameSetByFullPartsCardFrame()
		{
			if (FullPartsCardFrame == default) return null;
			return SBDataSheet.Instance.CardFrameSet[FullPartsCardFrame];
		}
		public List<CardGradeReward> GetGradeRewardBundle()
		{
			if (GradeRewardBundle == default) return null;
			return SBDataSheet.Instance.GetCardGradeRewardListByBundle(GradeRewardBundle);
		}
		public ItemProduction GetItemProductionByCardItem()
		{
			if (CardItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[CardItem];
		}
	}
}
