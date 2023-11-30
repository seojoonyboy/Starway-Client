using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>조회 결과</para>
	/// </summary>
	[Serializable]
	public class SonPlayerShortDto
	{
		/// <summary>플레이어 UID</summary>
		public UInt32 uid;
		/// <summary>플레이어 이름(닉네임)</summary>
		public String name;
		/// <summary>플레이어 스테이지 레벨</summary>
		public Int32 stageLevel;
		/// <summary>플레이어 챌린지 레벨</summary>
		public Int32 challengeLevel;
		/// <summary>가장 많이 플레이한 리듬 곡 앨범</summary>
		public Int32 bestAlbum;
		/// <summary>장착된 명함 코드</summary>
		public Int32 idCard;
		/// <summary>프로필 종류      (일반 프로필, Son 프로필)</summary>
		public EquipKind profileKind;
		/// <summary>장착된 프로필 이미지 코드</summary>
		public Int32 profile;
		/// <summary>베스트 Son카드</summary>
		public SonCardDto[] bestSonCards;
		/// <summary>보유한 카드 종류 수</summary>
		public UInt32 collectCount;
		/// <summary>보유한 Son카드 종류 수</summary>
		public UInt32 collectSonCount;
		/// <summary>로비 이미지 종류      (스테이지, 스페셜)</summary>
		public EquipKind lobbyKind;
		/// <summary>장착된 로비 이미지 코드</summary>
		public Int32 lobby;
		/// <summary>
		/// <para>조회 결과</para>
		/// </summary>
		/// <param name="uid">플레이어 UID</param>
		/// <param name="name">플레이어 이름(닉네임)</param>
		/// <param name="stageLevel">플레이어 스테이지 레벨</param>
		/// <param name="challengeLevel">플레이어 챌린지 레벨</param>
		/// <param name="bestAlbum">가장 많이 플레이한 리듬 곡 앨범</param>
		/// <param name="idCard">장착된 명함 코드</param>
		/// <param name="profileKind">프로필 종류      (일반 프로필, Son 프로필)</param>
		/// <param name="profile">장착된 프로필 이미지 코드</param>
		/// <param name="bestSonCards">베스트 Son카드</param>
		/// <param name="collectCount">보유한 카드 종류 수</param>
		/// <param name="collectSonCount">보유한 Son카드 종류 수</param>
		/// <param name="lobbyKind">로비 이미지 종류      (스테이지, 스페셜)</param>
		/// <param name="lobby">장착된 로비 이미지 코드</param>
		public SonPlayerShortDto(UInt32 uid, String name, Int32 stageLevel, Int32 challengeLevel, Int32 bestAlbum, Int32 idCard, EquipKind profileKind, Int32 profile, SonCardDto[] bestSonCards, UInt32 collectCount, UInt32 collectSonCount, EquipKind lobbyKind, Int32 lobby)
		{
			this.uid = uid;
			this.name = name;
			this.stageLevel = stageLevel;
			this.challengeLevel = challengeLevel;
			this.bestAlbum = bestAlbum;
			this.idCard = idCard;
			this.profileKind = profileKind;
			this.profile = profile;
			this.bestSonCards = bestSonCards;
			this.collectCount = collectCount;
			this.collectSonCount = collectSonCount;
			this.lobbyKind = lobbyKind;
			this.lobby = lobby;
		}
	}
}
