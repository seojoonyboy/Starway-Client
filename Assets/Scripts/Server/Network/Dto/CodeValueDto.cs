using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>보상 받을 코드</para>
	/// </summary>
	[Serializable]
	public class CodeValueDto
	{
		/// <summary>코드</summary>
		public Int32 code;
		/// <summary>값</summary>
		public Int32 value;
		/// <summary>
		/// <para>보상 받을 코드</para>
		/// </summary>
		/// <param name="code">코드</param>
		/// <param name="value">값</param>
		public CodeValueDto(Int32 code, Int32 value)
		{
			this.code = code;
			this.value = value;
		}
	}
}
