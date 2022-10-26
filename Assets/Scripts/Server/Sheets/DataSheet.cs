using ICSharpCode.SharpZipLib.GZip;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Sheets
{
	public class SheetInfo<T>
	{
		public string name;
		public List<T> rows;
	}
	public class SheetData<T>
	{
		private Dictionary<Int32, T> dict;
		public T this[Int32 Code] {
			get {
				T target;
				dict.TryGetValue(Code, out target);
				return target;
			}
		}
		public Dictionary<Int32, T>.ValueCollection Values { get { return dict.Values; } }

		public SheetData(Dictionary<Int32, T> _dict)
		{
			dict = _dict;
		}

		public bool ContainsCode(Int32 Code)
		{
			return dict.ContainsKey(Code);
		}
	}

	public class SBDataSheet
	{
		private static SBDataSheet instance;
		public static SBDataSheet Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new SBDataSheet();
				}
				return instance;
			}
		}

		private SheetData<ActiveItemInfo> _ActiveItemInfo;
		public SheetData<ActiveItemInfo> ActiveItemInfo { get { return _ActiveItemInfo; } }

		private SheetData<Advertisement> _Advertisement;
		public SheetData<Advertisement> Advertisement { get { return _Advertisement; } }

		private SheetData<ArtistInfo> _ArtistInfo;
		public SheetData<ArtistInfo> ArtistInfo { get { return _ArtistInfo; } }

		private SheetData<ArtistLevelUpInfo> _ArtistLevelUpInfo;
		public SheetData<ArtistLevelUpInfo> ArtistLevelUpInfo { get { return _ArtistLevelUpInfo; } }

		private SheetData<ArtistLocale> _ArtistLocale;
		public SheetData<ArtistLocale> ArtistLocale { get { return _ArtistLocale; } }

		private SheetData<ArtistResource> _ArtistResource;
		public SheetData<ArtistResource> ArtistResource { get { return _ArtistResource; } }

		private SheetData<ArtistVoice> _ArtistVoice;
		public SheetData<ArtistVoice> ArtistVoice { get { return _ArtistVoice; } }

		private SheetData<BannerResource> _BannerResource;
		public SheetData<BannerResource> BannerResource { get { return _BannerResource; } }

		private SheetData<Buff> _Buff;
		public SheetData<Buff> Buff { get { return _Buff; } }

		private SheetData<CardEnhanceItemInfo> _CardEnhanceItemInfo;
		public SheetData<CardEnhanceItemInfo> CardEnhanceItemInfo { get { return _CardEnhanceItemInfo; } }

		private SheetData<CardExp> _CardExp;
		public SheetData<CardExp> CardExp { get { return _CardExp; } }

		private SheetData<CardExtraResource> _CardExtraResource;
		public SheetData<CardExtraResource> CardExtraResource { get { return _CardExtraResource; } }

		private SheetData<CardFrameBundle> _CardFrameBundle;
		public SheetData<CardFrameBundle> CardFrameBundle { get { return _CardFrameBundle; } }
		public List<CardFrameBundle> GetCardFrameBundleListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardFrameBundle>();
			foreach (CardFrameBundle data in CardFrameBundle.Values)
			{
				if (data.Bundle == key)
				{
					if (CardFrameBundle.ContainsCode(data.Code))
						list.Add(data.Code, CardFrameBundle[data.Code]);
				}
			}
			return new List<CardFrameBundle>(list.Values);
		}

		private SheetData<CardFrameBundle2> _CardFrameBundle2;
		public SheetData<CardFrameBundle2> CardFrameBundle2 { get { return _CardFrameBundle2; } }
		public List<CardFrameBundle2> GetCardFrameBundle2ListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardFrameBundle2>();
			foreach (CardFrameBundle2 data in CardFrameBundle2.Values)
			{
				if (data.Bundle == key)
				{
					if (CardFrameBundle2.ContainsCode(data.Code))
						list.Add(data.Code, CardFrameBundle2[data.Code]);
				}
			}
			return new List<CardFrameBundle2>(list.Values);
		}

		private SheetData<CardFrameGacha> _CardFrameGacha;
		public SheetData<CardFrameGacha> CardFrameGacha { get { return _CardFrameGacha; } }

		private SheetData<CardFrameGacha2> _CardFrameGacha2;
		public SheetData<CardFrameGacha2> CardFrameGacha2 { get { return _CardFrameGacha2; } }

		private SheetData<CardFrameLocale> _CardFrameLocale;
		public SheetData<CardFrameLocale> CardFrameLocale { get { return _CardFrameLocale; } }

		private SheetData<CardFramePackage> _CardFramePackage;
		public SheetData<CardFramePackage> CardFramePackage { get { return _CardFramePackage; } }
		public List<CardFramePackage> GetCardFramePackageListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardFramePackage>();
			foreach (CardFramePackage data in CardFramePackage.Values)
			{
				if (data.Bundle == key)
				{
					if (CardFramePackage.ContainsCode(data.Code))
						list.Add(data.Code, CardFramePackage[data.Code]);
				}
			}
			return new List<CardFramePackage>(list.Values);
		}

		private SheetData<CardFramePackage2> _CardFramePackage2;
		public SheetData<CardFramePackage2> CardFramePackage2 { get { return _CardFramePackage2; } }
		public List<CardFramePackage2> GetCardFramePackage2ListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardFramePackage2>();
			foreach (CardFramePackage2 data in CardFramePackage2.Values)
			{
				if (data.Bundle == key)
				{
					if (CardFramePackage2.ContainsCode(data.Code))
						list.Add(data.Code, CardFramePackage2[data.Code]);
				}
			}
			return new List<CardFramePackage2>(list.Values);
		}

		private SheetData<CardFrameParts> _CardFrameParts;
		public SheetData<CardFrameParts> CardFrameParts { get { return _CardFrameParts; } }

		private SheetData<CardFrameParts2> _CardFrameParts2;
		public SheetData<CardFrameParts2> CardFrameParts2 { get { return _CardFrameParts2; } }

		private SheetData<CardFrameResource> _CardFrameResource;
		public SheetData<CardFrameResource> CardFrameResource { get { return _CardFrameResource; } }

		private SheetData<CardFrameSet> _CardFrameSet;
		public SheetData<CardFrameSet> CardFrameSet { get { return _CardFrameSet; } }

		private SheetData<CardFrameSet2> _CardFrameSet2;
		public SheetData<CardFrameSet2> CardFrameSet2 { get { return _CardFrameSet2; } }

		private SheetData<CardGacha> _CardGacha;
		public SheetData<CardGacha> CardGacha { get { return _CardGacha; } }

		private SheetData<CardGacha2> _CardGacha2;
		public SheetData<CardGacha2> CardGacha2 { get { return _CardGacha2; } }

		private SheetData<CardGachaEvent> _CardGachaEvent;
		public SheetData<CardGachaEvent> CardGachaEvent { get { return _CardGachaEvent; } }
		public List<CardGachaEvent> GetCardGachaEventListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardGachaEvent>();
			foreach (CardGachaEvent data in CardGachaEvent.Values)
			{
				if (data.Bundle == key)
				{
					if (CardGachaEvent.ContainsCode(data.Code))
						list.Add(data.Code, CardGachaEvent[data.Code]);
				}
			}
			return new List<CardGachaEvent>(list.Values);
		}

		private SheetData<CardGachaInfo> _CardGachaInfo;
		public SheetData<CardGachaInfo> CardGachaInfo { get { return _CardGachaInfo; } }
		public List<CardGachaInfo> GetCardGachaInfoListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardGachaInfo>();
			foreach (CardGachaInfo data in CardGachaInfo.Values)
			{
				if (data.Bundle == key)
				{
					if (CardGachaInfo.ContainsCode(data.Code))
						list.Add(data.Code, CardGachaInfo[data.Code]);
				}
			}
			return new List<CardGachaInfo>(list.Values);
		}

		private SheetData<CardGachaLvUpPackage> _CardGachaLvUpPackage;
		public SheetData<CardGachaLvUpPackage> CardGachaLvUpPackage { get { return _CardGachaLvUpPackage; } }
		public List<CardGachaLvUpPackage> GetCardGachaLvUpPackageListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardGachaLvUpPackage>();
			foreach (CardGachaLvUpPackage data in CardGachaLvUpPackage.Values)
			{
				if (data.Bundle == key)
				{
					if (CardGachaLvUpPackage.ContainsCode(data.Code))
						list.Add(data.Code, CardGachaLvUpPackage[data.Code]);
				}
			}
			return new List<CardGachaLvUpPackage>(list.Values);
		}

		private SheetData<CardGachaPackage> _CardGachaPackage;
		public SheetData<CardGachaPackage> CardGachaPackage { get { return _CardGachaPackage; } }
		public List<CardGachaPackage> GetCardGachaPackageListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardGachaPackage>();
			foreach (CardGachaPackage data in CardGachaPackage.Values)
			{
				if (data.Bundle == key)
				{
					if (CardGachaPackage.ContainsCode(data.Code))
						list.Add(data.Code, CardGachaPackage[data.Code]);
				}
			}
			return new List<CardGachaPackage>(list.Values);
		}

		private SheetData<CardGachaPackage2> _CardGachaPackage2;
		public SheetData<CardGachaPackage2> CardGachaPackage2 { get { return _CardGachaPackage2; } }
		public List<CardGachaPackage2> GetCardGachaPackage2ListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardGachaPackage2>();
			foreach (CardGachaPackage2 data in CardGachaPackage2.Values)
			{
				if (data.Bundle == key)
				{
					if (CardGachaPackage2.ContainsCode(data.Code))
						list.Add(data.Code, CardGachaPackage2[data.Code]);
				}
			}
			return new List<CardGachaPackage2>(list.Values);
		}

		private SheetData<CardGachaPrice> _CardGachaPrice;
		public SheetData<CardGachaPrice> CardGachaPrice { get { return _CardGachaPrice; } }
		public List<CardGachaPrice> GetCardGachaPriceListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardGachaPrice>();
			foreach (CardGachaPrice data in CardGachaPrice.Values)
			{
				if (data.Bundle == key)
				{
					if (CardGachaPrice.ContainsCode(data.Code))
						list.Add(data.Code, CardGachaPrice[data.Code]);
				}
			}
			return new List<CardGachaPrice>(list.Values);
		}

		private SheetData<CardGrade> _CardGrade;
		public SheetData<CardGrade> CardGrade { get { return _CardGrade; } }

		private SheetData<CardGrade2> _CardGrade2;
		public SheetData<CardGrade2> CardGrade2 { get { return _CardGrade2; } }
		public List<CardGrade2> GetCardGrade2ListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardGrade2>();
			foreach (CardGrade2 data in CardGrade2.Values)
			{
				if (data.Bundle == key)
				{
					if (CardGrade2.ContainsCode(data.Code))
						list.Add(data.Code, CardGrade2[data.Code]);
				}
			}
			return new List<CardGrade2>(list.Values);
		}

		private SheetData<CardGradeReward> _CardGradeReward;
		public SheetData<CardGradeReward> CardGradeReward { get { return _CardGradeReward; } }
		public List<CardGradeReward> GetCardGradeRewardListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardGradeReward>();
			foreach (CardGradeReward data in CardGradeReward.Values)
			{
				if (data.Bundle == key)
				{
					if (CardGradeReward.ContainsCode(data.Code))
						list.Add(data.Code, CardGradeReward[data.Code]);
				}
			}
			return new List<CardGradeReward>(list.Values);
		}

		private SheetData<CardGradeReward2> _CardGradeReward2;
		public SheetData<CardGradeReward2> CardGradeReward2 { get { return _CardGradeReward2; } }
		public List<CardGradeReward2> GetCardGradeReward2ListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardGradeReward2>();
			foreach (CardGradeReward2 data in CardGradeReward2.Values)
			{
				if (data.Bundle == key)
				{
					if (CardGradeReward2.ContainsCode(data.Code))
						list.Add(data.Code, CardGradeReward2[data.Code]);
				}
			}
			return new List<CardGradeReward2>(list.Values);
		}

		private SheetData<CardInfo> _CardInfo;
		public SheetData<CardInfo> CardInfo { get { return _CardInfo; } }

		private SheetData<CardInfo2> _CardInfo2;
		public SheetData<CardInfo2> CardInfo2 { get { return _CardInfo2; } }

		private SheetData<CardLvUpItemInfo> _CardLvUpItemInfo;
		public SheetData<CardLvUpItemInfo> CardLvUpItemInfo { get { return _CardLvUpItemInfo; } }

		private SheetData<CardPartsInfo> _CardPartsInfo;
		public SheetData<CardPartsInfo> CardPartsInfo { get { return _CardPartsInfo; } }

		private SheetData<CardPartsInfo2> _CardPartsInfo2;
		public SheetData<CardPartsInfo2> CardPartsInfo2 { get { return _CardPartsInfo2; } }

		private SheetData<CardProfileLocale> _CardProfileLocale;
		public SheetData<CardProfileLocale> CardProfileLocale { get { return _CardProfileLocale; } }

		private SheetData<CardResource> _CardResource;
		public SheetData<CardResource> CardResource { get { return _CardResource; } }

		private SheetData<CardSkill> _CardSkill;
		public SheetData<CardSkill> CardSkill { get { return _CardSkill; } }

		private SheetData<CardSkillSet> _CardSkillSet;
		public SheetData<CardSkillSet> CardSkillSet { get { return _CardSkillSet; } }
		public List<CardSkillSet> GetCardSkillSetListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardSkillSet>();
			foreach (CardSkillSet data in CardSkillSet.Values)
			{
				if (data.Bundle == key)
				{
					if (CardSkillSet.ContainsCode(data.Code))
						list.Add(data.Code, CardSkillSet[data.Code]);
				}
			}
			return new List<CardSkillSet>(list.Values);
		}

		private SheetData<CardSkillSet2> _CardSkillSet2;
		public SheetData<CardSkillSet2> CardSkillSet2 { get { return _CardSkillSet2; } }
		public List<CardSkillSet2> GetCardSkillSet2ListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CardSkillSet2>();
			foreach (CardSkillSet2 data in CardSkillSet2.Values)
			{
				if (data.Bundle == key)
				{
					if (CardSkillSet2.ContainsCode(data.Code))
						list.Add(data.Code, CardSkillSet2[data.Code]);
				}
			}
			return new List<CardSkillSet2>(list.Values);
		}

		private SheetData<ChallengeStage> _ChallengeStage;
		public SheetData<ChallengeStage> ChallengeStage { get { return _ChallengeStage; } }

		private SheetData<CollectingEventInfo> _CollectingEventInfo;
		public SheetData<CollectingEventInfo> CollectingEventInfo { get { return _CollectingEventInfo; } }

		private SheetData<CollectingEventReward> _CollectingEventReward;
		public SheetData<CollectingEventReward> CollectingEventReward { get { return _CollectingEventReward; } }
		public List<CollectingEventReward> GetCollectingEventRewardListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, CollectingEventReward>();
			foreach (CollectingEventReward data in CollectingEventReward.Values)
			{
				if (data.Bundle == key)
				{
					if (CollectingEventReward.ContainsCode(data.Code))
						list.Add(data.Code, CollectingEventReward[data.Code]);
				}
			}
			return new List<CollectingEventReward>(list.Values);
		}

		private SheetData<DailyBonusInfo> _DailyBonusInfo;
		public SheetData<DailyBonusInfo> DailyBonusInfo { get { return _DailyBonusInfo; } }

		private SheetData<DailyCumReward> _DailyCumReward;
		public SheetData<DailyCumReward> DailyCumReward { get { return _DailyCumReward; } }
		public List<DailyCumReward> GetDailyCumRewardListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, DailyCumReward>();
			foreach (DailyCumReward data in DailyCumReward.Values)
			{
				if (data.Bundle == key)
				{
					if (DailyCumReward.ContainsCode(data.Code))
						list.Add(data.Code, DailyCumReward[data.Code]);
				}
			}
			return new List<DailyCumReward>(list.Values);
		}

		private SheetData<DailyReward> _DailyReward;
		public SheetData<DailyReward> DailyReward { get { return _DailyReward; } }
		public List<DailyReward> GetDailyRewardListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, DailyReward>();
			foreach (DailyReward data in DailyReward.Values)
			{
				if (data.Bundle == key)
				{
					if (DailyReward.ContainsCode(data.Code))
						list.Add(data.Code, DailyReward[data.Code]);
				}
			}
			return new List<DailyReward>(list.Values);
		}

		private SheetData<DefaultItemInfo> _DefaultItemInfo;
		public SheetData<DefaultItemInfo> DefaultItemInfo { get { return _DefaultItemInfo; } }

		private SheetData<DiaEvent> _DiaEvent;
		public SheetData<DiaEvent> DiaEvent { get { return _DiaEvent; } }

		private SheetData<DiaStore> _DiaStore;
		public SheetData<DiaStore> DiaStore { get { return _DiaStore; } }

		private SheetData<EventLocale> _EventLocale;
		public SheetData<EventLocale> EventLocale { get { return _EventLocale; } }

		private SheetData<EventResource> _EventResource;
		public SheetData<EventResource> EventResource { get { return _EventResource; } }

		private SheetData<ExtraLocale> _ExtraLocale;
		public SheetData<ExtraLocale> ExtraLocale { get { return _ExtraLocale; } }

		private SheetData<FrameGachaPrice> _FrameGachaPrice;
		public SheetData<FrameGachaPrice> FrameGachaPrice { get { return _FrameGachaPrice; } }
		public List<FrameGachaPrice> GetFrameGachaPriceListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, FrameGachaPrice>();
			foreach (FrameGachaPrice data in FrameGachaPrice.Values)
			{
				if (data.Bundle == key)
				{
					if (FrameGachaPrice.ContainsCode(data.Code))
						list.Add(data.Code, FrameGachaPrice[data.Code]);
				}
			}
			return new List<FrameGachaPrice>(list.Values);
		}

		private SheetData<GachaResource> _GachaResource;
		public SheetData<GachaResource> GachaResource { get { return _GachaResource; } }

		private SheetData<GameConfig> _GameConfig;
		public SheetData<GameConfig> GameConfig { get { return _GameConfig; } }

		private SheetData<GoldStore> _GoldStore;
		public SheetData<GoldStore> GoldStore { get { return _GoldStore; } }

		private SheetData<ItemBox> _ItemBox;
		public SheetData<ItemBox> ItemBox { get { return _ItemBox; } }
		public List<ItemBox> GetItemBoxListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, ItemBox>();
			foreach (ItemBox data in ItemBox.Values)
			{
				if (data.Bundle == key)
				{
					if (ItemBox.ContainsCode(data.Code))
						list.Add(data.Code, ItemBox[data.Code]);
				}
			}
			return new List<ItemBox>(list.Values);
		}

		private SheetData<ItemLocale> _ItemLocale;
		public SheetData<ItemLocale> ItemLocale { get { return _ItemLocale; } }

		private SheetData<ItemProduction> _ItemProduction;
		public SheetData<ItemProduction> ItemProduction { get { return _ItemProduction; } }

		private SheetData<ItemRandomBox> _ItemRandomBox;
		public SheetData<ItemRandomBox> ItemRandomBox { get { return _ItemRandomBox; } }
		public List<ItemRandomBox> GetItemRandomBoxListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, ItemRandomBox>();
			foreach (ItemRandomBox data in ItemRandomBox.Values)
			{
				if (data.Bundle == key)
				{
					if (ItemRandomBox.ContainsCode(data.Code))
						list.Add(data.Code, ItemRandomBox[data.Code]);
				}
			}
			return new List<ItemRandomBox>(list.Values);
		}

		private SheetData<ItemResource> _ItemResource;
		public SheetData<ItemResource> ItemResource { get { return _ItemResource; } }

		private SheetData<ItemType> _ItemType;
		public SheetData<ItemType> ItemType { get { return _ItemType; } }

		private SheetData<LoadingImageInfo> _LoadingImageInfo;
		public SheetData<LoadingImageInfo> LoadingImageInfo { get { return _LoadingImageInfo; } }

		private SheetData<LobbyBanner> _LobbyBanner;
		public SheetData<LobbyBanner> LobbyBanner { get { return _LobbyBanner; } }

		private SheetData<LobbyIcon> _LobbyIcon;
		public SheetData<LobbyIcon> LobbyIcon { get { return _LobbyIcon; } }

		private SheetData<LobbyIconResource> _LobbyIconResource;
		public SheetData<LobbyIconResource> LobbyIconResource { get { return _LobbyIconResource; } }

		private SheetData<MagazineLocale> _MagazineLocale;
		public SheetData<MagazineLocale> MagazineLocale { get { return _MagazineLocale; } }

		private SheetData<MagazineResource> _MagazineResource;
		public SheetData<MagazineResource> MagazineResource { get { return _MagazineResource; } }

		private SheetData<MembershipCumReward> _MembershipCumReward;
		public SheetData<MembershipCumReward> MembershipCumReward { get { return _MembershipCumReward; } }
		public List<MembershipCumReward> GetMembershipCumRewardListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, MembershipCumReward>();
			foreach (MembershipCumReward data in MembershipCumReward.Values)
			{
				if (data.Bundle == key)
				{
					if (MembershipCumReward.ContainsCode(data.Code))
						list.Add(data.Code, MembershipCumReward[data.Code]);
				}
			}
			return new List<MembershipCumReward>(list.Values);
		}

		private SheetData<MembershipInfo> _MembershipInfo;
		public SheetData<MembershipInfo> MembershipInfo { get { return _MembershipInfo; } }
		public List<MembershipInfo> GetMembershipInfoListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, MembershipInfo>();
			foreach (MembershipInfo data in MembershipInfo.Values)
			{
				if (data.Bundle == key)
				{
					if (MembershipInfo.ContainsCode(data.Code))
						list.Add(data.Code, MembershipInfo[data.Code]);
				}
			}
			return new List<MembershipInfo>(list.Values);
		}

		private SheetData<MileageStore> _MileageStore;
		public SheetData<MileageStore> MileageStore { get { return _MileageStore; } }
		public List<MileageStore> GetMileageStoreListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, MileageStore>();
			foreach (MileageStore data in MileageStore.Values)
			{
				if (data.Bundle == key)
				{
					if (MileageStore.ContainsCode(data.Code))
						list.Add(data.Code, MileageStore[data.Code]);
				}
			}
			return new List<MileageStore>(list.Values);
		}

		private SheetData<MileageStoreInfo> _MileageStoreInfo;
		public SheetData<MileageStoreInfo> MileageStoreInfo { get { return _MileageStoreInfo; } }

		private SheetData<PackageBundle> _PackageBundle;
		public SheetData<PackageBundle> PackageBundle { get { return _PackageBundle; } }
		public List<PackageBundle> GetPackageBundleListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, PackageBundle>();
			foreach (PackageBundle data in PackageBundle.Values)
			{
				if (data.Bundle == key)
				{
					if (PackageBundle.ContainsCode(data.Code))
						list.Add(data.Code, PackageBundle[data.Code]);
				}
			}
			return new List<PackageBundle>(list.Values);
		}

		private SheetData<PackagePopUp> _PackagePopUp;
		public SheetData<PackagePopUp> PackagePopUp { get { return _PackagePopUp; } }
		public List<PackagePopUp> GetPackagePopUpListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, PackagePopUp>();
			foreach (PackagePopUp data in PackagePopUp.Values)
			{
				if (data.Bundle == key)
				{
					if (PackagePopUp.ContainsCode(data.Code))
						list.Add(data.Code, PackagePopUp[data.Code]);
				}
			}
			return new List<PackagePopUp>(list.Values);
		}

		private SheetData<PassInfo> _PassInfo;
		public SheetData<PassInfo> PassInfo { get { return _PassInfo; } }

		private SheetData<PassReward> _PassReward;
		public SheetData<PassReward> PassReward { get { return _PassReward; } }
		public List<PassReward> GetPassRewardListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, PassReward>();
			foreach (PassReward data in PassReward.Values)
			{
				if (data.Bundle == key)
				{
					if (PassReward.ContainsCode(data.Code))
						list.Add(data.Code, PassReward[data.Code]);
				}
			}
			return new List<PassReward>(list.Values);
		}

		private SheetData<PopupDes> _PopupDes;
		public SheetData<PopupDes> PopupDes { get { return _PopupDes; } }
		public List<PopupDes> GetPopupDesListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, PopupDes>();
			foreach (PopupDes data in PopupDes.Values)
			{
				if (data.Bundle == key)
				{
					if (PopupDes.ContainsCode(data.Code))
						list.Add(data.Code, PopupDes[data.Code]);
				}
			}
			return new List<PopupDes>(list.Values);
		}

		private SheetData<PopupInfo> _PopupInfo;
		public SheetData<PopupInfo> PopupInfo { get { return _PopupInfo; } }

		private SheetData<ProductLocale> _ProductLocale;
		public SheetData<ProductLocale> ProductLocale { get { return _ProductLocale; } }

		private SheetData<Profile> _Profile;
		public SheetData<Profile> Profile { get { return _Profile; } }

		private SheetData<Profile2> _Profile2;
		public SheetData<Profile2> Profile2 { get { return _Profile2; } }

		private SheetData<ProfileResource> _ProfileResource;
		public SheetData<ProfileResource> ProfileResource { get { return _ProfileResource; } }

		private SheetData<RecommendStore> _RecommendStore;
		public SheetData<RecommendStore> RecommendStore { get { return _RecommendStore; } }

		private SheetData<ScoreBuffCard> _ScoreBuffCard;
		public SheetData<ScoreBuffCard> ScoreBuffCard { get { return _ScoreBuffCard; } }
		public List<ScoreBuffCard> GetScoreBuffCardListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, ScoreBuffCard>();
			foreach (ScoreBuffCard data in ScoreBuffCard.Values)
			{
				if (data.Bundle == key)
				{
					if (ScoreBuffCard.ContainsCode(data.Code))
						list.Add(data.Code, ScoreBuffCard[data.Code]);
				}
			}
			return new List<ScoreBuffCard>(list.Values);
		}

		private SheetData<ScoreModeInfo> _ScoreModeInfo;
		public SheetData<ScoreModeInfo> ScoreModeInfo { get { return _ScoreModeInfo; } }

		private SheetData<ScoreModeStage> _ScoreModeStage;
		public SheetData<ScoreModeStage> ScoreModeStage { get { return _ScoreModeStage; } }
		public List<ScoreModeStage> GetScoreModeStageListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, ScoreModeStage>();
			foreach (ScoreModeStage data in ScoreModeStage.Values)
			{
				if (data.Bundle == key)
				{
					if (ScoreModeStage.ContainsCode(data.Code))
						list.Add(data.Code, ScoreModeStage[data.Code]);
				}
			}
			return new List<ScoreModeStage>(list.Values);
		}

		private SheetData<ScoreReward> _ScoreReward;
		public SheetData<ScoreReward> ScoreReward { get { return _ScoreReward; } }
		public List<ScoreReward> GetScoreRewardListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, ScoreReward>();
			foreach (ScoreReward data in ScoreReward.Values)
			{
				if (data.Bundle == key)
				{
					if (ScoreReward.ContainsCode(data.Code))
						list.Add(data.Code, ScoreReward[data.Code]);
				}
			}
			return new List<ScoreReward>(list.Values);
		}

		private SheetData<SlotItem> _SlotItem;
		public SheetData<SlotItem> SlotItem { get { return _SlotItem; } }

		private SheetData<SpecialID> _SpecialID;
		public SheetData<SpecialID> SpecialID { get { return _SpecialID; } }

		private SheetData<SpecialIDLocale> _SpecialIDLocale;
		public SheetData<SpecialIDLocale> SpecialIDLocale { get { return _SpecialIDLocale; } }

		private SheetData<SpecialIDResource> _SpecialIDResource;
		public SheetData<SpecialIDResource> SpecialIDResource { get { return _SpecialIDResource; } }

		private SheetData<SpecialMagazineInfo> _SpecialMagazineInfo;
		public SheetData<SpecialMagazineInfo> SpecialMagazineInfo { get { return _SpecialMagazineInfo; } }

		private SheetData<SpecialMagazinePicture> _SpecialMagazinePicture;
		public SheetData<SpecialMagazinePicture> SpecialMagazinePicture { get { return _SpecialMagazinePicture; } }
		public List<SpecialMagazinePicture> GetSpecialMagazinePictureListByGroup(Int32 key)
		{
			var list = new Dictionary<Int32, SpecialMagazinePicture>();
			foreach (SpecialMagazinePicture data in SpecialMagazinePicture.Values)
			{
				if (data.Group == key)
				{
					if (SpecialMagazinePicture.ContainsCode(data.Code))
						list.Add(data.Code, SpecialMagazinePicture[data.Code]);
				}
			}
			return new List<SpecialMagazinePicture>(list.Values);
		}

		private SheetData<StageInfo> _StageInfo;
		public SheetData<StageInfo> StageInfo { get { return _StageInfo; } }

		private SheetData<StageMagazineInfo> _StageMagazineInfo;
		public SheetData<StageMagazineInfo> StageMagazineInfo { get { return _StageMagazineInfo; } }

		private SheetData<StageMagazinePicture> _StageMagazinePicture;
		public SheetData<StageMagazinePicture> StageMagazinePicture { get { return _StageMagazinePicture; } }
		public List<StageMagazinePicture> GetStageMagazinePictureListByGroup(Int32 key)
		{
			var list = new Dictionary<Int32, StageMagazinePicture>();
			foreach (StageMagazinePicture data in StageMagazinePicture.Values)
			{
				if (data.Group == key)
				{
					if (StageMagazinePicture.ContainsCode(data.Code))
						list.Add(data.Code, StageMagazinePicture[data.Code]);
				}
			}
			return new List<StageMagazinePicture>(list.Values);
		}

		private SheetData<StagePurchaseInfo> _StagePurchaseInfo;
		public SheetData<StagePurchaseInfo> StagePurchaseInfo { get { return _StagePurchaseInfo; } }

		private SheetData<StageResource> _StageResource;
		public SheetData<StageResource> StageResource { get { return _StageResource; } }

		private SheetData<StageRewardInfo> _StageRewardInfo;
		public SheetData<StageRewardInfo> StageRewardInfo { get { return _StageRewardInfo; } }

		private SheetData<StoreLocale> _StoreLocale;
		public SheetData<StoreLocale> StoreLocale { get { return _StoreLocale; } }

		private SheetData<StoreResource> _StoreResource;
		public SheetData<StoreResource> StoreResource { get { return _StoreResource; } }

		private SheetData<SubscribeBuff> _SubscribeBuff;
		public SheetData<SubscribeBuff> SubscribeBuff { get { return _SubscribeBuff; } }

		private SheetData<SystemLocale> _SystemLocale;
		public SheetData<SystemLocale> SystemLocale { get { return _SystemLocale; } }

		private SheetData<SystemResource> _SystemResource;
		public SheetData<SystemResource> SystemResource { get { return _SystemResource; } }

		private SheetData<ThemeBonus> _ThemeBonus;
		public SheetData<ThemeBonus> ThemeBonus { get { return _ThemeBonus; } }
		public List<ThemeBonus> GetThemeBonusListByBundle(Int32 key)
		{
			var list = new Dictionary<Int32, ThemeBonus>();
			foreach (ThemeBonus data in ThemeBonus.Values)
			{
				if (data.Bundle == key)
				{
					if (ThemeBonus.ContainsCode(data.Code))
						list.Add(data.Code, ThemeBonus[data.Code]);
				}
			}
			return new List<ThemeBonus>(list.Values);
		}

		private SheetData<ThemeInfo> _ThemeInfo;
		public SheetData<ThemeInfo> ThemeInfo { get { return _ThemeInfo; } }

		private SheetData<ThemeLocale> _ThemeLocale;
		public SheetData<ThemeLocale> ThemeLocale { get { return _ThemeLocale; } }

		private SheetData<TimeChargeItemInfo> _TimeChargeItemInfo;
		public SheetData<TimeChargeItemInfo> TimeChargeItemInfo { get { return _TimeChargeItemInfo; } }

		private SheetData<ToastMsgInfo> _ToastMsgInfo;
		public SheetData<ToastMsgInfo> ToastMsgInfo { get { return _ToastMsgInfo; } }

		private SheetData<TutorialLocale> _TutorialLocale;
		public SheetData<TutorialLocale> TutorialLocale { get { return _TutorialLocale; } }

		private SheetData<TutorialResource> _TutorialResource;
		public SheetData<TutorialResource> TutorialResource { get { return _TutorialResource; } }

		private SheetData<TutorialVideo> _TutorialVideo;
		public SheetData<TutorialVideo> TutorialVideo { get { return _TutorialVideo; } }

		private SheetData<UsableItemInfo> _UsableItemInfo;
		public SheetData<UsableItemInfo> UsableItemInfo { get { return _UsableItemInfo; } }

		private SheetData<VoiceResource> _VoiceResource;
		public SheetData<VoiceResource> VoiceResource { get { return _VoiceResource; } }

		public void SetData(String name, byte[] data)
		{
			byte[] decrypted = SBCrypto.DecryptData(data);
			string json = DecompressData(decrypted);
			switch (name) {
				case "ActiveItemInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<ActiveItemInfo>>(json);
					_ActiveItemInfo = new SheetData<ActiveItemInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "Advertisement": {
					var sheet = JsonUtility.FromJson<SheetInfo<Advertisement>>(json);
					_Advertisement = new SheetData<Advertisement>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ArtistInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<ArtistInfo>>(json);
					_ArtistInfo = new SheetData<ArtistInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ArtistLevelUpInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<ArtistLevelUpInfo>>(json);
					_ArtistLevelUpInfo = new SheetData<ArtistLevelUpInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ArtistLocale": {
					var sheet = JsonUtility.FromJson<SheetInfo<ArtistLocale>>(json);
					_ArtistLocale = new SheetData<ArtistLocale>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ArtistResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<ArtistResource>>(json);
					_ArtistResource = new SheetData<ArtistResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ArtistVoice": {
					var sheet = JsonUtility.FromJson<SheetInfo<ArtistVoice>>(json);
					_ArtistVoice = new SheetData<ArtistVoice>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "BannerResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<BannerResource>>(json);
					_BannerResource = new SheetData<BannerResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "Buff": {
					var sheet = JsonUtility.FromJson<SheetInfo<Buff>>(json);
					_Buff = new SheetData<Buff>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardEnhanceItemInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardEnhanceItemInfo>>(json);
					_CardEnhanceItemInfo = new SheetData<CardEnhanceItemInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardExp": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardExp>>(json);
					_CardExp = new SheetData<CardExp>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardExtraResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardExtraResource>>(json);
					_CardExtraResource = new SheetData<CardExtraResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardFrameBundle": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardFrameBundle>>(json);
					_CardFrameBundle = new SheetData<CardFrameBundle>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardFrameBundle2": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardFrameBundle2>>(json);
					_CardFrameBundle2 = new SheetData<CardFrameBundle2>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardFrameGacha": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardFrameGacha>>(json);
					_CardFrameGacha = new SheetData<CardFrameGacha>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardFrameGacha2": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardFrameGacha2>>(json);
					_CardFrameGacha2 = new SheetData<CardFrameGacha2>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardFrameLocale": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardFrameLocale>>(json);
					_CardFrameLocale = new SheetData<CardFrameLocale>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardFramePackage": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardFramePackage>>(json);
					_CardFramePackage = new SheetData<CardFramePackage>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardFramePackage2": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardFramePackage2>>(json);
					_CardFramePackage2 = new SheetData<CardFramePackage2>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardFrameParts": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardFrameParts>>(json);
					_CardFrameParts = new SheetData<CardFrameParts>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardFrameParts2": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardFrameParts2>>(json);
					_CardFrameParts2 = new SheetData<CardFrameParts2>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardFrameResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardFrameResource>>(json);
					_CardFrameResource = new SheetData<CardFrameResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardFrameSet": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardFrameSet>>(json);
					_CardFrameSet = new SheetData<CardFrameSet>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardFrameSet2": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardFrameSet2>>(json);
					_CardFrameSet2 = new SheetData<CardFrameSet2>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardGacha": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardGacha>>(json);
					_CardGacha = new SheetData<CardGacha>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardGacha2": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardGacha2>>(json);
					_CardGacha2 = new SheetData<CardGacha2>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardGachaEvent": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardGachaEvent>>(json);
					_CardGachaEvent = new SheetData<CardGachaEvent>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardGachaInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardGachaInfo>>(json);
					_CardGachaInfo = new SheetData<CardGachaInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardGachaLvUpPackage": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardGachaLvUpPackage>>(json);
					_CardGachaLvUpPackage = new SheetData<CardGachaLvUpPackage>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardGachaPackage": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardGachaPackage>>(json);
					_CardGachaPackage = new SheetData<CardGachaPackage>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardGachaPackage2": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardGachaPackage2>>(json);
					_CardGachaPackage2 = new SheetData<CardGachaPackage2>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardGachaPrice": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardGachaPrice>>(json);
					_CardGachaPrice = new SheetData<CardGachaPrice>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardGrade": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardGrade>>(json);
					_CardGrade = new SheetData<CardGrade>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardGrade2": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardGrade2>>(json);
					_CardGrade2 = new SheetData<CardGrade2>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardGradeReward": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardGradeReward>>(json);
					_CardGradeReward = new SheetData<CardGradeReward>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardGradeReward2": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardGradeReward2>>(json);
					_CardGradeReward2 = new SheetData<CardGradeReward2>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardInfo>>(json);
					_CardInfo = new SheetData<CardInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardInfo2": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardInfo2>>(json);
					_CardInfo2 = new SheetData<CardInfo2>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardLvUpItemInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardLvUpItemInfo>>(json);
					_CardLvUpItemInfo = new SheetData<CardLvUpItemInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardPartsInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardPartsInfo>>(json);
					_CardPartsInfo = new SheetData<CardPartsInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardPartsInfo2": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardPartsInfo2>>(json);
					_CardPartsInfo2 = new SheetData<CardPartsInfo2>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardProfileLocale": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardProfileLocale>>(json);
					_CardProfileLocale = new SheetData<CardProfileLocale>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardResource>>(json);
					_CardResource = new SheetData<CardResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardSkill": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardSkill>>(json);
					_CardSkill = new SheetData<CardSkill>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardSkillSet": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardSkillSet>>(json);
					_CardSkillSet = new SheetData<CardSkillSet>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CardSkillSet2": {
					var sheet = JsonUtility.FromJson<SheetInfo<CardSkillSet2>>(json);
					_CardSkillSet2 = new SheetData<CardSkillSet2>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ChallengeStage": {
					var sheet = JsonUtility.FromJson<SheetInfo<ChallengeStage>>(json);
					_ChallengeStage = new SheetData<ChallengeStage>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CollectingEventInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<CollectingEventInfo>>(json);
					_CollectingEventInfo = new SheetData<CollectingEventInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "CollectingEventReward": {
					var sheet = JsonUtility.FromJson<SheetInfo<CollectingEventReward>>(json);
					_CollectingEventReward = new SheetData<CollectingEventReward>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "DailyBonusInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<DailyBonusInfo>>(json);
					_DailyBonusInfo = new SheetData<DailyBonusInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "DailyCumReward": {
					var sheet = JsonUtility.FromJson<SheetInfo<DailyCumReward>>(json);
					_DailyCumReward = new SheetData<DailyCumReward>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "DailyReward": {
					var sheet = JsonUtility.FromJson<SheetInfo<DailyReward>>(json);
					_DailyReward = new SheetData<DailyReward>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "DefaultItemInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<DefaultItemInfo>>(json);
					_DefaultItemInfo = new SheetData<DefaultItemInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "DiaEvent": {
					var sheet = JsonUtility.FromJson<SheetInfo<DiaEvent>>(json);
					_DiaEvent = new SheetData<DiaEvent>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "DiaStore": {
					var sheet = JsonUtility.FromJson<SheetInfo<DiaStore>>(json);
					_DiaStore = new SheetData<DiaStore>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "EventLocale": {
					var sheet = JsonUtility.FromJson<SheetInfo<EventLocale>>(json);
					_EventLocale = new SheetData<EventLocale>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "EventResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<EventResource>>(json);
					_EventResource = new SheetData<EventResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ExtraLocale": {
					var sheet = JsonUtility.FromJson<SheetInfo<ExtraLocale>>(json);
					_ExtraLocale = new SheetData<ExtraLocale>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "FrameGachaPrice": {
					var sheet = JsonUtility.FromJson<SheetInfo<FrameGachaPrice>>(json);
					_FrameGachaPrice = new SheetData<FrameGachaPrice>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "GachaResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<GachaResource>>(json);
					_GachaResource = new SheetData<GachaResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "GameConfig": {
					var sheet = JsonUtility.FromJson<SheetInfo<GameConfig>>(json);
					_GameConfig = new SheetData<GameConfig>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "GoldStore": {
					var sheet = JsonUtility.FromJson<SheetInfo<GoldStore>>(json);
					_GoldStore = new SheetData<GoldStore>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ItemBox": {
					var sheet = JsonUtility.FromJson<SheetInfo<ItemBox>>(json);
					_ItemBox = new SheetData<ItemBox>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ItemLocale": {
					var sheet = JsonUtility.FromJson<SheetInfo<ItemLocale>>(json);
					_ItemLocale = new SheetData<ItemLocale>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ItemProduction": {
					var sheet = JsonUtility.FromJson<SheetInfo<ItemProduction>>(json);
					_ItemProduction = new SheetData<ItemProduction>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ItemRandomBox": {
					var sheet = JsonUtility.FromJson<SheetInfo<ItemRandomBox>>(json);
					_ItemRandomBox = new SheetData<ItemRandomBox>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ItemResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<ItemResource>>(json);
					_ItemResource = new SheetData<ItemResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ItemType": {
					var sheet = JsonUtility.FromJson<SheetInfo<ItemType>>(json);
					_ItemType = new SheetData<ItemType>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "LoadingImageInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<LoadingImageInfo>>(json);
					_LoadingImageInfo = new SheetData<LoadingImageInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "LobbyBanner": {
					var sheet = JsonUtility.FromJson<SheetInfo<LobbyBanner>>(json);
					_LobbyBanner = new SheetData<LobbyBanner>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "LobbyIcon": {
					var sheet = JsonUtility.FromJson<SheetInfo<LobbyIcon>>(json);
					_LobbyIcon = new SheetData<LobbyIcon>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "LobbyIconResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<LobbyIconResource>>(json);
					_LobbyIconResource = new SheetData<LobbyIconResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "MagazineLocale": {
					var sheet = JsonUtility.FromJson<SheetInfo<MagazineLocale>>(json);
					_MagazineLocale = new SheetData<MagazineLocale>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "MagazineResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<MagazineResource>>(json);
					_MagazineResource = new SheetData<MagazineResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "MembershipCumReward": {
					var sheet = JsonUtility.FromJson<SheetInfo<MembershipCumReward>>(json);
					_MembershipCumReward = new SheetData<MembershipCumReward>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "MembershipInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<MembershipInfo>>(json);
					_MembershipInfo = new SheetData<MembershipInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "MileageStore": {
					var sheet = JsonUtility.FromJson<SheetInfo<MileageStore>>(json);
					_MileageStore = new SheetData<MileageStore>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "MileageStoreInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<MileageStoreInfo>>(json);
					_MileageStoreInfo = new SheetData<MileageStoreInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "PackageBundle": {
					var sheet = JsonUtility.FromJson<SheetInfo<PackageBundle>>(json);
					_PackageBundle = new SheetData<PackageBundle>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "PackagePopUp": {
					var sheet = JsonUtility.FromJson<SheetInfo<PackagePopUp>>(json);
					_PackagePopUp = new SheetData<PackagePopUp>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "PassInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<PassInfo>>(json);
					_PassInfo = new SheetData<PassInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "PassReward": {
					var sheet = JsonUtility.FromJson<SheetInfo<PassReward>>(json);
					_PassReward = new SheetData<PassReward>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "PopupDes": {
					var sheet = JsonUtility.FromJson<SheetInfo<PopupDes>>(json);
					_PopupDes = new SheetData<PopupDes>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "PopupInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<PopupInfo>>(json);
					_PopupInfo = new SheetData<PopupInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ProductLocale": {
					var sheet = JsonUtility.FromJson<SheetInfo<ProductLocale>>(json);
					_ProductLocale = new SheetData<ProductLocale>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "Profile": {
					var sheet = JsonUtility.FromJson<SheetInfo<Profile>>(json);
					_Profile = new SheetData<Profile>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "Profile2": {
					var sheet = JsonUtility.FromJson<SheetInfo<Profile2>>(json);
					_Profile2 = new SheetData<Profile2>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ProfileResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<ProfileResource>>(json);
					_ProfileResource = new SheetData<ProfileResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "RecommendStore": {
					var sheet = JsonUtility.FromJson<SheetInfo<RecommendStore>>(json);
					_RecommendStore = new SheetData<RecommendStore>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ScoreBuffCard": {
					var sheet = JsonUtility.FromJson<SheetInfo<ScoreBuffCard>>(json);
					_ScoreBuffCard = new SheetData<ScoreBuffCard>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ScoreModeInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<ScoreModeInfo>>(json);
					_ScoreModeInfo = new SheetData<ScoreModeInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ScoreModeStage": {
					var sheet = JsonUtility.FromJson<SheetInfo<ScoreModeStage>>(json);
					_ScoreModeStage = new SheetData<ScoreModeStage>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ScoreReward": {
					var sheet = JsonUtility.FromJson<SheetInfo<ScoreReward>>(json);
					_ScoreReward = new SheetData<ScoreReward>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "SlotItem": {
					var sheet = JsonUtility.FromJson<SheetInfo<SlotItem>>(json);
					_SlotItem = new SheetData<SlotItem>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "SpecialID": {
					var sheet = JsonUtility.FromJson<SheetInfo<SpecialID>>(json);
					_SpecialID = new SheetData<SpecialID>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "SpecialIDLocale": {
					var sheet = JsonUtility.FromJson<SheetInfo<SpecialIDLocale>>(json);
					_SpecialIDLocale = new SheetData<SpecialIDLocale>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "SpecialIDResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<SpecialIDResource>>(json);
					_SpecialIDResource = new SheetData<SpecialIDResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "SpecialMagazineInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<SpecialMagazineInfo>>(json);
					_SpecialMagazineInfo = new SheetData<SpecialMagazineInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "SpecialMagazinePicture": {
					var sheet = JsonUtility.FromJson<SheetInfo<SpecialMagazinePicture>>(json);
					_SpecialMagazinePicture = new SheetData<SpecialMagazinePicture>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "StageInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<StageInfo>>(json);
					_StageInfo = new SheetData<StageInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "StageMagazineInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<StageMagazineInfo>>(json);
					_StageMagazineInfo = new SheetData<StageMagazineInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "StageMagazinePicture": {
					var sheet = JsonUtility.FromJson<SheetInfo<StageMagazinePicture>>(json);
					_StageMagazinePicture = new SheetData<StageMagazinePicture>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "StagePurchaseInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<StagePurchaseInfo>>(json);
					_StagePurchaseInfo = new SheetData<StagePurchaseInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "StageResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<StageResource>>(json);
					_StageResource = new SheetData<StageResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "StageRewardInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<StageRewardInfo>>(json);
					_StageRewardInfo = new SheetData<StageRewardInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "StoreLocale": {
					var sheet = JsonUtility.FromJson<SheetInfo<StoreLocale>>(json);
					_StoreLocale = new SheetData<StoreLocale>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "StoreResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<StoreResource>>(json);
					_StoreResource = new SheetData<StoreResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "SubscribeBuff": {
					var sheet = JsonUtility.FromJson<SheetInfo<SubscribeBuff>>(json);
					_SubscribeBuff = new SheetData<SubscribeBuff>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "SystemLocale": {
					var sheet = JsonUtility.FromJson<SheetInfo<SystemLocale>>(json);
					_SystemLocale = new SheetData<SystemLocale>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "SystemResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<SystemResource>>(json);
					_SystemResource = new SheetData<SystemResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ThemeBonus": {
					var sheet = JsonUtility.FromJson<SheetInfo<ThemeBonus>>(json);
					_ThemeBonus = new SheetData<ThemeBonus>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ThemeInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<ThemeInfo>>(json);
					_ThemeInfo = new SheetData<ThemeInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ThemeLocale": {
					var sheet = JsonUtility.FromJson<SheetInfo<ThemeLocale>>(json);
					_ThemeLocale = new SheetData<ThemeLocale>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "TimeChargeItemInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<TimeChargeItemInfo>>(json);
					_TimeChargeItemInfo = new SheetData<TimeChargeItemInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "ToastMsgInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<ToastMsgInfo>>(json);
					_ToastMsgInfo = new SheetData<ToastMsgInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "TutorialLocale": {
					var sheet = JsonUtility.FromJson<SheetInfo<TutorialLocale>>(json);
					_TutorialLocale = new SheetData<TutorialLocale>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "TutorialResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<TutorialResource>>(json);
					_TutorialResource = new SheetData<TutorialResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "TutorialVideo": {
					var sheet = JsonUtility.FromJson<SheetInfo<TutorialVideo>>(json);
					_TutorialVideo = new SheetData<TutorialVideo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "UsableItemInfo": {
					var sheet = JsonUtility.FromJson<SheetInfo<UsableItemInfo>>(json);
					_UsableItemInfo = new SheetData<UsableItemInfo>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
				case "VoiceResource": {
					var sheet = JsonUtility.FromJson<SheetInfo<VoiceResource>>(json);
					_VoiceResource = new SheetData<VoiceResource>(sheet.rows.ToDictionary(m => m.Code));
					break;
				}
			}
		}

		public string DecompressData(byte[] compressed)
		{
			MemoryStream inputMS = new MemoryStream(compressed);
			MemoryStream outputMS = new MemoryStream();
			var gzipIS = new GZipInputStream(inputMS);
			gzipIS.CopyTo(outputMS);
			byte[] outputBytes = outputMS.ToArray();
			return Encoding.UTF8.GetString(outputBytes);
		}
	}
}
