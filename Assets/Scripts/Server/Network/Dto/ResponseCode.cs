using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// 응답 코드
	/// </summary>
	[Serializable]
	public enum ResponseCode	{
		/// <summary>
		/// <para>OK</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: false</para>
		/// </summary>
		OK = 200,

		/// <summary>
		/// <para>BadRequest</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		BadRequest = 400,

		/// <summary>
		/// <para>Unauthorized</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		Unauthorized = 401,

		/// <summary>
		/// <para>Forbidden</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		Forbidden = 403,

		/// <summary>
		/// <para>NotFound</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		NotFound = 404,

		/// <summary>
		/// <para>MethodNotAllowed</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		MethodNotAllowed = 405,

		/// <summary>
		/// <para>NotAcceptable</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		NotAcceptable = 406,

		/// <summary>
		/// <para>RequestTimeout</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: true</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		RequestTimeout = 408,

		/// <summary>
		/// <para>Conflict</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		Conflict = 409,

		/// <summary>
		/// <para>InternalServerError</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		InternalServerError = 500,

		/// <summary>
		/// <para>BadGateway</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		BadGateway = 502,

		/// <summary>
		/// <para>ServiceUnavailable</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		ServiceUnavailable = 503,

		/// <summary>
		/// <para>GatewayTimeout</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: true</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GatewayTimeout = 504,

		/// <summary>
		/// <para>HTTPVersionNotSupported</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		HTTPVersionNotSupported = 505,

		/// <summary>
		/// <para>ConnectionRefused</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		ConnectionRefused = 521,

		/// <summary>
		/// <para>AuthNeedInit</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		AuthNeedInit = 1000,

		/// <summary>
		/// <para>AuthSuspendAccount</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		AuthSuspendAccount = 1001,

		/// <summary>
		/// <para>AuthSuspendByRefund</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		AuthSuspendByRefund = 1002,

		/// <summary>
		/// <para>AuthBlockAccount</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		AuthBlockAccount = 1003,

		/// <summary>
		/// <para>AuthDropAccount</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		AuthDropAccount = 1004,

		/// <summary>
		/// <para>AuthUnmatchedGuestInfo</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		AuthUnmatchedGuestInfo = 1010,

		/// <summary>
		/// <para>AuthNotExistsAccount</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		AuthNotExistsAccount = 1011,

		/// <summary>
		/// <para>AuthInvalidToken</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		AuthInvalidToken = 1012,

		/// <summary>
		/// <para>AuthExpiredToken</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		AuthExpiredToken = 1013,

		/// <summary>
		/// <para>AuthSSOVerifyFail</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: true</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		AuthSSOVerifyFail = 1014,

		/// <summary>
		/// <para>GamePlayerDuplicateNickname</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GamePlayerDuplicateNickname = 1100,

		/// <summary>
		/// <para>GamePlayerNicknameNotChangeable</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GamePlayerNicknameNotChangeable = 1101,

		/// <summary>
		/// <para>GamePlayerNicknameNotAvailableWord</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GamePlayerNicknameNotAvailableWord = 1102,

		/// <summary>
		/// <para>GameIsGuest</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameIsGuest = 1103,

		/// <summary>
		/// <para>GamePlayerNicknameIsTooShortOrTooLong</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GamePlayerNicknameIsTooShortOrTooLong = 1104,

		/// <summary>
		/// <para>GameTimeToReceiveHasPassed</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameTimeToReceiveHasPassed = 1110,

		/// <summary>
		/// <para>GameRequestHasAlreadyBeenProcessed</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameRequestHasAlreadyBeenProcessed = 1200,

		/// <summary>
		/// <para>GameCurrencyNotEnough</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCurrencyNotEnough = 1201,

		/// <summary>
		/// <para>GameNotSellNow</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotSellNow = 1202,

		/// <summary>
		/// <para>GameNotCorrectItemValue</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectItemValue = 1203,

		/// <summary>
		/// <para>GameNotCorrectBuyNo</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectBuyNo = 1204,

		/// <summary>
		/// <para>GameActiveTimeEnd</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameActiveTimeEnd = 1205,

		/// <summary>
		/// <para>GameTryOverDailyBuy</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameTryOverDailyBuy = 1206,

		/// <summary>
		/// <para>GameTryOverTotalBuy</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameTryOverTotalBuy = 1207,

		/// <summary>
		/// <para>GameBuyForOnlyMembership</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameBuyForOnlyMembership = 1208,

		/// <summary>
		/// <para>GameNeedLevelForBuy</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNeedLevelForBuy = 1209,

		/// <summary>
		/// <para>GameAlreadyMembership</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameAlreadyMembership = 1210,

		/// <summary>
		/// <para>GameAlreadyPremiumPass</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameAlreadyPremiumPass = 1211,

		/// <summary>
		/// <para>GameNotPremiumPass</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotPremiumPass = 1212,

		/// <summary>
		/// <para>GameDisabledPopUpStore</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameDisabledPopUpStore = 1213,

		/// <summary>
		/// <para>GameNotSubscription</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotSubscription = 1240,

		/// <summary>
		/// <para>GameInvalidGoogleReceipt</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameInvalidGoogleReceipt = 1250,

		/// <summary>
		/// <para>GameVerifyGoogleReceiptRequestFail</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: true</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameVerifyGoogleReceiptRequestFail = 1251,

		/// <summary>
		/// <para>GameGoogleReceiptIsCancel</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameGoogleReceiptIsCancel = 1252,

		/// <summary>
		/// <para>GameGoogleReceiptIsPending</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: true</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameGoogleReceiptIsPending = 1253,

		/// <summary>
		/// <para>GameGoogleReceiptIsConsumed</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameGoogleReceiptIsConsumed = 1254,

		/// <summary>
		/// <para>GameGoogleReceiptIsAcknowledged</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameGoogleReceiptIsAcknowledged = 1255,

		/// <summary>
		/// <para>GameGoogleSubscriptionStateUnspecified</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameGoogleSubscriptionStateUnspecified = 1256,

		/// <summary>
		/// <para>GameInvalidAppleReceipt</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameInvalidAppleReceipt = 1270,

		/// <summary>
		/// <para>GameInvalidAppleReceiptRequest</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameInvalidAppleReceiptRequest = 1271,

		/// <summary>
		/// <para>GameVerifyAppleReceiptRequestFail</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: true</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameVerifyAppleReceiptRequestFail = 1272,

		/// <summary>
		/// <para>GameVerifyAppleReceiptServerError</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: true</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameVerifyAppleReceiptServerError = 1273,

		/// <summary>
		/// <para>GameVerifyAppleReceiptRetry</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: true</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameVerifyAppleReceiptRetry = 1274,

		/// <summary>
		/// <para>GameCanNotFoundCardCode</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundCardCode = 1300,

		/// <summary>
		/// <para>GameNotCorrectCardGrade</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectCardGrade = 1301,

		/// <summary>
		/// <para>GameNeedMoreCardExp</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNeedMoreCardExp = 1302,

		/// <summary>
		/// <para>GameAlreadyReceivedCardUpgradeReward</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameAlreadyReceivedCardUpgradeReward = 1303,

		/// <summary>
		/// <para>GameNotCorrectCardLevel</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectCardLevel = 1304,

		/// <summary>
		/// <para>GameNotCorrectCardExp</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectCardExp = 1305,

		/// <summary>
		/// <para>GameCanNotCardLevelUp</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotCardLevelUp = 1306,

		/// <summary>
		/// <para>GameNotCorrectCardRank</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectCardRank = 1308,

		/// <summary>
		/// <para>GameCanNotFoundRankUpItem</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundRankUpItem = 1309,

		/// <summary>
		/// <para>GameNoCollectingEvent</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNoCollectingEvent = 1310,

		/// <summary>
		/// <para>GameNotCorrectCollectingEventLevel</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectCollectingEventLevel = 1311,

		/// <summary>
		/// <para>GameAlreadyReceivedCollectingEventReward</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameAlreadyReceivedCollectingEventReward = 1312,

		/// <summary>
		/// <para>GameAlreadyReceivedPassReward</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameAlreadyReceivedPassReward = 1313,

		/// <summary>
		/// <para>GameCanNotReceivePassBonus</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotReceivePassBonus = 1314,

		/// <summary>
		/// <para>GameCurrentCardRankIsMaximum</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCurrentCardRankIsMaximum = 1315,

		/// <summary>
		/// <para>GameDailyTryOverADReward</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameDailyTryOverADReward = 1320,

		/// <summary>
		/// <para>GameWaitingResponseADReward</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: false</para>
		/// </summary>
		GameWaitingResponseADReward = 1321,

		/// <summary>
		/// <para>GameRevokeADReward</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameRevokeADReward = 1322,

		/// <summary>
		/// <para>GameAlreadyReceivedADReward</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameAlreadyReceivedADReward = 1323,

		/// <summary>
		/// <para>GameMessageIsTooLong</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameMessageIsTooLong = 1330,

		/// <summary>
		/// <para>GameMessageNotAvailableWord</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameMessageNotAvailableWord = 1331,

		/// <summary>
		/// <para>GameAlreadyStart</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameAlreadyStart = 1400,

		/// <summary>
		/// <para>GameNotPlayablePeriod</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotPlayablePeriod = 1401,

		/// <summary>
		/// <para>GameAlreadyReceivedStageScoreReward</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameAlreadyReceivedStageScoreReward = 1402,

		/// <summary>
		/// <para>GameNoActiveRhythm</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNoActiveRhythm = 1410,

		/// <summary>
		/// <para>GameNoActiveRhythmMode</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNoActiveRhythmMode = 1411,

		/// <summary>
		/// <para>GameCanNotFoundMission</para>
		/// <para>* 애플리케이션 재시작 필요 여부: false</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundMission = 1500,

		/// <summary>
		/// <para>GameMissionCountShortfall</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameMissionCountShortfall = 1501,

		/// <summary>
		/// <para>DatabaseError</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		DatabaseError = 1900,

		/// <summary>
		/// <para>BodyDecryptError</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		BodyDecryptError = 1901,

		/// <summary>
		/// <para>BodyEncryptError</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		BodyEncryptError = 1902,

		/// <summary>
		/// <para>StatusError</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		StatusError = 1910,

		/// <summary>
		/// <para>StatusAbort</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		StatusAbort = 1911,

		/// <summary>
		/// <para>StatusUnknown</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		StatusUnknown = 1912,

		/// <summary>
		/// <para>CanNotFoundServerStatus</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		CanNotFoundServerStatus = 1920,

		/// <summary>
		/// <para>UnacceptableConnection</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		UnacceptableConnection = 1921,

		/// <summary>
		/// <para>NeedUpdateStore</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		NeedUpdateStore = 1922,

		/// <summary>
		/// <para>NeedUpdateSheet</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		NeedUpdateSheet = 1923,

		/// <summary>
		/// <para>EmptyParameters</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		EmptyParameters = 1924,

		/// <summary>
		/// <para>ServerMaintenance</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		ServerMaintenance = 1925,

		/// <summary>
		/// <para>UndefinedException</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		UndefinedException = 1999,

		/// <summary>
		/// <para>SSOInvalidHeader</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		SSOInvalidHeader = 4000,

		/// <summary>
		/// <para>SSOUnmatchedAppKey</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		SSOUnmatchedAppKey = 4001,

		/// <summary>
		/// <para>SSOUnmatchedAppID</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		SSOUnmatchedAppID = 4002,

#if SBDebug
		/// <summary>
		/// <para>AuthGuestCreateNeedAuth</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		AuthGuestCreateNeedAuth = 5000,

		/// <summary>
		/// <para>AuthRefreshTokenNoCreate</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		AuthRefreshTokenNoCreate = 5001,

		/// <summary>
		/// <para>AuthGuestWithNoSSO</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		AuthGuestWithNoSSO = 5002,

		/// <summary>
		/// <para>GameNeedCardInfo</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNeedCardInfo = 5003,

		/// <summary>
		/// <para>GameDuplicateDelegateCard</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameDuplicateDelegateCard = 5004,

		/// <summary>
		/// <para>GameDuplicateCardPosition</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameDuplicateCardPosition = 5005,

		/// <summary>
		/// <para>GameCanNotFoundCardGradeFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundCardGradeFromSheet = 5006,

		/// <summary>
		/// <para>GameCanNotFoundRewardItems</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundRewardItems = 5007,

		/// <summary>
		/// <para>GameCanNotFoundCollectingEventInfoFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundCollectingEventInfoFromSheet = 5008,

		/// <summary>
		/// <para>GameCanNotFoundCollectingEventRewardFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundCollectingEventRewardFromSheet = 5009,

		/// <summary>
		/// <para>GameCollectingEventRewardNotMatching</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCollectingEventRewardNotMatching = 5010,

		/// <summary>
		/// <para>GameCanNotFoundDailyBonusInfoFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundDailyBonusInfoFromSheet = 5011,

		/// <summary>
		/// <para>GameCanNotFoundCardGachaFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundCardGachaFromSheet = 5012,

		/// <summary>
		/// <para>GameCardGachaCountOutOfRange</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCardGachaCountOutOfRange = 5013,

		/// <summary>
		/// <para>GameCanNotFoundCardGachaPriceFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundCardGachaPriceFromSheet = 5014,

		/// <summary>
		/// <para>GameNotCorrectCurrency</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectCurrency = 5015,

		/// <summary>
		/// <para>GameNotCorrectPrice</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectPrice = 5016,

		/// <summary>
		/// <para>GamePartsLockOutOfRange</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GamePartsLockOutOfRange = 5017,

		/// <summary>
		/// <para>GameNotInPossessionCurrency</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotInPossessionCurrency = 5018,

		/// <summary>
		/// <para>GameCanNotPartsLockPosition</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotPartsLockPosition = 5019,

		/// <summary>
		/// <para>GameCanFoundHistory</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanFoundHistory = 5020,

		/// <summary>
		/// <para>GameCanNotFoundStageMagazinePictureFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundStageMagazinePictureFromSheet = 5021,

		/// <summary>
		/// <para>GameCanNotOpenMagazinePicture</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotOpenMagazinePicture = 5022,

		/// <summary>
		/// <para>GameCanNotFoundPassInfoFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundPassInfoFromSheet = 5023,

		/// <summary>
		/// <para>GameNotCorrectPassLevel</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectPassLevel = 5024,

		/// <summary>
		/// <para>GameCanNotFoundPass</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundPass = 5025,

		/// <summary>
		/// <para>GameAlreadyInit</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameAlreadyInit = 5026,

		/// <summary>
		/// <para>GameCanNotFoundProfile</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundProfile = 5027,

		/// <summary>
		/// <para>GameCanNotFoundPurchaseInfoFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundPurchaseInfoFromSheet = 5028,

		/// <summary>
		/// <para>GameCanNotBuyAtAfterStart</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotBuyAtAfterStart = 5029,

		/// <summary>
		/// <para>GameCanNotBuyAtBeforeStart</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotBuyAtBeforeStart = 5030,

		/// <summary>
		/// <para>GameCanNotUseItemForStart</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotUseItemForStart = 5031,

		/// <summary>
		/// <para>GameCanNotFoundStage</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundStage = 5032,

		/// <summary>
		/// <para>GameNotCorrectStageLevel</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectStageLevel = 5033,

		/// <summary>
		/// <para>GameCanNotFoundStageeInfoFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundStageeInfoFromSheet = 5034,

		/// <summary>
		/// <para>GameUnknownStageDifficult</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameUnknownStageDifficult = 5035,

		/// <summary>
		/// <para>GameNotCorrectChallengeStageLevel</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectChallengeStageLevel = 5036,

		/// <summary>
		/// <para>GameNotCorrectInfiniteStageLevel</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectInfiniteStageLevel = 5037,

		/// <summary>
		/// <para>GameNotFoundStageItem</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotFoundStageItem = 5038,

		/// <summary>
		/// <para>GameNotFoundStageState</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotFoundStageState = 5039,

		/// <summary>
		/// <para>GameCanNotFoundRecommendStoreFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundRecommendStoreFromSheet = 5040,

		/// <summary>
		/// <para>GameNeedBuyInfoByInApp</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNeedBuyInfoByInApp = 5041,

		/// <summary>
		/// <para>GameNeedBuyInfoByCurrency</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNeedBuyInfoByCurrency = 5042,

		/// <summary>
		/// <para>GameCanNotFoundMembershipInfoFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundMembershipInfoFromSheet = 5043,

		/// <summary>
		/// <para>GameNotCorrectMembershipRecommendStore</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectMembershipRecommendStore = 5044,

		/// <summary>
		/// <para>GameUnknownStore</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameUnknownStore = 5045,

		/// <summary>
		/// <para>GameCanNotFoundGoldStoreFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundGoldStoreFromSheet = 5046,

		/// <summary>
		/// <para>GameCanNotFoundDiaStoreFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundDiaStoreFromSheet = 5047,

		/// <summary>
		/// <para>GameCanNotFoundMileageStoreFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundMileageStoreFromSheet = 5048,

		/// <summary>
		/// <para>GameCanNotFoundMileageStoreInfoFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundMileageStoreInfoFromSheet = 5049,

		/// <summary>
		/// <para>GameCanNotFoundAdvertisementFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundAdvertisementFromSheet = 5050,

		/// <summary>
		/// <para>GameNotFoundSpecialMagazinePicture</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotFoundSpecialMagazinePicture = 5051,

		/// <summary>
		/// <para>GameInvalidSheetDataVersion</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameInvalidSheetDataVersion = 5052,

		/// <summary>
		/// <para>GameCanNotFoundIDCard</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundIDCard = 5053,

		/// <summary>
		/// <para>GameInvalidEquipKind</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameInvalidEquipKind = 5054,

		/// <summary>
		/// <para>GameNotCorrectCardGachaEvent</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotCorrectCardGachaEvent = 5055,

		/// <summary>
		/// <para>GameUnmatchedCardGachaEventCode</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameUnmatchedCardGachaEventCode = 5056,

		/// <summary>
		/// <para>GameCanNotFoundScoreModeInfoSonFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundScoreModeInfoSonFromSheet = 5057,

		/// <summary>
		/// <para>GameCanNotFoundScoreModeStageSonFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundScoreModeStageSonFromSheet = 5058,

		/// <summary>
		/// <para>GameNotConditionToReceiveReward</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameNotConditionToReceiveReward = 5059,

		/// <summary>
		/// <para>GameCanNotFoundMissionBundle</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundMissionBundle = 5060,

		/// <summary>
		/// <para>GameCanNotFoundMissionReward</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundMissionReward = 5061,

		/// <summary>
		/// <para>GameCanNotFoundPopUpStoreFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundPopUpStoreFromSheet = 5062,

		/// <summary>
		/// <para>GameCanNotFoundRhythmSongListFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundRhythmSongListFromSheet = 5063,

		/// <summary>
		/// <para>GameCanNotFoundRhythmHPInfoFromSheet</para>
		/// <para>* 해당 에러코드는 라이브 서버에서 BadRequest[400]으로 대체됩니다.</para>
		/// <para>* 애플리케이션 재시작 필요 여부: true</para>
		/// <para>* 패킷 서버 재전송 가능 여부: false</para>
		/// <para>* 결과 내용 화면 표시 여부: true</para>
		/// </summary>
		GameCanNotFoundRhythmHPInfoFromSheet = 5064,

#endif
	}
}
