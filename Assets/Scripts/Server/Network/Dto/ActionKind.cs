using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>행동 종류</para>
	/// </summary>
	[Serializable]
	public enum ActionKind	{
		/// <summary>CANNT_MOVE_RESET: 0</summary>
		CANNT_MOVE_RESET = 0,
		/// <summary>MOVE: 1</summary>
		MOVE = 1,
		/// <summary>NORMAL_REMOVE: 2</summary>
		NORMAL_REMOVE = 2,
		/// <summary>CARD_SKILL_00: 10</summary>
		CARD_SKILL_00 = 10,
		/// <summary>CARD_SKILL_01: 11</summary>
		CARD_SKILL_01 = 11,
		/// <summary>CARD_SKILL_02: 12</summary>
		CARD_SKILL_02 = 12,
		/// <summary>BLOCK_ROCKET_EFFECT: 100</summary>
		BLOCK_ROCKET_EFFECT = 100,
		/// <summary>BLOCK_AIRPLANE_EFFECT: 101</summary>
		BLOCK_AIRPLANE_EFFECT = 101,
		/// <summary>BLOCK_BOMB_EFFECT: 102</summary>
		BLOCK_BOMB_EFFECT = 102,
		/// <summary>BLOCK_MIRRORBALL_EFFECT: 103</summary>
		BLOCK_MIRRORBALL_EFFECT = 103,
		/// <summary>BLOCK_SHOOTINGSTAR_EFFECT: 104</summary>
		BLOCK_SHOOTINGSTAR_EFFECT = 104,
		/// <summary>BLOCK_ROCKET_ROCKET_EFFECT: 200</summary>
		BLOCK_ROCKET_ROCKET_EFFECT = 200,
		/// <summary>BLOCK_AIRPLANE_AIRPLANE_EFFECT: 201</summary>
		BLOCK_AIRPLANE_AIRPLANE_EFFECT = 201,
		/// <summary>BLOCK_BOMB_BOMB_EFFECT: 202</summary>
		BLOCK_BOMB_BOMB_EFFECT = 202,
		/// <summary>BLOCK_ROCKET_BOMB_EFFECT: 203</summary>
		BLOCK_ROCKET_BOMB_EFFECT = 203,
		/// <summary>BLOCK_AIRPLANE_ROCKET_EFFECT: 204</summary>
		BLOCK_AIRPLANE_ROCKET_EFFECT = 204,
		/// <summary>BLOCK_AIRPLANE_BOMB_EFFECT: 205</summary>
		BLOCK_AIRPLANE_BOMB_EFFECT = 205,
		/// <summary>BLOCK_MIRRORBALL_ROCKET_EFFECT: 206</summary>
		BLOCK_MIRRORBALL_ROCKET_EFFECT = 206,
		/// <summary>BLOCK_MIRRORBALL_AIRPLANE_EFFECT: 207</summary>
		BLOCK_MIRRORBALL_AIRPLANE_EFFECT = 207,
		/// <summary>BLOCK_MIRRORBALL_BOMB_EFFECT: 208</summary>
		BLOCK_MIRRORBALL_BOMB_EFFECT = 208,
		/// <summary>BLOCK_MIRRORBALL_MIRRORBALL_EFFECT: 209</summary>
		BLOCK_MIRRORBALL_MIRRORBALL_EFFECT = 209,
	}
}
