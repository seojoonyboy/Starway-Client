using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// RhythmDto
	/// </summary>
	[Serializable]
	public class RhythmDto
	{
		/// <summary>곡 코드</summary>
		public Int32 code;
		/// <summary>곡 난이도(RhythmLevelType 시트)</summary>
		public Int32 mode;
		/// <summary>클리어 등급</summary>
		public Int32 grade;
		/// <summary>최고 점수</summary>
		public Int32 highRecord;
		/// <summary>최고 점수 달성 시 퍼펙트 수</summary>
		public Int32 highRecordPerfect;
		/// <summary>최고 점수 달성 시 그레이트 수</summary>
		public Int32 highRecordGreat;
		/// <summary>최고 점수 달성 시 굿 수</summary>
		public Int32 highRecordGood;
		/// <summary>최고 점수 달성 시 배드 수</summary>
		public Int32 highRecordBad;
		/// <summary>최고 점수 달성 시 미스 수</summary>
		public Int32 highRecordMiss;
		/// <summary>최고 스테이지 달성 시간(IOS 8601)</summary>
		public String highRecordedAt;
		/// <summary>현재 스테이지 시도 수</summary>
		public Int32 tryCount;
		/// <summary>전체 스테이지 플레이 수</summary>
		public Int32 totalCount;
		/// <summary>즐겨찾기 여부</summary>
		public Boolean favorate;
		/// <summary>
		/// RhythmDto
		/// </summary>
		/// <param name="code">곡 코드</param>
		public RhythmDto(Int32 code)
		{
			this.code = code;
		}
	}
}
