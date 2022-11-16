using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// CodeIndexDto
	/// </summary>
	[Serializable]
	public class CodeIndexDto
	{
		/// <summary>코드</summary>
		public Int32 code;
		/// <summary>인덱스</summary>
		public Int32 index;
		/// <summary>
		/// CodeIndexDto
		/// </summary>
		/// <param name="code">코드</param>
		/// <param name="index">인덱스</param>
		public CodeIndexDto(Int32 code, Int32 index)
		{
			this.code = code;
			this.index = index;
		}
	}
}
