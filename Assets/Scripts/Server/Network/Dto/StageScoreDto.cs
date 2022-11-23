using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// StageScoreDto
	/// </summary>
	[Serializable]
	public class StageScoreDto
	{
		/// <summary>현재 스테이지 레벨. 무한 모드는 서버에서 임의로 플레이할 레벨을 내려 줌</summary>
		public Int32 code;
		/// <summary>현재 스테이지 레벨. 무한 모드는 서버에서 임의로 플레이할 레벨을 내려 줌</summary>
		public Int32 stage;
		/// <summary>최고 스테이지 달성 시간(IOS 8601)</summary>
		public String highRecordedAt;
		/// <summary>현재 스테이지 시도 수</summary>
		public Int32 tryCount;
		/// <summary>전체 스테이지 플레이 수</summary>
		public Int32 dailyCount;
		/// <summary>한정 스테이지 달성 시간(IOS 8601)</summary>
		public String updatedAt;
		/// <summary>
		/// StageScoreDto
		/// </summary>
		/// <param name="code">현재 스테이지 레벨. 무한 모드는 서버에서 임의로 플레이할 레벨을 내려 줌</param>
		/// <param name="stage">현재 스테이지 레벨. 무한 모드는 서버에서 임의로 플레이할 레벨을 내려 줌</param>
		public StageScoreDto(Int32 code, Int32 stage)
		{
			this.code = code;
			this.stage = stage;
		}
	}
}
