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
		/// <summary>재도전 여부</summary>
		public Boolean isRetry;
		/// <summary>리듬 모드 시작할 때 유저가 소지하고 있던 지불할 아이템 수량</summary>
		public Int32 beforeCurrency;
		/// <summary>노트 속도</summary>
		public float speed;
		/// <summary>장착한 스킬 카드 코드</summary>
		public Int32[] skillCards;
		/// <summary>
		/// <para>리듬 모드 시작 요청</para>
		/// </summary>
		/// <param name="code">곡 코드</param>
		/// <param name="mode">곡 난이도</param>
		/// <param name="isRetry">재도전 여부</param>
		/// <param name="beforeCurrency">리듬 모드 시작할 때 유저가 소지하고 있던 지불할 아이템 수량</param>
		/// <param name="speed">노트 속도</param>
		public RhythmStartDto(Int32 code, Int32 mode, Boolean isRetry, Int32 beforeCurrency, float speed)
		{
			this.code = code;
			this.mode = mode;
			this.isRetry = isRetry;
			this.beforeCurrency = beforeCurrency;
			this.speed = speed;
		}
	}
}
