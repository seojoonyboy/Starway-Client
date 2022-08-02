using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>다이아몬드 상점 구매를 위한 정보</para>
	/// </summary>
	[Serializable]
	public class StoreBuyDto
	{
		/// <summary>구매 상품 코드</summary>
		public Int32 code;
		/// <summary>멤버쉽 상품일 경우 해당 시트 코드 (멤버쉽이 아니면 0)</summary>
		public Int32 membershipCode;
		/// <summary>해당 상품이 몇 번째 구매인지 횟수</summary>
		public Int32 buyNo;
		/// <summary>인앱 구매인지 여부 (인앱: true, 게임 재화: false)</summary>
		public Boolean isInApp;
		/// <summary>구매 시도할 때 지불할 아이템 코드 (인앱 결제일 경우 0)</summary>
		public Int32 currencyItem;
		/// <summary>구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량 (인앱 결제일 경우 0)</summary>
		public Int32 beforeCurrency;
		/// <summary>영수증 정보 (게임 재화일 경우 "" 빈 문자열)</summary>
		public String receipt;
		/// <summary>iOS 에서 영수증 구분에 사용하는 appAccountToken 값 (게임 재화일 경우 "" 빈 문자열)</summary>
		public String appAccountToken;
		/// <summary>
		/// <para>다이아몬드 상점 구매를 위한 정보</para>
		/// </summary>
		/// <param name="code">구매 상품 코드</param>
		/// <param name="membershipCode">멤버쉽 상품일 경우 해당 시트 코드 (멤버쉽이 아니면 0)</param>
		/// <param name="buyNo">해당 상품이 몇 번째 구매인지 횟수</param>
		/// <param name="isInApp">인앱 구매인지 여부 (인앱: true, 게임 재화: false)</param>
		/// <param name="currencyItem">구매 시도할 때 지불할 아이템 코드 (인앱 결제일 경우 0)</param>
		/// <param name="beforeCurrency">구매 시도할 때 유저가 소지하고 있던 지불할 아이템 수량 (인앱 결제일 경우 0)</param>
		/// <param name="receipt">영수증 정보 (게임 재화일 경우 "" 빈 문자열)</param>
		/// <param name="appAccountToken">iOS 에서 영수증 구분에 사용하는 appAccountToken 값 (게임 재화일 경우 "" 빈 문자열)</param>
		public StoreBuyDto(Int32 code, Int32 membershipCode, Int32 buyNo, Boolean isInApp, Int32 currencyItem, Int32 beforeCurrency, String receipt, String appAccountToken)
		{
			this.code = code;
			this.membershipCode = membershipCode;
			this.buyNo = buyNo;
			this.isInApp = isInApp;
			this.currencyItem = currencyItem;
			this.beforeCurrency = beforeCurrency;
			this.receipt = receipt;
			this.appAccountToken = appAccountToken;
		}
	}
}
