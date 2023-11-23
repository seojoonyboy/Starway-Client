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
using System.Collections.Generic;
using Snowballs.Util;
using TMPro;
using UnityEngine.Networking;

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

        [SerializeField] private Slider volumSlider;
        [SerializeField] private TextMeshProUGUI volumText;

        [SerializeField] private RhythmLobbyMusicView musicView;

        private List<RhythmGameStorage.SongData> songData = new (); 

        float vla = 0;

        bool isClick = false;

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

            LoadingIndicator.Show();

            GameScene.Instance.AudioController.OpenPreviewBGM(() =>
            {
                //LoadingIndicator.Hide();
            });

            this.myLobbyView = (RhythmLoobyView)this.mainSceneView;

            instance = this;
            this.lobbyBackground.texture = Resources.Load<Texture2D>("NewUI_StarWay/X.Background/LobbyDefault_bg");

            SceneController.SetSceneInstance(this);

            this.StateChange(STATE.ResizingCanvas);
            Application.targetFrameRate = 60;

            volumSlider.value = GameStorage.RhythmBGM;
            vla = volumSlider.value;
            volumText.text = (vla * 100).ToString("F0") + " %";

            
        }

        void Start()
        {
            this.BindMainViewEvents();
            
            GameScene.Instance.TutorialManager.PlayTutorial(10, () =>
            {
                YesNoPopup.Params yesNoPopupParm = new YesNoPopup.Params();
                yesNoPopupParm.headerText = "안내";
                yesNoPopupParm.context = "튜토리얼 스테이지를 진행하시겠습니까?";
                yesNoPopupParm.yesBtnText = "진행하기";
                yesNoPopupParm.noBtnText = "건너뛰기";
                YesNoPopup popup = Popup.Load(
                    "System/YesNoPopup", 
                    yesNoPopupParm, 
                    (popup, result) =>
                    {
                        //튜토리얼 진행
                        if (result.isOnOk)
                        {
                            this.OnRhythmTutorialStart();
                        }
                    }
                ) as YesNoPopup;
                popup.RefreshUIText(yesNoPopupParm);
            });
        }

        void Update()
        {

#if UNITY_EDITOR
            if (Input.GetMouseButtonDown(0))
            {
                isClick = true;
            }

            if (isClick)
            {
                vla = volumSlider.value;
                volumText.text = (volumSlider.value * 100).ToString("F0") + " %";
            }

            if (Input.GetMouseButtonUp(0))
            {
                vla = Mathf.Floor(volumSlider.value * 100f) / 100f;
                GameStorage.RhythmBGM = vla;
                isClick = false;
                //musicView.PerviewVolume();
            }
#endif

#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            if(Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        isClick = true;
                        break;
                    case TouchPhase.Ended:
                        vla = Mathf.Floor(volumSlider.value * 100f) / 100f;
                        GameStorage.RhythmBGM = vla;
                        isClick = false;
                        musicView.PerviewVolume();
                        break;
                }


                if (isClick)
                {
                    vla = volumSlider.value;
                    volumText.text = (volumSlider.value * 100).ToString("F0") + " %";
                }
            }
#endif
        }

        private void BindMainViewEvents()
        {
            //this.myLobbyView.AlbumView.clickAction += (arg) => { this.OnClick((GameObject)arg); };
            this.myLobbyView.MusicView.clickAction += (arg) => { this.OnClick((GameObject)arg); };
            //this.myLobbyView.MusicView.clickAction += (arg) => { this.OnSelectSong((GameObject)arg); };
            //this.myLobbyView.MusicView.clickAction += (arg) => { this.OnSongRanking((GameObject)arg); };
            this.mainSceneView.BindEvent(RhythmLoobyView.EVENT.ProfileBtnClicked, this.OnProfileBtnClicked);
            
            this.musicView.BindEvent(RhythmLobbyMusicView.Event.Filter,(evt,arg) => { this.OnFilter((TMP_Dropdown)arg); });
            this.musicView.BindEvent(RhythmLobbyMusicView.Event.Order,(evt,arg) => { this.OnOrder((SwitchToggle)arg); });
        }

        RhythmLobbyMusicCellView itemScript2 = null;
        public void OnClick(GameObject arg)
        {

            // 클릭에 대한 처리            
            RhythmLobbyMusicCellView itemScript = arg.GetComponent<RhythmLobbyMusicCellView>();


            if (itemScript2 == null) 
            {
                //itemScript.GetComponent<RectTransform>().sizeDelta = new Vector2(1141f, 226f);
                //itemScript.GetComponent<RectTransform>().localPosition = new Vector3(80f, itemScript.transform.localPosition.y + 50f, 0);
                //itemScript.MainIcon.GetComponent<Image>().sprite = musicView.selectImage;
                //itemScript.highScorText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-735, 47);
                //itemScript.selectSong.SetActive(true);
                //itemScript.ranking.SetActive(true);
                GameScene.Instance.AudioController.GetRhythmPreviewAudioClip(itemScript.idCode);
                GameStorage.RhythmCode = itemScript.idCode;
                itemScript.isSelect = true;
                itemScript.SetSelect(true);
                itemScript2 = itemScript;
                GameStorage.RhythmSongPos = itemScript2.di;
            }
            else
            {
                if (itemScript2.di != itemScript.di)
                {
                    //itemScript2.GetComponent<RectTransform>().sizeDelta = new Vector2(872f, 155f);
                    //itemScript2.GetComponent<RectTransform>().localPosition = new Vector3(200f, itemScript2.transform.localPosition.y - 50f, 0);
                    //itemScript2.MainIcon.GetComponent<Image>().sprite = musicView.initImage;
                    //itemScript2.highScorText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-473f, 9);
                    //itemScript2.selectSong.SetActive(false);
                    //itemScript2.ranking.SetActive(false);
                    itemScript2.isSelect = false;
                    itemScript2.SetSelect(false);
                    itemScript2 = null;
                    //itemScript.GetComponent<RectTransform>().sizeDelta = new Vector2(1141f, 226f);
                    //itemScript.GetComponent<RectTransform>().localPosition = new Vector3(80f, itemScript.transform.localPosition.y + 50f, 0);
                    //itemScript.MainIcon.GetComponent<Image>().sprite = musicView.selectImage;
                    //itemScript.highScorText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-735, 47);
                    //itemScript.selectSong.SetActive(true);
                    //itemScript.ranking.SetActive(true);
                    itemScript.isSelect = true;
                    itemScript.SetSelect(true);
                    GameStorage.RhythmCode = itemScript.idCode;
                    itemScript2 = itemScript;
                    GameStorage.RhythmSongPos = itemScript2.di;
                }
                else if(musicView.ismove)
                {
                    itemScript2.GetComponent<RectTransform>().sizeDelta = new Vector2(872f, 155f);
                    itemScript2.GetComponent<RectTransform>().localPosition = new Vector3(200f, itemScript2.transform.localPosition.y - 50f, 0);
                    itemScript2.MainIcon.GetComponent<Image>().sprite = musicView.initImage;
                    itemScript2.highScorText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-473f, 9);
                    itemScript2.selectSong.SetActive(false);
                    itemScript2.ranking.SetActive(false);
                    itemScript2 = null;
                    itemScript.GetComponent<RectTransform>().sizeDelta = new Vector2(1141f, 226f);
                    itemScript.GetComponent<RectTransform>().localPosition = new Vector3(80f, itemScript.transform.localPosition.y + 50f, 0);
                    itemScript.MainIcon.GetComponent<Image>().sprite = musicView.selectImage;
                    itemScript.highScorText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-735, 47);
                    itemScript.selectSong.SetActive(true);
                    itemScript.ranking.SetActive(true);
                    itemScript2 = itemScript;
                    GameStorage.RhythmSongPos = itemScript2.di;
                }
                else
                {
                    SBDebug.Log(string.Format("<color=red>오류</color>"));
                }
            }            
        }        
        
        private void CheckFileSize(string filePath, Action<bool, string> callback)
        {
            string[] musicUrl = filePath.Split("?v=");

            StartCoroutine(GetFileSize(musicUrl[0], (size) =>
            {
                var mbSize = this.ToMegaByte(size);

                if (mbSize < 1.0d)
                {
                    mbSize = 1.0d;
                }

                string text  = string.Format(LocaleController.GetBuiltInLocale(2), mbSize);

                callback(true, text);
     
            }));
                
            IEnumerator GetFileSize(string url, Action<uint> resut)
            {
                UnityWebRequest uwr = UnityWebRequest.Head(url);
                yield return uwr.SendWebRequest();
                string size = uwr.GetResponseHeader("Content-Length");

                if (uwr.result != UnityWebRequest.Result.Success)
                {
                    SBDebug.Log("Download title image error : " + uwr.result);
                    if (resut != null)
                        resut(0);
                }
                else
                {
                    if (resut != null)
                        resut(Convert.ToUInt32(size));
                }
            }
        }
        
        private double ToMegaByte(uint byteSize)
        {
            const int scale = 1024;
            float mbSize = (float)byteSize / scale / scale;
            return Math.Round(mbSize, 2);
        }

        public void OnRhythmTutorialStart()
        {
            if(!GameStorage.RhythmGameStorage.IsTutorialSongMusicFileExist()) return;
            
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
            SceneController.OpenScene(SceneController.Scene.Orientation, () => { LoadingIndicator.Hide(); });
        }

        //리듬 시작! [프로토콜 보내고 인게임 진입]
        public void OnRhythmStart()
        {

            var data = SBDataSheet.Instance.RhythmUseItemInfo[1];
            PaymentItem item = (PaymentItem)SBDataSheet.Instance.ItemProduction[data.RythmUseItem].ConnectCode;

            if (GameStorage.PlayerStorage.GetCurrencyItemValue(item) >= data.RythmUseItemCnt)
            {
                var networkManager = GameScene.Instance.NetworkManager;

                RhythmStartDto dto = new RhythmStartDto(GameStorage.RhythmGameStorage.StartStageInfo.musicCode, (int)GameStorage.RhythmGameStorage.StartStageInfo.difficulty, false, (int)GameStorage.PlayerStorage.RhythmTicket, 1);

                RequestDto<RhythmStartDto> requestDto = new RequestDto<RhythmStartDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                LoadingIndicator.Show();
                networkManager.RhythmStart(requestDto, (response) =>
                {
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        BlackNormalFade.FadeOut(() =>
                        {
                        // 이거때문에 안됨. 공용으로 호출하게 수정필요.
                        GoodsView.Instance.canChangeView = true;

                            TextureController.ClearTextures();
                            Resources.UnloadUnusedAssets();
                            GC.Collect();

                        /*GameStorage.RhythmGameStorage.StartStageInfo = new RhythmGameStorage.StartStage();
                        GameStorage.RhythmGameStorage.StartStageInfo.difficulty = Artistar.Rhythm.Core.InGameLoadingData.DifficultyType.Normal;
                        GameStorage.RhythmGameStorage.StartStageInfo.type = Artistar.Rhythm.Core.InGameLoadingData.BackgroundType.BackgroundStage;
                        GameStorage.RhythmGameStorage.StartStageInfo.musicCode = 11;*/
                            GameStorage.RhythmGameStorage.StartStageInfo.rhythmStartNo = response.data.rhythmStartNo;

                            SBDebug.Log("------------------------------------------------------------------");
                            SBDebug.Log(GameStorage.RhythmGameStorage.StartStageInfo.difficulty);
                            SBDebug.Log(GameStorage.RhythmGameStorage.StartStageInfo.type);
                            SBDebug.Log(GameStorage.RhythmGameStorage.StartStageInfo.musicCode);
                            SBDebug.Log("------------------------------------------------------------------");

                            Artistar.Rhythm.Core.InGameLoadingScene.IsTestPlay = false;

                            GameStorage.PlayerStorage.UpdateItem(response.data.item.items);

                            SceneController.nextSceneSceneId = SceneController.Scene.RhythmInGameLoading;
                            SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                            {
                                LoadingIndicator.Hide();
                            });
                        });
                    }
                });
            }
            else
            {
                LoadingIndicator.Hide();
                ViewController.OpenRhythmTicketBuyPopup((isOk) =>
                {
                    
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
                    this.StateChange(STATE.Done);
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

                    //if (SceneController.previousSceneId == SceneController.Scene.Login)
                    //{
                    //    CommonProcessController.PlayVoice(AudioController.VoiceBundle.FirstLobby);
                    //}

                    //PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

                    //GameScene.Instance.UnLockBackButton();


                    //lobbySceneGoldEffect =
                    //    SceneController.previousSceneId == SceneController.Scene.InGame ? false : true;
                    //GoodsView ����
                    this.ResourceChanged();

                    GameScene.Instance.GoodsView.gameObject.SetActive(true);

                    //if (GameStorage.PlayerStorage.StageClearHeartCount > 0)
                    //    StartCoroutine(ShowHeartIngameGainEffect());

                    //if (GameStorage.PlayerStorage.StageClearGoldCount > 0)
                    //{
                    //    StartCoroutine(ShowCoinEffect());
                    //}


                    GameScene.Instance.HeartAutoCharger.CheckCondition();
                    GameScene.Instance.CloverAutoCharger.CheckCondition();
                    GameScene.Instance.RhythmTicketAutoCharger.CheckCondition();

                    //if (SceneController.previousSceneId == SceneController.Scene.InGame)
                    //{
                    //    if (InGameController.isScoreModeSelected)
                    //    {
                    //        lobbyView.OnScoreModeBtn();
                    //    }
                    //}

                    //lobbySceneGoldEffect = true;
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

            RhythmLoobyView lobbyView = this.myLobbyView as RhythmLoobyView;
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

        public void OnFilter(TMP_Dropdown select)
        {
            switch (select.value)
            {
                case 0:
                    GameStorage.MySongSortType = (int)SongSortType.Word;
                    break;
                case 1:
                    GameStorage.MySongSortType = (int)SongSortType.Score;
                    break;
                case 2:
                    GameStorage.MySongSortType = (int)SongSortType.Grade;
                    break;
            }

            this.musicView.SetDropDownText(select);
            
            RefreshDropDown();
        }
        
        public void OnOrder(SwitchToggle go)
        {
            GameStorage.MySongOrderType = (go.ToggleIsOn) ? (int)OrderType.Asc : (int)OrderType.Desc;

            RefreshDropDown();
        }

        private void RefreshDropDown()
        {
            GameStorage.RhythmGameStorage.AddSongData(this.musicView.AlbumCode);

            this.songData = GameStorage.RhythmGameStorage.songData;
            
            ViewController.GetMusicListSorting(this.songData, (SongSortType)GameStorage.MySongSortType, (OrderType)GameStorage.MySongOrderType);
                
            this.musicView.RefreshSongList(songData);
            
            this.musicView.listView.RefreshAllShownItem();
        }
    }
}
