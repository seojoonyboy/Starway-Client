using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>장착 타입</para>
	/// <para>(일반, 일반프로필, Son프로필, 로비스테이지이미지, 로비스페셜이미지, 일반카드, Son카드)</para>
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
		/// <summary>RHYTHM_CARD: 7</summary>
		RHYTHM_CARD = 7,
	}
}
