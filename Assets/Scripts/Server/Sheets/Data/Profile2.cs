using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class Profile2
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

		public ArtistInfo GetArtistInfoByArtistCode()
		{
			if (ArtistCode == default) return null;
			return SBDataSheet.Instance.ArtistInfo[ArtistCode];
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
