using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// BuffDto
	/// </summary>
	[Serializable]
	public class BuffDto
	{
		/// <summary>버프 코드</summary>
		public Int32 code;
		/// <summary>버프 값</summary>
		public Int32 value;
		/// <summary>
		/// BuffDto
		/// </summary>
		/// <param name="code">버프 코드</param>
		/// <param name="value">버프 값</param>
		public BuffDto(Int32 code, Int32 value)
		{
			this.code = code;
			this.value = value;
		}
	}
}
