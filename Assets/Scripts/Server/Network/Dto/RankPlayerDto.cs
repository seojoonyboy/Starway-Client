using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// RankPlayerDto
	/// </summary>
	[Serializable]
	public class RankPlayerDto
	{
		/// <summary>플레이어 고유 번호</summary>
		public Int64 no;
		/// <summary>플레이어 닉네임</summary>
		public String name;
		/// <summary>프로필 종류      (일반 프로필, Son 프로필)</summary>
		public EquipKind profileKind;
		/// <summary>플레이어 프로필 코드</summary>
		public Int32 profile;
		/// <summary>랭킹</summary>
		public Int32 rank;
		/// <summary>스테이지 레벨</summary>
		public Int32 stage;
		/// <summary>도전 모드 레벨</summary>
		public Int32 challenge;
		/// <summary>
		/// RankPlayerDto
		/// </summary>
		/// <param name="no">플레이어 고유 번호</param>
		/// <param name="name">플레이어 닉네임</param>
		/// <param name="profileKind">프로필 종류      (일반 프로필, Son 프로필)</param>
		/// <param name="profile">플레이어 프로필 코드</param>
		/// <param name="rank">랭킹</param>
		/// <param name="stage">스테이지 레벨</param>
		/// <param name="challenge">도전 모드 레벨</param>
		public RankPlayerDto(Int64 no, String name, EquipKind profileKind, Int32 profile, Int32 rank, Int32 stage, Int32 challenge)
		{
			this.no = no;
			this.name = name;
			this.profileKind = profileKind;
			this.profile = profile;
			this.rank = rank;
			this.stage = stage;
			this.challenge = challenge;
		}
	}
}
