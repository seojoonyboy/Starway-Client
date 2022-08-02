using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>계정 타입과 액세스 토큰 생성을 위한 인증 토큰</para>
	/// </summary>
	[Serializable]
	public class AuthDto
	{
		/// <summary>계정 종류 (게스트, 통합인증)</summary>
		public AuthKind type;
		/// <summary>계정 생성/로그인에 사용하는 값</summary>
		public String auth;
		/// <summary>인증할 때 계정이 없으면 생성할 것인지 여부</summary>
		public Boolean create;
		/// <summary>로그인 한 디바이스 정보</summary>
		public DeviceDto device;
		/// <summary>
		/// <para>계정 타입과 액세스 토큰 생성을 위한 인증 토큰</para>
		/// </summary>
		/// <param name="type">계정 종류 (게스트, 통합인증)</param>
		/// <param name="auth">계정 생성/로그인에 사용하는 값</param>
		/// <param name="create">인증할 때 계정이 없으면 생성할 것인지 여부</param>
		public AuthDto(AuthKind type, String auth, Boolean create)
		{
			this.type = type;
			this.auth = auth;
			this.create = create;
		}
	}
}
