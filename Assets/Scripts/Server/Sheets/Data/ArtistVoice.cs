using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class ArtistVoice
	{
		public Int32 Code;
		public Int32 VoiceBundle;
		public Int32 VoiceRes;
		public Int32 ArtistCode;

		public VoiceResource GetVoiceResourceByVoiceRes()
		{
			if (VoiceRes == default) return null;
			return SBDataSheet.Instance.VoiceResource[VoiceRes];
		}
		public ArtistInfoSon GetArtistInfoSonByArtistCode()
		{
			if (ArtistCode == default) return null;
			return SBDataSheet.Instance.ArtistInfoSon[ArtistCode];
		}
	}
}
