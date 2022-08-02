using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>상점에서 카드 뽑기를 시도하기 위한 정보</para>
	/// </summary>
	[Serializable]
	public class GachaCardBuyDto
	{
		/// <summary>카드 가챠 코드</summary>
		public Int32 code;
		/// <summary>뽑을 카드 수</summary>
		public Int32 count;
		/// <summary>해당 상품이 몇 번째 구매인지 횟수</summary>
		public Int32 buyNo;
		/// <summary>구매 시도할 때 지불할 아이템 코드</summary>
		public Int32 currencyItem;
		/// <summary>구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량</summary>
		public Int32 beforeCurrency;
		/// <summary>
		/// <para>상점에서 카드 뽑기를 시도하기 위한 정보</para>
		/// </summary>
		/// <param name="code">카드 가챠 코드</param>
		/// <param name="count">뽑을 카드 수</param>
		/// <param name="buyNo">해당 상품이 몇 번째 구매인지 횟수</param>
		/// <param name="currencyItem">구매 시도할 때 지불할 아이템 코드</param>
		/// <param name="beforeCurrency">구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량</param>
		public GachaCardBuyDto(Int32 code, Int32 count, Int32 buyNo, Int32 currencyItem, Int32 beforeCurrency)
		{
			this.code = code;
			this.count = count;
			this.buyNo = buyNo;
			this.currencyItem = currencyItem;
			this.beforeCurrency = beforeCurrency;
		}
	}
}
