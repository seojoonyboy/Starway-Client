using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>디바이스 종류 (유니티, iOS, Android)</para>
	/// </summary>
	[Serializable]
	public enum DeviceType	{
		/// <summary>UNKNOWN: 0</summary>
		UNKNOWN = 0,
		/// <summary>UNITY: 1</summary>
		UNITY = 1,
		/// <summary>IOS: 2</summary>
		IOS = 2,
		/// <summary>ANDROID: 3</summary>
		ANDROID = 3,
	}
}
