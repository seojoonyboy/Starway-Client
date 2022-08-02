using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// StageDto
	/// </summary>
	[Serializable]
	public class StageDto
	{
		/// <summary>현재 스테이지 모드</summary>
		public StageMode mode;
		/// <summary>현재 스테이지 레벨. 무한 모드는 서버에서 임의로 플레이할 레벨을 내려 줌</summary>
		public Int32 level;
		/// <summary>최고 스테이지 달성 시간(IOS 8601)</summary>
		public String highRecordedAt;
		/// <summary>일일 광고 플레이 수</summary>
		public Int32 dailyAdCount;
		/// <summary>총 광고 플레이 수</summary>
		public Int32 totalAdCount;
		/// <summary>한정 스테이지 달성 시간(IOS 8601)</summary>
		public String adUpdatedAt;
		/// <summary>현재 스테이지 시도 수</summary>
		public Int32 tryCount;
		/// <summary>전체 스테이지 플레이 수</summary>
		public Int32 totalCount;
		/// <summary>한정 스테이지 달성 시간(IOS 8601)</summary>
		public String updatedAt;
		/// <summary>
		/// StageDto
		/// </summary>
		/// <param name="mode">현재 스테이지 모드</param>
		/// <param name="level">현재 스테이지 레벨. 무한 모드는 서버에서 임의로 플레이할 레벨을 내려 줌</param>
		public StageDto(StageMode mode, Int32 level)
		{
			this.mode = mode;
			this.level = level;
		}
	}
}
