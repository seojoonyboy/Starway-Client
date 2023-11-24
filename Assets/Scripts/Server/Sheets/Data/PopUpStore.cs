using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class PopUpStore
	{
		public Int32 Code;
		public Int32 PopUpType;
		public Int32 ExposurePos;
		public Int32 PopUpStoreTypeConnectCode;
		public Int32 PopUpStoreTypeCnt;
		public Boolean PopUpStoreRepeat;
		public Int32 LimitedPurchase;
		public Int32 PopUpStoreTime;
		public Int32 PopupDailyReset;
		public Int32 PopUpStoreBundle;
		public Int32 PopUpStoreUseItem;
		public Int32 BuyItemCnt;
		public Int32 BannerImage;
		public Int32 PopUpName;
		public Int32 PopUpDescription;
		public Int32 PopUpInAppPriceKo;
		public Int32 PopUpInAppPriceEn;
		public String PopUpGoogleSku;
		public String PopUpAppleSku;

		public PopUpStoreType GetPopUpStoreTypeByPopUpType()
		{
			if (PopUpType == default) return null;
			return SBDataSheet.Instance.PopUpStoreType[PopUpType];
		}
		public List<PackageBundle> GetPopUpStoreBundle()
		{
			if (PopUpStoreBundle == default) return null;
			return SBDataSheet.Instance.GetPackageBundleListByBundle(PopUpStoreBundle);
		}
		public ItemProduction GetItemProductionByPopUpStoreUseItem()
		{
			if (PopUpStoreUseItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[PopUpStoreUseItem];
		}
		public StoreResource GetStoreResourceByBannerImage()
		{
			if (BannerImage == default) return null;
			return SBDataSheet.Instance.StoreResource[BannerImage];
		}
		public StoreLocale GetStoreLocaleByPopUpName()
		{
			if (PopUpName == default) return null;
			return SBDataSheet.Instance.StoreLocale[PopUpName];
		}
		public StoreLocale GetStoreLocaleByPopUpDescription()
		{
			if (PopUpDescription == default) return null;
			return SBDataSheet.Instance.StoreLocale[PopUpDescription];
		}
	}
}
