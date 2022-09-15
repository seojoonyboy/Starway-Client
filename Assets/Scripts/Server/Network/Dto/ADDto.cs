using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>광고 보상 요청을 위한 정보</para>
	/// </summary>
	[Serializable]
	public class ADDto
	{
		/// <summary>광고 코드</summary>
		public Int32 code;
		/// <summary>광고 고유 코드</summary>
		public String uniqueKey;
		/// <summary>
		/// <para>광고 보상 요청을 위한 정보</para>
		/// </summary>
		/// <param name="code">광고 코드</param>
		/// <param name="uniqueKey">광고 고유 코드</param>
		public ADDto(Int32 code, String uniqueKey)
		{
			this.code = code;
			this.uniqueKey = uniqueKey;
		}
	}
}
