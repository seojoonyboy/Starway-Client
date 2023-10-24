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
	public enum EquipType	{
		/// <summary>PROFILE: 0</summary>
		PROFILE = 0,
		/// <summary>LOBBY_IMAGE: 1</summary>
		LOBBY_IMAGE = 1,
		/// <summary>ID_CARD: 2</summary>
		ID_CARD = 2,
		/// <summary>BEST_CARD: 3</summary>
		BEST_CARD = 3,
		/// <summary>NORMAL_CARD_DECK: 4</summary>
		NORMAL_CARD_DECK = 4,
		/// <summary>SCORE_CARD_DECK: 5</summary>
		SCORE_CARD_DECK = 5,
		/// <summary>RHYTHM_CARD_DECK: 6</summary>
		RHYTHM_CARD_DECK = 6,
	}
}
