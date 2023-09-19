using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Artistar.Puzzle.Core;
using UnityEngine;

using Snowballs.Network.Dto;
using Snowballs.Util;

using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.type;
using com.snowballs.SWHJ.view;
using Newtonsoft.Json.Linq;
using Snowballs.Network.API;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using UnityEngine.UI;
using com.snowballs.SWHJ.Foundation;
using DG.Tweening;
using Assets.Scripts.Particle;
using Unity.VisualScripting;
using static com.snowballs.SWHJ.client.model.MissionStorage;
using System.Reflection;

namespace com.snowballs.SWHJ.presenter
{
    public class LobbyScene : Scene
    {
        [SerializeField] private LobbyResolutionController resolutionController;
        [SerializeField] private Texture2D[] dummySideBtnTextures;
        [SerializeField] private Transform topPanel;

        [SerializeField] private LobbyBannerView lobbyBannerView;

        [SerializeField] private RoundPortraitView portraitView;

        [SerializeField] private RawImage lobbyBackground;
        [SerializeField] private LobbyStageButtonView lobbyStageButtonView;
        [SerializeField] private InfiniteBoxKeyEffect infiniteBoxKey;
        public InfiniteBoxKeyEffect InfiniteBoxKey => this.infiniteBoxKey;
        
        [SerializeField] private PassEffect passEffect;

        //[SerializeField] private GameObject leftVerticalGroup;
        //public GameObject _leftVerticalGroup => this.leftVerticalGroup;

        //[SerializeField] private GameObject rightVerticalGroup;
        //public GameObject _rightVerticalGroup=>this.rightVerticalGroup;

        [SerializeField] private GameObject proFile;
        public GameObject _proFile => this.proFile;

        //[SerializeField] private GameObject gameStart;
        //[SerializeField] private GameObject timeAttack;
        //[SerializeField] private GameObject reRank;
        //[SerializeField] private RawImage buttonimage;

        [SerializeField] private GameObject box;        

        public ParticleSystem particle;
        public Sprite[] rankImage;
        public Image rank_img;

        //public GameObject keyStart => this.gameStart;
        public GameObject keyEnd => this.box;

        DG.Tweening.Sequence lobbyProfile;
        DG.Tweening.Sequence goodsView;

        public static LobbyScene instance = null;
        public static bool lobbySceneGoldEffect = false;

        public Vector3 plus;

        public enum STATE
        {
            None = 0,
            ResizingCanvas = 1,             //runtime 캔버스 해상도 대응
            ResizingCanvasFinished = 2,     //해상도 대응 완료
            UpdatePlayerInfo = 3,           //플레이어 정보 업데이트
            MagazineReceiveEvent = 4,       //로비에서 보여줄 이벤트 확인
            CheckStageModeChangeEvent = 5,
            DateCheck = 6,                  //날짜가 바뀌었는지 확인
            UpdateStageButton = 7,
            AckCheck = 8,                   //미획득 보상 처리
            CheckTutorialVideo = 9,         //튜토리얼 영상 체크
            Done = 10,                      //모든 처리 완료
        }

        private void Awake()
        {
            instance = this;
            //MoveEffect.SceneChangeEffect(LoadingIndicator.instance.survivalTime);

            this.lobbyBackground.texture = GameScene.Instance.LobbyTexture;
            
            if(!GameScene.Instance.isEffect)
            {
                particle.Stop();
            }

            SceneController.SetSceneInstance(this);

            this.StateChange(STATE.ResizingCanvas);
            Application.targetFrameRate = 60;

            /*ScoreModeStorage scoreModeStorage = GameStorage.Instance.GetStorage<ScoreModeStorage>();

            Debug.Log("NotExpiredSeasons count : " + scoreModeStorage.NotExpiredSeasons.Count);

            //var scoreModeInfo = scoreModeStorage.NotExpiredSeasons[0].Value;
            var passInfo = SBDataSheet.Instance.ScoreModeInfoSon.Values.ToList().Find(x => x.Code == 1);


            EventResource iconRes = passInfo.GetEventResourceByButtonImage();


            WWWFile.DownloadPath downloadPath = TextureController.GetTexturePath(iconRes);

            TextureController.GetTexture(downloadPath, false, (isSuccess, newTexture) =>
            {
                this.buttonimage.texture = newTexture;
            });*/



            //timeAttack.GetComponent<Image>().sprite = GameScene.Instance
            //EventResource eventResource = GameStorage.Instance.
            //timeAttack.GetComponent<Image>().sprite = SBDataSheet.Instance.ScoreModeInfoSon[10000];


        }

        private void Start()
        {
            GameScene.Instance.sceneCam.clearFlags = CameraClearFlags.Depth;
            this.BindMainViewEvents();
            this.AddNotify();

            GameScene.Instance.ResolutionController.DeactiveBackground();
            GameScene.Instance.ResolutionController.DeativePadding();

            GameScene.Instance.NewMarkMailBox();

            if (SceneController.previousSceneId == SceneController.Scene.Login)
            {
                GameScene.Instance.SetMenuViewText();
            }

            GameScene.Instance.HeartAutoCharger.OnOpen();
            GameScene.Instance.CloverAutoCharger.OnOpen();
            
            switch (CommonProcessController.GetNameString())
            {
                // 권은비 이후 부터는 제거
                case CommonProcessController.KWONEUNBIINFO :
                    break;
                // 에이티즈
                default:
                    // 상단 아이콘 이펙트 추가
                    //foreach (Transform rightChild in _rightVerticalGroup.transform)
                    //{
                    //    MoveEffect.IconMoveEffect(rightChild.gameObject, 300,0);
                    //}
                    //foreach (Transform leftChild in _leftVerticalGroup.transform)
                    //{
                    //    MoveEffect.IconMoveEffect(leftChild.gameObject, -300, 0);
                    //}
            
                    //MoveEffect.IconMoveEffect(gameStart, 90, 0);
                    //MoveEffect.IconMoveEffect(timeAttack, 90, 0);
                    //MoveEffect.IconMoveEffect(reRank, -100, -80);
                    MoveEffect.IconMoveEffect(box, -75, 30);
            
                    MoveEffect.GoodsViewEffect(MoveEffect.MOVETYPE.Profile,_proFile, 400.0f, -117.0f);
                    MoveEffect.GoodsViewEffect(MoveEffect.MOVETYPE.Goods,GameScene.Instance.GoodsView.gameObject, 1360.0f, 960f);
                    break;
            }

            switch (CommonProcessController.GetNameString())
            {
                case CommonProcessController.KWONEUNBIINFO:
                    LanguageRank(GameStorage.UserAccountLanguage);
                    break;
            }
            
            this.CheckScoreModeButtonState();
            
            LobbyView lobbyView = mainSceneView as LobbyView;
            if (lobbyView != null) lobbyView.InitTestStageBtn();
            // if (lobbyView != null) lobbyView.InitTestRewardBtn();
            // if (lobbyView != null) lobbyView.InitTestMagazineRewardBtn();
        }

        public void CheckScoreModeButtonState()
        {

            var lobbyView = this.mainSceneView as LobbyView;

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

                            lobbyView.SetScoreModeButton(TextureController.GetTexturePath(data.GetEventResourceByButtonImage()));
                        }

                        if (lobbyView != null)
                            lobbyView.ScoreModeButtonObj.SetActive(isSeasonExist);

                        break;

                    case 2:

                        bool isExist = GameStorage.ScoreModeStorage.CanActivateScoreModeButton();

                        if (isExist)
                        {
                            var data = GameStorage.ScoreModeStorage.NotExpiredSeasons[0];

                            lobbyView.SetScoreModeButton(TextureController.GetTexturePath(data.GetEventResourceByButtonImage()));
                        }

                        if (lobbyView != null)
                        {
                                lobbyView.ScoreModeButtonObj.SetActive(isExist);
                                lobbyView.ScoreModeButtonObj.GetComponent<Button>().interactable = false;
                        }      

                        break;
    

                    case 3:

                        if (lobbyView != null)
                            lobbyView.ScoreModeButtonObj.SetActive(false);

                        break;
                }

            }
            else
            {
                bool isSeasonExist = GameStorage.ScoreModeStorage.CanActivateScoreModeButton();

                if (isSeasonExist)
                {
                    var data = GameStorage.ScoreModeStorage.NotExpiredSeasons[0];

                    lobbyView.SetScoreModeButton(TextureController.GetTexturePath(data.GetEventResourceByButtonImage()));
                }

                if (lobbyView != null)
                    lobbyView.ScoreModeButtonObj.SetActive(isSeasonExist);

            }

        }

        protected override void OnBack()
        {
            switch ((STATE)this.State)
            {
                case STATE.Done:
                    ApplicationQuitPopup.Params param = new ApplicationQuitPopup.Params();

                    param.Code = 72;

                    var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();

                    param.contextLocaleCode = data[0].DesLocale;
                    param.noBtnLocaleCode = data[1].DesLocale;
                    param.yesBtnLocaleCode = data[2].DesLocale;

                    param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
                    param.imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());

                    CommonProcessController.PlayVoice(AudioController.VoiceBundle.Exit);

                    Popup.Load("System/AppQuitPopup", param, (popup, result) =>
                    {
                        if (result.isOnOk)
                        {
                            try
                            {
                                if (this.IsLocalPushAvailable())
                                {
                                    GameScene.Instance.HeartAutoCharger.SetHeartPushAfterQuit(() => { });
                                    Application.Quit();
                                }
                                else
                                {
                                    Application.Quit();
                                }
                            }
                            catch(Exception ex){ }
                        }
                    });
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

        private void PeekStageModeChangeEvents()
        {
            this.StateChange(STATE.DateCheck);
        }

        private void OpenPictureRewardPopup()
        {
            if (GameStorage.MagazineStorage.PictureRewards.Count == 0)
            {
                this.StateChange(STATE.CheckStageModeChangeEvent);
                return;
            }

            // 로비 처음 들어올때 체크해서 있으면 띄우는 형식으로 구현하면 됨.
            PictureReceivePopup.Params param = new PictureReceivePopup.Params();
            param.Code = 52;

            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            var pictureData = SBDataSheet.Instance.StageMagazinePicture[GameStorage.MagazineStorage.PictureRewards[0]];

            param.dummyHeaderText = String.Format(LocaleController.GetSystemLocale(411), pictureData.OpenLevel);

            param.contextLocaleCode = data[0].DesLocale;
            param.contextArgs = new string[] { pictureData.OpenLevel.ToString() };
            param.yesBtnLocaleCode = data[1].DesLocale;
            param.noBtnLocaleCode = data[2].DesLocale;

            param.imagePath = TextureController.GetTexturePath(pictureData.GetMagazineResourceBySmallImage());

            param.Enjoy = (pop) =>
            {
                GameStorage.SelectedMagazineCode = pictureData.Group;
                GameStorage.SelectedPictureDataIndex = pictureData.OrderIndex - 1;

                List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                var path = TextureController.GetTexturePath(pictureData.GetMagazineResourceByLargeImage());

                pathList.Add(path);

                LoadingIndicator.Show();
                TextureController.PreloadTexture(pathList, (result) =>
                {
                    GameStorage.MagazineStorage.PictureRewards.RemoveAt(0);

                    pop.Close();

                    GameStorage.MagazinePageType = MagazineType.Level;

                    LobbyView lobbyView = (LobbyView)this.mainSceneView;
                    lobbyView.ShowUIChangeScene();
                    
                    SceneController.OpenScene(SceneController.Scene.ArtBook, () =>
                    {
                        LoadingIndicator.Hide();
                    });
                });
            };

            Popup.Load("Album/PictureReceivePopup", param, (pop, result) =>
            {
                if (result.isOnOk)
                {
                    GameStorage.MagazineStorage.PictureRewards.RemoveAt(0);
                    OpenPictureRewardPopup();
                }
            });

            // 로비 처음 들어올때 체크해서 있으면 띄우는 형식으로 구현하면 됨.
            /* MagazineReceivePopup.Params param = new MagazineReceivePopup.Params();
             param.Code = 51;

             var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
             var magazineData = SBDataSheet.Instance.StageMagazineInfo[GameStorage.MagazineStorage.PictureRewards[0]];

             param.contextLocaleCode = data[0].DesLocale;
             param.contextArgs = new string[] { magazineData.DesMinLevel.ToString(), magazineData.DesMaxLevel.ToString(), magazineData.GetMagazineLocaleByNameLocale().KoKR };
             param.yesBtnLocaleCode = data[1].DesLocale;

             param.imagePath = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + magazineData.GetMagazineResourceByCoverImage().KoKRAddress);

             Popup.Load("Album/MagazineReceivePopup", param, (pop, result) =>
             {
                 if (result.isOnOk)
                 {
                     GameStorage.MagazineStorage.PictureRewards.RemoveAt(0);
                     OpenPictureRewardPopup();
                 }
             });*/
        }

        private void InitBanner()
        {
            this.lobbyBannerView.gameObject.SetActive(true);

            GameStorage.EventStorage.UpdateLobbyBannerDataList();
            
            var data = GameStorage.EventStorage.LobbyBannerDisplayList;

            this.lobbyBannerView.SetData(data.Count, 570f, (cell, dataIndex) =>
            {
                return this.GetLobbyBannerParam(dataIndex);
            }, (cell, dataIndex) =>
            {
                //Debug.Log("dataInde = " + dataIndex);

                var data = GameStorage.EventStorage.LobbyBannerDisplayList[dataIndex];

                if (data.LobbyBanner.URI.Contains("Pass")) 
                    ClickEventIcon(data.LobbyBanner.URI, 4);
                else if (data.LobbyBanner.URI.Contains("DailyBonus")) 
                    ClickEventIcon(data.LobbyBanner.URI, 3);
                else if(data.LobbyBanner.URI.Contains("ScoreMode"))
                    ClickScoreMode();
                else 
                    CommonProcessController.OnOpenUri(data.LobbyBanner.URI);
            });

            void ClickEventIcon(string uri, int lobbyIconType)
            {
                var lobbyView = this.mainSceneView as LobbyView;
                string[] subs = uri.Split(":");

                if ((subs != null) && (subs.Length > 1))
                {
                    if (lobbyIconType == 3)
                    {
                        int dailyBonusID = -1;
                        int.TryParse(subs[1], out dailyBonusID);

                        if (dailyBonusID != -1)
                        {
                            var targetIconObj = lobbyView.GetDailyEventObj(dailyBonusID);
                            if(targetIconObj == null) return;
                            
                            var buttonView = targetIconObj.GetComponent<LobbySubMenuButtonView>();
                            if (buttonView != null)
                            {
                                buttonView.OnClick();
                            }
                        }
                    }
                    else if (lobbyIconType == 4)
                    {
                        int passID = -1;
                        int.TryParse(subs[1], out passID);

                        if (passID != -1)
                        {
                            var targetIconObj = lobbyView.GetPassIconObj(passID);
                            if(targetIconObj == null) return;
                            
                            var buttonView = targetIconObj.GetComponent<LobbySubMenuButtonView>();
                            if (buttonView != null)
                            {
                                buttonView.OnClick();
                            }
                        }
                    }
                }
            }

            void ClickScoreMode()
            {
                LobbyView lobbyView = this.mainSceneView as LobbyView;
                if(lobbyView != null) lobbyView.OnScoreModeBtn();
            }
        }

        LobbyBannerItemView.Params GetLobbyBannerParam(int dataIndex)
        {
            var data = GameStorage.EventStorage.LobbyBannerDisplayList[dataIndex];

            LobbyBannerItemView.Params param = new LobbyBannerItemView.Params();

            param.itemPath = data.BannerImagePath;

            return param;
        }
        
        //sceneView event
        private void BindMainViewEvents()
        {
            this.mainSceneView.BindEvent(LobbyView.EVENT.IngameBtnClicked, this.OnIngameBtnClicked);
            this.mainSceneView.BindEvent(LobbyView.EVENT.MailBoxBtnClicked, this.OnMailBoxBtnClicked);
            this.mainSceneView.BindEvent(LobbyView.EVENT.PassBtnClicked, this.OnPassBtnClicked);
            this.mainSceneView.BindEvent(LobbyView.EVENT.AttendanceBtnClicked, this.OnAttendanceBtnClicked);
            this.mainSceneView.BindEvent(LobbyView.EVENT.ProfileBtnClicked, this.OnProfileBtnClicked);
            this.mainSceneView.BindEvent(LobbyView.EVENT.RankingBtnClicked, this.OnRankingBtnClicked);
            this.mainSceneView.BindEvent(LobbyView.EVENT.PackageBtnClicked, this.OnPackageBtnClicked);
            this.mainSceneView.BindEvent(LobbyView.EVENT.PassIconInit, this.OnPassIconInitialized);
            this.mainSceneView.BindEvent(LobbyView.EVENT.ScoreModeBtnClicked, this.OnScoreModeBtnClicked);
            this.mainSceneView.BindEvent(LobbyView.EVENT.ScoreModeStartBtnClicked, this.OnScoreModeStartBtnClicked);
            this.mainSceneView.BindEvent(LobbyView.EVENT.NormalMissionBtnClicked, this.OnNormalMissionBtnClicked);
            this.mainSceneView.BindEvent(LobbyView.EVENT.EventMissionBtnClicked, this.OnEventMissionBtnClicked);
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
                    p.stageLevel = this._nextPlayInfo.stageLevel;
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

        private void OnScoreModeBtnClicked(int arg, object selfObj)
        {
            //안전장치.
            if (SBDataSheet.Instance.GameConfig.ContainsCode(18))
            {
                int state = SBDataSheet.Instance.GameConfig[18].integerValue;
                //신규 모드 활성화 / 비활성화
                //(1 - 활성화 / 2 - 잠금 / 3 - 제거)

                if(state == 2 || state == 3)
                {
                    return;
                }
            }
            
            BeforeStartScoreModePopup.Params p = new BeforeStartScoreModePopup.Params();
            if (GameStorage.ScoreModeStorage.NotExpiredSeasons == null || GameStorage.ScoreModeStorage.NotExpiredSeasons.Count == 0)
            {
                ViewController.OpenConfirmPopup("알림", "시즌중이 아닙니다.\n다음 시즌을 기다려주세요.", (isOk) =>
                {
                    //진행중인 스코어모드 다시 계산하고 View Refresh.
                    GameStorage.ScoreModeStorage.UpdateDisplayList();
                    this.CheckScoreModeButtonState();
                });

                return;
            }

            var data = GameStorage.ScoreModeStorage.NotExpiredSeasons[0];

            if (SBTime.Instance.ServerTime >= data.DT_StartAt && SBTime.Instance.ServerTime <= data.DT_AdjustEndAt)
            {
                var networkManager = GameScene.Instance.NetworkManager;

                LoadingIndicator.Show();

                CommonProcessController.SeasonRank(data.Code, (success) =>
                {
                    if (success)
                    {
                        p.scoreModeInfoCode = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
                        p.lobbyView = this.mainSceneView as LobbyView;

                        if (GameStorage.ScoreModeStorage.LastExpiredSeason == null)
                        {
                            LoadingIndicator.Hide();

                            GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.HeartGoldDia);
                            
                            Popup.Load("Ingame/BeforeScoreMode/BeforeStartScoreModePopup", p, (popup, result) =>
                            {
                                GameScene.Instance.GoodsView.gameObject.SetActive(true);
                            });
                        }
                        else
                        {
                            CommonProcessController.SeasonRank(GameStorage.ScoreModeStorage.LastExpiredSeason.Code, (success) =>
                            {
                                LoadingIndicator.Hide();

                                GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.CloverGoldDia);
                                
                                if (success)
                                {
                                    Popup.Load("Ingame/BeforeScoreMode/BeforeStartScoreModePopup", p, (popup, result) =>
                                    {
                                        GameScene.Instance.GoodsView.gameObject.SetActive(true);
                                    });
                                }
                                else
                                {
                           
                                    SBDebug.Log("실패.");
                                }
                            });
                        }
                    }
                    else
                    {
                        LoadingIndicator.Hide();
                        SBDebug.Log("실패.");
                    }
                });
            }
            else
            {
                ViewController.OpenConfirmPopup("알림", "시즌중이 아닙니다.\n다음 시즌을 기다려주세요.", (isOk) =>
                {
                    //진행중인 스코어모드 다시 계산하고 View Refresh.
                    GameStorage.ScoreModeStorage.UpdateDisplayList();
                    this.CheckScoreModeButtonState();
                });

                return;
            }  
        }

        private void OnPassIconInitialized(int key, object data)
        {
            LobbyView lobbyView = this.mainSceneView as LobbyView;
            this.passEffect.Init(
                lobbyView.StartButtonObj, 
                lobbyView.passIconObj, 
                lobbyView.passKeyIconTexture
            );
        }

        // 노말 미션 버튼 클릭.
        private void OnNormalMissionBtnClicked(int arg, object selfObj)
        {
            SBDebug.LogColor(Color.yellow, "OnNormalMissionBtnClicked");

            if (GameStorage.MissionStorage.DailyWeeklyMissionUserDataSetTime.Day != SBTime.Instance.ServerTime.Day)
            {
                ViewController.OpenConfirmPopup(129, (isOk) =>
                {
                    OpenMissionPopup();
                });
            }
            else
            {
                OpenMissionPopup();
            }


            void OpenMissionPopup()
            {
                LoadingIndicator.Show();

                GameStorage.MissionStorage.UpdateDailyMissionData();
                GameStorage.MissionStorage.UpdateWeeklyMissionData();

                CommonProcessController.WeekdailyMission((responseCode) =>
                {
                    LoadingIndicator.Hide();
                    if (responseCode == ResponseCode.OK)
                    {
                        MissionPopup.Params p = new MissionPopup.Params();

                        MissionStorage mission = GameStorage.Instance.GetStorage<MissionStorage>();


                        p.title = mission.DailyMissionData.TitleLocale;
                        p.titleImage = mission.DailyMissionData.TitleImage;
                        p.timeFunc = () =>
                        {
                            return SBTime.Instance.ServerTime;
                        };
                        p.endTime = mission.DailyMissionData.MissionEndTime;
                        p.rewardTitle = mission.DailyMissionData.ClearRewardTitle;
                        p.rewardQuantity = mission.DailyMissionData.ClearRewardQuantity;
                        p.rewardIcon = mission.DailyMissionData.ClearRewardImage;
                        p.rewardTitleTop = LocaleController.GetMissionLocale(1);
                        p.allClearCount = mission.DailyMissionData.ClearAllCount;
                        p.clearCount = mission.DailyMissionData.ClearCount;
                        p.datas = mission.DailyMissionData.Missions;
                        p.rewardTitleIcon = TextureController.GetTexturePath(SBDataSheet.Instance.MissionResource[2]);
                        p.rewardstatus = mission.DailyMissionData.ClearStatus;
                        p.tap_daily = LocaleController.GetMissionLocale(50);
                        p.tap_weekly = LocaleController.GetMissionLocale(51);

                        p.dailyCount = mission.RewardableDailyMissionCount;
                        p.weeklyCount = mission.RewardableWeeklyMissionCount;
                        p.IsClearRewardBoxItem = mission.DailyMissionData.IsClearRewardBoxItem;
                        p.itemBoxes = mission.DailyMissionData.ClearRewardBoxItems;
                        p.missionCode = mission.DailyMissionData.MissionInfoSheetData.Code;
                        p.missionType = type.MissionType.Daily;
                        Popup.Load("Mission/MissionPopup", p, (popup, result) => { });
                    }
                    else if(responseCode == ResponseCode.GameCanNotFoundMission)
                    {
                        ViewController.OpenConfirmPopup(129, (isOk) =>
                        {
                            GameStorage.MissionStorage.UpdateDailyMissionData();
                            GameStorage.MissionStorage.UpdateWeeklyMissionData();
                        });
                    }
                    else
                    {
                        // 에러코드 팝업 뜰 예정.
                    }

                });
            }
        }

        // 이벤트 미션 버튼 클릭.
        private void OnEventMissionBtnClicked(int arg, object selfObj)
        {
            SBDebug.LogColor(Color.green, "OnEventMissionBtnClicked");

            if (GameStorage.MissionStorage.IsCheckEventMissionEnd())
            {
                // 이벤트 미션 데이터 업데이트.
                ViewController.OpenConfirmPopup(129, (isOk) =>
                {
                    GameStorage.MissionStorage.UpdateEventMissionDataList();
                    OpenMissionPopup();
                });  
            }
            else
            {
                OpenMissionPopup();
            }

            void OpenMissionPopup()
            {
                LoadingIndicator.Show();

                CoroutineTaskManager.AddTask(CommonProcessController.RequestUpdateEventMissionInfo((success) =>
                {
                    LoadingIndicator.Hide();
                    if (success)
                    {
                        MissionStorage missionStorage = GameStorage.Instance.GetStorage<MissionStorage>();

                        var eventMissionInfoDataList = missionStorage.EventMissionDisplayList;

                        EventMissionInfoPopup.Params p = new EventMissionInfoPopup.Params();

                        p.title = LocaleController.GetMissionLocale(6);
                        p.eventMissionsList = eventMissionInfoDataList;
                        p.bottomTitle = LocaleController.GetMissionLocale(7);
                        p._titleImage = TextureController.GetTexturePath(SBDataSheet.Instance.MissionResource[1]);
                        p.missionType = type.MissionType.Event;
                        Popup.Load("Mission/EventMissionInfoPopup", p, (popup, result) => { });
                    }
                    else
                    {
                        // 통신, 서버 에러. 에러 팝업 추가 필요.
                    }
                }));
            }
        }

        //global event
        private void AddNotify()
        {
            BroadcastTunnel<string, bool>.Add("com.snowballs.SWAT.player.ConsumeItem", this.ResourceChanged);
            BroadcastTunnel<string, int>.Add("com.snowballs.SWAT.ProfileChanged", this.OnProfileChanged);
        }

        private void OnProfileChanged(int profileCode)
        {
            this.ProfileInit();
        }

        private void RemoveMainViewEvents()
        {
            this.mainSceneView.RemoveEvent(LobbyView.EVENT.IngameBtnClicked);
            this.mainSceneView.RemoveEvent(LobbyView.EVENT.MailBoxBtnClicked);
            this.mainSceneView.RemoveEvent(LobbyView.EVENT.ProfileBtnClicked);
            this.mainSceneView.RemoveEvent(LobbyView.EVENT.AttendanceBtnClicked);
            this.mainSceneView.RemoveEvent(LobbyView.EVENT.RankingBtnClicked);
            this.mainSceneView.RemoveEvent(LobbyView.EVENT.PackageBtnClicked);
            this.mainSceneView.RemoveEvent(LobbyView.EVENT.PassIconInit);
        }

        private void RemoveNotify()
        {
            BroadcastTunnel<string, bool>.Remove("com.snowballs.SWAT.player.ConsumeItem", this.ResourceChanged);
            BroadcastTunnel<string, int>.Remove("com.snowballs.SWAT.ProfileChanged", this.OnProfileChanged);
            BroadcastTunnel<string, int>.Remove("com.snowballs.SWAT.DayChanged", this.CheckNewEvents);
        }

        private void ResourceChanged(bool isReload = true)
        {
            GameScene.Instance.RefreshGoodsView();
        }

        public void OnPassBtnClicked(int buttonIndex, object data)
        {
            LobbyIcon lobbyIcon = data as LobbyIcon;
            LobbyView lobbyView = this.mainSceneView as LobbyView;
            
            if(lobbyIcon == null) return;

            PassPopup.Params p = new PassPopup.Params();

            EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
            var eventData = eventStorage.GetPassEventData(lobbyIcon.PassID);
            
            SBDebug.Log(eventData);
            p.passDto = eventData.passDto;
            p.passDto.rewards = eventData.playerRewards.ToArray();
            p.passCode = eventData.Code;
            p.passInfo = eventData.passInfo;
            p.passReward = eventData.playerRewards;
            p.passIconObj = lobbyView.passIconObj;
            
            Popup.Load("Event/Pass/PassPopup", p, (popup, result) =>
            {
                if (result.args != null)
                {
                    bool isReOpen = (bool)result.args;
                    if (isReOpen)
                    {
                        OnPassBtnClicked(buttonIndex, data);
                    }
                }
            });
        }
        
        private void OnRankingBtnClicked(int arg1, object arg2)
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
                    Popup.Load("Ranking/RankingPopup", p, (popup, result) =>
                    {

                    });
                }
            });
        }

        private void OnMailBoxBtnClicked(int arg1, object arg2)
        {
            LoadingIndicator.Show();

            GamePost.GetList((response =>
            {
                LoadingIndicator.Hide();
                if (response.code == (int)ResponseCode.OK)
                {
                    MailBoxPopup.Params p = new MailBoxPopup.Params();
                    p.Code = 1;
                    p.adRewardHeaderLocaleCode = 10001;
                    p.adRewardDescLocaleCode = 10002;
                    p.viewBtnLocaleCode = 10003;
                    p.receiveBtnLocaleCode = 10004;
                    p.moveBtnLocaleCode = 10005;
                    p.footerDescLocaleCode = 10006;
                    p.posts = response.data.posts;
                    Popup.Load("MailBox/MailBoxPopup", p, (popup, result) => 
                    {
                        GameScene.Instance.NewMarkMailBox();
                    });
                }
                else
                {
                    //response error
                }
            }));
        }
        
        private void OnPackageBtnClicked(int evt, object data)
        {
            LobbyIcon lobbyIcon = data as LobbyIcon;
            
            int packageID = lobbyIcon.ProductID;
            ViewController.OpenRecommendPackagePopup(packageID);
        }

        private void OnIngameBtnClicked(int evt, object go)
        {
            LobbyView lobbyView = this.mainSceneView as LobbyView;
            this.OpenBeforeStartPopup();
        }

        private void OpenBeforeStartPopup()
        {
            GoodsEffects.instance.StopGoodsEffect();
            
            InGameController.isScoreModeSelected = false;
            InGameController.isTestStageMode = false;
            
            GameScene.Instance.GoodsView.gameObject.SetActive(true);
            
            // 1. 인게임에서 사용할 아이템 선택 팝업
            // 2. FadeIn 연출
            // LobbyView lobbyView = (LobbyView)this.mainSceneView;
            BeforeStartPopup.Params p = new BeforeStartPopup.Params();

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            p.Code = 20;
            p.playerLocale = playerStorage.Locale;
            p.headerArgs = new string[] { this._nextPlayInfo.stageLevel.ToString() }; //레벨 넣어야함.            
            p.missionDatas = new BeforeStartPopup.MissionData[3];
            p.stageMode = this._nextPlayInfo.stageMode;
            p.stageDifficult = SBDataSheet.Instance.StageInfo[this._nextPlayInfo.stageLevel].StageDifficult;
            p.isCloseBtnNeed = true;

            p.isADAvailable = GameStorage.ADStorage.IsEnable(ADType.Move);
            
            string stageFilePath = String.Empty;
            if (this._nextPlayInfo.stageMode == StageMode.NORMAL)
            {
                string stageFileLocaleAddress = SBDataSheet.Instance
                    .StageInfo[this._nextPlayInfo.stageLevel]
                    .CollectionAddress;
                stageFilePath = AssetPathController.PATH_FOLDER_ASSETS + stageFileLocaleAddress;
            }
            else if(this._nextPlayInfo.stageMode == StageMode.CHALLENGE)
            {
                string stageFileLocaleAddress = SBDataSheet.Instance
                    .ChallengeStage[this._nextPlayInfo.stageLevel]
                    .CollectionAddress;
                stageFilePath = AssetPathController.PATH_FOLDER_ASSETS + stageFileLocaleAddress;
            }
            else if (this._nextPlayInfo.stageMode == StageMode.INFINITE)
            {
                //무한모드는 도전 모드 중 무작위 스테이지 하나를 플레이한다.
                string stageFileLocaleAddress = SBDataSheet.Instance
                    .ChallengeStage[this._nextPlayInfo.stageLevel]
                    .CollectionAddress;
                stageFilePath = AssetPathController.PATH_FOLDER_ASSETS + stageFileLocaleAddress;
            }

            try {
                string json = String.Empty;
                if (File.Exists(stageFilePath))
                {
                    json = System.IO.File.ReadAllText(stageFilePath);   
                }
                else
                {
                    json = Resources.Load<TextAsset>(stageFilePath).text;
                }
                
                JObject obj = JObject.Parse(json);
                JArray clears = obj["clears"] as JArray;
                
                if (clears != null)
                {
                    int index = 0;
                    foreach (var jToken in clears)
                    {
                        var o = (JObject)jToken;
                        Clear clear = new Clear();
                        clear.FromJObject(o);

                        string iconPath = GetClearIconName(clear.type);
                        
                        if (!string.IsNullOrEmpty(iconPath) && (clear.total != 0))
                        {
                            var texture = Resources.Load(
                                "Blocks/MissionIcon/" + GetClearIconName(clear.type), 
                                typeof(Texture2D)) as Texture2D;
                            p.missionDatas[index] = new BeforeStartPopup.MissionData(
                                texture, 
                                clear.total
                            );
                        }
                        else
                        {
                            p.missionDatas[index] = new BeforeStartPopup.MissionData(
                                null,
                                0
                            );
                        }
                        index++;
                    }
                }
            } catch (Exception e) {
                Debug.Log(e.ToString());
            }
            
            GameScene.Instance.LockBackButton();
            GoodsView.Instance.HideHeartPlusIcon();
            
            Popup.Load("Ingame/BeforeStartPopup", p, (popup, result) =>
            {
                //인게임 진입시작...
                if (result.isOnOk)
                {
                    GameScene.Instance.GoodsView.gameObject.SetActive(false);
                    GameScene.Instance.MaskController.OnFadeIn(false, () =>
                    {
                        List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();
                        
                        int loadingImageIndex = UnityEngine.Random.Range(1, 16);
                        var imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.TutorialResource[loadingImageIndex]);
                        pathList.Add(imagePath);

                        TextureController.PreloadTexture(pathList, (result) =>
                        {
                            //로비로 이동
                            IngameDesPopup.Params p = new IngameDesPopup.Params();
                            p.interval = 2f;
                            p.stageLevel = this._nextPlayInfo.stageLevel;
                            p.imagePath = imagePath;

                            SceneController.OpenScene(SceneController.Scene.InGame, () =>
                            {
                                GameScene.Instance.MaskController.OffMask();
                                Popup.Load("Loading/IngameLoadingPopup", p, (popup, result) =>
                                {
                                    this.CheckTutorial();
                                    GameScene.Instance.UnLockBackButton();
                                });
                            });
                        });
                    });
                }
                else
                {
                    GameScene.Instance.GoodsView.gameObject.SetActive(true);
                    GoodsView.Instance.ShowHeartPlusIcon();
                }
            });

            string GetClearIconName(ClearType type)
            {
                if ((int)type == 0)
                {
                    return String.Empty;
                }
                string iconName = ((int)type).ToString();
                SBDebug.Log("Icon Name : " + iconName);
                return iconName;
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

            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_profile", 1);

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

        private void OnAttendanceBtnClicked(int arg1, object data)
        {
            LobbyIcon lobbyIcon = data as LobbyIcon;
            int eventCode = lobbyIcon.DaillyBonusID;
            
            AttendanceCheckPopup.Params p = new AttendanceCheckPopup.Params();
            p.notReceiveRewardCommentLocale = SBDataSheet.Instance.DailyBonusInfo[eventCode].DesLocale;
            p.alreadyReceiveRewardCommentLocale = 9997;
            p.bottomHeaderLocale = SBDataSheet.Instance.DailyBonusInfo[eventCode].CumRewardDesLocale;
            p.isCloseBtnNeed = true;
            p.lobbyIconCode = lobbyIcon.Code;
            p.isTimerExist = lobbyIcon.TimerUseBool;
            p.eventCode = eventCode;

            EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
            var targetEventData = eventStorage.GetDailyEventData(eventCode);
            if(targetEventData == null) return;
            
            p.dailyDto = targetEventData.dailyDto;
            p.dailyBonusInfoData = targetEventData.dailyBonusInfo;
            p.dailyRewardData = targetEventData.dailyRewards;
            p.dailyCumRewardData = targetEventData.dailyCumRewards;

            Popup.Load("Event/Attendance/AttendancePopup", p, (popup, result) =>
            {
                if (result.args != null)
                {
                    bool isReOpen = (bool)result.args;
                    if (isReOpen)
                    {
                        // OnAttendanceBtnClicked(arg1, data);
                        PopupRoot.Instance.CloseNoneResultAllPopup();
                    }
                }
            });
        }

        private void StateChange(STATE to)
        {
            this.SetState(to);
            LobbyView lobbyView = (LobbyView)this.mainSceneView;
            switch (to)
            {
                case STATE.ResizingCanvas:
                    //lobbyView.HideUI();
                    
                    GameScene.Instance.LockBackButton();
                    resolutionController.Open((() =>
                    {
                        this.StateChange(STATE.ResizingCanvasFinished);
                    }));
                    break;

                case STATE.ResizingCanvasFinished:
                    this.StateChange(STATE.UpdatePlayerInfo);
                    break;

                case STATE.UpdatePlayerInfo:
                    lobbyView.Refresh();
                    this.ProfileInit();
                    this.SetSideMenus();

                    GameStorage.ScoreModeStorage.InitImageSetDataDict();
                    
                    this.StateChange(STATE.MagazineReceiveEvent);
                    break;

                case STATE.MagazineReceiveEvent:
                    LoadingIndicator.Hide();
                    this.InitBanner();
                    this.PeekEvents();

                    this.OpenMagaZineRewardPopup();
                    break;
                
                case STATE.CheckStageModeChangeEvent:
                    this.PeekStageModeChangeEvents();
                    break;

                case STATE.DateCheck:
                    this.StateChange(STATE.UpdateStageButton);
                    break;

                case STATE.UpdateStageButton:
                    this.InitStartButton(lobbyView);                    

                    break;

                case STATE.AckCheck:
                    this.RequestUnreceivedRewards();
                    break;
                
                case STATE.CheckTutorialVideo:
                    this.CheckTutorialVideo();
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


                    StartCoroutine(this.ShowPassInfoChangeEffect());
                                        
                    GameScene.Instance.UnLockBackButton();

                    
                    lobbySceneGoldEffect = SceneController.previousSceneId == SceneController.Scene.InGame ? false : true; 
                    //GoodsView 갱신
                    this.ResourceChanged();

                    GameScene.Instance.GoodsView.gameObject.SetActive(true);
                    
                    //이벤트 오픈 팝업 처리
                    this.OpenEventNoticePopups(() => 
                    {
                        this.CheckSubscriptionPopup();
                    });

                    //다가올(예정) 이벤트를 대기한다.
                    var signal = new CancellableSignal(() => { return this == null; });
                    CoroutineTaskManager.AddTask(CheckNewEvents(signal));

                    this.WaitUpcomingDailyEvent();
                                 
                    if(GameStorage.PlayerStorage.StageClearHeartCount > 0)
                        StartCoroutine(ShowHeartIngameGainEffect());

                    if (GameStorage.PlayerStorage.StageClearGoldCount > 0)
                    {
                        StartCoroutine(ShowCoinEffect());                                              
                    }

                    if (GameStorage.PlayerStorage.StageClearGoldCount > 0 &&  box.activeSelf)
                    {                                               
                        StartCoroutine(InfiniteKey());
                    }


                    GameScene.Instance.HeartAutoCharger.CheckCondition();
                    GameScene.Instance.CloverAutoCharger.CheckCondition();

                    if (SceneController.previousSceneId == SceneController.Scene.InGame)
                    {
                        if (InGameController.isScoreModeSelected)
                        {
                            lobbyView.OnScoreModeBtn();
                        }
                    }
                    lobbySceneGoldEffect = true;
                    break;
            }
        }

        public void OpenEventNoticePopups(Action cb)
        {
            CoroutineTaskManager.AddTask(Task(cb));
            
            IEnumerator Task(Action cb)
            {
                bool isUrlMoved = false;
                yield return EventNoticePopupTask((res) =>
                {
                    isUrlMoved = res;
                });

                if (isUrlMoved)
                {
                    cb?.Invoke();
                    yield break;
                }
                
                yield return PassOpenNoticePopupTask();
            }

            IEnumerator EventNoticePopupTask(Action<bool> cb)
            {
                bool isFinished = false;
                bool isUrlMoved = false;
                if (GameStorage.EventNoticeTodayDate == SBTime.Instance.ServerTime.ToString("yyyyMMdd") || GameStorage.EventStorage.EventNoticeDisplayList.Count == 0)
                {
                    yield break;
                }
                else
                {
                    if (SceneController.previousSceneId == SceneController.Scene.Login)
                    {
                        EventNoticePopup.Params param = new EventNoticePopup.Params();
                        param.Code = 97;
                        param.lobbyView = this.mainSceneView as LobbyView;

                        var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();

                        param.contextLocaleCode = data[0].DesLocale;

                        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
                        Popup.Load("EventNoticePopup", param, (pop, result) =>
                        {
                            isFinished = true;
                            isUrlMoved = (bool)result.args;
                            cb?.Invoke(isUrlMoved);
                        });
                    }
                }
                yield return new WaitUntil(() => isFinished);
            }

            IEnumerator PassOpenNoticePopupTask()
            {
                //보여줄 패스가 없으면 생략
                EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
                var displayList = eventStorage.GetOpenedPassDisplayList();
                if(displayList == null) yield break;

                bool isFinished = false;
                
                //로그인 해서 첫 진입시...
                if (SceneController.previousSceneId == SceneController.Scene.Login)
                {
                    PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                    var passAppearInfo = playerStorage.PassAppearInfo;
                    
                    //test code
                    // passAppearInfo = null;
                    //end test code
                    
                    if (passAppearInfo == null)
                    {
                        this.OpenPassOpenNoticePopup(displayList, () => { isFinished = true; });
                    }
                    else if (!passAppearInfo.isAppeared)
                    {
                        this.OpenPassOpenNoticePopup(displayList, () => { isFinished = true; });
                    }
                    else isFinished = true;
                }
                
                yield return new WaitUntil(() => isFinished);
            }
        }
        
        private void OpenPassOpenNoticePopup(EventStorage.PassEventData displayList, Action cb)
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            PassOpenNoticePopup.Params popupParam = new PassOpenNoticePopup.Params();
            int openPopupResCode = displayList.passInfo.OpenPopUpRes;
            popupParam.eventLocaleCode = displayList.passInfo.NameLocale;

            if (openPopupResCode == 0) return;

            WWWFile.DownloadPath downloadPath = TextureController.GetTexturePath(displayList.passInfo.GetEventResourceByOpenPopUpRes());

            TextureController.GetTexture(downloadPath, false, (isSuccess, backgroundTexture) =>
            {
                popupParam.mainTexture = backgroundTexture;
                popupParam.toggleContextLocaleCode = 12802;
                popupParam.isCloseBtnNeed = true;
                popupParam.endTime = displayList.passInfo.DT_EndAt;
                
                Popup.Load("Event/Pass/PassOpenNoticePopup", popupParam, (popup, result) =>
                {
                    if (result.isOnOk)
                    {
                        LobbyView lobbyView = mainSceneView as LobbyView;
                        var passIconObj = lobbyView.GetPassIconObj(displayList.Code);
                        passIconObj.GetComponent<LobbySubMenuButtonView>().OnClick();
                    }
                    cb?.Invoke();
                });
            });
            
            PlayerStorage.PassOpenPopupAppearInfo appearInfo = new PlayerStorage.PassOpenPopupAppearInfo();
            appearInfo.isAppeared = true;
            appearInfo.passID = displayList.Code;

            playerStorage.PassAppearInfo = appearInfo;
        }

        private Coroutine _requestUnReceivedRewardsCoroutine;
        public void RequestUnreceivedRewards()
        {
            if(this._requestUnReceivedRewardsCoroutine != null) CoroutineTaskManager.RemoveTask(this._requestUnReceivedRewardsCoroutine);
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
                if(GameScene.unreceivedStageReward == null) yield break;
                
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
                                    var targetItem = GameScene.unreceivedStageReward.Find(x => x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedStageReward.Remove(targetItem);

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
            IEnumerator RequestUnreceivedDailyRewards()
            {
                if(GameScene.unreceivedDailyBonusReward == null) yield break;
                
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
                                    var targetItem = GameScene.unreceivedDailyBonusReward.Find(x => x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedDailyBonusReward.Remove(targetItem);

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
            IEnumerator RequestUnreceivedPassRewards()
            {
                if(GameScene.unreceivedPassReward == null) yield break;
                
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
                                    var targetItem = GameScene.unreceivedPassReward.Find(x => x.value == invokeDto.value);
                                    if (targetItem != null) GameScene.unreceivedPassReward.Remove(targetItem);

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
                                    var targetItem = GameScene.unreceivedCardGachaReward.Find(x => x.value == invokeDto.value);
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
                                    var targetItem = GameScene.unreceivedEtcReward.Find(x => x.resource == invokeDto.resource && x.value == invokeDto.value);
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

        private void PeekEvents()
        {
            IngameEventStackStorage eventStackStorage = GameStorage.Instance.GetStorage<IngameEventStackStorage>();
            var peekEvent = eventStackStorage.GetEvent(IngameEventStackStorage.EventType.StageClear);
            if (peekEvent == null)
            {
                Debug.Log("쌓인 이벤트가 없음");
            }
            else
            {
                if (peekEvent is IngameEventStackStorage.StageClearEventInfo)
                {
                    var clearInfo = peekEvent as IngameEventStackStorage.StageClearEventInfo;

                    if (clearInfo.stageMode == StageMode.NORMAL)
                    {
                        GameStorage.MagazineStorage.CheckMagazineReward(clearInfo.stageNum + 1);
                        GameStorage.MagazineStorage.CheckPictureReward(clearInfo.stageNum + 1);
                    }
                }

                eventStackStorage.RemoveEvent(peekEvent);
                Debug.Log("이벤트 Dequeue");
            }
        }


        private void OpenMagaZineRewardPopup()
        {
            if (GameStorage.MagazineStorage.MagazineRewards.Count == 0)
            {
                GameStorage.MagazineStorage.CheckSpecialMagazinePopup();
                this.OpenSpecialMagaZineRewardPopup();
            }
            else
            {
                // 로비 처음 들어올때 체크해서 있으면 띄우는 형식으로 구현하면 됨.
                MagazineReceivePopup.Params param = new MagazineReceivePopup.Params();
                param.Code = 51;

                var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
                var magazineData = SBDataSheet.Instance.StageMagazineInfo[GameStorage.MagazineStorage.MagazineRewards[0]];

                param.dummyHeaderText = String.Format(LocaleController.GetSystemLocale(34), magazineData.DesMinLevel, magazineData.DesMaxLevel);

                param.contextLocaleCode = data[0].DesLocale;
                param.contextArgs = new string[] { magazineData.DesMinLevel.ToString(), magazineData.DesMaxLevel.ToString(), LocaleController.GetLocale(magazineData.GetMagazineLocaleByNameLocale()) };
                param.yesBtnLocaleCode = data[1].DesLocale;

                param.imagePath = TextureController.GetTexturePath(magazineData.GetMagazineResourceByCoverImage());//  new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + magazineData.GetMagazineResourceByCoverImage().KoKRAddress);

                CommonProcessController.PlayVoice(AudioController.VoiceBundle.GetMagazine);

                Popup.Load("Album/MagazineReceivePopup", param, (pop, result) =>
                {
                    if (result.isOnOk)
                    {
                        GameStorage.MagazineStorage.MagazineRewards.RemoveAt(0);
                        OpenMagaZineRewardPopup();
                    }
                });
            }
        }


        private void OpenSpecialMagaZineRewardPopup()
        {
            if (GameStorage.MagazineStorage.SpecialMagazinePopupCodes.Count == 0)
            {
                this.OpenPictureRewardPopup();
            }
            else
            {
                // 로비 처음 들어올때 체크해서 있으면 띄우는 형식으로 구현하면 됨.
                MagazineReceivePopup.Params param = new MagazineReceivePopup.Params();
                param.Code = 51;

                var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
                var magazineData = SBDataSheet.Instance.SpecialMagazineInfo[GameStorage.MagazineStorage.SpecialMagazinePopupCodes[0]];

                param.dummyContext = string.Format(LocaleController.GetMagazineLocale(9999), LocaleController.GetLocale(magazineData.GetMagazineLocaleByTitleLocale()));
                param.yesBtnLocaleCode = data[1].DesLocale;

                param.imagePath = TextureController.GetTexturePath(magazineData.GetMagazineResourceByCoverImage());

                CommonProcessController.PlayVoice(AudioController.VoiceBundle.GetMagazine);

                string playerPrefsString = string.Format("SpecialMagazine_{0}", magazineData.Code);

                PlayerPrefs.SetString(playerPrefsString, "1");

                Popup.Load("Album/MagazineReceivePopup", param, (pop, result) =>
                {
                    GameStorage.MagazineStorage.SpecialMagazinePopupCodes.RemoveAt(0);
                    OpenSpecialMagaZineRewardPopup();
                });
            }
        }



        private void CheckSubscriptionPopup()
        {
            if(GameStorage.PlayerStorage.IsRenewSubscription)
            {
                SubscriptionRenewPopup.Params param = new SubscriptionRenewPopup.Params();

                param.Code = 17;

                var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();

                param.contextLocaleCode = data[0].DesLocale;
                param.imagePath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());
                param.yesBtnLocaleCode = data[1].DesLocale;

                var popup = Popup.Load("SubscriptionRenewPopup", param, (popup, result) =>
                {
                    if (result.isOnOk)
                    {

                    }
                });
            }
            else
            {
                if(GameStorage.PlayerStorage.IsRevokeSubscription)
                {
                    SubscriptionRevokePopup.Params param = new SubscriptionRevokePopup.Params();

                    param.Code = 18;

                    var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();

                    param.contextLocaleCode = data[0].DesLocale;
                    param.noBtnLocaleCode = data[1].DesLocale;
                    param.yesBtnLocaleCode = data[2].DesLocale;

                    var popup = Popup.Load("SubscriptionRevokePopup", param, (popup, result) =>
                    {
                        if (result.isOnOk)
                        {
                            LoadingIndicator.Show();
                            SceneController.OpenScene(SceneController.Scene.Shop, () =>
                            {
                                LoadingIndicator.Hide();
                            });
                        }
                    });
                }
            }
        }

        IEnumerator ShowCoinEffect()
        {
            yield return new WaitForSeconds(1.0f);
            while(true)
            {
                if (!PopupRoot.Instance.IsPopupExist()) { break; }
                yield return new WaitForSeconds(0.2f);
            }
            string countString = string.Format("+{0}", GameStorage.PlayerStorage.StageClearGoldCount.ConvertCommaString());
   
            GameScene.Instance.GoodsView.ShowGetGold(countString);

            int count = GameStorage.PlayerStorage.StageClearGoldCount / 100;

            if(GameStorage.PlayerStorage.StageClearGoldCount<1000 && GameStorage.PlayerStorage.StageClearGoldCount > 0)
            {
                count = 5;
            }
            else if (GameStorage.PlayerStorage.StageClearGoldCount <10000 && GameStorage.PlayerStorage.StageClearGoldCount > 1000)
            {
                count = 10;
            }

            GameScene.Instance.GoodsEffects.GoodsAnimate(
                count, 
                TailEffectType.Gold,
                2.0f,
                GameScene.Instance.GoodsView.NormalButtonPos.position,
                GameScene.Instance.GoodsView.GoldIconPos,
                 () =>
                 {
                     GameStorage.PlayerStorage.StageClearGoldCount = 0;
                 }
            );
            GameStorage.PlayerStorage.StageClearGoldCount = 0;
        }

        IEnumerator ShowHeartIngameGainEffect()
        {
            yield return new WaitForSeconds(1.0f);
            while (true)
            {
                if (!PopupRoot.Instance.IsPopupExist()) { break; }
                yield return new WaitForSeconds(0.2f);
            }
            
            int amount = GameStorage.PlayerStorage.StageClearHeartCount;
            if(amount <= 0) yield break;
            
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
                from.position,
                to.position,
                () =>
                {
                    GameStorage.PlayerStorage.StageClearHeartCount = 0;
                });
        }

        IEnumerator InfiniteKey()
        {
            yield return new WaitForSeconds(1.0f);

            //infiniteBoxKey.ShowEffect(
            //    gameStart.transform.position,
            //    box.transform.position);
        }

        IEnumerator ShowPassInfoChangeEffect()
        {
            yield return new WaitForSeconds(0.8f);

            while (true)
            {
                if (!PopupRoot.Instance.IsPopupExist()) { break; }
                yield return new WaitForSeconds(0.2f);
            }

            //활성화된 패스가 없으면 skip 한다.
            EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
            if(eventStorage.PassEventDisplayList == null || eventStorage.PassEventDisplayList.Count == 0) yield break;
            
            yield return new WaitForSeconds(1.0f);
            
            IngameEventStackStorage ingameEventStackStorage =
                GameStorage.Instance.GetStorage<IngameEventStackStorage>();

            var peekEvent = ingameEventStackStorage.GetEvent(IngameEventStackStorage.EventType.PassChange) 
                as IngameEventStackStorage.PassStateChangeEventInfo;
            if (peekEvent != null)
            {
                if(GameStorage.PlayerStorage.PlayerSubDto.pass == null) yield break;
                int passCode = GameStorage.PlayerStorage.PlayerSubDto.pass.code;
                
                //이벤트 기간이 종료되지 않은 경우 재생
                var dailyEventData = eventStorage.GetPassEventData(passCode);
                if(dailyEventData == null) yield break;
                
                if (dailyEventData.IsExpired())
                {
                    RefreshPassGaugeImmediately();
                    yield break;
                }
                
                //1. 열쇠 날라가는 이펙트
                //2. 로비 아이콘 게이지 상승
                //3. 레벨업 표시
                //4. 획득 가능한 보상 수량 갱신
                ingameEventStackStorage.ClearAllPassInfoEvents();
                
                LobbyView lobbyView = this.mainSceneView as LobbyView;
                
                PassEffect.EffectParam effectParam = new PassEffect.EffectParam();
                effectParam.eventInfo = peekEvent;
                effectParam.callback = () => { };
                this.passEffect.ShowEffect(effectParam);
            }
            else
            {
                //게이지만 갱신 시켜준다.
                RefreshPassGaugeImmediately();
            }
        }

        private void RefreshPassGaugeImmediately()
        {
            try
            {
                //게이지만 갱신 시켜준다.
                //pass 정보가 없을 수 있음
                LobbyView lobbyView = this.mainSceneView as LobbyView;
                PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                LobbySubMenuButtonView buttonView = lobbyView.passIconObj.GetComponent<LobbySubMenuButtonView>();
                buttonView.UpdateGauge(playerStorage.PlayerSubDto.pass.exp);
            }
            catch(Exception ex){ }
        }

        private void FixedUpdate()
        {
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.F1))
            {
                GameStorage.PlayerStorage.StageClearHeartCount = 1;
                StartCoroutine(ShowHeartIngameGainEffect());
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                PlayerPrefs.SetInt("InfiniteModePopupAppeared", 0);
                GameStorage.PlayerStorage.OpenInfiniteModeOpenPopup();
            }
            
            if (Input.GetKeyDown(KeyCode.W))
            {
                PlayerPrefs.SetInt("ChallengePopupAppeared", 0);
                GameStorage.PlayerStorage.OpenChallengeModeOpenPopup();
            }
#endif
        }

        /// <summary>
        /// 테스트용 패스 경험치 획득 이벤트
        /// </summary>
        private void DoDummyKeyIconEffect(int amount)
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            var peekEvent = new IngameEventStackStorage.PassStateChangeEventInfo(playerStorage.PlayerSubDto.pass);
            peekEvent.prevPassDto = new PassDto(
                peekEvent.prevPassDto.code, 
                peekEvent.prevPassDto.isPremium, 
                1, 
                8, 
                10, 
                0, 
                false, 
                false, 
                new PassRewardDto[0]
            );
            peekEvent.nextPassDto = new PassDto(
                peekEvent.prevPassDto.code, 
                peekEvent.prevPassDto.isPremium, 
                2, 
                0, 
                10, 
                0, 
                false, 
                false, 
                new PassRewardDto[0]
            );
            
            LobbyView lobbyView = this.mainSceneView as LobbyView;

            PassEffect.EffectParam effectParam = new PassEffect.EffectParam();
            effectParam.eventInfo = peekEvent;
            effectParam.eventInfo.amount = amount;
            lobbyView.passIconObj.GetComponent<LobbySubMenuButtonView>().UpdateGauge(1.0f);
            effectParam.callback = () => { };
            this.passEffect.ShowEffect(effectParam);
        }

        private void CheckTutorialVideo()
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            var targetStageInfo = playerStorage.PlayerDto.stages.ToList()
                .Find(x => x.mode == StageMode.NORMAL);

            if (targetStageInfo != null)
            {
                //SB_TUTORIAL 레벨이 1이고 Code 50의 튜토리얼 영상을 안본 상태 -> 튜토리얼 재생
                if (targetStageInfo.level == 1)
                {
                    if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(50))
                    {
                        GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(50, () =>
                        {
                            Debug.Log("50 Video Finished");
                            this.StateChange(STATE.Done);
                        });
                    }
                    else this.StateChange(STATE.Done);
                }
                //SB_TUTORIAL 레벨이 2이고 Code 51 튜토리얼 영상을 안본 상태 -> 튜토리얼 재생
                else if (targetStageInfo.level == 2)
                {
                    if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(51))
                    {
                        GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(51, () =>
                        {
                            Debug.Log("51 Video Finished");
                            this.StateChange(STATE.Done);
                        });
                    }
                    else this.StateChange(STATE.Done);
                }
                else this.StateChange(STATE.Done);
            }
            else this.StateChange(STATE.Done);
        }

        /// <summary>
        /// 프로필 관련 처리
        /// </summary>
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
            portraitViewParams.onClickCallback = () =>
            {
                lobbyView.OnProfileBtn();
            };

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

        protected override void OnClose()
        {
            if (GameScene.Instance != null)
            {
                if(GameScene.Instance.GoodsView !=null)
                    GameScene.Instance.GoodsView.HideGetGold();
            }

            this.RemoveMainViewEvents();
            this.RemoveNotify();
            
            if(_requestUnReceivedRewardsCoroutine != null)
                CoroutineTaskManager.RemoveTask(_requestUnReceivedRewardsCoroutine);
            
            StopAllCoroutines();

            DOTween.Kill("icon");
            DOTween.Kill("Goods");
            GoodsView.Instance.SetCanvasAlpha(1f);
            DOTween.Kill("Profile");
        }

        //좌측, 우측 사이드 메뉴 세팅
        //서버에서 가져온 orderIndex와 texture 정보로 세팅한다.
        private void SetSideMenus()
        {
            var lobbyIconValues = SBDataSheet.Instance.LobbyIcon.Values.ToList();

            EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
            
            List<LobbyIcon> leftLobbyIcons = new List<LobbyIcon>();
            List<LobbyIcon> rightLobbyIcons = new List<LobbyIcon>();
            foreach (LobbyIcon lobbyIcon in lobbyIconValues)
            {
                //일일 이벤트에 대한 필터링
                if (lobbyIcon.LobbyIconType == 3)
                {
                    int dailyEventID = lobbyIcon.DaillyBonusID;
                    bool isExist = eventStorage.DailyEventDisplayList.Exists(x => x.dailyDto.code == dailyEventID);
                    if(!isExist) continue;
                }
                else if (lobbyIcon.LobbyIconType == 4)
                {
                    int passID = lobbyIcon.PassID;
                    bool isExist = eventStorage.PassEventDisplayList.Exists(x => x.passDto.code == passID);
                    if(!isExist) continue;
                }
                else if ((LobbyIconType)lobbyIcon.LobbyIconType == LobbyIconType.EventMission)
                {
                    if (GameStorage.MissionStorage.EventMissionDisplayList != null)
                    {
                        if (GameStorage.MissionStorage.EventMissionDisplayList.Count == 0)
                        {
                            GameStorage.MissionStorage.UpdateEventMissionDataList();
                        }

                        bool isExist = false;

                        for (int i = 0; i < GameStorage.MissionStorage.EventMissionDisplayList.Count; i++)
                        {
                            if (GameStorage.MissionStorage.EventMissionDisplayList[i].IsEventTime)
                            {
                                isExist = true;
                                break;
                            }
                        }

                        if (!isExist)
                        {
                            continue;
                        }
                    }

                }

                //left side
                if (lobbyIcon.SideSelect == 1) leftLobbyIcons.Add(lobbyIcon);
                //right side
                else if (lobbyIcon.SideSelect == 2) rightLobbyIcons.Add(lobbyIcon);
            }
            
            LobbyView lobbyView = (LobbyView)this.mainSceneView;
            
            LobbySubMenu.Params leftSubMenuParam = new LobbySubMenu.Params();
            leftSubMenuParam.lobbyView = lobbyView;
            leftSubMenuParam.iconDatas = leftLobbyIcons
                .OrderBy(x => x.SideSelect)
                .ToList();
            lobbyView.leftSubMenu.Refresh(leftSubMenuParam, OnClickSideBtn);

            
            LobbySubMenu.Params rightSubMenuParam = new LobbySubMenu.Params();
            rightSubMenuParam.lobbyView = lobbyView;
            rightSubMenuParam.iconDatas = rightLobbyIcons
                .OrderBy(x => x.OrderIndex)
                .ToList();
            lobbyView.rightSubMenu.Refresh(rightSubMenuParam, OnClickSideBtn);
        }

        private void AddDummyEvent(ref List<LobbyIcon> iconList)
        {
            LobbyIcon lobbyIcon = new LobbyIcon();
            lobbyIcon.Code = 10;
            lobbyIcon.LobbyIconType = 4;
            lobbyIcon.SideSelect = 2;
            lobbyIcon.OrderIndex = 2;
            lobbyIcon.IconBgImage = 1;
            lobbyIcon.IconImage = 103;
            lobbyIcon.TimerUseBool = false;
            lobbyIcon.TimerImage = 0;
            lobbyIcon.FxUseBool = true;
            lobbyIcon.ExpUseBool = true;
            lobbyIcon.RewardUseBool = true;
            lobbyIcon.PassID = 1;
            iconList.Add(lobbyIcon);
        }

        private void OnClickSideBtn(int btnCode, LobbyIcon lobbyIconData)
        {
            LobbyView lobbyView = (LobbyView)this.mainSceneView;
            switch ((LobbyIconType)btnCode)
            {
                //랭킹
                case LobbyIconType.Ranking:
                    lobbyView.OnRankingBtn();
                    break;
                //우편
                case LobbyIconType.Mail:
                    lobbyView.OnMailBoxBtn();
                    break;
                //출석
                case LobbyIconType.Attendance:
                    lobbyView.OnAttendanceBtn(lobbyIconData);
                    break;
                //패스
                case LobbyIconType.Pass:
                    lobbyView.OnPassBtn(lobbyIconData);
                    break;
                //패키지
                case LobbyIconType.Package:
                    lobbyView.OnPackageBtn(lobbyIconData);
                    break;
                // 상시 미션(일일, 주간)
                case LobbyIconType.NormalMission:
                    lobbyView.OnNormalMissionBtn(lobbyIconData);
                    break;
                // 이벤트 미션
                case LobbyIconType.EventMission:
                    lobbyView.OnEventMissionBtn(lobbyIconData);
                    break;
            }
        }

        private PlayerStorage.LoadNextPlayInfoResult _nextPlayInfo;
        private void InitStartButton(LobbyView lobbyView)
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

            this._nextPlayInfo = nextPlayInfo;

            LobbyStageButtonView.Params buttonParam = new LobbyStageButtonView.Params();
            buttonParam.stageLevel = this._nextPlayInfo.stageLevel;
            buttonParam.stageMode = this._nextPlayInfo.stageMode;

           
            if (this._nextPlayInfo.stageMode == StageMode.INFINITE)
            {
                playerStorage.OpenInfiniteModeOpenPopup();
            }
            else if (this._nextPlayInfo.stageMode == StageMode.CHALLENGE)
            {
                playerStorage.OpenChallengeModeOpenPopup();
            }
            

            if (this._nextPlayInfo.stageMode == StageMode.NORMAL)
            {
                buttonParam.stageDifficult = SBDataSheet.Instance.StageInfo[this._nextPlayInfo.stageLevel].StageDifficult;
            }

            this.lobbyStageButtonView.OnRefresh(buttonParam);

            if (nextPlayInfo.stageMode == StageMode.INFINITE)
            {
                lobbyView.infiniteModeButtonView
                    .UpdateGauge(playerStorage.InfiniteModeTicket);
            }

            playerStorage.prevIngameResult = null;
            playerStorage.newStageInfo = null;
            
            this.StateChange(STATE.AckCheck);
        }
        
        private void CheckTutorial()
        {
            //노말모드가 아니면 skip
            if (InGameController.selectedStageDto.mode != StageMode.NORMAL)
            {
                GameScene.Instance.sceneCam.enabled = false;
                InGameController.IsInGameCameraOn = true;
                return;
            }

            //SB_TUTORIAL 인게임 튜토리얼이 필요한 경우 -> 튜토리얼 재생
            var tutorialManager = GameScene.Instance.TutorialManager;
            bool isTutorialExist = tutorialManager.IsIngameTutorialExist(InGameController.selectedStageDto.level);

            if (isTutorialExist)
            {
                int targetTutorialCode = tutorialManager.GetIngameTutorialCode(InGameController.selectedStageDto.level);
                if (targetTutorialCode != -1)
                {
                    if (!tutorialManager.IsAlreadyWatchedTutorial(targetTutorialCode))
                    {
                        tutorialManager.OpenIngameTutorialVideo(InGameController.selectedStageDto.level,
                            targetTutorialCode, () =>
                            {
                                GameScene.Instance.sceneCam.enabled = false;
                                InGameController.IsInGameCameraOn = true;
                            });
                    }
                    else
                    {
                        GameScene.Instance.sceneCam.enabled = false;
                        InGameController.IsInGameCameraOn = true;
                    }
                }
                else 
                { 
                    GameScene.Instance.sceneCam.enabled = false;
                    InGameController.IsInGameCameraOn = true;
                }
            }
            else 
            { 
                GameScene.Instance.sceneCam.enabled = false;
                InGameController.IsInGameCameraOn = true;
            }
        }

        /// <summary>
        /// 다가올 일일출석 이벤트를 대기한다.
        /// </summary>
        private void WaitUpcomingDailyEvent()
        {
            //날짜가 바뀔 때마다 체크하여 이벤트 기간에 진입하는 경우 프로토콜 호출
            BroadcastTunnel<string, int>.Add("com.snowballs.SWHJ.DayChanged", this.CheckNewEvents);
        }

        private Func<DateTime> timeFunc = () => { return SBTime.Instance.ServerTime; };
        IEnumerator CheckNewEvents(CancellableSignal signal)
        {
            do
            {
                if (this == null) { yield break; }
                yield return new WaitForSeconds(60f);
                if (this == null) { yield break; }
                
                this.CheckNewEvents();
            } while (true);
        }

        private void CheckNewEvents(int arg = 0)
        {
            SBDebug.Log("CheckNewEvents");

            EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
            var now = this.timeFunc();
            if (GameStorage.DailyDtoUpdatedTime.Day < now.Day)
            {
                SBDebug.Log("Day Changed!!!");
                eventStorage.ResetDailyEventStorageAfterDayChanged();
                GameStorage.DailyDtoUpdatedTime = now;
            }
            
            var upcomingDailyEvents = eventStorage.GetNewDailyEvents();

            if (upcomingDailyEvents == null || upcomingDailyEvents.Count == 0)
            {
                SBDebug.Log("On CheckNewEvents. But no upcoming dailyEvent List");
            }

            var upcomingPassEvents = eventStorage.GetUpcomingPassEvents();

            if (upcomingPassEvents == null || upcomingPassEvents.Count == 0)
            {
                SBDebug.Log("On CheckNewEvents. But no upcoming passEvent List");
            }
            
            SBDebug.Log(string.Format("On CheckNewEvents. Upcoming DailyEvent exist! count : {0}", upcomingDailyEvents.Count));
            StartCoroutine(RequestTask(() =>
            {
                if((upcomingDailyEvents.Count == 0) && (upcomingPassEvents == null || upcomingPassEvents.Count == 0)) return;
                
                SBDebug.Log("Refresh Side Menu");
                this.SetSideMenus();
                
                if (upcomingPassEvents != null)
                {
                    var passEventData = eventStorage.GetPassEventData(upcomingPassEvents[0].Code);
                    this.OpenPassOpenNoticePopup(passEventData, () => { });
                }
            }));

            IEnumerator RequestTask(Action cb)
            {
                foreach (DailyBonusInfo dailyBonusInfo in upcomingDailyEvents)
                {
                    SBDebug.Log(string.Format("Upcoming DailyEvent code : {0}", dailyBonusInfo.Code));

                    bool isFinished = false;
                    eventStorage.RequestDailyDtoFromProtocol(dailyBonusInfo.Code, dailyDto =>
                    {
                        EventStorage.DailyEventData newEventData = new EventStorage.DailyEventData();
                        newEventData.dailyDto = dailyDto;
                        newEventData.dailyBonusInfo = SBDataSheet.Instance.DailyBonusInfo[dailyDto.code];
                        newEventData.dailyCumRewards = newEventData.dailyBonusInfo.GetDailyCumReward();
                        newEventData.dailyRewards = newEventData.dailyBonusInfo.GetDailyReward();
                        
                        eventStorage.DailyEventDisplayList.Add(newEventData);
                        
                        isFinished = true;
                    });

                    yield return new WaitUntil(() => isFinished);
                }

                foreach (PassInfo passInfo in upcomingPassEvents)
                {
                    SBDebug.Log(string.Format("Upcoming passInfo code : {0}", passInfo.Code));

                    bool isFinished = false;
                    eventStorage.InitPlayerPassInfoFromProtocol(passInfo.Code, passDto =>
                    {
                        isFinished = true;
                    });
                    
                    yield return new WaitUntil(() => isFinished);
                }
                
                SBDebug.Log("RequestTask finished");
                cb?.Invoke();
            }
        }
        
        public void OnTestStageBtnClick()
        {
            BeforeStartTestStagePopup.Params p = new BeforeStartTestStagePopup.Params();
            Popup.Load("Ingame/TestStage/BeforeStartTestStagePopup", p, (popup, result) =>
            {
                
            });
        }

        public void onMissionTest()
        {            

            MissionStorage missionStorage = GameStorage.Instance.GetStorage<MissionStorage>();

            var eventMissionInfoDataList = missionStorage.EventMissionDisplayList;

            EventMissionInfoPopup.Params p = new EventMissionInfoPopup.Params();       
            
            p.title = LocaleController.GetMissionLocale(6);
            p.eventMissionsList = eventMissionInfoDataList;
            p.bottomTitle = LocaleController.GetMissionLocale(7);     
            p._titleImage = TextureController.GetTexturePath(SBDataSheet.Instance.MissionResource[1]);
            Popup.Load("Mission/EventMissionInfoPopup", p, (popup, result) => { });            
        }

        public void LanguageRank(Language language)
        {
            if(language == Language.ko)
            {
                rank_img.sprite = rankImage[0];
            }
            else
            {
                rank_img.sprite = rankImage[1];
            }
        }
    }
}
