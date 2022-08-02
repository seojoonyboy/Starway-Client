using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>스테이지 진행 결과에 대한 응답</para>
	/// </summary>
	[Serializable]
	public class StageResponseDto
	{
		/// <summary>스테이지 결과를 보낼 때 사용할 스테이지 시작 고유 번호</summary>
		public Int32 stageStartNo;
		/// <summary>스테이지 정보</summary>
		public StageDto stage;
		/// <summary>새로운 스테이지 정보</summary>
		public StageDto newStage;
		/// <summary>스테이지 시작으로 변동된 아이템 정보</summary>
		public AcquiredItemDto item;
		/// <summary>업데이트된 수집 이벤트 리스트</summary>
		public CollectingDto collectingEvents;
		/// <summary>패스 진행 상황</summary>
		public PassDto pass;
		/// <summary>
		/// <para>스테이지 진행 결과에 대한 응답</para>
		/// </summary>
		/// <param name="stageStartNo">스테이지 결과를 보낼 때 사용할 스테이지 시작 고유 번호</param>
		/// <param name="stage">스테이지 정보</param>
		/// <param name="item">스테이지 시작으로 변동된 아이템 정보</param>
		public StageResponseDto(Int32 stageStartNo, StageDto stage, AcquiredItemDto item)
		{
			this.stageStartNo = stageStartNo;
			this.stage = stage;
			this.item = item;
		}
	}
}
