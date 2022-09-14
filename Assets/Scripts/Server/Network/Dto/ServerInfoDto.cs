using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>계정 생성이 정상적으로 처리된 결과</para>
	/// </summary>
	[Serializable]
	public class ServerInfoDto
	{
		/// <summary>타임 존 -23시 ~ +23시 (기본 값 한국 시간 +9)</summary>
		public Int16 timezone;
		/// <summary>시간 오프셋 값 (개발 및 QA를 위한 시간 변경 값)</summary>
		public Int64 timeOffset;
		/// <summary>접속 지역 코드</summary>
		public String clientRegion;
		/// <summary>광고 표시 여부</summary>
		public Boolean adEnabled;
		/// <summary>
		/// <para>계정 생성이 정상적으로 처리된 결과</para>
		/// </summary>
		/// <param name="timezone">타임 존 -23시 ~ +23시 (기본 값 한국 시간 +9)</param>
		/// <param name="timeOffset">시간 오프셋 값 (개발 및 QA를 위한 시간 변경 값)</param>
		/// <param name="clientRegion">접속 지역 코드</param>
		/// <param name="adEnabled">광고 표시 여부</param>
		public ServerInfoDto(Int16 timezone, Int64 timeOffset, String clientRegion, Boolean adEnabled)
		{
			this.timezone = timezone;
			this.timeOffset = timeOffset;
			this.clientRegion = clientRegion;
			this.adEnabled = adEnabled;
		}
	}
}
