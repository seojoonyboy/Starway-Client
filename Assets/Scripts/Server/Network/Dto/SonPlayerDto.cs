using System;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network.Dto
{
	/// <summary>
	/// <para>Son플레이어 정보</para>
	/// </summary>
	[Serializable]
	public class SonPlayerDto
	{
		/// <summary>플레이어 UID</summary>
		public UInt32 uid;
		/// <summary>플레이어 이름(닉네임)</summary>
		public String name;
		/// <summary>언어</summary>
		public String locale;
		/// <summary>장착된 명함 코드</summary>
		public Int32 idCard;
		/// <summary>대표 화보 사진의 매거진 종류      (일반 프로필, Son 프로필)</summary>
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
		/// <summary>스테이지 연속 클리어 수</summary>
		public UInt32 stageContinuousClear;
		/// <summary>스테이지 진행 상황</summary>
		public StageDto[] stages;
		/// <summary>
		/// <para>Son플레이어 정보</para>
		/// </summary>
		/// <param name="uid">플레이어 UID</param>
		/// <param name="name">플레이어 이름(닉네임)</param>
		/// <param name="locale">언어</param>
		/// <param name="idCard">장착된 명함 코드</param>
		/// <param name="profileKind">대표 화보 사진의 매거진 종류      (일반 프로필, Son 프로필)</param>
		/// <param name="profile">장착된 프로필 이미지 코드</param>
		/// <param name="bestSonCards">베스트 Son카드</param>
		/// <param name="collectCount">보유한 카드 종류 수</param>
		/// <param name="collectSonCount">보유한 Son카드 종류 수</param>
		/// <param name="lobbyKind">로비 이미지 종류      (스테이지, 스페셜)</param>
		/// <param name="lobby">장착된 로비 이미지 코드</param>
		/// <param name="stageContinuousClear">스테이지 연속 클리어 수</param>
		/// <param name="stages">스테이지 진행 상황</param>
		public SonPlayerDto(UInt32 uid, String name, String locale, Int32 idCard, EquipKind profileKind, Int32 profile, SonCardDto[] bestSonCards, UInt32 collectCount, UInt32 collectSonCount, EquipKind lobbyKind, Int32 lobby, UInt32 stageContinuousClear, StageDto[] stages)
		{
			this.uid = uid;
			this.name = name;
			this.locale = locale;
			this.idCard = idCard;
			this.profileKind = profileKind;
			this.profile = profile;
			this.bestSonCards = bestSonCards;
			this.collectCount = collectCount;
			this.collectSonCount = collectSonCount;
			this.lobbyKind = lobbyKind;
			this.lobby = lobby;
			this.stageContinuousClear = stageContinuousClear;
			this.stages = stages;
		}
	}
}
