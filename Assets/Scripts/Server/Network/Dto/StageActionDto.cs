using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// StageActionDto
	/// </summary>
	[Serializable]
	public class StageActionDto
	{
		/// <summary>행동 종류</summary>
		public ActionKind kind;
		/// <summary>행동 종류가 이동일 경우 몇 번째 이동인지</summary>
		public Int32 move;
		/// <summary>행동 시작 좌표</summary>
		public StageCoordDto start;
		/// <summary>행동 끝 좌표</summary>
		public StageCoordDto end;
		/// <summary>스킬 게이지</summary>
		public Int32 skillGage;
		/// <summary>생성된 블럭들</summary>
		public StageBlockDto[] generateBlocks;
		/// <summary>지워진 블럭들</summary>
		public StageBlockDto[] removeBlocks;
		/// <summary>
		/// StageActionDto
		/// </summary>
		/// <param name="kind">행동 종류</param>
		/// <param name="move">행동 종류가 이동일 경우 몇 번째 이동인지</param>
		/// <param name="start">행동 시작 좌표</param>
		/// <param name="end">행동 끝 좌표</param>
		/// <param name="skillGage">스킬 게이지</param>
		/// <param name="generateBlocks">생성된 블럭들</param>
		/// <param name="removeBlocks">지워진 블럭들</param>
		public StageActionDto(ActionKind kind, Int32 move, StageCoordDto start, StageCoordDto end, Int32 skillGage, StageBlockDto[] generateBlocks, StageBlockDto[] removeBlocks)
		{
			this.kind = kind;
			this.move = move;
			this.start = start;
			this.end = end;
			this.skillGage = skillGage;
			this.generateBlocks = generateBlocks;
			this.removeBlocks = removeBlocks;
		}
	}
}
