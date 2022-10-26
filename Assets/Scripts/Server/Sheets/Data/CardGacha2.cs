using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardGacha2
	{
		public Int32 Code;
		public Int32 NameLocale;
		public Int32 DesLocale;
		public Int32 Type;
		public Int32 OrderIndex;
		public Int32 LvUpProbability;
		public Int32 LvUpPackageCode;
		public Int32 CardProbability;
		public Int32 PackageCode;
		public Boolean EventBool;
		public Int32 CardGachaEvent;
		public Int32 MainImage;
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
		public Int32 N1Price;
		public Int32 N1BonusItem;
		public Int32 N1BonusValue;
		public Int32 N11Price;
		public Int32 N11BonusItem;
		public Int32 N11BonusValue;

		public ProductLocale GetProductLocaleByNameLocale()
		{
			if (NameLocale == default) return null;
			return SBDataSheet.Instance.ProductLocale[NameLocale];
		}
		public ProductLocale GetProductLocaleByDesLocale()
		{
			if (DesLocale == default) return null;
			return SBDataSheet.Instance.ProductLocale[DesLocale];
		}
		public List<CardGachaLvUpPackage> GetLvUpPackageCode()
		{
			if (LvUpPackageCode == default) return null;
			return SBDataSheet.Instance.GetCardGachaLvUpPackageListByBundle(LvUpPackageCode);
		}
		public List<CardGachaPackage> GetPackageCode()
		{
			if (PackageCode == default) return null;
			return SBDataSheet.Instance.GetCardGachaPackageListByBundle(PackageCode);
		}
		public List<CardGachaEvent> GetCardGachaEvent()
		{
			if (CardGachaEvent == default) return null;
			return SBDataSheet.Instance.GetCardGachaEventListByBundle(CardGachaEvent);
		}
		public GachaResource GetGachaResourceByMainImage()
		{
			if (MainImage == default) return null;
			return SBDataSheet.Instance.GachaResource[MainImage];
		}
		public List<CardGachaPrice> GetN1Price()
		{
			if (N1Price == default) return null;
			return SBDataSheet.Instance.GetCardGachaPriceListByBundle(N1Price);
		}
		public ItemProduction GetItemProductionByN1BonusItem()
		{
			if (N1BonusItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[N1BonusItem];
		}
		public List<CardGachaPrice> GetN11Price()
		{
			if (N11Price == default) return null;
			return SBDataSheet.Instance.GetCardGachaPriceListByBundle(N11Price);
		}
		public ItemProduction GetItemProductionByN11BonusItem()
		{
			if (N11BonusItem == default) return null;
			return SBDataSheet.Instance.ItemProduction[N11BonusItem];
		}
	}
}
