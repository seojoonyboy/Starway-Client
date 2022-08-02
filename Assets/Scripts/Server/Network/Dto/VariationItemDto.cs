using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// VariationItemDto
	/// </summary>
	[Serializable]
	public class VariationItemDto
	{
		/// <summary>아이템 종류</summary>
		public Int32 code;
		/// <summary>사용하거나 획득한 수</summary>
		public Int64 count;
		/// <summary>다른 아이템에서 나왔을 경우 해당 아이템 코드</summary>
		public Int32 parent;
		/// <summary>
		/// VariationItemDto
		/// </summary>
		/// <param name="code">아이템 종류</param>
		/// <param name="count">사용하거나 획득한 수</param>
		public VariationItemDto(Int32 code, Int64 count)
		{
			this.code = code;
			this.count = count;
		}
	}
}
