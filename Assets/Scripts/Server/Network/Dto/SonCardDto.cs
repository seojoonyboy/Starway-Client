using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// SonCardDto
	/// </summary>
	[Serializable]
	public class SonCardDto
	{
		/// <summary>카드 코드</summary>
		public Int32 code;
		/// <summary>카드 경험치</summary>
		public Int32 exp;
		/// <summary>카드 레벨</summary>
		public Int32 level;
		/// <summary>카드 수량</summary>
		public Int32 count;
		/// <summary>카드 등급</summary>
		public Int32 grade;
		/// <summary>대표 카드 위치 (1, 2, 3)</summary>
		public Int32 delegatePos;
		/// <summary>받은 보상 등급</summary>
		public Int32[] rewards;
		/// <summary>파츠 코드</summary>
		public PartDto[] parts;
		/// <summary>카드 뒷면 메시지</summary>
		public String message;
		/// <summary>카드 고유 번호</summary>
		public String uniqueNo;
		/// <summary>획득한 시간(IOS 8601)</summary>
		public String acquiredAt;
		/// <summary>
		/// SonCardDto
		/// </summary>
		/// <param name="code">카드 코드</param>
		/// <param name="exp">카드 경험치</param>
		/// <param name="level">카드 레벨</param>
		/// <param name="count">카드 수량</param>
		/// <param name="grade">카드 등급</param>
		/// <param name="rewards">받은 보상 등급</param>
		/// <param name="parts">파츠 코드</param>
		/// <param name="message">카드 뒷면 메시지</param>
		/// <param name="uniqueNo">카드 고유 번호</param>
		/// <param name="acquiredAt">획득한 시간(IOS 8601)</param>
		public SonCardDto(Int32 code, Int32 exp, Int32 level, Int32 count, Int32 grade, Int32[] rewards, PartDto[] parts, String message, String uniqueNo, String acquiredAt)
		{
			this.code = code;
			this.exp = exp;
			this.level = level;
			this.count = count;
			this.grade = grade;
			this.rewards = rewards;
			this.parts = parts;
			this.message = message;
			this.uniqueNo = uniqueNo;
			this.acquiredAt = acquiredAt;
		}
	}
}
