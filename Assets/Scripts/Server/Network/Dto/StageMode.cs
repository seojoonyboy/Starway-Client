using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>게임 시작 종류</para>
	/// <para>(일반, 스타웨이, 무한)</para>
	/// </summary>
	[Serializable]
	public enum StageMode	{
		/// <summary>NORMAL: 0</summary>
		NORMAL = 0,
		/// <summary>CHALLENGE: 1</summary>
		CHALLENGE = 1,
		/// <summary>INFINITE: 2</summary>
		INFINITE = 2,

		HARD = 3,

		STARWAY = 4,
	}
}
