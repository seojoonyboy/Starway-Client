using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>결과 종류</para>
	/// <para>(클리어, 실패, 포기)</para>
	/// </summary>
	[Serializable]
	public enum RhythmState	{
		/// <summary>COMPLETE: 0</summary>
		COMPLETE = 0,
		/// <summary>FAIL: 1</summary>
		FAIL = 1,
		/// <summary>CANCEL: 2</summary>
		CANCEL = 2,
		/// <summary>SYSTEM_FAIL: 3</summary>
		SYSTEM_FAIL = 3,
		/// <summary>RETRY: 4</summary>
		RETRY = 4,
	}
}
