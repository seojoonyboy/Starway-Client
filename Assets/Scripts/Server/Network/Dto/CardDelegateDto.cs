using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// CardDelegateDto
	/// </summary>
	[Serializable]
	public class CardDelegateDto
	{
		/// <summary>카드 코드</summary>
		public Int32 code;
		/// <summary>대표 카드로 지정할 위치</summary>
		public Int32 index;
		/// <summary>
		/// CardDelegateDto
		/// </summary>
		/// <param name="code">카드 코드</param>
		/// <param name="index">대표 카드로 지정할 위치</param>
		public CardDelegateDto(Int32 code, Int32 index)
		{
			this.code = code;
			this.index = index;
		}
	}
}
