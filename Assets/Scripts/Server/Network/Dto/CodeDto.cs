using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>조회할 일일 보상 정보 코드</para>
	/// </summary>
	[Serializable]
	public class CodeDto
	{
		/// <summary>코드 값</summary>
		public Int32 code;
		/// <summary>
		/// <para>조회할 일일 보상 정보 코드</para>
		/// </summary>
		/// <param name="code">코드 값</param>
		public CodeDto(Int32 code)
		{
			this.code = code;
		}
	}
}
