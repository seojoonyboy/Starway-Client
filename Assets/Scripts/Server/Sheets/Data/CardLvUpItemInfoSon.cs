using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class CardLvUpItemInfoSon
	{
		public Int32 Code;
		public Int32 ArtistCode;
		public Int32 Exp;

		public ArtistInfoSon GetArtistInfoSonByArtistCode()
		{
			if (ArtistCode == default) return null;
			return SBDataSheet.Instance.ArtistInfoSon[ArtistCode];
		}
	}
}
