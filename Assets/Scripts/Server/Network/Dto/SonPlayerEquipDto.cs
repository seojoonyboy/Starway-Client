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
		/// <summary>자동 장착 여부. 자동 장착일 경우에만 codes에 값이 여러개일 수 있음</summary>
		public Boolean isAuto;
		/// <summary>장착 타입      (프로필, 명함, 베스트카드, 로비이미지)</summary>
		public EquipType type;
		/// <summary>장착 타입      (일반, 일반프로필, Son프로필, 로비스테이지이미지, 로비스페셜이미지, 일반카드, Son카드)</summary>
		public EquipKind kind;
		/// <summary>장착 코드와 인덱스 리스트</summary>
		public CodeIndexDto[] codes;
		/// <summary>
		/// <para>장착할 타입과 위치, 아이템 코드</para>
		/// </summary>
		/// <param name="isAuto">자동 장착 여부. 자동 장착일 경우에만 codes에 값이 여러개일 수 있음</param>
		/// <param name="type">장착 타입      (프로필, 명함, 베스트카드, 로비이미지)</param>
		/// <param name="kind">장착 타입      (일반, 일반프로필, Son프로필, 로비스테이지이미지, 로비스페셜이미지, 일반카드, Son카드)</param>
		/// <param name="codes">장착 코드와 인덱스 리스트</param>
		public SonPlayerEquipDto(Boolean isAuto, EquipType type, EquipKind kind, CodeIndexDto[] codes)
		{
			this.isAuto = isAuto;
			this.type = type;
			this.kind = kind;
			this.codes = codes;
		}
	}
}
