using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ArtistInfoSon
	{
		public Int32 Code;
		public Int32 NameLocle;
		public Int32 NameImage;
		public Int32 SignImage;
		public Boolean UseBool;

		public ArtistLocaleSon GetArtistLocaleSonByNameLocle()
		{
			if (NameLocle == default) return null;
			return SBDataSheet.Instance.ArtistLocaleSon[NameLocle];
		}
		public ArtistResourceSon GetArtistResourceSonByNameImage()
		{
			if (NameImage == default) return null;
			return SBDataSheet.Instance.ArtistResourceSon[NameImage];
		}
		public ArtistResourceSon GetArtistResourceSonBySignImage()
		{
			if (SignImage == default) return null;
			return SBDataSheet.Instance.ArtistResourceSon[SignImage];
		}
	}
}
