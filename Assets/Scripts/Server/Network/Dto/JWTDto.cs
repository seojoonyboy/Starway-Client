using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>선택한 계정 타입으로 인증을 거쳐 생성한 AccessToken 결과</para>
	/// </summary>
	[Serializable]
	public class JWTDto
	{
		/// <summary>액세스 토큰 값</summary>
		public String accessToken;
		/// <summary>액세스 토큰 만료시간</summary>
		public UInt64 expiresIn;
		/// <summary>갱신 토큰 값</summary>
		public String refreshToken;
		/// <summary>갱신 토큰 만료시간</summary>
		public UInt64 refreshTokenExpiresIn;
		/// <summary>
		/// <para>선택한 계정 타입으로 인증을 거쳐 생성한 AccessToken 결과</para>
		/// </summary>
		/// <param name="accessToken">액세스 토큰 값</param>
		/// <param name="expiresIn">액세스 토큰 만료시간</param>
		/// <param name="refreshToken">갱신 토큰 값</param>
		/// <param name="refreshTokenExpiresIn">갱신 토큰 만료시간</param>
		public JWTDto(String accessToken, UInt64 expiresIn, String refreshToken, UInt64 refreshTokenExpiresIn)
		{
			this.accessToken = accessToken;
			this.expiresIn = expiresIn;
			this.refreshToken = refreshToken;
			this.refreshTokenExpiresIn = refreshTokenExpiresIn;
		}
	}
}
