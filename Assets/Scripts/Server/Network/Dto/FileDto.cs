using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// FileDto
	/// </summary>
	[Serializable]
	public class FileDto
	{
		/// <summary>실제 이름</summary>
		public String name;
		/// <summary>파일 이름</summary>
		public String filename;
		/// <summary>파일 크기</summary>
		public long size;
		/// <summary>파일이 업로드 된 시각</summary>
		public String createdAt;
		/// <summary>
		/// FileDto
		/// </summary>
		/// <param name="filename">파일 이름</param>
		/// <param name="createdAt">파일이 업로드 된 시각</param>
		public FileDto(String filename, String createdAt)
		{
			this.filename = filename;
			this.createdAt = createdAt;
		}
	}
}
