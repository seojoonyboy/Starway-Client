using System;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.API
{
	/// <summary>
	/// GamePlayer
	/// </summary>
	public static class GamePlayer
	{

		/// 플레이어 정보 요청 (<v1.1.100)
		/// <summary>
		/// <para>게임 진입 시 필요한 플레이어 정보를 요청한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetPlayerInfo_deprecated(Action<ResponseDto<PlayerDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/player]</color> ");
#endif
			SBHttp.RequestAPI<PlayerDto>(BestHTTP.HTTPMethods.Get, "/api/player", (response) =>
			{
				cb(response);
			});
		}

		/// 플레이어 계정 조회 (<v1.1.100)
		/// <summary>
		/// <para>지정한 플레이어의 정보를 조회한다</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void FindPlayerInfo_deprecated(RequestDto<CodeDto> data, Action<ResponseDto<PlayerShortDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/player]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, PlayerShortDto>(BestHTTP.HTTPMethods.Post, "/api/player", data, (response) =>
			{
				cb(response);
			});
		}

		/// Son플레이어 정보 요청
		/// <summary>
		/// <para>게임 진입 시 필요한 Son플레이어 정보를 요청한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetSonPlayerInfo(Action<ResponseDto<SonPlayerDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/player/son]</color> ");
#endif
			SBHttp.RequestAPI<SonPlayerDto>(BestHTTP.HTTPMethods.Get, "/api/player/son", (response) =>
			{
				cb(response);
			});
		}

		/// Son플레이어 계정 조회
		/// <summary>
		/// <para>지정한 플레이어의 정보를 조회한다</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void FindSonPlayerInfo(RequestDto<CodeDto> data, Action<ResponseDto<SonPlayerShortDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/player/son]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, SonPlayerShortDto>(BestHTTP.HTTPMethods.Post, "/api/player/son", data, (response) =>
			{
				cb(response);
			});
		}

		/// Son플레이어 추가 정보 요청
		/// <summary>
		/// <para>Son플레이어 추가 정보를 요청한다.</para>
		/// </summary>
		/// <param name="cb">응답 결과</param>
		public static void GetSonPlayerSubInfo(Action<ResponseDto<SonPlayerSubDto>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Get):/api/player/son/sub]</color> ");
#endif
			SBHttp.RequestAPI<SonPlayerSubDto>(BestHTTP.HTTPMethods.Get, "/api/player/son/sub", (response) =>
			{
				cb(response);
			});
		}

		/// 플레이어 계정 초기화
		/// <summary>
		/// <para>최초 접속 시 플레이어 닉네임을 설정하거나 초기 설정 값을 지정 함</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Init(RequestDto<String> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/player/init]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<String, String>(BestHTTP.HTTPMethods.Post, "/api/player/init", data, (response) =>
			{
				cb(response);
			});
		}

		/// 플레이어 닉네임 설정
		/// <summary>
		/// <para>비용을 지불하고 플레이어 닉네임을 변경할 수 있음</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void ChangeNickname(RequestDto<String> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/player/nickname]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<String, String>(BestHTTP.HTTPMethods.Post, "/api/player/nickname", data, (response) =>
			{
				cb(response);
			});
		}

		/// 플레이어 아이템 장착
		/// <summary>
		/// <para>지정한 아이템을 플레이어에 장착</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void Equip(RequestDto<SonPlayerEquipDto> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/player/equip]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<SonPlayerEquipDto, String>(BestHTTP.HTTPMethods.Post, "/api/player/equip", data, (response) =>
			{
				cb(response);
			});
		}

		/// 플레이어 대표 화보 사진 변경 (<v1.1.100)
		/// <summary>
		/// <para>지정한 대표 화보 사진으로 변경</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void ChangeDelegatePhoto_deprecated(RequestDto<MagazineCodeDto> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/player/delegate/photo]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<MagazineCodeDto, String>(BestHTTP.HTTPMethods.Post, "/api/player/delegate/photo", data, (response) =>
			{
				cb(response);
			});
		}

		/// 플레이어 프로필 변경 (<v1.1.100)
		/// <summary>
		/// <para>지정한 프로필로 변경</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void ChangeProfile_deprecated(RequestDto<CodeDto> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/player/profile]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<CodeDto, String>(BestHTTP.HTTPMethods.Post, "/api/player/profile", data, (response) =>
			{
				cb(response);
			});
		}

		/// 플레이어 설정 변경
		/// <summary>
		/// <para>설정 값을 변경함</para>
		/// </summary>
		/// <param name="data">요청 데이터</param>
		/// <param name="cb">응답 결과</param>
		public static void ChangeSetting(RequestDto<SettingDto> data, Action<ResponseDto<String>> cb)
		{
#if UNITY_EDITOR
			Debug.Log("<color=green>[SBHttp.RequestAPI(Post):/api/player/setting]</color> " + JsonUtility.ToJson(data));
#endif
			SBHttp.RequestAPI<SettingDto, String>(BestHTTP.HTTPMethods.Post, "/api/player/setting", data, (response) =>
			{
				cb(response);
			});
		}
	}
}
