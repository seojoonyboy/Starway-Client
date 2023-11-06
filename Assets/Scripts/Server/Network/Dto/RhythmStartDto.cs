using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>리듬 모드 시작 요청</para>
	/// </summary>
	[Serializable]
	public class RhythmStartDto
	{
		/// <summary>곡 코드</summary>
		public Int32 code;
		/// <summary>곡 난이도</summary>
		public Int32 mode;
		/// <summary>실패 후 이어하기 여부</summary>
		public Boolean isContinue;
		/// <summary>갖고 있는 티켓 수</summary>
		public Int32 ticket;
		/// <summary>노트 속도</summary>
		public Float speed;
		/// <summary>장착한 스킬 카드 코드</summary>
		public Int32[] skillCards;
		/// <summary>
		/// <para>리듬 모드 시작 요청</para>
		/// </summary>
		/// <param name="code">곡 코드</param>
		/// <param name="mode">곡 난이도</param>
		/// <param name="isContinue">실패 후 이어하기 여부</param>
		/// <param name="ticket">갖고 있는 티켓 수</param>
		/// <param name="speed">노트 속도</param>
		public RhythmStartDto(Int32 code, Int32 mode, Boolean isContinue, Int32 ticket, Float speed)
		{
			this.code = code;
			this.mode = mode;
			this.isContinue = isContinue;
			this.ticket = ticket;
			this.speed = speed;
		}
	}
}
