using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// RhythmNoteDto
	/// </summary>
	[Serializable]
	public class RhythmNoteDto
	{
		/// <summary>노트 코드 (1: 기본, 2: 롱, 3: 플릭, 7: 부스터(단), 8: 부스터(롱), 9: 부스터(플릭)</summary>
		public Int32 note;
		/// <summary>터치 수</summary>
		public Int32 count;
		/// <summary>
		/// RhythmNoteDto
		/// </summary>
		/// <param name="note">노트 코드 (1: 기본, 2: 롱, 3: 플릭, 7: 부스터(단), 8: 부스터(롱), 9: 부스터(플릭)</param>
		/// <param name="count">터치 수</param>
		public RhythmNoteDto(Int32 note, Int32 count)
		{
			this.note = note;
			this.count = count;
		}
	}
}
