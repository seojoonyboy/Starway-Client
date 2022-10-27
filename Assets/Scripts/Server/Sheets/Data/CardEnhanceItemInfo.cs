using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardEnhanceItemInfo
	{
		public Int32 Code;
		public Int32 ConnectCard;

		public CardInfo2 GetCardInfo2ByConnectCard()
		{
			if (ConnectCard == default) return null;
			return SBDataSheet.Instance.CardInfo2[ConnectCard];
		}
	}
}
