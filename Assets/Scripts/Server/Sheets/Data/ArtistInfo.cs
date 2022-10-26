using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ArtistInfo
	{
		public Int32 Code;
		public Int32 NameLocle;
		public Int32 NameImage;
		public Int32 SignImage;
		public Boolean UseBool;

		public ArtistLocale GetArtistLocaleByNameLocle()
		{
			if (NameLocle == default) return null;
			return SBDataSheet.Instance.ArtistLocale[NameLocle];
		}
		public ArtistResource GetArtistResourceByNameImage()
		{
			if (NameImage == default) return null;
			return SBDataSheet.Instance.ArtistResource[NameImage];
		}
		public ArtistResource GetArtistResourceBySignImage()
		{
			if (SignImage == default) return null;
			return SBDataSheet.Instance.ArtistResource[SignImage];
		}
	}
}
