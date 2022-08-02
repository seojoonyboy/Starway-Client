using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>스테이지 시작 요청</para>
	/// </summary>
	[Serializable]
	public class StageStartDto
	{
		/// <summary>게임 시작 종류       (일반, 스타웨이, 무한)</summary>
		public StageMode mode;
		/// <summary>스테이지 레벨</summary>
		public Int32 level;
		/// <summary>게임 시작 종류       (하트, 무제한 하트, 광고)</summary>
		public StartKind kind;
		/// <summary>갖고 있는 하트 수</summary>
		public Int32 heart;
		/// <summary>사용할 아이템 코드 리스트</summary>
		public StageItemDto[] items;
		/// <summary>장착한 스킬 카드 코드</summary>
		public Int32[] skillCards;
		/// <summary>
		/// <para>스테이지 시작 요청</para>
		/// </summary>
		/// <param name="mode">게임 시작 종류       (일반, 스타웨이, 무한)</param>
		/// <param name="level">스테이지 레벨</param>
		/// <param name="kind">게임 시작 종류       (하트, 무제한 하트, 광고)</param>
		/// <param name="heart">갖고 있는 하트 수</param>
		public StageStartDto(StageMode mode, Int32 level, StartKind kind, Int32 heart)
		{
			this.mode = mode;
			this.level = level;
			this.kind = kind;
			this.heart = heart;
		}
	}
}
