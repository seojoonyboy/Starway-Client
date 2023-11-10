using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// RhythmRankPlayerDto
	/// </summary>
	[Serializable]
	public class RhythmRankPlayerDto
	{
		/// <summary>플레이어 고유 번호</summary>
		public Int64 no;
		/// <summary>플레이어 닉네임</summary>
		public String name;
		/// <summary>스페셜 유저 여부</summary>
		public Boolean isSpecial;
		/// <summary>프로필 종류      (일반 프로필, Son 프로필)</summary>
		public EquipKind profileKind;
		/// <summary>플레이어 프로필 코드</summary>
		public Int32 profile;
		/// <summary>랭킹</summary>
		public Int32 rank;
		/// <summary>곡 클리어 등급</summary>
		public Int32 grade;
		/// <summary>점수</summary>
		public Int32 score;
		/// <summary>
		/// RhythmRankPlayerDto
		/// </summary>
		/// <param name="no">플레이어 고유 번호</param>
		/// <param name="name">플레이어 닉네임</param>
		/// <param name="isSpecial">스페셜 유저 여부</param>
		/// <param name="profileKind">프로필 종류      (일반 프로필, Son 프로필)</param>
		/// <param name="profile">플레이어 프로필 코드</param>
		/// <param name="rank">랭킹</param>
		/// <param name="grade">곡 클리어 등급</param>
		/// <param name="score">점수</param>
		public RhythmRankPlayerDto(Int64 no, String name, Boolean isSpecial, EquipKind profileKind, Int32 profile, Int32 rank, Int32 grade, Int32 score)
		{
			this.no = no;
			this.name = name;
			this.isSpecial = isSpecial;
			this.profileKind = profileKind;
			this.profile = profile;
			this.rank = rank;
			this.grade = grade;
			this.score = score;
		}
	}
}
