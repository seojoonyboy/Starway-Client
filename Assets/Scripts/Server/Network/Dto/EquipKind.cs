using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>장착 타입</para>
	/// <para>(프로필, 명함, 베스트카드, 로비이미지)</para>
	/// </summary>
	[Serializable]
	public enum EquipKind	{
		/// <summary>NORMAL: 0</summary>
		NORMAL = 0,
		/// <summary>NORMAL_PROFILE: 1</summary>
		NORMAL_PROFILE = 1,
		/// <summary>SON_PROFILE: 2</summary>
		SON_PROFILE = 2,
		/// <summary>LOBBY_STAGE: 3</summary>
		LOBBY_STAGE = 3,
		/// <summary>LOBBY_SPECIAL: 4</summary>
		LOBBY_SPECIAL = 4,
		/// <summary>NORMAL_CARD: 5</summary>
		NORMAL_CARD = 5,
		/// <summary>SON_CARD: 6</summary>
		SON_CARD = 6,
	}
}
