using UnityEngine;
using com.snowballs.SWHJ.client.view;
using Snowballs.Sheets;
using System;
using com.snowballs.SWHJ.client.model;
using System.Collections.Generic;
using Snowballs.Network.Dto;
using Snowballs.Util;
using com.snowballs.SWHJ.type;
using Snowballs.Sheets.Data;
using Assets.Scripts.Particle;

namespace com.snowballs.SWHJ.presenter
{
    public class ArtBookScene : Scene
    {
        [SerializeField] private ResolutionControllerBase resolutionController;

        ArtBookView artBookView;

        List<int> showMagazineCodeList = new List<int>();

        List<int> showSpecialMagazineCodeList = new List<int>();

        MagazineType type = MagazineType.Level;

        List<SpecialMagazinePicture> OpenSpecialPictureList = new List<SpecialMagazinePicture>();

        // UI를 숨기기 전의 상태를 기억하기 위해서
        private List<GameObject> hideList = new();

        public enum STATE
        {
            None = 0,
            ResizingCanvas = 1,  //runtime 캔버스 해상도 대응
            ResizingCanvasFinished = 2,

            TutorialCheck = 3,  //튜토리얼 재생여부 체크

            // 처음 기본 화면.
            Main = 4,

            // 감상 모드 화면.
            Enjoy = 5,

            // 모두보기.
            All = 6,
        }

        private void Awake()
        {
            //MoveEffect.SceneChangeEffect(LoadingIndicator.instance.survivalTime);

            this.artBookView = (ArtBookView)this.mainSceneView;

            // 임시     
            type = GameStorage.MagazinePageType;
            GameStorage.MagazinePageType = MagazineType.Level;

            SceneController.SetSceneInstance(this);

            this.StateChange(STATE.ResizingCanvas);
            Application.targetFrameRate = 60;

            this.artBookView.ArtBookMainView.SetText(LocaleController.GetSystemLocale(37), LocaleController.GetSystemLocale(36));
            this.artBookView.ArtBookEnjoyView.SetText(LocaleController.GetSystemLocale(38), LocaleController.GetSystemLocale(39)); 
        }

        private void Start()
        {
            this.BindMainViewEvents();
        }

        private void BindMainViewEvents()
        {
            this.artBookView.BindEvent(ArtBookView.EVENT.Special, (evt, arg) => { this.OnSpecial((GameObject)arg); });
            this.artBookView.BindEvent(ArtBookView.EVENT.Level, (evt, arg) => { this.OnLevel((GameObject)arg); });

            this.artBookView.ArtBookMainView.BindEvent(ArtBookMainView.EVENT.Help, (evt, arg) => { this.OnHelp((GameObject)arg); });

            this.artBookView.ArtBookEnjoyView.BindEvent(ArtBookEnjoyView.EVENT.Close, (evt, arg) => { this.OnEnjoyClose((GameObject)arg); });
            this.artBookView.ArtBookEnjoyView.BindEvent(ArtBookEnjoyView.EVENT.Left, (evt, arg) => { this.OnEnjoyLeft((GameObject)arg); });
            this.artBookView.ArtBookEnjoyView.BindEvent(ArtBookEnjoyView.EVENT.Right, (evt, arg) => { this.OnEnjoyRight((GameObject)arg); });
            this.artBookView.ArtBookEnjoyView.BindEvent(ArtBookEnjoyView.EVENT.All, (evt, arg) => { this.OnEnjoyAll((GameObject)arg); });
            this.artBookView.ArtBookEnjoyView.BindEvent(ArtBookEnjoyView.EVENT.Message, (evt, arg) => { this.OnEnjoyMessage((GameObject)arg); });
            this.artBookView.ArtBookEnjoyView.BindEvent(ArtBookEnjoyView.EVENT.SetOnLobby, (evt, arg) => { this.OnEnjoySetOnLobby((GameObject)arg); });
            this.artBookView.ArtBookEnjoyView.BindEvent(ArtBookEnjoyView.EVENT.HideUI,(evt,arg)=> { this.OnHideUI((GameObject)arg); });
            this.artBookView.ArtBookEnjoyView.BindEvent(ArtBookEnjoyView.EVENT.UnHideUI,(evt,arg)=> { this.OnUnHideUI((GameObject)arg); });

            this.artBookView.ArtBookAllView.BindEvent(ArtBookAllView.EVENT.Item, (evt, arg) => { this.OnPicture((GameObject)arg); });
            this.artBookView.ArtBookAllView.BindEvent(ArtBookAllView.EVENT.Back, (evt, arg) => { this.OnAllBack((GameObject)arg); });
            this.artBookView.ArtBookAllView.BindEvent(ArtBookAllView.EVENT.Close, (evt, arg) => { this.OnAllClose((GameObject)arg); });
        }

        private void RemoveMainViewEvents()
        {
            this.artBookView.RemoveEvent(ArtBookView.EVENT.Special);
            this.artBookView.RemoveEvent(ArtBookView.EVENT.Level);

            this.artBookView.ArtBookMainView.RemoveEvent(ArtBookMainView.EVENT.Help);

            this.artBookView.ArtBookEnjoyView.RemoveEvent(ArtBookEnjoyView.EVENT.Close);
            this.artBookView.ArtBookEnjoyView.RemoveEvent(ArtBookEnjoyView.EVENT.Left);
            this.artBookView.ArtBookEnjoyView.RemoveEvent(ArtBookEnjoyView.EVENT.Right);
            this.artBookView.ArtBookEnjoyView.RemoveEvent(ArtBookEnjoyView.EVENT.All);
            this.artBookView.ArtBookEnjoyView.RemoveEvent(ArtBookEnjoyView.EVENT.Message);
            this.artBookView.ArtBookEnjoyView.RemoveEvent(ArtBookEnjoyView.EVENT.SetOnLobby);

            this.artBookView.ArtBookAllView.RemoveEvent(ArtBookAllView.EVENT.Item);
            this.artBookView.ArtBookAllView.RemoveEvent(ArtBookAllView.EVENT.Back);
            this.artBookView.ArtBookAllView.RemoveEvent(ArtBookAllView.EVENT.Close);
        }

        protected override void OnBack()
        {
            switch ((STATE)this.State)
            {
                case STATE.Main:
                    LoadingIndicator.Show();
                    SceneController.OpenScene(SceneController.Scene.Lobby, () => { });
                    break;

                case STATE.Enjoy:
                    this.OnEnjoyClose(null);
                    break;

                case STATE.All:
                    this.OnAllBack(null);
                    break;
            }
        }
        public void onLobby()
        {
            LoadingIndicator.Show();
            SceneController.OpenScene(SceneController.Scene.Lobby, () => { });
        }


        // 현재 선택된 매거진 코드.
        int selectedMagazineCode = 0;

        bool isInit;
        bool isInitEnjoy;
        private void StateChange(STATE to)
        {
            this.SetState(to);

            switch (to)
            {
                case STATE.ResizingCanvas:
                    
                    resolutionController.Open(() =>
                    {
                        this.StateChange(STATE.ResizingCanvasFinished);
                    });
                    GameScene.Instance.RefreshMenuUI(false);
                    break;

                case STATE.ResizingCanvasFinished:
                    
                    ((ArtBookView)this.mainSceneView).Refresh();

                    if (GameStorage.SelectedMagazineCode == 0)
                    {
                        if (GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(52))
                            CommonProcessController.PlayVoice(AudioController.VoiceBundle.EntryMagazine);
                    }

                    if (GameStorage.SelectedMagazineCode == 0)
                    {
                        this.StateChange(STATE.TutorialCheck);
                    }
                    else
                    {
                        this.selectedMagazineCode = GameStorage.SelectedMagazineCode;
                        this.selectedPictureDataIndex = GameStorage.SelectedPictureDataIndex;
                        this.StateChange(STATE.Enjoy);
                    }
                    GameScene.Instance.RefreshMenuUI(false);
                    break;

                case STATE.TutorialCheck:
                    GameScene.Instance.RefreshMenuUI(false);
                    //SB_TUTORIAL 매거진 씬 첫 진입인 경우 -> 튜토리얼 재생
                    if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(52))
                    {
                        GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(52, () =>
                        {
                            this.StateChange(STATE.Main);
                        });
                    }
                    else this.StateChange(STATE.Main);

                    break;
                case STATE.Main:
                    
                    this.artBookView.ArtBookMainView.gameObject.SetActive(true);
                    this.artBookView.Top.gameObject.SetActive(true);
                    this.artBookView.Bottom.gameObject.SetActive(true);
                    this.artBookView.ArtBookEnjoyView.gameObject.SetActive(false);
                    this.artBookView.ArtBookAllView.gameObject.SetActive(false);

                    this.selectedPictureDataIndex = 0;

                   switch(type)
                    {
                        case MagazineType.Level:
                            this.SetMainLevelMagazine();
                            break;

                        case MagazineType.Special:
                            this.SetMainSpecialMagazine();
                            break;
                    }
                    GameScene.Instance.RefreshMenuUI(false);
                    break;

                case STATE.Enjoy:

                    LoadingIndicator.Show();

                    if (type == MagazineType.Level)
                    {
                        var data = SBDataSheet.Instance.StageMagazineInfo[selectedMagazineCode];
                        var pictures = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(data.Code);

                        List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                        var path = TextureController.GetTexturePath(pictures[this.selectedPictureDataIndex].GetMagazineResourceByLargeImage());
                        var path2 = TextureController.GetTexturePath(pictures[0].GetMagazineResourceByLargeImage());
                        pathList.Add(path);
                        pathList.Add(path2);

                        TextureController.PreloadTexture(pathList, (result) =>
                        {
                            LoadingIndicator.Hide();

                            this.artBookView.ArtBookMainView.gameObject.SetActive(false);
                            this.artBookView.Top.gameObject.SetActive(false);
                            this.artBookView.Bottom.gameObject.SetActive(false);
                            this.artBookView.ArtBookEnjoyView.gameObject.SetActive(true);
                            // Esc 예외처리
                            InitEnjoyHideObj();
                            
                            this.artBookView.ArtBookEnjoyView.Refresh();

                            var data = SBDataSheet.Instance.StageMagazineInfo[selectedMagazineCode];
                            var pictures = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(data.Code);

                            int openCount = 0;
                            for (int i = 0; i < pictures.Count; i++)
                            {
                                if (GameStorage.PlayerStorage.GetCurrentNormalStageLevel >= pictures[i].OpenLevel)
                                {
                                    openCount += 1;
                                }
                            }

                            float width = this.artBookView.ArtBookEnjoyView.Scroller.transform.parent.GetComponent<RectTransform>().rect.width;
                            this.artBookView.ArtBookEnjoyView.ClearCell();
                            this.artBookView.ArtBookEnjoyView.SetData(openCount, width, (cell, dataIndex) =>
                            {
                                return this.GetArtBookEnjoyItemParam(dataIndex, MagazineType.Level);
                            }, (dataIndex) =>
                            {
                                this.selectedPictureDataIndex = dataIndex;
                                this.artBookView.ArtBookEnjoyView.RefreshSelectPicture(this.GetArtBookEnjoyParam());
                            });

                            this.artBookView.ArtBookEnjoyView.Scroller.JumpToDataIndex(this.selectedPictureDataIndex);

                            this.artBookView.ArtBookEnjoyView.RefreshSelectPicture(this.GetArtBookEnjoyParam());

                            GameScene.Instance.RefreshMenuUI(false);
                        });
                    }
                    else
                    {
                        var pictures = GameStorage.MagazineStorage.SpecialPictureListByOrderIndex(selectedMagazineCode);

                        List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                        for (int i = 0; i < pictures.Count; i++)
                        {
                            if (GameStorage.MagazineStorage.CheckSpecialMagazinePicture(pictures[i].Code))
                            {
                                var path = TextureController.GetTexturePath(pictures[i].GetMagazineResourceByLargeImage());
                                pathList.Add(path);
                            }
                        }


                        TextureController.PreloadTexture(pathList, (result) =>
                        {
                            LoadingIndicator.Hide();

                            this.artBookView.ArtBookMainView.gameObject.SetActive(false);
                            this.artBookView.Top.gameObject.SetActive(false);
                            this.artBookView.Bottom.gameObject.SetActive(false);
                            this.artBookView.ArtBookEnjoyView.gameObject.SetActive(true);
                            // Esc 예외처리
                            InitEnjoyHideObj();
                            
                            this.artBookView.ArtBookAllView.gameObject.SetActive(false);

                            this.artBookView.ArtBookEnjoyView.Refresh();

                            var pictures = GameStorage.MagazineStorage.SpecialPictureListByOrderIndex(selectedMagazineCode);

                            this.OpenSpecialPictureList.Clear();

                            for (int i = 0; i < pictures.Count; i++)
                            {
                                if (GameStorage.MagazineStorage.CheckSpecialMagazinePicture(pictures[i].Code))
                                {
                                    this.OpenSpecialPictureList.Add(pictures[i]);
                                }
                            }

                            float width = this.artBookView.ArtBookEnjoyView.Scroller.transform.parent.GetComponent<RectTransform>().rect.width;
                            this.artBookView.ArtBookEnjoyView.ClearCell();
                            this.artBookView.ArtBookEnjoyView.SetData(this.OpenSpecialPictureList.Count, width, (cell, dataIndex) =>
                            {
                                return this.GetArtBookEnjoyItemParam(dataIndex, MagazineType.Special);
                            }, (dataIndex) =>
                            {
                                this.selectedPictureDataIndex = dataIndex;
                                this.artBookView.ArtBookEnjoyView.RefreshSelectPicture(this.GetArtBookEnjoyParam());
                            });

                            int jumpIndex = 0;

                            for (int i = 0; i < this.OpenSpecialPictureList.Count; i++)
                            {
                                if (this.OpenSpecialPictureList[i].Code == pictures[selectedPictureDataIndex].Code)
                                {
                                    jumpIndex = i;
                                }
                            }

                            this.artBookView.ArtBookEnjoyView.Scroller.JumpToDataIndex(selectedPictureDataIndex);
                            this.artBookView.ArtBookEnjoyView.SelectedIndex = selectedPictureDataIndex;

                            this.artBookView.ArtBookEnjoyView.RefreshSelectPicture(this.GetArtBookEnjoyParam());

                            GameScene.Instance.RefreshMenuUI(false);
                        });
                    }

                    isInitEnjoy = true;

                    break;
                case STATE.All:
                    
                    LoadingIndicator.Show();

                    this.artBookView.SetBackgdround(type);

                    if (type == MagazineType.Level)
                    {
                        var magazineData = SBDataSheet.Instance.StageMagazineInfo[selectedMagazineCode];
                        var pictureData = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(magazineData.Code);

                        List<WWWFile.DownloadPath> imagePathList = new List<WWWFile.DownloadPath>();

                        for (int i = 0; i < pictureData.Count; i++)
                        {
                            var imagePath = TextureController.GetTexturePath(pictureData[i].GetMagazineResourceBySmallImage());
                            imagePathList.Add(imagePath);
                        }

                        TextureController.PreloadTexture(imagePathList, (result) =>
                        {
                            LoadingIndicator.Hide();
                            this.artBookView.ArtBookMainView.gameObject.SetActive(false);
                            this.artBookView.Top.gameObject.SetActive(false);
                            this.artBookView.Bottom.gameObject.SetActive(false);
                            this.artBookView.ArtBookEnjoyView.gameObject.SetActive(false);
                            this.artBookView.ArtBookAllView.gameObject.SetActive(true);

                            this.artBookView.ArtBookAllView.Refresh();

                            this.artBookView.ArtBookAllView.RefreshAllPictureView(this.GetArtBookAllParam(MagazineType.Level));

                            var magazineData = SBDataSheet.Instance.StageMagazineInfo[selectedMagazineCode];
                            var pictureData = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(magazineData.Code);

                            this.artBookView.ArtBookAllView.SetData(pictureData.Count, 401, (cell, view, cellIndex, dataIndex) =>
                            {
                            // 해당 리스트, 배열의 아이템 인덱스 값.
                            int index = cell.Di + dataIndex;

                                return this.GetArtBookPictureParam(index, MagazineType.Level);
                            });

                            GameScene.Instance.RefreshMenuUI(false);
                        });
                    }
                    else
                    {
                        var pictureData = GameStorage.MagazineStorage.SpecialPictureListByOrderIndex(selectedMagazineCode);

                        List<WWWFile.DownloadPath> imagePathList = new List<WWWFile.DownloadPath>();

                        for (int i = 0; i < pictureData.Count; i++)
                        {
                            var imagePath = TextureController.GetTexturePath(pictureData[i].GetMagazineResourceBySmallImage());
                            imagePathList.Add(imagePath);
                        }

                        TextureController.PreloadTexture(imagePathList, (result) =>
                        {
                            LoadingIndicator.Hide();
                            this.artBookView.ArtBookMainView.gameObject.SetActive(false);
                            this.artBookView.Top.gameObject.SetActive(false);
                            this.artBookView.Bottom.gameObject.SetActive(false);
                            this.artBookView.ArtBookEnjoyView.gameObject.SetActive(false);
                            this.artBookView.ArtBookAllView.gameObject.SetActive(true);

                            this.artBookView.ArtBookAllView.Refresh();

                            this.artBookView.ArtBookAllView.RefreshAllPictureView(this.GetArtBookAllParam(MagazineType.Special));

                            var pictureData = GameStorage.MagazineStorage.SpecialPictureListByOrderIndex(selectedMagazineCode);

                            this.artBookView.ArtBookAllView.SetData(pictureData.Count, 401, (cell, view, cellIndex, dataIndex) =>
                            {
                                // 해당 리스트, 배열의 아이템 인덱스 값.
                                int index = cell.Di + dataIndex;

                                return this.GetArtBookPictureParam(index, MagazineType.Special);
                            });

                            GameScene.Instance.RefreshMenuUI(false);

                        });
                    }
                    break;
            }
        }

        private void SetMainLevelMagazine(bool isForced = false)
        {
            if (!isInit || isForced)
            {
                this.artBookView.ArtBookMainView.Refresh();

                //      bool isLevelNew = DotController.GetMagazineListCount() > 0;

                bool isSpecialNew = DotController.GetSpecialMagazineListCount() > 0;

                this.artBookView.ArtBookMainView.ChangeState(MagazineType.Level, isSpecialNew);

                this.type = MagazineType.Level;
                this.artBookView.SetBackgdround(type);

                if (SBDataSheet.Instance.SpecialMagazineInfo == null || SBDataSheet.Instance.SpecialMagazineInfo.Values.Count == 0)
                {
                    this.artBookView.ArtBookMainView.HideSpecialButton();
                }

                this.artBookView.ArtBookMainView.ClearData();

                int allCount = SBDataSheet.Instance.StageMagazineInfo.Values.Count;
                this.artBookView.ArtBookMainView.SetData(allCount, 1460, (cell, dataIndex) =>
                {
                    return this.GetArtBookItemParam((allCount - 1) - dataIndex, MagazineType.Level);
                }, (cell, dataIndex) =>
                {
                    //SB_TUTORIAL 튜토리얼 재생 여부 확인
                    if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(53))
                    {
                        GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(53, () =>
                        {
                            Debug.Log("53 Video Finished");
                        });
                    }

                    selectedMagazineCode = (allCount - dataIndex);

                    if (!showMagazineCodeList.Contains(selectedMagazineCode))
                    {
                        showMagazineCodeList.Add(selectedMagazineCode);
                    }

                    bool isOpen = SBDataSheet.Instance.StageMagazineInfo[selectedMagazineCode].OpenLevel <= GameStorage.PlayerStorage.GetCurrentNormalStageLevel;

                    if (isOpen)
                    {
                        this.StateChange(STATE.Enjoy);
                    }
                });


                int dataIndex = GameStorage.MagazineStorage.CurrentMagazineIndex;
                float offset = 0;

                int realIndex = 0;

                if (dataIndex != 0 && (dataIndex - 1) != allCount)
                {
                    offset = 1.0f;
                    realIndex = allCount - dataIndex;
                }
                else
                {
                    realIndex = allCount - dataIndex - 1;
                }

                this.artBookView.ArtBookMainView.Scroller.JumpToDataIndex(realIndex, offset);

                isInit = true;
            }

            GameScene.Instance.RefreshMenuUI(false);

        }

        private void SetMainSpecialMagazine(bool isForced = false)
        {
            if (!isInit || isForced)
            {
                this.artBookView.ArtBookMainView.Refresh();

                //   bool isSpecialNew = DotController.GetSpecialMagazineListCount() > 0;
                bool isLevelNew = DotController.GetMagazineListCount() > 0;

                this.artBookView.ArtBookMainView.ChangeState(MagazineType.Special, isLevelNew);

                this.type = MagazineType.Special;
                this.artBookView.SetBackgdround(type);
                this.artBookView.ArtBookMainView.ClearData();

                int allCount = SBDataSheet.Instance.SpecialMagazineInfo.Values.Count;

                Debug.Log((int)this.resolutionController.FullStretchCanvas.GetComponent<RectTransform>().rect.height);

                int height = 1460;// (allCount == 1) ? (int)this.resolutionController.FullStretchCanvas.GetComponent<RectTransform>().rect.height  : 1460;

                this.artBookView.ArtBookMainView.SetData(allCount, height, (cell, dataIndex) =>
                {
                    return this.GetArtBookItemParam((allCount - 1) - dataIndex, MagazineType.Special);
                }, (cell, dataIndex) =>
                {
                    selectedMagazineCode = (allCount - dataIndex);

                    var pictures = GameStorage.MagazineStorage.SpecialPictureListByOrderIndex(selectedMagazineCode);

                    if (!showSpecialMagazineCodeList.Contains(selectedMagazineCode))
                    {
                        showSpecialMagazineCodeList.Add(selectedMagazineCode);
                    }

                    this.OpenSpecialPictureList.Clear();
                    for (int i = 0; i < pictures.Count; i++)
                    {
                        if (GameStorage.MagazineStorage.CheckSpecialMagazinePicture(pictures[i].Code))
                        {
                            this.OpenSpecialPictureList.Add(pictures[i]);
                        }
                    }

                    if (OpenSpecialPictureList.Count > 0)
                    {
                        this.StateChange(STATE.Enjoy);
                    }
                    else
                    {
                        this.StateChange(STATE.All);
                    }
                });

                isInit = true;
            }

            GameScene.Instance.RefreshMenuUI(true);
        }

        ArtBookAllRowCellView.Params GetArtBookPictureParam(int dataIndex, MagazineType type)
        {
            if (type == MagazineType.Level)
            {
                var data = SBDataSheet.Instance.StageMagazineInfo[selectedMagazineCode];
                var pictures = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(data.Code);

                int openCount = 0;
                for (int i = 0; i < pictures.Count; i++)
                {
                    if (GameStorage.PlayerStorage.GetCurrentNormalStageLevel >= pictures[i].OpenLevel)
                    {
                        openCount += 1;
                    }
                }

                ArtBookAllRowCellView.Params param = new ArtBookAllRowCellView.Params();
                if (dataIndex >= pictures.Count)
                {
                    param = null;
                }
                else
                {
                    param.backgroundPath = TextureController.GetTexturePath(pictures[dataIndex].GetMagazineResourceBySmallImage());

                    param.isLock = (GameStorage.PlayerStorage.GetCurrentNormalStageLevel < pictures[dataIndex].OpenLevel);
                    param.isEvent = false;

                    param.isLobby = (GameStorage.PlayerStorage.GetDelegatePictureKind == MagazineKind.STAGE) && GameStorage.PlayerStorage.GetDelegatePicture == SBDataSheet.Instance.GetStageMagazinePictureListByGroup(selectedMagazineCode)[dataIndex].Code;

                    //셋팅해야함
                    param.isMessage = !string.IsNullOrEmpty(GameStorage.MagazineStorage.GetMagazinePictureMessage(pictures[dataIndex].Code));

                    //셋팅해야함
                    param.isNew = DotController.ContainsPicture(pictures[dataIndex].Code);


                    param.lockDesc = string.Format(LocaleController.GetSystemLocale(33), pictures[dataIndex].OpenLevel);
                }

                return param;
            }
            else
            {
                var pictures = GameStorage.MagazineStorage.SpecialPictureListByOrderIndex(selectedMagazineCode);

                int openCount = 0;
                for (int i = 0; i < pictures.Count; i++)
                {
                 //   if (GameStorage.PlayerStorage.GetCurrentNormalStageLevel >= pictures[i].OpenLevel)
                  //  {
                  //      openCount += 1;
                  //  }
                }

                ArtBookAllRowCellView.Params param = new ArtBookAllRowCellView.Params();
                if (dataIndex >= pictures.Count)
                {
                    param = null;
                }
                else
                {
                    param.backgroundPath = TextureController.GetTexturePath(pictures[dataIndex].GetMagazineResourceBySmallImage());

                    param.isLock = !GameStorage.MagazineStorage.CheckSpecialMagazinePicture(pictures[dataIndex].Code); // (GameStorage.PlayerStorage.GetCurrentNormalStageLevel < pictures[dataIndex].OpenLevel);
                    param.isEvent = true;

                    param.isLobby = (GameStorage.PlayerStorage.GetDelegatePictureKind == MagazineKind.SPECIAL) && GameStorage.PlayerStorage.GetDelegatePicture == SBDataSheet.Instance.GetSpecialMagazinePictureListByGroup(selectedMagazineCode)[dataIndex].Code;

                    //셋팅해야함
                    param.isMessage = !string.IsNullOrEmpty(GameStorage.MagazineStorage.GetSpecialMagazinePictureMessage(pictures[dataIndex].Code));

                    //셋팅해야함
                    param.isNew = DotController.ContainsSpecialPicture(pictures[dataIndex].Code);


                    param.lockDesc = LocaleController.GetLocale(pictures[dataIndex].GetMagazineLocaleByConditionLocale());
                }

                return param;
            }
        }


        int selectedPictureDataIndex = 0;

        ArtBookEnjoyView.Params GetArtBookEnjoyParam()
        {
            ArtBookEnjoyView.Params param = new ArtBookEnjoyView.Params();

            if (type == MagazineType.Level)
            {
                var data = SBDataSheet.Instance.StageMagazineInfo[selectedMagazineCode];

                var pictures = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(data.Code);

                int openCount = 0;
                for (int i = 0; i < pictures.Count; i++)
                {
                    if (GameStorage.PlayerStorage.GetCurrentNormalStageLevel >= pictures[i].OpenLevel)
                    {
                        openCount += 1;
                    }
                }

                param.isAllButtonNew = false;

                for (int i = 0; i < pictures.Count; i++)
                {
                    if (GameStorage.PlayerStorage.GetCurrentNormalStageLevel >= pictures[i].OpenLevel)
                    {
                        if (SBDataSheet.Instance.GetStageMagazinePictureListByGroup(selectedMagazineCode)[selectedPictureDataIndex].Code != pictures[i].Code)
                        {
                            if (DotController.ContainsPicture(pictures[i].Code))
                            {
                                param.isAllButtonNew = true;
                                break;
                            }
                        }
                    }
                }

                // 셋팅 필요.
                param.isNew = DotController.ContainsPicture(SBDataSheet.Instance.GetStageMagazinePictureListByGroup(selectedMagazineCode)[selectedPictureDataIndex].Code);

                // 셋팅 필요.
                param.isLobby = (GameStorage.PlayerStorage.GetDelegatePictureKind == MagazineKind.STAGE) && GameStorage.PlayerStorage.GetDelegatePicture == (SBDataSheet.Instance.GetStageMagazinePictureListByGroup(selectedMagazineCode)[selectedPictureDataIndex].Code);

                // 셋팅 필요.
                param.message = GameStorage.MagazineStorage.GetMagazinePictureMessage(pictures[selectedPictureDataIndex].Code);


                param.isLeft = (selectedPictureDataIndex != 0);

                //     int pictureAllCount = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(selectedMagazineCode).Count;

                param.isRight = ((selectedPictureDataIndex + 1) < openCount);

                param.currentCount = (selectedPictureDataIndex + 1).ToString();

                param.lobbybackgroundText = LocaleController.GetSystemLocale(30);
                param.lobbybackgroundIngText = LocaleController.GetSystemLocale(31);

                param.allCount = pictures.Count.ToString();

                return param;
            }
            else
            {
                var pictures = GameStorage.MagazineStorage.SpecialPictureListByOrderIndex(selectedMagazineCode);

                int openCount = 0;
                for (int i = 0; i < pictures.Count; i++)
                {
                    if (GameStorage.MagazineStorage.CheckSpecialMagazinePicture(pictures[i].Code))
                    {
                        openCount += 1;
                    }
                }

                this.OpenSpecialPictureList.Clear();

                for (int i = 0; i < pictures.Count; i++)
                {
                    if (GameStorage.MagazineStorage.CheckSpecialMagazinePicture(pictures[i].Code))
                    {
                        this.OpenSpecialPictureList.Add(pictures[i]);
                    }
                }

               // int dataIndex = 0;

                /* for(int i =0; i < pictures.Count; i++)
                 {
                     if(pictures[i].Code ==  )
                 }*/

                Debug.Log("selectedPictureDataIndex = " + selectedPictureDataIndex);

              /*  for (int i = 0; i < this.OpenSpecialPictureList.Count; i++)
                {
                    if (this.OpenSpecialPictureList[i].Code == pictures[this.selectedPictureDataIndex].Code)
                    {
                        dataIndex = i;
                        break;
                    }
                }*/

                param.isAllButtonNew = false;

                for (int i = 0; i < pictures.Count; i++)
                {
                    if (GameStorage.MagazineStorage.CheckSpecialMagazinePicture(pictures[i].Code))
                    {
                        if(this.OpenSpecialPictureList[selectedPictureDataIndex].Code != pictures[i].Code)
                        {
                            if (DotController.ContainsSpecialPicture(pictures[i].Code))
                            {
                                param.isAllButtonNew = true;
                                break;
                            }
                        }
                    }
                }

                // 셋팅 필요.
                param.isNew = DotController.ContainsSpecialPicture(this.OpenSpecialPictureList[selectedPictureDataIndex].Code);
                
                // 셋팅 필요.
                param.isLobby = (GameStorage.PlayerStorage.GetDelegatePictureKind == MagazineKind.SPECIAL) && GameStorage.PlayerStorage.GetDelegatePicture == (this.OpenSpecialPictureList[selectedPictureDataIndex].Code);

                // 셋팅 필요.
                param.message = GameStorage.MagazineStorage.GetSpecialMagazinePictureMessage(this.OpenSpecialPictureList[selectedPictureDataIndex].Code);


                param.isLeft = (selectedPictureDataIndex != 0);

                //     int pictureAllCount = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(selectedMagazineCode).Count;

                param.isRight = ((selectedPictureDataIndex + 1) < openCount);



                param.currentCount = this.OpenSpecialPictureList[selectedPictureDataIndex].OrderIndex.ToString();

                param.lobbybackgroundText = LocaleController.GetSystemLocale(30);
                param.lobbybackgroundIngText = LocaleController.GetSystemLocale(31);

                param.allCount = pictures.Count.ToString();
                return param;
            }
        }

        ArtBookAllView.Params GetArtBookAllParam(MagazineType type)
        {
            ArtBookAllView.Params param = new ArtBookAllView.Params();

            if (type == MagazineType.Level)
            {
                param.title = LocaleController.GetLocale(SBDataSheet.Instance.StageMagazineInfo[selectedMagazineCode].GetMagazineLocaleByNameLocale());
                param.type = MagazineType.Level;
            }
            else
            {
                param.title = LocaleController.GetLocale(SBDataSheet.Instance.SpecialMagazineInfo[selectedMagazineCode].GetMagazineLocaleByTitleLocale());
                param.type = MagazineType.Special;

                var pictures = GameStorage.MagazineStorage.SpecialPictureListByOrderIndex(selectedMagazineCode);

                int openCount = 0;          

                for (int i = 0; i < pictures.Count; i++)
                {
                    if (GameStorage.MagazineStorage.CheckSpecialMagazinePicture(pictures[i].Code))
                    {
                        openCount += 1;
                    }
                }

                param.progressText = string.Format("{0}/{1}", openCount, pictures.Count);
            }
            param.desc = LocaleController.GetSystemLocale(32);


            return param;
        }

        // 셋팅 할 가챠 개수. Test용.
        // int allCount = 5;

        ArtBookCellView.Param GetArtBookItemParam(int dataIndex, MagazineType type)
        {
            ArtBookCellView.Param param = new ArtBookCellView.Param();

            if (type == MagazineType.Level)
            {
                var data = SBDataSheet.Instance.StageMagazineInfo[dataIndex + 1];

                param.type = MagazineType.Level;

                param.title = LocaleController.GetLocale(data.GetMagazineLocaleByNameLocale());

                param.isAvailable = (GameStorage.PlayerStorage.GetCurrentNormalStageLevel >= data.OpenLevel) ? true : false;

                if (param.isAvailable)
                {
                    param.background = TextureController.GetTexturePath(data.GetMagazineResourceByCoverImage());
                }

                var pictures = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(data.Code);

                int openCount = 0;
                bool isLobby = false;

                for (int i = 0; i < pictures.Count; i++)
                {
                    if (GameStorage.PlayerStorage.GetCurrentNormalStageLevel >= pictures[i].OpenLevel)
                    {
                        openCount += 1;
                    }

                    if (pictures[i].Code == GameStorage.PlayerStorage.GetDelegatePicture)
                    {
                        isLobby = true;
                    }
                }

                param.isSetLobby = isLobby;

                param.progress = string.Format("{0}/{1}", openCount, pictures.Count);

                if (openCount >= pictures.Count)
                {
                    param.isClear = true;
                }
                else
                {
                    param.isClear = false;
                }

                param.isRedDot = false;
                if (param.isAvailable)
                {
                    for (int i = 0; i < pictures.Count; i++)
                    {
                        if (GameStorage.PlayerStorage.GetCurrentNormalStageLevel >= pictures[i].OpenLevel)
                        {
                            if (DotController.ContainsMagazine(data.Code) || DotController.ContainsPicture(pictures[i].Code))
                            {
                                param.isRedDot = true;
                                break;
                            }
                        }
                    }
                }

                param.title = LocaleController.GetLocale(data.GetMagazineLocaleByNameLocale());
                param.level = string.Format(LocaleController.GetSystemLocale(34), data.DesMinLevel, data.DesMaxLevel);

                return param;
            }
            else
            {
                var data = SBDataSheet.Instance.SpecialMagazineInfo[dataIndex + 1];

                param.type = MagazineType.Special;

                param.title = LocaleController.GetLocale(data.GetMagazineLocaleByTitleLocale());

                param.isAvailable = SBTime.Instance.ServerTime >= data.DT_Open;

                if (param.isAvailable)
                {
                    param.background = TextureController.GetTexturePath(data.GetMagazineResourceByCoverImage());
                }

                var pictures = GameStorage.MagazineStorage.SpecialPictureListByOrderIndex(data.Code);

                int openCount = 0;
                bool isLobby = false;

                for (int i = 0; i < pictures.Count; i++)
                {
                    if (GameStorage.MagazineStorage.CheckSpecialMagazinePicture(pictures[i].Code))
                    {
                        openCount += 1;
                    }

                    if (pictures[i].Code == GameStorage.PlayerStorage.GetDelegatePicture)
                    {
                        isLobby = true;
                    }
                }

                param.isSetLobby = isLobby;

                param.progress = string.Format("{0}/{1}", openCount, pictures.Count);

                param.isClear = false;

                param.isRedDot = false;

                if (param.isAvailable)
                {
                    for (int i = 0; i < pictures.Count; i++)
                    {
                        if (DotController.ContainsSpecialMagazine(data.Code) || DotController.ContainsSpecialPicture(pictures[i].Code))
                        {
                            param.isRedDot = true;
                            break;
                        }
                    }
                }

                param.title = LocaleController.GetLocale(data.GetMagazineLocaleByTitleLocale());

                return param;
            }
        }

        ArtBookEnjoyCellView.Param GetArtBookEnjoyItemParam(int dataIndex, MagazineType type)
        {
            ArtBookEnjoyCellView.Param param = new ArtBookEnjoyCellView.Param();

            if (type == MagazineType.Level)
            {
                param.background = TextureController.GetTexturePath(SBDataSheet.Instance.GetStageMagazinePictureListByGroup(selectedMagazineCode)[dataIndex].GetMagazineResourceByLargeImage());
            }
            else
            {
                param.background = TextureController.GetTexturePath(OpenSpecialPictureList[dataIndex].GetMagazineResourceByLargeImage());
            }
            // param.trans = resolutionController.FixedBgRect;

            return param;
        }

        void InitEnjoyHideObj()
        {
            if (hideList.Count > 0 && hideList != null)
            {
                // Esc 예외처리
                foreach (var initObj in hideList)
                {
                    initObj.SetActive(true);
                }
            }

            if (this.artBookView.ArtBookEnjoyView != null && this.artBookView.ArtBookEnjoyView.UnHideObj != null)
            {
                this.artBookView.ArtBookEnjoyView.UnHideObj.SetActive(false);
            }
        }

        void OnSpecial(GameObject go)
        {
            this.SetMainSpecialMagazine(true);

            this.RemoveMagazineRedDot();
        }

        void OnLevel(GameObject go)
        {
            this.SetMainLevelMagazine(true);

            this.RemoveSpecialMagazineRedDot();
        }

        void OnHelp(GameObject go)
        {
            HelpPopup.Params param = new HelpPopup.Params();

            param.Code = 50;

            var data = SBDataSheet.Instance.PopupInfo[param.Code];

            param.isCloseBtnNeed = data.CloseBtnBool;
            param.helpPath = TextureController.GetTexturePath(data.GetSystemResourceByDesImage());
            
            var popup = Popup.Load("HelpPopup", param, (popup, result) =>
            {
                if (result.isOnOk)
                {

                }
            });
        }

        void OnEnjoyClose(GameObject go)
        {
            if (type == MagazineType.Level)
            {
                var code = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(selectedMagazineCode)[selectedPictureDataIndex].Code;
                RemovePictureRedDot(code);
            }
            else
            {
                var code = this.OpenSpecialPictureList[selectedPictureDataIndex].Code;
                RemoveSpecialPictureRedDot(code);
            }

            this.selectedPictureDataIndex = 0;

            this.StateChange(STATE.Main);
            this.artBookView.ArtBookEnjoyView.Scroller.SetScrollPositionImmediately(0);
        }

        void OnEnjoyLeft(GameObject go)
        {

        }

        void OnEnjoyRight(GameObject go)
        {

        }

        void OnEnjoyAll(GameObject go)
        {
            if (type == MagazineType.Level)
            {
                var code = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(selectedMagazineCode)[selectedPictureDataIndex].Code;
                RemovePictureRedDot(code);
            }
            else
            {
                var code = this.OpenSpecialPictureList[selectedPictureDataIndex].Code;
                RemoveSpecialPictureRedDot(code);
            }
            this.selectedPictureDataIndex = 0;
            this.StateChange(STATE.All);
        }

        void OnEnjoyMessage(GameObject go)
        {
            CardMessageInputPopup.Params param = new CardMessageInputPopup.Params();

            param.Code = 53;

            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            param.contextLocaleCode = data[0].DesLocale;

            int code = 0;
            string message;
            if (type == MagazineType.Level)
            {
                code = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(selectedMagazineCode)[selectedPictureDataIndex].Code;
                message = GameStorage.MagazineStorage.GetMagazinePictureMessage(code);
            }
            else
            {
                code = this.OpenSpecialPictureList[selectedPictureDataIndex].Code;
                message = GameStorage.MagazineStorage.GetSpecialMagazinePictureMessage(code);
            }

            param.LimitCount = 58;
            param.placeholderText = LocaleController.GetSystemLocale(data[1].GetSystemLocaleByDesLocale());
            param.backMessage = (String.IsNullOrEmpty(message)) ? string.Empty : message;
            param.sideContextLocaleCode = data[2].DesLocale;

            param.noBtnLocaleCode = data[3].DesLocale;
            param.yesBtnLocaleCode = data[4].DesLocale;


            Action<CardMessageInputPopup, string> action = (inputPopup, str) =>
            {

            };

            param.tryConfirmCallback = (pop, message) =>
            {
                int code = 0;

                if (type == MagazineType.Level)
                {
                    code = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(selectedMagazineCode)[selectedPictureDataIndex].Code;
                }
                else
                {
                    code = this.OpenSpecialPictureList[selectedPictureDataIndex].Code;
                }

                var networkManager = GameScene.Instance.NetworkManager;

                MagazineDto dto = new MagazineDto(code);
                dto.message = message;

                RequestDto<MagazineDto> requestDto = new RequestDto<MagazineDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                LoadingIndicator.Show();
                if (type == MagazineType.Level)
                {
                    networkManager.SetStageMagazineMessage(requestDto, (response) =>
                    {
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            LoadingIndicator.Hide();

                            GameStorage.MagazineStorage.SetMagazinePictureMessage(code, message);

                            this.artBookView.ArtBookEnjoyView.RefreshSelectPicture(this.GetArtBookEnjoyParam());

                            pop.OnTriggerOk();
                            Toast.Active(LocaleController.GetSystemLocale(35), 0.8f);
                        }
                        else
                        {
                            LoadingIndicator.Hide();

                            if ((ResponseCode)response.code == ResponseCode.GamePlayerNicknameNotAvailableWord)
                            {
                                pop.Hide();
                                ViewController.OpenConfirmPopup(54, (isOk) =>
                                {
                                    pop.Show();
                                });
                            }
                            // 예외 처리 필요. 
                            // 팝업을 띄우던가
                        }
                    });
                }
                else
                {
                    networkManager.SetSpecialMagazineMessage(requestDto, (response) =>
                    {
                        if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                        {
                            LoadingIndicator.Hide();

                            GameStorage.MagazineStorage.SetSpecialMagazinePictureMessage(code, message);

                            this.artBookView.ArtBookEnjoyView.RefreshSelectPicture(this.GetArtBookEnjoyParam());

                            pop.OnTriggerOk();
                            Toast.Active(LocaleController.GetSystemLocale(35), 0.8f);
                        }
                        else
                        {
                            LoadingIndicator.Hide();

                            if ((ResponseCode)response.code == ResponseCode.GamePlayerNicknameNotAvailableWord)
                            {
                                pop.Hide();
                                ViewController.OpenConfirmPopup(54, (isOk) =>
                                {
                                    pop.Show();
                                });
                            }
                            // 예외 처리 필요. 
                            // 팝업을 띄우던가
                        }
                    });
                }
            };


            param.confirmCallback = action;

            Popup.Load("CardMessageInputPopup", param, (popup, result) => { });
        }

        //  int currentLobbyPictureCode = 1;

        void OnEnjoySetOnLobby(GameObject go)
        {
            // 초기화
            hideList.Clear();
            
            int code = 0;
            MagazineKind kind = MagazineKind.STAGE;
            if (type == MagazineType.Level)
            {
                code = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(selectedMagazineCode)[selectedPictureDataIndex].Code;
                kind = MagazineKind.STAGE;
            }
            else
            {
                code = this.OpenSpecialPictureList[selectedPictureDataIndex].Code;
                kind = MagazineKind.SPECIAL;
            }

            var networkManager = GameScene.Instance.NetworkManager;

            //MagazineCodeDto dto = new MagazineCodeDto(kind, code);

            //RequestDto<MagazineCodeDto> requestDto = new RequestDto<MagazineCodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);



            CodeIndexDto[] codeValueDtos = new CodeIndexDto[1]
            {
                new CodeIndexDto(code, 0)
            };
            SonPlayerEquipDto codeDto = new SonPlayerEquipDto(false, EquipType.LOBBY_IMAGE, (kind == MagazineKind.STAGE) ? EquipKind.LOBBY_STAGE : EquipKind.LOBBY_SPECIAL, codeValueDtos);
            RequestDto<SonPlayerEquipDto> requestDto = new RequestDto<SonPlayerEquipDto>(0, codeDto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

            LoadingIndicator.Show();
            networkManager.Equip(requestDto, (response) =>
            {
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    TapjoyUnity.Tapjoy.TrackEvent("UserAction", "magazine_lobby_select", 1);

                    LoadingIndicator.Hide();

                    Toast.Active(LocaleController.GetSystemLocale(14), 1.0f);
                    if (type == MagazineType.Level)
                    {
                        GameStorage.PlayerStorage.SetDelegatePicture(SBDataSheet.Instance.GetStageMagazinePictureListByGroup(selectedMagazineCode)[selectedPictureDataIndex].Code);
                    }
                    else
                    {
                        GameStorage.PlayerStorage.SetDelegatePicture(this.OpenSpecialPictureList[selectedPictureDataIndex].Code);
                    }

                    GameStorage.PlayerStorage.SetDelegatePictureKind(kind);

                    GameScene.Instance.LoadLobbyBackground();
                    this.artBookView.ArtBookEnjoyView.RefreshSelectPicture(this.GetArtBookEnjoyParam());

                    this.artBookView.ArtBookMainView.Scroller.RefreshActiveCellViews();
                }
                else
                {
                    // 예외처리.
                    LoadingIndicator.Hide();
                }
            });
        }

        void OnAll(GameObject go)
        {

            this.StateChange(STATE.All);
        }

        void OnHideUI(GameObject go)
        { 
            // 0이면 추가 해주고
            AddHideList();
            
            // Add에서 예외를 처리해주니 hideList가 비어 있는 경우는 없다.
            foreach (var list in this.hideList)
            {
                list.SetActive(false);
            }
            
            this.artBookView.ArtBookEnjoyView.UnHideObj.SetActive(true);
        }

        void OnUnHideUI(GameObject go)
        {
            foreach (GameObject child in this.hideList)
            {
                child.SetActive(true);
            }
            this.artBookView.ArtBookEnjoyView.UnHideObj.SetActive(false);
        }

        void AddHideList()
        {
            if (this.hideList.Count <= 0)
            {
                foreach (Transform child in this.artBookView.ArtBookEnjoyView.transform)
                {
                    if (child.name != "Scroller" && child.gameObject.activeSelf)
                    {
                        // 한번만 추가
                        this.hideList.Add(child.gameObject);
                    }
                }
            }
        }

        void OnPicture(GameObject go)
        {
            int index = int.Parse(go.name);

            Debug.Log("Selected Index : " + index.ToString());

            if (type == MagazineType.Level)
            {
                this.selectedPictureDataIndex = index;

                var data = SBDataSheet.Instance.StageMagazineInfo[selectedMagazineCode];
                var pictures = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(data.Code);

                List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                var path = TextureController.GetTexturePath(pictures[selectedPictureDataIndex].GetMagazineResourceByLargeImage());

                pathList.Add(path);
                TextureController.PreloadTexture(pathList, (result) =>
                {
                    LoadingIndicator.Hide();
                    this.artBookView.ArtBookMainView.gameObject.SetActive(false);
                    this.artBookView.Top.gameObject.SetActive(false);
                    this.artBookView.Bottom.gameObject.SetActive(false);
                    this.artBookView.ArtBookEnjoyView.gameObject.SetActive(true);
                    this.artBookView.ArtBookAllView.gameObject.SetActive(false);

                    this.artBookView.ArtBookEnjoyView.SelectedIndex = this.selectedPictureDataIndex;
                    this.artBookView.ArtBookEnjoyView.Scroller.JumpToDataIndex(index);
                    this.artBookView.ArtBookEnjoyView.RefreshSelectPicture(this.GetArtBookEnjoyParam());

                    this.SetState(STATE.Enjoy);
                });
            }
            else
            {
                var pictures = GameStorage.MagazineStorage.SpecialPictureListByOrderIndex(selectedMagazineCode);
                pictures.Sort((l, r) =>
                {
                    return (l.OrderIndex - r.OrderIndex);
                });

                List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                var path = TextureController.GetTexturePath(pictures[index].GetMagazineResourceByLargeImage());

                pathList.Add(path);
                TextureController.PreloadTexture(pathList, (result) =>
                {
                    LoadingIndicator.Hide();
                    this.artBookView.ArtBookMainView.gameObject.SetActive(false);
                    this.artBookView.Top.gameObject.SetActive(false);
                    this.artBookView.Bottom.gameObject.SetActive(false);
                    this.artBookView.ArtBookEnjoyView.gameObject.SetActive(true);
                    this.artBookView.ArtBookAllView.gameObject.SetActive(false);


                    for(int i = 0; i < this.OpenSpecialPictureList.Count; i++)
                    {
                        if (this.OpenSpecialPictureList[i].Code == pictures[index].Code)
                        {
                            this.selectedPictureDataIndex = i;
                        }
                    }

                    this.artBookView.ArtBookEnjoyView.SelectedIndex = this.selectedPictureDataIndex;
                    this.artBookView.ArtBookEnjoyView.Scroller.JumpToDataIndex(this.selectedPictureDataIndex);
                    this.artBookView.ArtBookEnjoyView.RefreshSelectPicture(this.GetArtBookEnjoyParam());

                    this.SetState(STATE.Enjoy);
                });
            }
        }

        void OnAllBack(GameObject go)
        {
            if (type == MagazineType.Level)
            {
                this.artBookView.ArtBookMainView.gameObject.SetActive(false);
                this.artBookView.Top.gameObject.SetActive(false);
                this.artBookView.Bottom.gameObject.SetActive(false);
                this.artBookView.ArtBookEnjoyView.gameObject.SetActive(true);
                this.artBookView.ArtBookAllView.gameObject.SetActive(false);

                this.RemoveAllPictureRedDot();

                this.artBookView.ArtBookEnjoyView.RefreshSelectPicture(this.GetArtBookEnjoyParam());

                this.SetState(STATE.Enjoy);
            }
            else
            {
                if (this.OpenSpecialPictureList.Count > 0)
                {
                    this.artBookView.ArtBookMainView.gameObject.SetActive(false);
                    this.artBookView.Top.gameObject.SetActive(false);
                    this.artBookView.Bottom.gameObject.SetActive(false);
                    this.artBookView.ArtBookEnjoyView.gameObject.SetActive(true);
                    this.artBookView.ArtBookAllView.gameObject.SetActive(false);

                    this.RemoveAllSpecialPictureRedDot();

                    this.artBookView.ArtBookEnjoyView.RefreshSelectPicture(this.GetArtBookEnjoyParam());

                    this.SetState(STATE.Enjoy);
                }
                else
                {
                    this.StateChange(STATE.Main);
                }
            }
        }



        void OnAllClose(GameObject go)
        {
            if (type == MagazineType.Level)
            {
                this.RemoveAllPictureRedDot();
            }
            else
            {
                this.RemoveAllSpecialPictureRedDot();
            }

            this.StateChange(STATE.Main);

            if (isInitEnjoy)
            {
                this.artBookView.ArtBookEnjoyView.Scroller.SetScrollPositionImmediately(0);
            }
        }


        void RemovePictureRedDot(int pictureCode)
        {
            DotController.RemovePicture(pictureCode);
        }

        void RemoveSpecialPictureRedDot(int pictureCode)
        {
            DotController.RemoveSpecialPicture(pictureCode);
        }

        void RemoveAllPictureRedDot()
        {
            var data = SBDataSheet.Instance.StageMagazineInfo[selectedMagazineCode];
            var pictures = SBDataSheet.Instance.GetStageMagazinePictureListByGroup(data.Code);

            for (int i = 0; i < pictures.Count; i++)
            {
                DotController.RemovePicture(pictures[i].Code);
            }
        }

        void RemoveAllSpecialPictureRedDot()
        {
            var data = SBDataSheet.Instance.SpecialMagazineInfo[selectedMagazineCode];
            var pictures = SBDataSheet.Instance.GetSpecialMagazinePictureListByGroup(data.Code);

            for (int i = 0; i < pictures.Count; i++)
            {
                DotController.RemoveSpecialPicture(pictures[i].Code);
            }
        }

        void RemoveMagazineRedDot()
        {
            for (int i = 0; i < showMagazineCodeList.Count; i++)
            {
                DotController.RemoveMagazine(showMagazineCodeList[i]);
            }
        }

        void RemoveSpecialMagazineRedDot()
        {
            for (int i = 0; i < showSpecialMagazineCodeList.Count; i++)
            {
                DotController.RemoveSpecialMagazine(showSpecialMagazineCodeList[i]);
            }
        }

        protected override void OnClose()
        {
            GameStorage.SelectedMagazineCode = 0;
            GameStorage.SelectedPictureDataIndex = 0;

            this.RemoveMagazineRedDot();
            this.RemoveSpecialMagazineRedDot();
            this.RemoveMainViewEvents();
        }
    }
}
