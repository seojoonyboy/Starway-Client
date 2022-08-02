using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// ActiveItemDto
	/// </summary>
	[Serializable]
	public class ActiveItemDto
	{
		/// <summary>아이템 종류</summary>
		public Int32 code;
		/// <summary>활성화 된 시간(IOS 8601)</summary>
		public String activatedAt;
		/// <summary>끝나는 시간(IOS 8601)</summary>
		public String endedAt;
		/// <summary>
		/// ActiveItemDto
		/// </summary>
		/// <param name="code">아이템 종류</param>
		/// <param name="activatedAt">활성화 된 시간(IOS 8601)</param>
		/// <param name="endedAt">끝나는 시간(IOS 8601)</param>
		public ActiveItemDto(Int32 code, String activatedAt, String endedAt)
		{
			this.code = code;
			this.activatedAt = activatedAt;
			this.endedAt = endedAt;
		}
	}
}
