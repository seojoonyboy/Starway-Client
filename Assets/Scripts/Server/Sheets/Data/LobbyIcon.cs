using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class LobbyIcon
	{
		public Int32 Code;
		public Int32 LobbyIconType;
		public Int32 SideSelect;
		public Int32 OrderIndex;
		public Int32 IconBgImage;
		public Int32 IconImage;
		public Boolean TimerUseBool;
		public Int32 TimerImage;
		public Int32 TimerSideImage;
		public Int32 TimeBarImage;
		public Boolean FxUseBool;
		public Boolean ExpUseBool;
		public Boolean RewardUseBool;
		public Int32 ProductID;
		public Int32 DaillyBonusID;
		public Int32 PassID;

		public LobbyIconResource GetLobbyIconResourceByIconBgImage()
		{
			if (IconBgImage == default) return null;
			return SBDataSheet.Instance.LobbyIconResource[IconBgImage];
		}
		public LobbyIconResource GetLobbyIconResourceByIconImage()
		{
			if (IconImage == default) return null;
			return SBDataSheet.Instance.LobbyIconResource[IconImage];
		}
		public LobbyIconResource GetLobbyIconResourceByTimerImage()
		{
			if (TimerImage == default) return null;
			return SBDataSheet.Instance.LobbyIconResource[TimerImage];
		}
		public LobbyIconResource GetLobbyIconResourceByTimerSideImage()
		{
			if (TimerSideImage == default) return null;
			return SBDataSheet.Instance.LobbyIconResource[TimerSideImage];
		}
		public LobbyIconResource GetLobbyIconResourceByTimeBarImage()
		{
			if (TimeBarImage == default) return null;
			return SBDataSheet.Instance.LobbyIconResource[TimeBarImage];
		}
		public RecommendStore GetRecommendStoreByProductID()
		{
			if (ProductID == default) return null;
			return SBDataSheet.Instance.RecommendStore[ProductID];
		}
		public DailyBonusInfo GetDailyBonusInfoByDaillyBonusID()
		{
			if (DaillyBonusID == default) return null;
			return SBDataSheet.Instance.DailyBonusInfo[DaillyBonusID];
		}
		public PassInfo GetPassInfoByPassID()
		{
			if (PassID == default) return null;
			return SBDataSheet.Instance.PassInfo[PassID];
		}
	}
}
