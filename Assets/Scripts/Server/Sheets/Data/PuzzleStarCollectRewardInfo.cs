using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class PuzzleStarCollectRewardInfo
	{
		public Int32 Code;
		public Int32 PuzzleModeType;
		public Int32 StarItemCode;
		public Int32 StarMinCollect;
		public Int32 StarMaxCollect;
		public Int32 TradeStartoItem;
		public Int32 StarCollectReward;
		public Int32 StarImgResource;
		public Int32 RewardBoxResource;
		public Int32 StarGaugeResource;

		public GameModeType GetGameModeTypeByPuzzleModeType()
		{
			if (PuzzleModeType == default) return null;
			return SBDataSheet.Instance.GameModeType[PuzzleModeType];
		}
		public ItemProduction GetItemProductionByStarItemCode()
		{
			if (StarItemCode == default) return null;
			return SBDataSheet.Instance.ItemProduction[StarItemCode];
		}
		public List<ItemBox> GetStarCollectReward()
		{
			if (StarCollectReward == default) return null;
			return SBDataSheet.Instance.GetItemBoxListByBundle(StarCollectReward);
		}
	}
}
