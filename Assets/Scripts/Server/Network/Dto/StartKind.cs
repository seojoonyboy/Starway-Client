using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>게임 시작 종류</para>
	/// <para>(하트, 무제한 하트, 광고)</para>
	/// </summary>
	[Serializable]
	public enum StartKind	{
		/// <summary>HEART: 0</summary>
		HEART = 0,
		/// <summary>HEART_INFINITE: 1</summary>
		HEART_INFINITE = 1,
		/// <summary>AD: 2</summary>
		AD = 2,
	}
}
