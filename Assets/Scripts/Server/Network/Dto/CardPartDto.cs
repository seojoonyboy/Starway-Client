using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>카드 꾸미기를 위한 정보</para>
	/// </summary>
	[Serializable]
	public class CardPartDto
	{
		/// <summary>카드 코드</summary>
		public Int32 code;
		/// <summary>변경할 테두리 아이템 코드</summary>
		public Int32 part;
		/// <summary>변경 시도할 때 유저가 소지하고 있던 테두리 아이템 수량</summary>
		public Int32 beforePart;
		/// <summary>
		/// <para>카드 꾸미기를 위한 정보</para>
		/// </summary>
		/// <param name="code">카드 코드</param>
		/// <param name="part">변경할 테두리 아이템 코드</param>
		/// <param name="beforePart">변경 시도할 때 유저가 소지하고 있던 테두리 아이템 수량</param>
		public CardPartDto(Int32 code, Int32 part, Int32 beforePart)
		{
			this.code = code;
			this.part = part;
			this.beforePart = beforePart;
		}
	}
}
