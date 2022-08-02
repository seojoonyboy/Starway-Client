using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>카드 꾸미기를 시도하기 위한 정보</para>
	/// </summary>
	[Serializable]
	public class GachaPartsBuyDto
	{
		/// <summary>카드 프레임 가챠 코드</summary>
		public Int32 code;
		/// <summary>카드 코드</summary>
		public Int32 card;
		/// <summary>락 걸은 영역 리스트</summary>
		public Int32[] locks;
		/// <summary>구매 시도할 때 지불할 아이템 코드</summary>
		public Int32 currencyItem;
		/// <summary>구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량</summary>
		public Int32 beforeCurrency;
		/// <summary>
		/// <para>카드 꾸미기를 시도하기 위한 정보</para>
		/// </summary>
		/// <param name="code">카드 프레임 가챠 코드</param>
		/// <param name="card">카드 코드</param>
		/// <param name="locks">락 걸은 영역 리스트</param>
		/// <param name="currencyItem">구매 시도할 때 지불할 아이템 코드</param>
		/// <param name="beforeCurrency">구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량</param>
		public GachaPartsBuyDto(Int32 code, Int32 card, Int32[] locks, Int32 currencyItem, Int32 beforeCurrency)
		{
			this.code = code;
			this.card = card;
			this.locks = locks;
			this.currencyItem = currencyItem;
			this.beforeCurrency = beforeCurrency;
		}
	}
}
