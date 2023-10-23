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
		/// <summary>프로필 종류      (일반 프로필, Son 프로필)</summary>
		public EquipKind profileKind;
		/// <summary>장착된 프로필 이미지 코드</summary>
		public Int32 profile;
		/// <summary>베스트 Son카드</summary>
		public SonCardDto[] bestSonCards;
		/// <summary>일반 모드 카드 덱에 장착된 카드 종류      (일반 카드, Son 카드)</summary>
		public EquipKind normalModeCardKind;
		/// <summary>일반 모드 카드</summary>
		public CodeIndexDto[] normalModeCard;
		/// <summary>스코어 모드 카드 덱에 장착된 카드 종류      (일반 카드, Son 카드)</summary>
		public EquipKind scoreModeCardKind;
		/// <summary>스코어 모드 카드</summary>
		public CodeIndexDto[] scoreModeCard;
		/// <summary>리듬 모드 카드 덱에 장착된 카드 종류      (일반 카드, Son 카드)</summary>
		public EquipKind rhythmModeCardKind;
		/// <summary>리듬 모드 카드</summary>
		public CodeIndexDto[] rhythmModeCard;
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
		/// <summary>스테이지 진행 상황</summary>
		public StageScoreDto[] stageScores;
		/// <summary>
		/// <para>Son플레이어 정보</para>
		/// </summary>
		/// <param name="uid">플레이어 UID</param>
		/// <param name="name">플레이어 이름(닉네임)</param>
		/// <param name="locale">언어</param>
		/// <param name="idCard">장착된 명함 코드</param>
		/// <param name="profileKind">프로필 종류      (일반 프로필, Son 프로필)</param>
		/// <param name="profile">장착된 프로필 이미지 코드</param>
		/// <param name="bestSonCards">베스트 Son카드</param>
		/// <param name="normalModeCardKind">일반 모드 카드 덱에 장착된 카드 종류      (일반 카드, Son 카드)</param>
		/// <param name="normalModeCard">일반 모드 카드</param>
		/// <param name="scoreModeCardKind">스코어 모드 카드 덱에 장착된 카드 종류      (일반 카드, Son 카드)</param>
		/// <param name="scoreModeCard">스코어 모드 카드</param>
		/// <param name="rhythmModeCardKind">리듬 모드 카드 덱에 장착된 카드 종류      (일반 카드, Son 카드)</param>
		/// <param name="rhythmModeCard">리듬 모드 카드</param>
		/// <param name="collectCount">보유한 카드 종류 수</param>
		/// <param name="collectSonCount">보유한 Son카드 종류 수</param>
		/// <param name="lobbyKind">로비 이미지 종류      (스테이지, 스페셜)</param>
		/// <param name="lobby">장착된 로비 이미지 코드</param>
		/// <param name="stageContinuousClear">스테이지 연속 클리어 수</param>
		/// <param name="stages">스테이지 진행 상황</param>
		/// <param name="stageScores">스테이지 진행 상황</param>
		public SonPlayerDto(UInt32 uid, String name, String locale, Int32 idCard, EquipKind profileKind, Int32 profile, SonCardDto[] bestSonCards, EquipKind normalModeCardKind, CodeIndexDto[] normalModeCard, EquipKind scoreModeCardKind, CodeIndexDto[] scoreModeCard, EquipKind rhythmModeCardKind, CodeIndexDto[] rhythmModeCard, UInt32 collectCount, UInt32 collectSonCount, EquipKind lobbyKind, Int32 lobby, UInt32 stageContinuousClear, StageDto[] stages, StageScoreDto[] stageScores)
		{
			this.uid = uid;
			this.name = name;
			this.locale = locale;
			this.idCard = idCard;
			this.profileKind = profileKind;
			this.profile = profile;
			this.bestSonCards = bestSonCards;
			this.normalModeCardKind = normalModeCardKind;
			this.normalModeCard = normalModeCard;
			this.scoreModeCardKind = scoreModeCardKind;
			this.scoreModeCard = scoreModeCard;
			this.rhythmModeCardKind = rhythmModeCardKind;
			this.rhythmModeCard = rhythmModeCard;
			this.collectCount = collectCount;
			this.collectSonCount = collectSonCount;
			this.lobbyKind = lobbyKind;
			this.lobby = lobby;
			this.stageContinuousClear = stageContinuousClear;
			this.stages = stages;
			this.stageScores = stageScores;
		}
	}
}
