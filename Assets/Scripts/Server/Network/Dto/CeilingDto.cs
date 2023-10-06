using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>소원 보상 교환을 위한 정보</para>
	/// </summary>
	[Serializable]
	public class CeilingDto
	{
		/// <summary>가챠 코드 (CardGachaSon)</summary>
		public Int32 gachaCode;
		/// <summary>소원 코드 (CardGachaEventSon)</summary>
		public Int32 gachaEventCode;
		/// <summary>카드 선택일 경우 선택 카드 코드</summary>
		public Int32 cardCode;
		/// <summary>교환 시도할 때 유저가 소지하고 있던 지불할 아이템 수량</summary>
		public Int32 beforeCurrency;
		/// <summary>
		/// <para>소원 보상 교환을 위한 정보</para>
		/// </summary>
		/// <param name="gachaCode">가챠 코드 (CardGachaSon)</param>
		/// <param name="gachaEventCode">소원 코드 (CardGachaEventSon)</param>
		/// <param name="beforeCurrency">교환 시도할 때 유저가 소지하고 있던 지불할 아이템 수량</param>
		public CeilingDto(Int32 gachaCode, Int32 gachaEventCode, Int32 beforeCurrency)
		{
			this.gachaCode = gachaCode;
			this.gachaEventCode = gachaEventCode;
			this.beforeCurrency = beforeCurrency;
		}
	}
}
