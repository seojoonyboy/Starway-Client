using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// VersionDto
	/// </summary>
	[Serializable]
	public class VersionDto
	{
		/// <summary>적용되는 최소 버전(포함)</summary>
		public String min;
		/// <summary>적용되는 최대 버전(포함)</summary>
		public String max;
		/// <summary>애셋 서버 네임</summary>
		public String asset;
		/// <summary>리소스를 받아올 주소의 기본 경로</summary>
		public String resourcePath;
		/// <summary>리소스 정보를 받아올 파일 이름</summary>
		public String resourceInfo;
		/// <summary>배경 이미지 리소스 URL 리스트</summary>
		public String[] bgImages;
		/// <summary>배경 영상 리소스 URL 리스트</summary>
		public String[] bgVideos;
		/// <summary>참일 경우 스토어에서 업데이트를 진행하도록 유도해야 함.</summary>
		public Boolean needToBeUpdated;
		/// <summary>접속가능 여부.      needToBeUpdated가 true면 이 값이 true여도 접속 불가.      allowIPs에 접속한 IP와 일치하는 정보가 있으면 무시하고 접속 가능.</summary>
		public Boolean allow;
		/// <summary>접속 전 보여 줄 팝업 사이트</summary>
		public String popupUrl;
		/// <summary>접속 전 보여 줄 메시지</summary>
		public LocaleDto[] popupMessage;
		/// <summary>로그인 페이지 주소</summary>
		public String loginUrl;
		/// <summary>로그인 키</summary>
		public String loginKey;
		/// <summary>대기열 서버 주소</summary>
		public String queueServer;
		/// <summary>API 서버 주소 리스트</summary>
		public String[] apiServers;
		/// <summary>이벤트 서버(소켓 통신) 주소 리스트</summary>
		public String[] eventServers;
		/// <summary>
		/// VersionDto
		/// </summary>
		/// <param name="needToBeUpdated">참일 경우 스토어에서 업데이트를 진행하도록 유도해야 함.</param>
		/// <param name="allow">접속가능 여부.      needToBeUpdated가 true면 이 값이 true여도 접속 불가.      allowIPs에 접속한 IP와 일치하는 정보가 있으면 무시하고 접속 가능.</param>
		public VersionDto(Boolean needToBeUpdated, Boolean allow)
		{
			this.needToBeUpdated = needToBeUpdated;
			this.allow = allow;
		}
	}
}
