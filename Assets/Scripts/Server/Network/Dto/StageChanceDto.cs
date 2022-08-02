using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>상품 구매를 위한 정보</para>
	/// </summary>
	[Serializable]
	public class StageChanceDto
	{
		/// <summary>StagePurchaceInfo 상품 코드</summary>
		public Int32 code;
		/// <summary>구매 번호</summary>
		public Int32 buyNo;
		/// <summary>구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량</summary>
		public Int32 beforeCurrency;
		/// <summary>
		/// <para>상품 구매를 위한 정보</para>
		/// </summary>
		/// <param name="code">StagePurchaceInfo 상품 코드</param>
		/// <param name="buyNo">구매 번호</param>
		/// <param name="beforeCurrency">구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량</param>
		public StageChanceDto(Int32 code, Int32 buyNo, Int32 beforeCurrency)
		{
			this.code = code;
			this.buyNo = buyNo;
			this.beforeCurrency = beforeCurrency;
		}
	}
}
