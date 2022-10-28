using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardEnhanceItemInfoSon
	{
		public Int32 Code;
		public Int32 ConnectCard;

		public CardInfoSon GetCardInfoSonByConnectCard()
		{
			if (ConnectCard == default) return null;
			return SBDataSheet.Instance.CardInfoSon[ConnectCard];
		}
	}
}
