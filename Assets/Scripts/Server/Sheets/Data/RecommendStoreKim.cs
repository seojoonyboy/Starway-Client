using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RecommendStoreKim
	{
		public Int32 Code;
		public Int32 OrderIndex;
		public Boolean LobbyIconVisible;
		public Int32 GoodsAccessType;
		public Int32 GoodsAccessMin;
		public Int32 NameLocale;
		public Int32 BannerImage;
		public Int32 GoodsType;
		public Boolean PopUpBool;
		public Int32 DesImage;
		public UInt64 SellStartAt;
		public DateTime DT_SellStartAt
		{
			get { return SBTime.Instance.ecma262ToServerTime(SellStartAt); }
		}
		public UInt64 SellEndAt;
		public DateTime DT_SellEndAt
		{
			get { return SBTime.Instance.ecma262ToServerTime(SellEndAt); }
		}
		public Int32 GoodsCoolTime;
		public Int32 BuyLimitPerDay;
		public Int32 BuyLimitPerAccount;
		public Int32 MembershipCode;
		public Int32 MembershipRewardCode;
		public Int32 PassCode;
		public Int32 PackageBundleCode;
		public Int32 CurrencyItem;
		public Int32 GoodsPrice;
		public Boolean InAppBool;
		public Int32 InAppPriceKo;
		public Int32 InAppPriceEn;
		public String GoogleSku;
		public String AppleSku;
		public Int32 AppearPopUp;

		public StoreLocale GetStoreLocaleByNameLocale()
		{
			if (NameLocale == default) return null;
			return SBDataSheet.Instance.StoreLocale[NameLocale];
		}
		public StoreResource GetStoreResourceByBannerImage()
		{
			if (BannerImage == default) return null;
			return SBDataSheet.Instance.StoreResource[BannerImage];
		}
		public StoreResource GetStoreResourceByDesImage()
		{
			if (DesImage == default) return null;
			return SBDataSheet.Instance.StoreResource[DesImage];
		}
		public List<MembershipInfo> GetMembershipCode()
		{
			if (MembershipCode == default) return null;
			return SBDataSheet.Instance.GetMembershipInfoListByBundle(MembershipCode);
		}
		public List<MembershipCumReward> GetMembershipRewardCode()
		{
			if (MembershipRewardCode == default) return null;
			return SBDataSheet.Instance.GetMembershipCumRewardListByBundle(MembershipRewardCode);
		}
		public PassInfo GetPassInfoByPassCode()
		{
			if (PassCode == default) return null;
			return SBDataSheet.Instance.PassInfo[PassCode];
		}
		public List<PackageBundle> GetPackageBundleCode()
		{
			if (PackageBundleCode == default) return null;
			return SBDataSheet.Instance.GetPackageBundleListByBundle(PackageBundleCode);
		}
		public ItemProduction GetItemProductionByCurrencyItem()
		{
			if (CurrencyItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[CurrencyItem];
		}
		public List<PackagePopUp> GetAppearPopUp()
		{
			if (AppearPopUp == default) return null;
			return SBDataSheet.Instance.GetPackagePopUpListByBundle(AppearPopUp);
		}
	}
}
