using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>조회된 미션 정보</para>
	/// </summary>
	[Serializable]
	public class MissionDto
	{
		/// <summary>미션 코드</summary>
		public Int32 code;
		/// <summary>미션 항목</summary>
		public MissionElementDto[] elements;
		/// <summary>
		/// <para>조회된 미션 정보</para>
		/// </summary>
		/// <param name="code">미션 코드</param>
		/// <param name="elements">미션 항목</param>
		public MissionDto(Int32 code, MissionElementDto[] elements)
		{
			this.code = code;
			this.elements = elements;
		}
	}
}
