using System;
using System.Collections;

using UnityEngine;
using UnityEngine.UI;

using Snowballs.Client.Model;
using Snowballs.Client.View;
using Snowballs.Client.Foundation;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Client.Controller;
using Snowballs.Client.View.Lobby;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Client.View.Rhythm;
using Snowballs.Sheets.Data;

namespace Snowballs.Client.Scene
{
    public class RhythmLobbyScene : Scene
    {
        private RhythmLoobyView myLobbyView;

        [SerializeField] private RhythmLobbyResolutionController resolutionController;

        [SerializeField] private RoundPortraitView portraitView;

        [SerializeField] private RawImage lobbyBackground;

        public static RhythmLobbyScene instance = null;

        public static bool lobbySceneGoldEffect = false;

        public enum STATE
        {
            None = 0,
            ResizingCanvas = 1, //runtime 캔버스 해상도 대응
            ResizingCanvasFinished = 2, //해상도 대응 완료
            UpdatePlayerInfo = 3, //플레이어 정보 업데이트
            CheckStageModeChangeEvent = 4,
            DateCheck = 5, //날짜가 바뀌었는지 확인
            UpdateStageButton = 6,
            CheckTutorialVideo = 7, //튜토리얼 영상 체크
            Done = 8, //모든 처리 완료
        }

        void Awake()
        {
            this.myLobbyView = (RhythmLoobyView)this.mainSceneView;

            instance = this;
            this.lobbyBackground.texture = Resources.Load<Texture2D>("NewUI_StarWay/06.LobbyUI/default_bg");

            SceneController.SetSceneInstance(this);

            this.StateChange(STATE.ResizingCanvas);
            Application.targetFrameRate = 60;
        }

        void Start()
        {
            this.BindMainViewEvents();
        }

        private void BindMainViewEvents()
        {
            this.myLobbyView.AlbumView.clickAction += (arg) => { this.OnClick((GameObject)arg); };
            this.myLobbyView.MusicView.clickAction += (arg) => { this.OnClick((GameObject)arg); };
            this.myLobbyView.MusicView.clickAction += (arg) => { this.OnSelectSong((GameObject)arg); };            
            //this.myLobbyView.MusicView.clickAction += (arg) => { this.OnSongRanking((GameObject)arg); };
        }

        public void OnClick(GameObject arg)
        {
            // 클릭에 대한 처리
            RhythmLobbyAlbumCellView itemScript = arg.GetComponent<RhythmLobbyAlbumCellView>();
            RhythmLobbyMusicCellView itemScript2 = arg.GetComponent<RhythmLobbyMusicCellView>();
            // 선택한 데이터 인덱스
            //SBDebug.Log(itemScript.di);
        }

        public void OnSelectSong(GameObject arg)
        {
            PlayerStorage playerStorage = GameStorage.PlayerStorage;
            
            // 리듬티켓이 없을때 처리
            // if (playerStorage.Clover <= 0)
            // {
            //     this.parentPopup.Hide();
            //     this.Hide();
            //     
            //     ViewController.OpenCloverBuyPopup((isOnOk) =>
            //     {
            //         if (isOnOk)
            //         {
            //             
            //         }
            //         else
            //         {
            //             
            //         }
            //         
            //         this.parentPopup.Show();
            //         this.Show();
            //     });
            //     
            //     return;
            // }

            GoodsView.Instance.canChangeView = false;

            GoodsEffects goodsEffects = GameScene.Instance.GoodsEffects;
            goodsEffects.GoodsAnimate(
                1,
                TailEffectType.RhythmTicket,
                2.0f,
                GoodsView.Instance.HeartIconPos,
                arg.transform,
                () =>
                {
                    //첫플레이시 튜토리얼 진행여부를 묻는 팝업을 먼저 띄운다.
                    //수락하면 시작 직전 팝업은 따로 띄우지 않고 튜토리얼 노트로 인게임을 진입한다.
                    //거부하면 기존에 선택한 팝업을 띄운다.
                    //TODO : 실제 Locale 적용
                    YesNoPopup.Params yesNoPopupParm = new YesNoPopup.Params();
                    yesNoPopupParm.headerText = "안내";
                    yesNoPopupParm.context = "튜토리얼 스테이지를 진행하시겠습니까?";
                    yesNoPopupParm.yesBtnText = "진행하기";
                    yesNoPopupParm.noBtnText = "건너뛰기";
                    YesNoPopup popup = Popup
                        .Load("System/YesNoPopup", yesNoPopupParm, (popup, result) =>
                        {
                            //튜토리얼 진행
                            if (result.isOnOk)
                            {
                                RequestTutorialPlay();
                            }
                            //기존 리듬 준비 팝업 띄우기
                            else
                            {
                                var itemView = arg.GetComponent<RhythmLobbyMusicCellView>();
                                RhythmPopup.Params param = new RhythmPopup.Params();
                                param.Title = itemView.musicTitle.text;
                                param.code = itemView.idCode;
                                param.albumName = LocaleController.GetLocale(SBDataSheet.Instance.RhythmAlbumLocale[itemView.albumSong]);
                                param.difficultyLock = this.myLobbyView.MusicView.songLevelName;
                                param.rank = null;
                                param.score = null;
                                param.albumCode = itemView.albumSong;
                                param.backgroundType = itemView.bgType;
                                Popup.Load("Rhythm/RhythmPopup", param, (popup, result) =>
                                {
                                    RequestGameStartProtocol();
                                });
                            }
                        }) as YesNoPopup;
                    popup.RefreshUIText(yesNoPopupParm);
                });


            void RequestGameStartProtocol()
            {
                // Dto 세팅 해야함
                // GameRhythm.ScoreStart(startRequestDto, responseDto =>
                // {
                //     if (responseDto.code == (int)ResponseCode.OK)
                //     {
                //         GameStorage.PlayerStorage.UpdateItem(responseDto.data.item.items);
                //         GameScene.Instance.CloverAutoCharger.CheckCondition();
                //     }
                // });
                // 
            }

            void RequestTutorialPlay()
            {
                LoadingIndicator.Show();
                
                GoodsView.Instance.canChangeView = true;

                TextureController.ClearTextures();
                Resources.UnloadUnusedAssets();
                GC.Collect();

                GameStorage.RhythmGameStorage.StartStageInfo = new RhythmGameStorage.StartStage();
                GameStorage.RhythmGameStorage.StartStageInfo.difficulty = Artistar.Rhythm.Core.InGameLoadingData.DifficultyType.Normal;
                GameStorage.RhythmGameStorage.StartStageInfo.type = Artistar.Rhythm.Core.InGameLoadingData.BackgroundType.BackgroundStage;
                
                GameStorage.RhythmGameStorage.StartStageInfo.isTutorial = true;
                
                SceneController.nextSceneSceneId = SceneController.Scene.RhythmInGameLoading;
                SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                {
                    LoadingIndicator.Hide();
                });
            }
        }        
        public void OnSongRanking(GameObject arg)
        {
            var itemView = arg.GetComponent<RhythmLobbyMusicCellView>();
            RhythmRankingPopup.Params param = new RhythmRankingPopup.Params();
            param.headerText = "랭킹";
            param.songTitleText = itemView.musicTitle.text;
            param.RhythmAlbumSong = itemView.albumSong;
            param.difficultyLock = itemView.difficulty;
            Popup.Load("Rhythm/RhythmRankingPopup", param, (popup, result) => { });
        }


        private void StateChange(STATE to)
        {
            this.SetState(to);
            RhythmLoobyView lobbyView = (RhythmLoobyView)this.mainSceneView;
            switch (to)
            {
                case STATE.ResizingCanvas:
                    //lobbyView.HideUI();

                    //GameScene.Instance.LockBackButton();
                    resolutionController.Open((() => { this.StateChange(STATE.ResizingCanvasFinished); }));
                    break;

                case STATE.ResizingCanvasFinished:
                    this.StateChange(STATE.UpdatePlayerInfo);

                    BlackNormalFade.FadeIn(() =>
                    {

                    });

                    break;

                case STATE.UpdatePlayerInfo:
                    lobbyView.Refresh();
                    this.ProfileInit();
                    //this.SetSideMenus();

                    GameStorage.ScoreModeStorage.InitImageSetDataDict();
                    break;

                case STATE.CheckStageModeChangeEvent:
                    //this.PeekStageModeChangeEvents();
                    break;

                case STATE.DateCheck:
                    this.StateChange(STATE.UpdateStageButton);
                    break;

                case STATE.UpdateStageButton:
                    //this.InitStartButton(lobbyView);

                    break;

                case STATE.CheckTutorialVideo:
                    //this.CheckTutorialVideo();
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


                    GameScene.Instance.HeartAutoCharger.CheckCondition();
                    GameScene.Instance.CloverAutoCharger.CheckCondition();

                    //if (SceneController.previousSceneId == SceneController.Scene.InGame)
                    //{
                    //    if (InGameController.isScoreModeSelected)
                    //    {
                    //        lobbyView.OnScoreModeBtn();
                    //    }
                    //}

                    lobbySceneGoldEffect = true;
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

        // 프로필 초기화
        private void ProfileInit()
        {
            GameStorage.Instance.OpenSubStorage(new ProfileStorage());
            GameStorage.Instance.OpenSubStorage(new ProfileSonStorage());
            GameStorage.Instance.OpenSubStorage(new IDCardInfoStorage());

            RoundPortraitView.Params portraitViewParams = new RoundPortraitView.Params();

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();

            int equipedProfile = playerStorage.EquipedProfile;

            LobbyView lobbyView = this.mainSceneView as LobbyView;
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

        private void ResourceChanged(bool isReload = true)
        {
            GameScene.Instance.RefreshGoodsView();
        }


        //��Ʈ ȹ�� ����Ʈ
        IEnumerator ShowHeartIngameGainEffect()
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
    }
}
