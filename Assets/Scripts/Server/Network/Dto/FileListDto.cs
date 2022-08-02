using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// FileListDto
	/// </summary>
	[Serializable]
	public class FileListDto
	{
		/// <summary>파일 정보 리스트</summary>
		public FileDto[] files;
		/// <summary>
		/// FileListDto
		/// </summary>
		/// <param name="files">파일 정보 리스트</param>
		public FileListDto(FileDto[] files)
		{
			this.files = files;
		}
	}
}
