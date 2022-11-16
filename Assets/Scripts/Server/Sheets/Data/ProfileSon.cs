using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ProfileSon
	{
		public Int32 Code;
		public Int32 ArtistCode;
		public Int32 OderIndex;
		public Int32 Image;
		public Int32 DesLocale;
		public UInt64 ProfileOpen;
		public DateTime DT_ProfileOpen
		{
			get { return SBTime.Instance.ecma262ToServerTime(ProfileOpen); }
		}

		public ArtistInfoSon GetArtistInfoSonByArtistCode()
		{
			if (ArtistCode == default) return null;
			return SBDataSheet.Instance.ArtistInfoSon[ArtistCode];
		}
		public bool GetArtistInfoSonArtistInfoUse()
        {
			if (ArtistCode == default) return false;
			return SBDataSheet.Instance.ArtistInfoSon[ArtistCode].UseBool;

        }
		public ProfileResource GetProfileResourceByImage()
		{
			if (Image == default) return null;
			return SBDataSheet.Instance.ProfileResource[Image];
		}
		public CardProfileLocale GetCardProfileLocaleByDesLocale()
		{
			if (DesLocale == default) return null;
			return SBDataSheet.Instance.CardProfileLocale[DesLocale];
		}
	}
}
