using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>스코어 모드 스테이지 진행 결과에 대한 응답</para>
	/// </summary>
	[Serializable]
	public class StageScoreResponseDto
	{
		/// <summary>스테이지 결과를 보낼 때 사용할 스테이지 시작 고유 번호</summary>
		public Int32 stageStartNo;
		/// <summary>스테이지 정보</summary>
		public StageScoreDto stage;
		/// <summary>스테이지 시작으로 변동된 아이템 정보</summary>
		public AcquiredItemDto item;
		/// <summary>
		/// <para>스코어 모드 스테이지 진행 결과에 대한 응답</para>
		/// </summary>
		/// <param name="stageStartNo">스테이지 결과를 보낼 때 사용할 스테이지 시작 고유 번호</param>
		/// <param name="stage">스테이지 정보</param>
		/// <param name="item">스테이지 시작으로 변동된 아이템 정보</param>
		public StageScoreResponseDto(Int32 stageStartNo, StageScoreDto stage, AcquiredItemDto item)
		{
			this.stageStartNo = stageStartNo;
			this.stage = stage;
			this.item = item;
		}
	}
}
