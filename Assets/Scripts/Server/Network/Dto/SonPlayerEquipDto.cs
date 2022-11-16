using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>장착할 타입과 위치, 아이템 코드</para>
	/// </summary>
	[Serializable]
	public class SonPlayerEquipDto
	{
		/// <summary>장착 타입      (프로필, 명함, 베스트카드, 로비이미지)</summary>
		public EquipType type;
		/// <summary>장착 위치</summary>
		public Int32 index;
		/// <summary>장착 타입      (프로필, 명함, 베스트카드, 로비이미지)</summary>
		public EquipKind kind;
		/// <summary>코드</summary>
		public Int32 code;
		/// <summary>
		/// <para>장착할 타입과 위치, 아이템 코드</para>
		/// </summary>
		/// <param name="type">장착 타입      (프로필, 명함, 베스트카드, 로비이미지)</param>
		/// <param name="index">장착 위치</param>
		/// <param name="kind">장착 타입      (프로필, 명함, 베스트카드, 로비이미지)</param>
		/// <param name="code">코드</param>
		public SonPlayerEquipDto(EquipType type, Int32 index, EquipKind kind, Int32 code)
		{
			this.type = type;
			this.index = index;
			this.kind = kind;
			this.code = code;
		}
	}
}
