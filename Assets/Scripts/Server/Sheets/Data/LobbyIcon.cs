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
		public Boolean FxUseBool;
		public Boolean ExpUseBool;
		public Boolean RewardUseBool;
		public Int32 ProductID;
		public Int32 DaillyBonusID;
		public Int32 PassID;
		public Int32 CollectingEventID;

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
		public CollectingEventInfo GetCollectingEventInfoByCollectingEventID()
		{
			if (CollectingEventID == default) return null;
			return SBDataSheet.Instance.CollectingEventInfo[CollectingEventID];
		}
	}
}
