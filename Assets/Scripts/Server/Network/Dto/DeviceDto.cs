using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// DeviceDto
	/// </summary>
	[Serializable]
	public class DeviceDto
	{
		/// <summary>디바이스 종류 (유니티, iOS, Android)</summary>
		public DeviceType type;
		/// <summary>푸시 토큰</summary>
		public String token;
		/// <summary>푸시 허용 여부 (설치 후 첫 진입 시에만)</summary>
		public Boolean push;
		/// <summary>언어 (설치 후 첫 진입 시에만)</summary>
		public String locale;
		/// <summary>
		/// DeviceDto
		/// </summary>
		/// <param name="type">디바이스 종류 (유니티, iOS, Android)</param>
		/// <param name="token">푸시 토큰</param>
		public DeviceDto(DeviceType type, String token)
		{
			this.type = type;
			this.token = token;
		}
	}
}
