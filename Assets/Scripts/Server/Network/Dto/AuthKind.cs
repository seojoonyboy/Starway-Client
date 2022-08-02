using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>계정 종류 (게스트, 통합인증)</para>
	/// </summary>
	[Serializable]
	public enum AuthKind	{
		/// <summary>GUEST: 0</summary>
		GUEST = 0,
		/// <summary>CODE: 1</summary>
		CODE = 1,
		/// <summary>REFRESH_TOKEN: 2</summary>
		REFRESH_TOKEN = 2,
	}
}
