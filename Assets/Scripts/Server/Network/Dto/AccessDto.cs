using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// AccessDto
	/// </summary>
	[Serializable]
	public class AccessDto
	{
		/// <summary>공지사항 페이지</summary>
		public String notice;
		/// <summary>Customer Service 페이지</summary>
		public String cs;
		/// <summary>이용약관 페이지</summary>
		public String terms;
		/// <summary>이용약관 페이지 버전</summary>
		public UInt16 termsVersion;
		/// <summary>내부 allow 체크를 무시할 IP 리스트.</summary>
		public String[] allowIPs;
		/// <summary>IP 주소를 체크할 URL. 해당 URL에 접속할 수 없을 경우 무시</summary>
		public string ipCheckUrl;
		/// <summary>버전 별 서버 정보</summary>
		public VersionDto[] versions;
		/// <summary>
		/// AccessDto
		/// </summary>
		/// <param name="allowIPs">내부 allow 체크를 무시할 IP 리스트.</param>
		/// <param name="versions">버전 별 서버 정보</param>
		public AccessDto(String[] allowIPs, VersionDto[] versions)
		{
			this.allowIPs = allowIPs;
			this.versions = versions;
		}
	}
}
