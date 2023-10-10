using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>리듬 모드 진행 결과에 대한 응답</para>
	/// </summary>
	[Serializable]
	public class RhythmResponseDto
	{
		/// <summary>리듬 모드 결과를 보낼 때 사용할 리듬 모드 시작 고유 번호</summary>
		public Int32 rhythmStartNo;
		/// <summary>리듬 모드 정보</summary>
		public RhythmDto rhythm;
		/// <summary>리듬 모드 시작으로 변동된 아이템 정보</summary>
		public AcquiredItemDto item;
		/// <summary>
		/// <para>리듬 모드 진행 결과에 대한 응답</para>
		/// </summary>
		/// <param name="rhythmStartNo">리듬 모드 결과를 보낼 때 사용할 리듬 모드 시작 고유 번호</param>
		/// <param name="rhythm">리듬 모드 정보</param>
		/// <param name="item">리듬 모드 시작으로 변동된 아이템 정보</param>
		public RhythmResponseDto(Int32 rhythmStartNo, RhythmDto rhythm, AcquiredItemDto item)
		{
			this.rhythmStartNo = rhythmStartNo;
			this.rhythm = rhythm;
			this.item = item;
		}
	}
}
