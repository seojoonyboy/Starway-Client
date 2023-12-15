using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using UnityEngine;
using UnityEngine.UI;

using Artistar.Puzzle.Core;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Foundation;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using Snowballs.Client.View.Puzzle;

using Newtonsoft.Json.Linq;
using Snowballs.Client.Controller;
using TMPro;
using UnityEngine.UI.Extensions;
using EnhancedUI.EnhancedScroller;
using DG.Tweening;

namespace Snowballs.Client.Scene
{
    public class PuzzleLobbyScene : Scene
    {
        public enum ViewState
        {
            ClickPuzzle,
            ClickScore,
        }

        public static PuzzleLobbyScene.ViewState puzzleForcedState = ViewState.ClickPuzzle;
        
        [SerializeField] private PuzzleLobbyResolutionController resolutionController;

        [SerializeField] private RoundPortraitView portraitView;

        [SerializeField] private RawImage lobbyBackground;

        [SerializeField] private InfiniteBoxKeyEffect infiniteBoxKey;
        public InfiniteBoxKeyEffect InfiniteBoxKey => this.infiniteBoxKey;
        

        [SerializeField] private GameObject box;

        [SerializeField] private PuzzleLobbyView lobbyView;

        public GameObject keyEnd => this.box;

        public static PuzzleLobbyScene instance = null;

        public static bool lobbySceneGoldEffect = false;

        
        //[SerializeField] private GameObject BeforeStart;

        [Header("노멀모드")]
        public NormalMode normalMode;



        [Header("스코어모드")]
        public ScoreMode scoreMode;
        

        public Sprite[] rankImage;        
        public Image rank_img;


        public enum STATE
        {
            None = 0,
            ResizingCanvas = 1, //runtime 캔버스 해상도 대응
            ResizingCanvasFinished = 2, //해상도 대응 완료
            UpdatePlayerInfo = 3, //플레이어 정보 업데이트
            CheckStageModeChangeEvent = 4,
            DateCheck = 5, //날짜가 바뀌었는지 확인
            UpdateStageButton = 6,
            AckCheck = 7, //미획득 보상 처리
            CheckTutorialVideo = 8, //튜토리얼 영상 체크
            Done = 9, //모든 처리 완료
        }

        void Awake()
        {
            instance = this;

            SceneController.SetSceneInstance(this);

            this.StateChange(STATE.ResizingCanvas);
            Application.targetFrameRate = 60;
        }


        // Start is called before the first frame update
        void Start()
        {
            PuzzleLobbyView lobbyView = mainSceneView as PuzzleLobbyView;

            GameScene.Instance.sceneCam.clearFlags = CameraClearFlags.Depth;

            GameScene.Instance.GoodsView.gameObject.SetActive(true);
            this.BindMainViewEvents();

            BroadcastTunnel<string, int>.Add("Snowballs.Client.OpenScoreMode", this.OpenScoreModeEvent);
            BroadcastTunnel<string, int>.Add("Snowballs.Client.RefreshStarBox", this.RefreshStarBox);

            this.AddNotify();


            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                case CommonProcessController.IKONINFO:
                    LanguageRank(GameStorage.UserAccountLanguage);
                    break;
            }

            //test code
            // ShowStarGainEffect(3);
            //end test code
        }

        private void OpenScoreModeEvent(int obj)
        {
            PuzzleLobbyView puzzleLobbyView = this.mainSceneView as PuzzleLobbyView;
            puzzleLobbyView.OnPuzzleMode(true);
        }

        private void RefreshStarBox(int obj)
        {
            normalMode.RefreshStarBoxButton(this.GetStarBoxParam());
            normalMode.OnRefreshUnlimited();
        }


        private void OnDisable()
        {
            this.RemoveMainViewEvents();
            
            BroadcastTunnel<string, int>.Remove("Snowballs.Client.OpenScoreMode", this.OpenScoreModeEvent);
            BroadcastTunnel<string, int>.Remove("Snowballs.Client.RefreshStarBox", this.RefreshStarBox);
        }

        private void BindMainViewEvents()
        {
            this.mainSceneView.BindEvent(LobbyView.EVENT.ProfileBtnClicked, this.OnProfileBtnClicked);
            this.mainSceneView.BindEvent(PuzzleLobbyView.EVENT.RankingBtnClicked, this.OnRankingBtnClicked);
            this.mainSceneView.BindEvent(PuzzleLobbyView.EVENT.ScoreModeStartBtnClicked, this.OnScoreModeStartBtnClicked);
            this.mainSceneView.BindEvent(PuzzleLobbyView.EVENT.StarBoxBtnClicked, this.OnStarBoxBtnClicked);
        }

        private void RemoveMainViewEvents()
        {
            this.mainSceneView.RemoveEvent(LobbyView.EVENT.ProfileBtnClicked);
            this.mainSceneView.RemoveEvent(PuzzleLobbyView.EVENT.RankingBtnClicked);
            this.mainSceneView.RemoveEvent(PuzzleLobbyView.EVENT.ScoreModeStartBtnClicked);
            this.mainSceneView.RemoveEvent(PuzzleLobbyView.EVENT.StarBoxBtnClicked);
        }

        //노멀모드, 스코어 모드별 랭킹팝업
        private void OnRankingBtnClicked(int arg1, object arg2)
        {

            if(lobbyView.isScoeMode)
            {
                //SeasonDetailRankingView.Param rankingViewParam = new SeasonDetailRankingView.Param();
                //rankingViewParam.scoreModeInfoCode = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
                //rankingViewParam.detailPopup = this;
                //rankingView.InitScroller(rankingViewParam);

                var networkManager2 = GameScene.Instance.NetworkManager;
                CodeDto dto = new CodeDto(GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code);
                RequestDto<CodeDto> requestDto =
                   new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                LoadingIndicator.Show();
                networkManager2.GetScoreRank100(requestDto, (response) =>
                {
                    LoadingIndicator.Hide();
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        GameStorage.ScoreModeStorage.SeasonRank100 = response.data;
                        SeasonRankingPopup.Param p = new SeasonRankingPopup.Param();
                        p.scoreModeInfoCode = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
                        Popup.Load("Ranking/SeasonRankingPopup", p, (popup, result) => { });

                    }
                });       
            }
            else
            {
                LoadingIndicator.Show();
                GameRank.GetRank100((rankDto) =>
                {
                    LoadingIndicator.Hide();

                    if (rankDto != null && (ResponseCode)rankDto.code == ResponseCode.OK)
                    {
                        RankingPopup.Params p = new RankingPopup.Params();
                        p.Code = 71;
                        p.rankDto = rankDto.data;
                        Popup.Load("Ranking/RankingPopup", p, (popup, result) => { });
                    }
                });
            }            
            //랭킹
        }


        private void AddNotify()
        {
            BroadcastTunnel<string, bool>.Add("com.snowballs.SWAT.player.ConsumeItem", this.ResourceChanged);
            BroadcastTunnel<string, int>.Add("com.snowballs.SWAT.ProfileChanged", this.OnProfileChanged);
        }

        private void OnProfileChanged(int profileCode)
        {
            this.ProfileInit();
        }


        // ������ ���� �ʱ�ȭ
        private void ProfileInit()
        {
            GameStorage.Instance.OpenSubStorage(new ProfileStorage());
            GameStorage.Instance.OpenSubStorage(new ProfileSonStorage());
            GameStorage.Instance.OpenSubStorage(new IDCardInfoStorage());

            RoundPortraitView.Params portraitViewParams = new RoundPortraitView.Params();

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();

            int equipedProfile = playerStorage.EquipedProfile;

            PuzzleLobbyView lobbyView = this.mainSceneView as PuzzleLobbyView;
            portraitViewParams.onClickCallback = () => { lobbyView.OnProfileBtn(); };

            if (equipedProfile != 0)
            {
                var profileImagePath = profileStorage.GetProfileImagePath(equipedProfile);
                WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                    WWWFile.TYPE.Bytes, String.Empty, profileImagePath);
                TextureController.GetTexture(downloadPath, true, (boolRes, texture) =>
                {
                    portraitViewParams.mainImage = texture;
                    portraitView.Refresh(portraitViewParams);
                });
            }
            else
            {
                portraitViewParams.mainImage = null;
                portraitView.Refresh(portraitViewParams);
            }

        }

        private void StateChange(STATE to)
        {
            this.SetState(to);
            PuzzleLobbyView lobbyView = (PuzzleLobbyView)this.mainSceneView;
            switch (to)
            {
                case STATE.ResizingCanvas:
                    //lobbyView.HideUI();

                    GameScene.Instance.LockBackButton();
                    resolutionController.Open((() => { this.StateChange(STATE.ResizingCanvasFinished); }));

                    //if (Screen.height > 2700)
                    //{
                    //    this.BeforeStart.GetComponent<RectTransform>().sizeDelta =
                    //        new Vector2(this.BeforeStart.GetComponent<RectTransform>().sizeDelta.x, -1000);
                    //}

               
                    break;

                case STATE.ResizingCanvasFinished:
                    this.InitStartButton(lobbyView);
                    //일반 모드                    
                    normalMode.BeforeStartDate();
                    normalMode.RefreshStarBoxButton(this.GetStarBoxParam());

                    //일반 모드
                    // 스코어 모드
                    //scoreMode.SetSeasconInit();
                    
                    //scoreMode.SetRewardButton(GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code);
                    //scoreMode.InitLocales(GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code);
                    //scoreMode.SetStageData(GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code);                    
                    // 스코어 모드
                    lobbyView.OnPuzzleMode(puzzleForcedState == ViewState.ClickScore);
                    this.ProfileInit();
                    scoreMode.SetSeasonData(() =>
                    {
                        this.StateChange(STATE.UpdatePlayerInfo);
                    });

                    //   this.StateChange(STATE.UpdatePlayerInfo);
                    break;

                case STATE.UpdatePlayerInfo:
                    lobbyView.Refresh();

                    //this.SetSideMenus();

                    GameStorage.ScoreModeStorage.InitImageSetDataDict();

                    if (GameStorage.PlayerStorage.StageClearGetStar)
                    {
                        ShowStarGainEffect(1, 3);
                        GameStorage.PlayerStorage.StageClearGetStar = false;
                    }

                    this.StateChange(STATE.AckCheck);

                    break;

                case STATE.CheckStageModeChangeEvent:
                    //this.PeekStageModeChangeEvents();
                    break;

                case STATE.DateCheck:
                    this.StateChange(STATE.UpdateStageButton);
                    break;

                case STATE.UpdateStageButton:
                    this.InitStartButton(lobbyView);
                    this.StateChange(STATE.Done);
                    break;

                case STATE.AckCheck:
                    this.RequestUnreceivedRewards();
                    break;

                case STATE.CheckTutorialVideo:
                    this.StateChange(STATE.Done);
                    break;

                case STATE.Done:
                    LoadingIndicator.Hide();

                    if (!this.IsLocalPushAvailable())
                    {
                        GameScene.Instance.HeartAutoCharger.CancelAllNotifications();
                    }

                    //lobbyView.ShowUI();

                    if (SceneController.previousSceneId == SceneController.Scene.Login)
                    {
                        CommonProcessController.PlayVoice(AudioController.VoiceBundle.FirstLobby);
                    }

                    PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

                    GameScene.Instance.UnLockBackButton();


                    lobbySceneGoldEffect =
                        SceneController.previousSceneId == SceneController.Scene.InGame ? false : true;
                    //GoodsView ����
                    this.ResourceChanged();

                    GameScene.Instance.GoodsView.gameObject.SetActive(true);

                    if (GameStorage.PlayerStorage.StageClearHeartCount > 0)
                        StartCoroutine(ShowHeartIngameGainEffect());

                    if (GameStorage.PlayerStorage.StageClearGoldCount > 0)
                    {
                        StartCoroutine(ShowCoinEffect());
                    }

                    if (GameStorage.PlayerStorage.StageClearGoldCount > 0 && box.activeSelf)
                    {
                        StartCoroutine(InfiniteKey());
                    }


                    GameScene.Instance.HeartAutoCharger.CheckCondition();
                    GameScene.Instance.CloverAutoCharger.CheckCondition();
                    GameScene.Instance.RhythmTicketAutoCharger.CheckCondition();

                    if (SceneController.previousSceneId == SceneController.Scene.InGame)
                    {
                        if (InGameController.isScoreModeSelected)
                        {
                            lobbyView.OnScoreModeBtn();
                        }
                    }

                    var visiblePopupStoreList = GameStorage.PopupStoreStorage.GetVisiblePuzzleLobbyPopupStoreList();
                    SBDebug.Log("GetVisiblePuzzleLobbyPopupStoreList 검사합니다.");
                    
                    if (visiblePopupStoreList != null && visiblePopupStoreList.Count > 0)
                    {
                        PopupStorePopup.Params popupParams = new PopupStorePopup.Params();
                        popupParams.packageDisplayList = visiblePopupStoreList;
                        popupParams.isAutoOpened = true;
                        
                        Popup.Load("Store/PopupStore/PopupStorePopup", popupParams, (popup, result) =>
                        {
                            GameStorage.PopupStoreStorage.ResetVisiblePopupStoreInPuzzleLobby();
                        });
                    }

                    lobbySceneGoldEffect = true;
                    CommonProcessController.PlayVoice(AudioController.VoiceBundle.EntryPuzzleMode);
                    break;
            }
        }


        private bool IsLocalPushAvailable()
        {
            try
            {
                int pushOnOffConfigCode = 12;
                return SBDataSheet.Instance.GameConfig[pushOnOffConfigCode].booleanValue;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private void ResourceChanged(bool isReload = true)
        {
            GameScene.Instance.RefreshGoodsView();
        }


        IEnumerator InfiniteKey()
        {
            yield return new WaitForSeconds(1.0f);

            infiniteBoxKey.ShowEffect(
                normalMode.gameStart.transform.position,
                box.transform.position);
        }

        //��Ʈ ȹ�� ����Ʈ
        IEnumerator ShowHeartIngameGainEffect()
        {
            yield return new WaitForSeconds(0.8f);
            while (true)
            {
                if (!PopupRoot.Instance.IsPopupExist())
                {
                    break;
                }

                yield return new WaitForSeconds(0.2f);
            }

            int amount = GameStorage.PlayerStorage.StageClearHeartCount;
            if (amount <= 0) yield break;

            string countString = string.Format("+{0}", amount);

            // GameScene.Instance.GoodsView.ShowGetHeart(countString);

            Transform from = GameScene.Instance.GoodsView.NormalButtonPos;
            Transform to = GameScene.Instance.GoodsView.HeartIconPos;

            SBDebug.Log("QQQ 01 PlayerStorage.Heart : " + GameStorage.PlayerStorage.Heart);
            GoodsEffects goodsEffects = GameScene.Instance.GoodsEffects;

            goodsEffects.GoodsAnimate(
                1,
                TailEffectType.Heart,
                2.0f,
                from,
                to,
                () => { GameStorage.PlayerStorage.StageClearHeartCount = 0; });
        }

        /// <param name="waitBeforeStart">시작 전 대기 시간</param>
        /// <param name="amount">Effect 갯수</param>
        /// <param name="onFinished">Effect 완료 콜백</param>
        /// <returns></returns>
        public void ShowStarGainEffect(float waitBeforeStart, int amount = 3, Action onFinished = null)
        {
            if(!SBDataSheet.Instance.GameConfig[30].booleanValue) return;
            
            CoroutineTaskManager.AddTask(ShowStarGainEffect(waitBeforeStart, amount, onFinished));
            
            IEnumerator ShowStarGainEffect(float waitBeforeStart, int amount = 3, Action onFinished = null)
            {
                yield return new WaitForSeconds(waitBeforeStart);
            
                PuzzleLobbyView puzzleLobbyView = this.mainSceneView as PuzzleLobbyView;

                if (puzzleLobbyView == null)
                {
                    onFinished?.Invoke();
                    yield break;
                }
                var startPos = normalMode.gameStart.transform;
                var endPos = puzzleLobbyView.starBoxTailTargetObj.transform;
            
                GoodsEffects.instance.GoodsAnimate(
                    amount, 
                    TailEffectType.StarGet, 
                    1.0f, 
                    startPos, 
                    endPos, 
                    onFinished
                );
            }
        }

        // ��� ȹ�� ����Ʈ
        IEnumerator ShowCoinEffect()
        {
            yield return new WaitForSeconds(1.0f);
            while (true)
            {
                if (!PopupRoot.Instance.IsPopupExist())
                {
                    break;
                }

                yield return new WaitForSeconds(0.2f);
            }

            string countString =
                string.Format("+{0}", GameStorage.PlayerStorage.StageClearGoldCount.ConvertCommaString());

            GameScene.Instance.GoodsView.ShowGetGold(countString);

            int count = GameStorage.PlayerStorage.StageClearGoldCount / 100;

            if (GameStorage.PlayerStorage.StageClearGoldCount < 1000 &&
                GameStorage.PlayerStorage.StageClearGoldCount > 0)
            {
                count = 5;
            }
            else if (GameStorage.PlayerStorage.StageClearGoldCount < 10000 &&
                     GameStorage.PlayerStorage.StageClearGoldCount > 1000)
            {
                count = 10;
            }

            GameScene.Instance.GoodsEffects.GoodsAnimate(
                count,
                TailEffectType.Gold,
                2.0f,
                GameScene.Instance.GoodsView.NormalButtonPos,
                GameScene.Instance.GoodsView.GoldIconPos,
                () => { GameStorage.PlayerStorage.StageClearGoldCount = 0; }
            );
            GameStorage.PlayerStorage.StageClearGoldCount = 0;
        }
                            
        private void InitStartButton(PuzzleLobbyView lobbyView)
        {
            PlayerStorage.LoadNextPlayInfoResult nextPlayInfo = null;
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

            //playerDto.stages = 스테이지 현재 진행 상황
            //[타이틀 -> 로비]로 진입한 상황이라면 현재 진행 상황으로 세팅한다!
            //[인게임 -> 로비]로 진입한 상황이라면 다음 스테이지를 찾는다!
            if (SceneController.previousSceneId == SceneController.Scene.InGame)
            {
                //[인게임 -> 로비]로 돌아온 상황
                //클리어를 하고 돌아온 경우 다음 스테이지를 찾아 세팅한다.
                //클리어가 아닌 경우 현재 스테이지를 찾아 세팅한다.
                if (playerStorage.prevIngameResult != null)
                {
                    if (playerStorage.newStageInfo != null)
                    {
                        //if (playerStorage.newStageInfo.mode == StageMode.INFINITE)
                        //{
                        //    playerStorage.OpenInfiniteModeOpenPopup();
                        //}
                        //else if (playerStorage.newStageInfo.mode == StageMode.CHALLENGE)
                        //{
                        //    playerStorage.OpenChallengeModeOpenPopup();
                        //}

                        nextPlayInfo = new PlayerStorage.LoadNextPlayInfoResult(
                            playerStorage.newStageInfo.mode,
                            playerStorage.newStageInfo.level
                        );
                    }
                }
                //로비로 중간에 빠져나간 경우
                else
                {
                    nextPlayInfo = playerStorage.LoadNextPlayInfo();
                }
            }
            else
            {
                //[타이틀 -> 로비]로 진입한 상황
                nextPlayInfo = playerStorage.LoadNextPlayInfo();
            }

            normalMode._nextPlayInfo = nextPlayInfo;

            LobbyStageButtonView.Params buttonParam = new LobbyStageButtonView.Params();
            buttonParam.stageLevel = normalMode._nextPlayInfo.stageLevel;
            buttonParam.stageMode = normalMode._nextPlayInfo.stageMode;


            if (normalMode._nextPlayInfo.stageMode == StageMode.INFINITE)
            {
                playerStorage.OpenInfiniteModeOpenPopup();
            }
            else if (normalMode._nextPlayInfo.stageMode == StageMode.CHALLENGE)
            {
                playerStorage.OpenChallengeModeOpenPopup();
            }


            if (normalMode._nextPlayInfo.stageMode == StageMode.NORMAL)
            {
                buttonParam.stageDifficult =
                    SBDataSheet.Instance.StageInfo[normalMode._nextPlayInfo.stageLevel].StageDifficult;
            }

            if (nextPlayInfo.stageMode == StageMode.INFINITE)
            {
                lobbyView.infiniteModeButtonView
                    .UpdateGauge(playerStorage.InfiniteModeTicket);
            }

            playerStorage.prevIngameResult = null;
            playerStorage.newStageInfo = null;

         //   this.StateChange(STATE.AckCheck);
        }

        private Coroutine _requestUnReceivedRewardsCoroutine;

        public void RequestUnreceivedRewards()
        {
            if (this._requestUnReceivedRewardsCoroutine != null)
                CoroutineTaskManager.RemoveTask(this._requestUnReceivedRewardsCoroutine);
            this._requestUnReceivedRewardsCoroutine = CoroutineTaskManager.AddTask(Task());

            IEnumerator Task()
            {
                yield return RequestUnreceivedStageRewardTask();
                yield return RequestUnreceivedDailyRewards();
                yield return RequestUnreceivedPassRewards();
                yield return RequestUnreceivedADRewards();
                yield return RequestUnreceivedCardGachaRewards();

                // 사용가능 한 부분이지만 QA가 필요한 부분이라 일단 주석.
                /*
                yield return RequestUnreceivedEtcRewards();
                */
                this.StateChange(STATE.CheckTutorialVideo);
            }

            IEnumerator RequestUnreceivedStageRewardTask()
            {
                if (GameScene.unreceivedStageReward == null) yield break;

                //deep copy queue
                List<InvokeDto> copiedList = new List<InvokeDto>(GameScene.unreceivedStageReward);

                foreach (var invokeDto in copiedList)
                {
                    bool isFinished = false;
                    SBDebug.Log("[INVOKE] Dequeue unreceivedStageReward : " + invokeDto.value);

                    HistoryDto dto = new HistoryDto("StageRewardInfo", invokeDto.value);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    GameHistory.Ack(historyRequestDto, (ackResponse) =>
                    {
                        if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            SBDebug.Log("[INVOKE] RequestUnreceivedStageRewardTask finished : " + invokeDto.value);

                            GameHistory.Check(historyRequestDto, responseDto =>
                            {
                                if (responseDto != null && ((ResponseCode)responseDto.code == ResponseCode.OK))
                                {
                                    var targetItem =
                                        GameScene.unreceivedStageReward.Find(x => x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedStageReward.Remove(targetItem);

                                    GameStorage.ItemStorage.GetReward(responseDto.data);
                                    isFinished = true;

                                    SBDebug.Log("<color=red>[INVOKE] �ΰ��� �̼��� ���� ���� �Ϸ�</color>");
                                }
                                else
                                {
                                    isFinished = true;
                                }
                            });
                        }
                        else
                        {
                            isFinished = true;
                        }
                    });

                    yield return new WaitUntil(() => isFinished);
                }
            }

            IEnumerator RequestUnreceivedDailyRewards()
            {
                if (GameScene.unreceivedDailyBonusReward == null) yield break;

                //deep copy queue
                List<InvokeDto> copiedList = new List<InvokeDto>(GameScene.unreceivedDailyBonusReward);

                foreach (var invokeDto in copiedList)
                {
                    bool isFinished = false;
                    SBDebug.Log("[INVOKE] Dequeue unreceivedDailyReward : " + invokeDto.value);

                    HistoryDto dto = new HistoryDto("DailyBonusInfo", invokeDto.value);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    GameHistory.Ack(historyRequestDto, (ackResponse) =>
                    {
                        if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            SBDebug.Log("[INVOKE] RequestUnreceivedDailyRewards finished : " + invokeDto.value);

                            GameHistory.Check(historyRequestDto, responseDto =>
                            {
                                if (responseDto != null && ((ResponseCode)responseDto.code == ResponseCode.OK))
                                {
                                    var targetItem =
                                        GameScene.unreceivedDailyBonusReward.Find(x => x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedDailyBonusReward.Remove(targetItem);

                                    GameStorage.ItemStorage.GetReward(responseDto.data);
                                    isFinished = true;

                                    SBDebug.Log("<color=red>[INVOKE] 인게임 미수령 보상 수령 완료</color>");
                                }
                                else
                                {
                                    isFinished = true;
                                }
                            });
                        }
                        else
                        {
                            isFinished = true;
                        }
                    });

                    yield return new WaitUntil(() => isFinished);
                }
            }

            IEnumerator RequestUnreceivedPassRewards()
            {
                if (GameScene.unreceivedPassReward == null) yield break;

                //deep copy queue
                List<InvokeDto> copiedList = new List<InvokeDto>(GameScene.unreceivedPassReward);

                foreach (var invokeDto in copiedList)
                {
                    bool isFinished = false;
                    SBDebug.Log("[INVOKE] Dequeue unreceivedPassReward : " + invokeDto.value);

                    HistoryDto dto = new HistoryDto("PassInfo", invokeDto.value);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    GameHistory.Ack(historyRequestDto, (ackResponse) =>
                    {
                        if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            SBDebug.Log("[INVOKE] RequestUnreceivedPassRewards finished : " + invokeDto.value);

                            GameHistory.Check(historyRequestDto, responseDto =>
                            {
                                if (responseDto != null && ((ResponseCode)responseDto.code == ResponseCode.OK))
                                {
                                    var targetItem =
                                        GameScene.unreceivedPassReward.Find(x => x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedPassReward.Remove(targetItem);

                                    GameStorage.ItemStorage.GetReward(responseDto.data);
                                    isFinished = true;

                                    SBDebug.Log("<color=red>[INVOKE] 일일출석 미수령 보상 수령 완료</color>");
                                }
                                else
                                {
                                    isFinished = true;
                                }
                            });
                        }
                        else
                        {
                            isFinished = true;
                        }
                    });

                    yield return new WaitUntil(() => isFinished);
                }
            }

            IEnumerator RequestUnreceivedADRewards()
            {
                if (GameScene.unreceivedADReward == null) yield break;

                //deep copy queue
                List<InvokeDto> copiedList = new List<InvokeDto>(GameScene.unreceivedADReward);

                foreach (var invokeDto in copiedList)
                {
                    bool isFinished = false;
                    SBDebug.Log("[INVOKE] Dequeue unreceivedADReward : " + invokeDto.value);

                    HistoryDto dto = new HistoryDto("Advertisement", invokeDto.value);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    GameHistory.Ack(historyRequestDto, (ackResponse) =>
                    {
                        if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            SBDebug.Log("[INVOKE] RequestUnreceivedADRewardTask finished : " + invokeDto.value);

                            GameHistory.Check(historyRequestDto, responseDto =>
                            {
                                if (responseDto != null && ((ResponseCode)responseDto.code == ResponseCode.OK))
                                {
                                    var targetItem = GameScene.unreceivedADReward.Find(x => x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedADReward.Remove(targetItem);

                                    GameStorage.ItemStorage.GetReward(responseDto.data);
                                    isFinished = true;

                                    SBDebug.Log("<color=red>[INVOKE] 패스 미수령 보상 수령 완료</color>");
                                }
                                else
                                {
                                    isFinished = true;
                                }
                            });
                        }
                        else
                        {
                            isFinished = true;
                        }
                    });

                    yield return new WaitUntil(() => isFinished);
                }
            }

            IEnumerator RequestUnreceivedCardGachaRewards()
            {
                if (GameScene.unreceivedCardGachaReward == null) yield break;

                //deep copy queue
                List<InvokeDto> copiedList = new List<InvokeDto>(GameScene.unreceivedCardGachaReward);

                foreach (var invokeDto in copiedList)
                {
                    bool isFinished = false;
                    SBDebug.Log("[INVOKE] Dequeue unreceivedCardGachaReward : " + invokeDto.value);

                    HistoryDto dto = new HistoryDto("CardGachaSon", invokeDto.value);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    GameHistory.Ack(historyRequestDto, (ackResponse) =>
                    {
                        if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            SBDebug.Log("[INVOKE] RequestUnreceivedCardGachaRewardTask finished : " + invokeDto.value);

                            GameHistory.Check(historyRequestDto, responseDto =>
                            {
                                if (responseDto != null && ((ResponseCode)responseDto.code == ResponseCode.OK))
                                {
                                    var targetItem =
                                        GameScene.unreceivedCardGachaReward.Find(x => x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedCardGachaReward.Remove(targetItem);

                                    SBDebug.Log("<color=red>[INVOKE] 인게임 미수령 보상 수령 완료</color>");

                                    isFinished = true;
                                }
                                else
                                {
                                    isFinished = true;
                                }
                            });
                        }
                        else
                        {
                            isFinished = true;
                        }
                    });

                    yield return new WaitUntil(() => isFinished);
                }
            }

            IEnumerator RequestUnreceivedEtcRewards()
            {
                if (GameScene.unreceivedEtcReward == null) yield break;

                //deep copy queue
                List<InvokeDto> copiedList = new List<InvokeDto>(GameScene.unreceivedEtcReward);

                foreach (var invokeDto in copiedList)
                {
                    bool isFinished = false;
                    SBDebug.Log("[INVOKE] Dequeue unreceivedEtcReward : " + invokeDto.value);

                    HistoryDto dto = new HistoryDto(invokeDto.resource, invokeDto.value);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(0, dto,
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                    GameHistory.Ack(historyRequestDto, (ackResponse) =>
                    {
                        if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            SBDebug.Log("[INVOKE] RequestunreceivedEtcRewardTask finished : " + invokeDto.value);

                            GameHistory.Check(historyRequestDto, responseDto =>
                            {
                                if (responseDto != null && ((ResponseCode)responseDto.code == ResponseCode.OK))
                                {
                                    var targetItem = GameScene.unreceivedEtcReward.Find(x =>
                                        x.resource == invokeDto.resource && x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedEtcReward.Remove(targetItem);

                                    SBDebug.Log("<color=red>[INVOKE] 인게임 미수령 보상 수령 완료</color>");

                                    isFinished = true;
                                }
                                else
                                {
                                    isFinished = true;
                                }
                            });
                        }
                        else
                        {
                            isFinished = true;
                        }
                    });

                    yield return new WaitUntil(() => isFinished);
                }
            }
        }
        
        //스코어 모드//                                                                                               

        public void OnClickShowReward()
        {
            CommonProcessController.PlayButtonSound();
            RewardShowPopup.Params popup = new RewardShowPopup.Params();

            int code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
            var data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);

            popup.itemParam = new List<RewardItemView.Param>();

            bool isBoxItem = ((ItemDataItemType)data.GetItemProductionByAllClearReward().ItemType == ItemDataItemType.ItemBox || (ItemDataItemType)data.GetItemProductionByAllClearReward().ItemType == ItemDataItemType.ItemRandomBox);

            if (isBoxItem)
            {
                var boxItems = data.GetItemProductionByAllClearReward().GetBoxBundle();

                for (int i = 0; i < boxItems.Count; i++)
                {
                    var item = boxItems[i].GetItemProductionByItemProduction();

                    RewardItemView.Param itemParam = new RewardItemView.Param();
                    itemParam.itemPath = TextureController.GetTexturePath(item.GetItemResourceByIconImage());
                    itemParam.itemName = LocaleController.GetLocale(item.GetItemLocaleByNameLocale());
                    itemParam.count = string.Format("X{0}", boxItems[i].ItemQuantity.ConvertCommaString());

                    popup.itemParam.Add(itemParam);
                }
            }
            else
            {
                RewardItemView.Param itemParam = new RewardItemView.Param();
                itemParam.itemPath = TextureController.GetTexturePath(data.GetItemProductionByAllClearReward().GetItemResourceByIconImage());
                itemParam.itemName = LocaleController.GetLocale(data.GetItemProductionByAllClearReward().GetItemLocaleByNameLocale());
                itemParam.count = string.Format("X{0}", data.Value);

                popup.itemParam.Add(itemParam);
            }

            //popup.iconPath = TextureController.GetTexturePath(data.GetItemProductionByAllClearReward().GetItemResourceByIconImage());
            //popup.count = data.Value.ConvertCommaString();

            //GoodsView.Instance.Hide();
            Popup.Load("RewardShowPopup", popup, (pop, result) =>
            {
            // GoodsView.Instance.Show();
        });
        }
        
        public void PlayTutorialVideo()
        {

            if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(58) && SBDataSheet.Instance.TutorialResource.ContainsCode(58))
            {
                GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(58, () =>
                {

                });
            }

            //switch (CommonProcessController.GetNameString())
            //{
            //    case CommonProcessController.KWONEUNBIINFO:

            //        break;

            //    default:
            //        break;
            //}
        }
        
        public void OnStartButton(BeforeStartScroeModeStageScroller.Data data)
        {
            BeforeStartScoreModeDetailPopup.Params popupParam = new BeforeStartScoreModeDetailPopup.Params();
            popupParam.scoreModeCode = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
            popupParam.scoreModeStageSon = data.stageData;
            popupParam.thumbnailTexure = data.thumbnailTexture;
            popupParam.stageJsonData = data.stageJsonText;
            popupParam.myHighestScoreStrValue = data.myScoreText;
            popupParam.rank1HighestScoreStrValue = data.rank1ScoreText;
            popupParam.missionValue = data.missionValueText;
            //popupParam.parentPopup = this;

            Popup.Load("Ingame/BeforeScoreMode/BeforeStartScoreModeDetailPopup", popupParam, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    //popup.OnTriggerOk();
                    InGameController.prevRecordedScoreStrValue = data.myScoreText;
                    lobbyView.OnScoreModeStartBtn();
                }
            });
        }

        private void OnScoreModeStartBtnClicked(int arg, object selfObj)
        {
            if (GameStorage.ScoreModeStorage.NotExpiredSeasons == null || GameStorage.ScoreModeStorage.NotExpiredSeasons.Count < 1)
            {
                ViewController.OpenConfirmPopup("알림", "시즌 플레이 가능 시간이 지났습니다.", (isOk) =>
                {
                //진행중인 스코어모드 다시 계산하고 View Refresh.
                GameStorage.ScoreModeStorage.UpdateDisplayList();
                    this.CheckScoreModeButtonState();
                });
            }

            var data = GameStorage.ScoreModeStorage.NotExpiredSeasons[0];

            if (SBTime.Instance.ServerTime >= data.DT_StartAt && SBTime.Instance.ServerTime <= data.DT_EndAt)
            {

            }
            else
            {
                ViewController.OpenConfirmPopup("알림", "시즌 플레이 가능 시간이 지났습니다.", (isOk) =>
                {
                //진행중인 스코어모드 다시 계산하고 View Refresh.
                GameStorage.ScoreModeStorage.UpdateDisplayList();
                    this.CheckScoreModeButtonState();
                });

                return;
            }

            GameScene.Instance.GoodsView.gameObject.SetActive(false);

            //인게임 진입시작...
            GameScene.Instance.MaskController.OnFadeIn(false, () =>
            {
                List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();
                int loadingImageIndex = UnityEngine.Random.Range(17, 20);
                var imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);
                pathList.Add(imagePath);

                TextureController.PreloadTexture(pathList, (result) =>
                {
                //로비로 이동
                IngameDesPopup.Params p = new IngameDesPopup.Params();
                    p.interval = 2f;
                    p.stageLevel = normalMode._nextPlayInfo.stageLevel;
                    p.imagePath = imagePath;

                    SceneController.OpenScene(SceneController.Scene.InGame, () =>
                    {
                        GameScene.Instance.MaskController.OffMask();
                        Popup.Load("Loading/IngameLoadingPopup", p, (popup, result) =>
                        {
                            GameScene.Instance.UnLockBackButton();

                            GameScene.Instance.sceneCam.enabled = false;
                            InGameController.IsInGameCameraOn = true;

                            GoodsView.Instance.canChangeView = true;
                        });
                    });
                });
            });
        }


        public void OnStarBoxBtnClicked(int arg, object selfObj)
        {
            SBDebug.Log("OnStarBoxBtnClicked !");

            var data = SBDataSheet.Instance.StagePurchaseInfo[12];

            // 20 은 나중에 테이블에서 가져와야함.
            if (GameStorage.PlayerStorage.Star >= data.PriceValue)
            {
                this.OnOpenStarBoxPopup(data.PriceValue);
            }
            else
            {
                this.OnOpenStarBoxNotEnoughPopup(data.PriceValue);
            }
        }

        private void OnOpenStarBoxPopup(int priceValue)
        {
            StarBoxOpenPopup.Params popupParam = new StarBoxOpenPopup.Params();

            popupParam.dummyHeaderText = LocaleController.GetSystemLocale(15015);

            int keyCount = (int)(Math.Truncate((float)GameStorage.PlayerStorage.Star / (float)priceValue));

            popupParam.dummyContext = string.Format(LocaleController.GetSystemLocale(15018), keyCount);

            popupParam.oneOpenText = LocaleController.GetSystemLocale(15019);
            popupParam.tenOpenText = LocaleController.GetSystemLocale(15020);

            var data = SBDataSheet.Instance.StagePurchaseInfo[13];
            int star10KeyCount = (int)(Math.Truncate((float)GameStorage.PlayerStorage.Star / (float)data.PriceValue));
            popupParam.isTenOpenAvaliable = (star10KeyCount > 0);

            popupParam.onOneOpenDelegate = (popup) =>
            {
                SBDebug.Log("onOneOpenDelegate !");

                LoadingIndicator.Show();

                var data = SBDataSheet.Instance.StagePurchaseInfo[12];

                PaymentItem item = (PaymentItem)SBDataSheet.Instance.ItemProduction[data.PriceItem].ConnectCode;

                CommonProcessController.BuyChance(data, item, (response, buyNo, dataCode) =>
                {
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        CommonProcessController.Ack(CommonProcessController.AckType.StagePurchase, buyNo, dataCode, (ackResponse) =>
                        {
                            // Ack 성공.
                            if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                            {
                                LoadingIndicator.Hide();

                                ViewController.OpenStarRewardPopup(response.data, () =>
                                {
                                    // 얻은 상품을 셋팅한다.
                                    GameStorage.ItemStorage.GetReward(response.data);

                                    BroadcastTunnel<string, int>.Notify("Snowballs.Client.RefreshStarBox", 0);
                                    popup.Close();

                                });
                            }
                            // Ack 실패.
                            else
                            {
                                LoadingIndicator.Hide();
                            }
                        });
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                    }
                });

            };

            popupParam.onTenOpenDelegate = (popup) =>
            {
                SBDebug.Log("onTenOpenDelegate !");

                LoadingIndicator.Show();

                var data = SBDataSheet.Instance.StagePurchaseInfo[13];

                PaymentItem item = (PaymentItem)SBDataSheet.Instance.ItemProduction[data.PriceItem].ConnectCode;

                CommonProcessController.BuyChance(data, item, (response, buyNo, dataCode) =>
                {
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        CommonProcessController.Ack(CommonProcessController.AckType.StagePurchase, buyNo, dataCode, (ackResponse) =>
                        {
                            // Ack 성공.
                            if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                            {
                                LoadingIndicator.Hide();

                                ViewController.OpenStarRewardPopup(response.data, () =>
                                {
                                    // 얻은 상품을 셋팅한다.
                                    GameStorage.ItemStorage.GetReward(response.data);

                                    BroadcastTunnel<string, int>.Notify("Snowballs.Client.RefreshStarBox", 0);
                                    popup.Close();

                                });
                            }
                            // Ack 실패.
                            else
                            {
                                LoadingIndicator.Hide();
                            }
                        });
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                    }
                });
            };

            Popup.Load("StarBoxOpenPopup", popupParam, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }


        private void OnOpenStarBoxNotEnoughPopup(int priceValue)
        {
            StarBoxNotEnoughPopup.Params popupParam = new StarBoxNotEnoughPopup.Params();
            popupParam.dummyHeaderText = LocaleController.GetSystemLocale(15015);
            popupParam.dummyContext = string.Format(LocaleController.GetSystemLocale(15016), priceValue - GameStorage.PlayerStorage.Star);
            popupParam.dummyYesBtnContext = LocaleController.GetSystemLocale(15017);
            popupParam.countText = string.Format("{0}/{1}", GameStorage.PlayerStorage.Star, priceValue);
            popupParam.gaugeValue = ((float)GameStorage.PlayerStorage.Star) / ((float)priceValue);

            Popup.Load("StarBoxNotEnoughPopup", popupParam, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }

        public void CheckScoreModeButtonState()
        {

            var lobbyView = this.mainSceneView as PuzzleLobbyView;

            if (SBDataSheet.Instance.GameConfig.ContainsCode(18))
            {
                int state = SBDataSheet.Instance.GameConfig[18].integerValue;
                //신규 모드 활성화 / 비활성화
                //(1 - 활성화 / 2 - 잠금 / 3 - 제거)

                // 안전하게 적용하려고 따로 코드적용. 나중에 정리필요.
                switch (state)
                {
                    case 1:

                        bool isSeasonExist = GameStorage.ScoreModeStorage.CanActivateScoreModeButton();

                        if (isSeasonExist)
                        {
                            var data = GameStorage.ScoreModeStorage.NotExpiredSeasons[0];

                            //lobbyView.SetScoreModeButton(TextureController.GetTexturePath(data.GetEventResourceByButtonImage()));
                        }

                        //if (lobbyView != null)
                        //lobbyView.ScoreModeButtonObj.SetActive(isSeasonExist);

                        break;

                    case 2:

                        bool isExist = GameStorage.ScoreModeStorage.CanActivateScoreModeButton();

                        if (isExist)
                        {
                            var data = GameStorage.ScoreModeStorage.NotExpiredSeasons[0];

                            //lobbyView.SetScoreModeButton(TextureController.GetTexturePath(data.GetEventResourceByButtonImage()));
                        }

                        //if (lobbyView != null)
                        //{
                        //lobbyView.ScoreModeButtonObj.SetActive(isExist);
                        //lobbyView.ScoreModeButtonObj.GetComponent<Button>().interactable = false;
                        //}

                        break;


                    case 3:

                        //if (lobbyView != null)
                        //lobbyView.ScoreModeButtonObj.SetActive(false);

                        break;
                }

            }
            else
            {
                bool isSeasonExist = GameStorage.ScoreModeStorage.CanActivateScoreModeButton();

                if (isSeasonExist)
                {
                    var data = GameStorage.ScoreModeStorage.NotExpiredSeasons[0];

                    //lobbyView.SetScoreModeButton(TextureController.GetTexturePath(data.GetEventResourceByButtonImage()));
                }

                //if (lobbyView != null)
                //lobbyView.ScoreModeButtonObj.SetActive(isSeasonExist);

            }

        }
        //스코어 모드//

        public void LanguageRank(Language language)
        {
            if (language == Language.ko)
            {
                if(PuzzleLobbyView.instance.isScoeMode)
                {

                }
                else
                {
                    rank_img.sprite = rankImage[0];
                }                
            }
            else
            {
                rank_img.sprite = rankImage[1];
            }
        }

        private void OnProfileBtnClicked(int evt, object go)
        {
            //MyInfoPopup.Params p = new MyInfoPopup.Params();
            RenewMyinfoPopup.Params p = new RenewMyinfoPopup.Params();
            p.Code = 2;
            p.nickNameHeaderLocaleCode = 10101;
            p.uidHeaderLocaleCode = 10102;
            p.subPanelHeader1LocaleCode = 10103;
            p.subPanelHeader2LocaleCode = 10104;
            p.leaderCardHeaderLocaleCode = 10113;
            p.magazineHeaderLocaleCode = 10114;
            p.cardInvenHeaderLocaleCode = 10107;
            p.haveCardNumberTextLocaleCode = 10108;
            p.inventoryStatusTextLocaleCode = 10109;
            p.gameConfigButtonLocaleCode = 10110;
            //p.totalCardCode = 10208;
            p.profileChange = 10112;
            p.businessCardChange = 10111;

            p.cardParams = this.GetLeaderCardParam();

            int magazineDelegateCode = GameStorage.PlayerStorage.GetDelegatePicture;
            MagazineKind kind = GameStorage.PlayerStorage.GetDelegatePictureKind;

            if (magazineDelegateCode != 0)
            {
                if (kind == MagazineKind.STAGE)
                {
                    var magazineResource = SBDataSheet.Instance
                        .StageMagazinePicture[magazineDelegateCode]
                        .GetMagazineResourceBySmallImage();

                    p.magazinePath = TextureController.GetTexturePath(magazineResource);
                }
                else
                {
                    var magazineResource = SBDataSheet.Instance
                     .SpecialMagazinePicture[magazineDelegateCode]
                     .GetMagazineResourceBySmallImage();

                    p.magazinePath = TextureController.GetTexturePath(magazineResource);
                }
            }
            else
            {
                p.magazinePath = null;
            }

            // 팝업 접근 
            // 테스트용 

            //Popup.Load("Profile/testProfile", p, (popup, result) => { });

            List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();
            ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            int equipedProfile = playerStorage.EquipedProfile;

            var profileImagePath = profileStorage.GetProfileImagePath(equipedProfile);
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, profileImagePath);

            var albumImagePath = GameStorage.RhythmGameStorage.rhythmSong.TotalClearAlbumCover;

            if (albumImagePath != null)
            {
                p.albumPath = TextureController.GetTexturePath(albumImagePath);
            }
            else
            {
                p.albumPath = null;
            }

            if (albumImagePath != null)
            {
                pathList.Add(p.albumPath);
            }

            if (profileImagePath != null)
            {

                // var imagePath = TextureController.GetTexturePath();
                pathList.Add(downloadPath);
            }
            LoadingIndicator.Show();
            TextureController.PreloadTexture(pathList, (result) =>
            {
                LoadingIndicator.Hide();
                Popup.Load("Profile/RenewMyinfoPopup", p, (popup, result) => {
                });
            });
        }

        List<MyCardMainLeaderView.Param> GetLeaderCardParam()
        {
            List<MyCardMainLeaderView.Param> param = new List<MyCardMainLeaderView.Param>();

            for (int i = 0; i < 9; i++)
            {
                MyCardMainLeaderView.Param leader = new MyCardMainLeaderView.Param();

                var cards = GameStorage.MyCardStorage.BestLeaderCards;

                if (i < cards.Count)
                {
                    if (cards[i] != null)
                    {
                        leader.isEquip = true;
                        leader.grade = cards[i].grade;
                        leader.cardParam = ViewController.GetSmallCardView(cards[i]);
                        leader.skillIcon = cards[i].GetSkillIconPath(cards[i].grade);
                    }
                    else
                    {
                        leader.isEquip = false;
                    }
                }
                else
                {
                    leader.isEquip = false;
                }

                param.Add(leader);
            }

            return param;
        }


        NormalMode.StarBoxParam GetStarBoxParam()
        {
            NormalMode.StarBoxParam param = new NormalMode.StarBoxParam();

            var nextPlayInfo = GameStorage.PlayerStorage.LoadNextPlayInfo();

            PuzzleModeType mode = PuzzleModeType.Normal;

            if (nextPlayInfo.stageMode == StageMode.STARWAY)
            {
                mode = PuzzleModeType.Starway;
            }

            //   var data = SBDataSheet.Instance.PuzzleStarCollectRewardInfo.Values.FirstOrDefault(x => x.PuzzleModeType == (int)mode);

            var data = SBDataSheet.Instance.StagePurchaseInfo[12];

            param.isOpenAvaliable = GameStorage.PlayerStorage.Star >= data.PriceValue;
            param.redDotNumber = ((int)Math.Truncate(((float)GameStorage.PlayerStorage.Star / (float)data.PriceValue))).ToString();
            param.gaugeText = string.Format("{0}/{1}", GameStorage.PlayerStorage.Star % data.PriceValue, data.PriceValue);
            param.gaugeValue = ((float)(GameStorage.PlayerStorage.Star % data.PriceValue)) / (float)data.PriceValue;
            param.isEffect = param.isOpenAvaliable;

            return param;
        }

    }
}
