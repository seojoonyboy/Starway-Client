using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>보상 교환을 위한 정보</para>
	/// </summary>
	[Serializable]
	public class PopUpStoreBuyDto
	{
		/// <summary>팝업 상점 코드</summary>
		public Int32 code;
		/// <summary>해당 상품이 몇 번째 구매인지 횟수</summary>
		public Int32 buyNo;
		/// <summary>구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량</summary>
		public Int32 beforeCurrency;
		/// <summary>
		/// <para>보상 교환을 위한 정보</para>
		/// </summary>
		/// <param name="code">팝업 상점 코드</param>
		/// <param name="buyNo">해당 상품이 몇 번째 구매인지 횟수</param>
		/// <param name="beforeCurrency">구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량</param>
		public PopUpStoreBuyDto(Int32 code, Int32 buyNo, Int32 beforeCurrency)
		{
			this.code = code;
			this.buyNo = buyNo;
			this.beforeCurrency = beforeCurrency;
		}
	}
}
