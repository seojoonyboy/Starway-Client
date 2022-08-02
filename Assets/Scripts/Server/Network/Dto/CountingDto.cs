using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// CountingDto
	/// </summary>
	[Serializable]
	public class CountingDto
	{
		/// <summary>카운팅 대상의 리소스 이름</summary>
		public String resource;
		/// <summary>분류 코드</summary>
		public Int32 code;
		/// <summary>오늘 하루 횟수</summary>
		public Int64 daily;
		/// <summary>전체 횟수</summary>
		public Int64 total;
		/// <summary>한 초기화 주기 동안의 횟수</summary>
		public Int64 inResetCycle;
		/// <summary>
		/// CountingDto
		/// </summary>
		/// <param name="resource">카운팅 대상의 리소스 이름</param>
		/// <param name="code">분류 코드</param>
		/// <param name="daily">오늘 하루 횟수</param>
		/// <param name="total">전체 횟수</param>
		/// <param name="inResetCycle">한 초기화 주기 동안의 횟수</param>
		public CountingDto(String resource, Int32 code, Int64 daily, Int64 total, Int64 inResetCycle)
		{
			this.resource = resource;
			this.code = code;
			this.daily = daily;
			this.total = total;
			this.inResetCycle = inResetCycle;
		}
	}
}
