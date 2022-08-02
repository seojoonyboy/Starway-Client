using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>수령할 일일 보상 정보</para>
	/// </summary>
	[Serializable]
	public class DailyReceiveDto
	{
		/// <summary>일일 보상 코드</summary>
		public Int32 code;
		/// <summary>일일 보상 선택 포지션</summary>
		public Int32 pos;
		/// <summary>
		/// <para>수령할 일일 보상 정보</para>
		/// </summary>
		/// <param name="code">일일 보상 코드</param>
		/// <param name="pos">일일 보상 선택 포지션</param>
		public DailyReceiveDto(Int32 code, Int32 pos)
		{
			this.code = code;
			this.pos = pos;
		}
	}
}
