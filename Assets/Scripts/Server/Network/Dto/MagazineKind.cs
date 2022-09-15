using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>대표 화보 사진의 매거진 종류</para>
	/// <para>(스테이지, 스페셜)</para>
	/// </summary>
	[Serializable]
	public enum MagazineKind	{
		/// <summary>STAGE: 0</summary>
		STAGE = 0,
		/// <summary>SPECIAL: 1</summary>
		SPECIAL = 1,
	}
}
