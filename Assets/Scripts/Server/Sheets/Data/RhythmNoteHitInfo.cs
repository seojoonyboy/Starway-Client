using System;
using System.Collections.Generic;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Snowballs.Sheets.Data
{
	[Serializable]
	public class RhythmNoteHitInfo
	{
		public Int32 Code;
		public Double MaxNoteHit;
		public Int32 NoteHitTimingSound;

		public RhythmPlayPreviewMusic GetRhythmPlayPreviewMusicByNoteHitTimingSound()
		{
			if (NoteHitTimingSound == default) return null;
			return SBDataSheet.Instance.RhythmPlayPreviewMusic[NoteHitTimingSound];
		}
	}
}
