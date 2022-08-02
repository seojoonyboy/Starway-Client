using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// UsableItemDto
	/// </summary>
	[Serializable]
	public class UsableItemDto
	{
		/// <summary>아이템 종류</summary>
		public Int32 code;
		/// <summary>소유 중인 값</summary>
		public Int64 value;
		/// <summary>충전 기준 시간(IOS 8601)</summary>
		public String chargeReferenceTime;
		/// <summary>
		/// UsableItemDto
		/// </summary>
		/// <param name="code">아이템 종류</param>
		/// <param name="value">소유 중인 값</param>
		public UsableItemDto(Int32 code, Int64 value)
		{
			this.code = code;
			this.value = value;
		}
	}
}
