using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class MembershipInfo
	{
		public Int32 Code;
		public Int32 Bundle;
		public Int32 BtnLocale;
		public Int32 FirstReward;
		public Int32 FirstRewardValue;
		public Int32 BillingCycleMonth;
		public Boolean InAppBool;
		public Int32 InAppPriceKo;
		public Int32 InAppPriceEn;
		public String GoogleSku;
		public String AppleSku;

		public StoreLocale GetStoreLocaleByBtnLocale()
		{
			if (BtnLocale == default) return null;
			return SBDataSheet.Instance.StoreLocale[BtnLocale];
		}
		public ItemProduction GetItemProductionByFirstReward()
		{
			if (FirstReward == default) return null;
			return SBDataSheet.Instance.ItemProduction[FirstReward];
		}
	}
}
