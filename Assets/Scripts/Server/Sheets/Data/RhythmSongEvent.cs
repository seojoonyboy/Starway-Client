using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmSongEvent
	{
		public Int32 Code;
		public Int32 RhythmAlbumSong;
		public Int32 APattenBoosterNoteCnt;
		public Int32 BPattenBoosterNoteCnt;
		public Int32 CPattenBoosterNoteCnt;
		public Int32 DPattenBoosterNoteCnt;

		public RhythmSongList GetRhythmSongListByRhythmAlbumSong()
		{
			if (RhythmAlbumSong == default) return null;
			return SBDataSheet.Instance.RhythmSongList[RhythmAlbumSong];
		}
	}
}
