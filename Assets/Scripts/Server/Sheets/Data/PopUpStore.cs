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
		public Int32 PopUpStoreTypeConnectCode;
		public Int32 PopUpStoreTypeCnt;
		public Boolean PopUpStoreRepeat;
		public Int32 LimitedPurchase;
		public Int32 PopUpStoreTime;
		public Int32 PopUpStoreBundle;
		public Int32 PopUpStoreUseItem;
		public Int32 BuyItemCnt;
		public Int32 BannerImage;
		public Int32 PopUpInAppPriceKo;
		public Int32 PopUpInAppPriceEn;
		public String PopUpGoogleSku;
		public String PopUpAppleSku;

		public PopUpStoreType GetPopUpStoreTypeByPopUpType()
		{
			if (PopUpType == default) return null;
			return SBDataSheet.Instance.PopUpStoreType[PopUpType];
		}
		public List<ItemBox> GetPopUpStoreBundle()
		{
			if (PopUpStoreBundle == default) return null;
			return SBDataSheet.Instance.GetItemBoxListByBundle(PopUpStoreBundle);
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
	}
}
