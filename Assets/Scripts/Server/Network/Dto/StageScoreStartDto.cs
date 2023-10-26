using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>스코어 모드 스테이지 시작 요청</para>
	/// </summary>
	[Serializable]
	public class StageScoreStartDto
	{
		/// <summary>스코어 모드 코드</summary>
		public Int32 code;
		/// <summary>스코어 스테이지 코드</summary>
		public Int32 stage;
		/// <summary>갖고 있는 클로버 수</summary>
		public Int32 clover;
		/// <summary>사용할 아이템 코드 리스트</summary>
		public StageItemDto[] items;
		/// <summary>장착한 스킬 카드 코드</summary>
		public Int32[] skillCards;
		/// <summary>
		/// <para>스코어 모드 스테이지 시작 요청</para>
		/// </summary>
		/// <param name="code">스코어 모드 코드</param>
		/// <param name="stage">스코어 스테이지 코드</param>
		/// <param name="clover">갖고 있는 클로버 수</param>
		public StageScoreStartDto(Int32 code, Int32 stage, Int32 clover)
		{
			this.code = code;
			this.stage = stage;
			this.clover = clover;
		}
	}
}
