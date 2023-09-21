using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using TMPro;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI.Extensions;

using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using com.snowballs.SWHJ.type;
using UnityEngine.UI;
using EnhancedUI.EnhancedScroller;
using Snowballs.Util;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.presenter;
using NaughtyAttributes;

public class BeforeStartScoreModePopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("스코어 모드 화면으로 진입했을때 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("BeforeScoreMode에서 Popup이 붙어있지않은 3개의 프리팹도 같이 수정 해주셔야 합니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private HorizontalScrollSnap seasonInfoScroller;
    [SerializeField] private BeforeStartScroeModeStageScroller stageViewScroller;

    [SerializeField] private SeasonInfoScrollView seasonInfoScrollView;

    [SerializeField] private GameObject seasonInfoView;
    [SerializeField] private Transform content;

    [SerializeField] private TextMeshProUGUI rightTopHeaderText;

    [SerializeField] private TextMeshProUGUI footerMissionText;
    [SerializeField] private TextMeshProUGUI footerMissionButtonText;

    [SerializeField] private Image profileImage;

    [SerializeField] private BeforeStartScoreModeUserInfoView userInfoView;
    private LobbyView lobbyView;

    [SerializeField] private RectTransform bgRect;
    private const float bgTextureWidth = 1661.0f;
    private const float bgTextureHeight = 1920.0f;

    [SerializeField] private GameObject stageObj;
    [SerializeField] private TextMeshProUGUI finishText;

    [SerializeField] private GameObject arrowObj;

    [SerializeField] private GameObject leftButton;
    [SerializeField] private GameObject rightButton;

    [SerializeField] private Button allClearRewardButton;
    [SerializeField] private GameObject allClearReceivedButton;

    [SerializeField] private GameObject SceneAppearEffectImage;

    [SerializeField] private GameObject footerObj;

    private int currentInfoDataIndex = 0;
    public int scoreModeInfoCode;
    
    bool isTween = false;

    bool isFirstSeason = false;

    public new class Params : Popup.Params
    {
        public int scoreModeInfoCode;
        public LobbyView lobbyView;
    }

    private void Start()
    {
        //MoveEffect.PopupFadeEffect(SceneAppearEffectImage,1f);
    }

    public override void OnOpen()
    {
        this.viewMode = GoodsView.ViewMode.CloverGoldDia;
        
        base.OnOpen();

        Params pB = this.paramBuffer as Params;
        this.lobbyView = pB.lobbyView;
        this.scoreModeInfoCode = pB.scoreModeInfoCode;

        this.SetSeasonData(pB);
        this.RefreshUserInfoView(pB);
        this.SetRewardButton(pB);
        this.InitLocales(pB);
        this.InitBg();

        this.SetStageData(pB);

        this.PlayTutorialVideo();
    }

    public void PlayTutorialVideo()
    {
        switch (CommonProcessController.GetNameString())
        {
            case CommonProcessController.KWONEUNBIINFO:
                if (!GameScene.Instance.TutorialManager.IsAlreadyWatchedTutorial(58) && SBDataSheet.Instance.TutorialResource.ContainsCode(58))
                {
                    GameScene.Instance.TutorialManager.OpenFullScreenTutorialVideo(58, () =>
                    {

                    });
                }
                break;

            default:
                break;
        }
    }


    private void InitLocales(Params p)
    {
        this.rightTopHeaderText.text = LocaleController.GetSystemLocale(400);

        int eventLocaleCode = GameStorage.ScoreModeStorage.GetScoreModeInfo(p.scoreModeInfoCode).AllClearLocale;
        this.footerMissionText.text = LocaleController.GetEventLocale(eventLocaleCode);
        this.footerMissionButtonText.text = LocaleController.GetSystemLocale(416);
        this.finishText.text = LocaleController.GetSystemLocale(406);
    }

    public void RefreshSeasonInfoView()
    {
        Params pB = this.paramBuffer as Params;
        this.SetSeasonData(pB);
    }

    public void RefreshUserInfoView(Params p)
    {
        BeforeStartScoreModeUserInfoView.Param infoViewParam = new BeforeStartScoreModeUserInfoView.Param();
        infoViewParam.userNickname = GameStorage.PlayerStorage.PlayerName;

        var data = GameStorage.ScoreModeStorage.GetSeasonScoreRankData(p.scoreModeInfoCode);

        infoViewParam.scoreValue = data.score;
        infoViewParam.rankValue = (data.rank == -1) ? "-" : data.rank.ConvertCommaString();
        infoViewParam.rankPercentage =(data.rate.Equals("-Infinity")) ? "-" : data.rate;
        this.userInfoView.Refresh(infoViewParam);
    }

    public void SetRewardButton(Params p)
    {
        var stageDataList = SBDataSheet.Instance.ScoreModeInfoSon[p.scoreModeInfoCode].GetSeasonStage();

        var stageScoreData = GameStorage.ScoreModeStorage.GetSeasonScoreRankData(p.scoreModeInfoCode);

        bool isAllClearReward = true;

        if (stageScoreData != null && stageScoreData.stages != null)
        {
            for (int i = 0; i < stageDataList.Count; i++)
            {
                var stage = stageScoreData.stages.FirstOrDefault(x => x.stage == i + 1);
                if (stage == null)
                {
                    isAllClearReward = false;
                    break;
                }
                else
                {
                    if(stage.score <= 0)
                    {
                        isAllClearReward = false;
                        break;
                    }
                }
            }
        }
        else
        {
            isAllClearReward = false;
        }
        
        if(isAllClearReward)
        {
            if(GameStorage.ScoreModeStorage.CheckAllClearReward(p.scoreModeInfoCode))
            {
                this.allClearRewardButton.gameObject.SetActive(false);
                this.allClearReceivedButton.gameObject.SetActive(true);
            }
            else
            {
                this.allClearRewardButton.gameObject.SetActive(true);
                this.allClearRewardButton.interactable = true;

                this.allClearReceivedButton.gameObject.SetActive(false);
            }
        }
        else
        {
            this.allClearRewardButton.gameObject.SetActive(true);
            this.allClearRewardButton.interactable = false;

            this.allClearReceivedButton.gameObject.SetActive(false);
        }
    }

    private void SetSeasonData(Params pB)
    {
        int seasonCount = (GameStorage.ScoreModeStorage.LastExpiredSeason != null) ? 2 : 1;

        this.isFirstSeason = (seasonCount == 1) ? true : false;

        if (seasonCount == 1)
        {
            this.arrowObj.gameObject.SetActive(false);
        }
        else
        {
            this.arrowObj.gameObject.SetActive(true);
            this.CheckArrowButton(currentInfoDataIndex);
        }

        this.seasonInfoScrollView.SetData(seasonCount, 1024, (cell, dataIndex) =>
        {
            return this.GetSeasonInfoParam(dataIndex);
        }, (cell, dataIndex) =>
        {
            this.OnClickSeasonReward();
        }, (cell, dataIndex) =>
        {
            ScoreModeStorage scoreModeStorage = GameStorage.Instance.GetStorage<ScoreModeStorage>();

            ScoreModeInfoSon scoreModeInfoSon = scoreModeStorage.NotExpiredSeasons.Find(x => x.Code == pB.scoreModeInfoCode);
            OnClickSeasonDetailButton(scoreModeInfoSon);
        }, (dataIndex) =>
        {
            currentInfoDataIndex = dataIndex;
            this.CheckArrowButton(currentInfoDataIndex);
            this.RefreshSeasonInfo(currentInfoDataIndex);
        });

        this.CheckArrowButton(currentInfoDataIndex);


        StartCoroutine(JumpIndex());
    }

    private IEnumerator JumpIndex()
    {
        yield return null;

        if (!isFirstSeason)
        {
            this.seasonInfoScrollView.Scroller.JumpToDataIndex(1, 0, 0, false);

            currentInfoDataIndex = 1;
            this.CheckArrowButton(currentInfoDataIndex);
            this.RefreshSeasonInfo(currentInfoDataIndex);
        }
    }

    private void CheckArrowButton(int index)
    {
        if (index == 0)
        {
            this.leftButton.gameObject.SetActive(false);
            this.rightButton.gameObject.SetActive(true);
        }
        else
        {
            this.leftButton.gameObject.SetActive(true);
            this.rightButton.gameObject.SetActive(false);
        }

        if(!isFirstSeason)
        {
            if (index == 0)
            {
                this.stageObj.gameObject.SetActive(false);
                this.footerObj.gameObject.SetActive(false);
                this.finishText.gameObject.SetActive(true);

            }
            else
            {
                this.stageObj.gameObject.SetActive(true);
                this.footerObj.gameObject.SetActive(true);
                this.finishText.gameObject.SetActive(false);
            }
        }
        else
        {
            this.stageObj.gameObject.SetActive(true);
            this.footerObj.gameObject.SetActive(true);
            this.finishText.gameObject.SetActive(false);
        }
    }

    private void OnClickSeasonDetailButton(ScoreModeInfoSon scoreModeInfo)
    {
        int eventResourceCode = scoreModeInfo.TitleImage;
        string resourceFilePath = AssetPathController.PATH_FOLDER_ASSETS +
                                  LocaleController.GetEventResource(eventResourceCode);

        WWWFile.DownloadPath seasonBackgroundTextureDownloadPath = new WWWFile.DownloadPath(
            WWWFile.TYPE.Bytes,
            String.Empty,
            resourceFilePath
        );

        string bannerTexture = GameStorage.ScoreModeStorage.GetBannerTexturePath(scoreModeInfo.Code);
        WWWFile.DownloadPath bannerTextureFilePath = new WWWFile.DownloadPath(
            WWWFile.TYPE.Bytes,
            String.Empty,
            bannerTexture
        );

        var networkManager = GameScene.Instance.NetworkManager;

        CodeDto dto = new CodeDto(scoreModeInfo.Code);

        LoadingIndicator.Show();
        RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
        this.Hide();
        networkManager.GetScoreRank100(requestDto, (response) =>
        {
            LoadingIndicator.Hide();
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                GameStorage.ScoreModeStorage.SeasonRank100 = response.data;

                SeasonDetailPopup.Params p = new SeasonDetailPopup.Params();
                p.scoreModeInfoCode = scoreModeInfo.Code;
                p.data = scoreModeInfo;
                p.parentPopup = this;
                p.seasonBackgroundTextureDownloadPath = seasonBackgroundTextureDownloadPath;
                p.rewardBannerTextureDownloadPath = bannerTextureFilePath;

                Popup.Load("Ingame/SeasonDetail/SeasonDetailPopup", p, (popup, result) =>
                {
                    this.Show();
                });
            }
        });      
    }

    SeasonInfoCellView.ViewState GetSeasonInfoViewState()
    {
        SeasonInfoCellView.ViewState state = SeasonInfoCellView.ViewState.Playing;

        int code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
        var data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);

        if (SBTime.Instance.ServerTime > data.DT_StartAt && SBTime.Instance.ServerTime < data.DT_EndAt)
        {
            state = SeasonInfoCellView.ViewState.Playing;
        }
        else if (SBTime.Instance.ServerTime > data.DT_StartAt && SBTime.Instance.ServerTime < data.DT_AdjustEndAt)
        {
            state = SeasonInfoCellView.ViewState.Adjust;
        }
        else
        {
            state = SeasonInfoCellView.ViewState.Finish;
        }

        return state;
    }


    SeasonInfoCellView.Params GetSeasonInfoParam(int dataIndex)
    {
        Params pB = this.paramBuffer as Params;

        SeasonInfoCellView.Params param = new SeasonInfoCellView.Params();

        int code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
        var data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);

        if (GameStorage.ScoreModeStorage.LastExpiredSeason != null)
        {
            if (dataIndex == 0)
            {
                param.viewState = SeasonInfoCellView.ViewState.Finish;
                code = GameStorage.ScoreModeStorage.LastExpiredSeason.Code;
                data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);
            }
            else
            {
                if (SBTime.Instance.ServerTime > data.DT_StartAt && SBTime.Instance.ServerTime < data.DT_EndAt)
                {
                    param.viewState = SeasonInfoCellView.ViewState.Playing;

                    // 이전시즌 보상 받았는지 체크해서 Reward 상태로 추가 구현 필요.
                    // 3시즌부터 시작한사람은 어떻게 처리 되지?

                    var lastRankingData =  GameStorage.ScoreModeStorage.GetSeasonScoreRankData(GameStorage.ScoreModeStorage.LastExpiredSeason.Code);

                    if (!GameStorage.ScoreModeStorage.CheckSeasonReward(GameStorage.ScoreModeStorage.LastExpiredSeason.Code) && (lastRankingData != null && lastRankingData.rank != -1))
                    {
                        param.viewState = SeasonInfoCellView.ViewState.Reward;
                    }
                }
                else if (SBTime.Instance.ServerTime > data.DT_StartAt && SBTime.Instance.ServerTime < data.DT_AdjustEndAt)
                {
                    param.viewState = SeasonInfoCellView.ViewState.Adjust;
                }
            }
        }
        else
        {
            if (SBTime.Instance.ServerTime > data.DT_StartAt && SBTime.Instance.ServerTime < data.DT_EndAt)
            {
                param.viewState = SeasonInfoCellView.ViewState.Playing;
            }
            else if (SBTime.Instance.ServerTime > data.DT_StartAt && SBTime.Instance.ServerTime < data.DT_AdjustEndAt)
            {
                param.viewState = SeasonInfoCellView.ViewState.Adjust;
            }
            else
            {
                param.viewState = SeasonInfoCellView.ViewState.Finish;
            }
        }


        param.background = TextureController.GetTexturePath(data.GetEventResourceByTitleImage());

        param.seasonTitle = LocaleController.GetLocale(data.GetEventLocaleByNameLocale());

        param.playPeriod = LocaleController.GetSystemLocale(401) + data.DT_StartAt.ToString("yyyy.MM.dd HH:mm") + " ~ " + data.DT_EndAt.ToString("yyyy.MM.dd HH:mm");
        param.adjustPeriod = LocaleController.GetSystemLocale(402) + data.DT_EndAt.ToString("yyyy.MM.dd HH:mm") + " ~ " + data.DT_AdjustEndAt.ToString("yyyy.MM.dd HH:mm");

        param.adjustText = LocaleController.GetSystemLocale(407);
        param.receiveText = LocaleController.GetSystemLocale(404);
        param.finishText = LocaleController.GetSystemLocale(406);
        param.infoText = LocaleController.GetSystemLocale(403);

        return param;
    }

    private void SetDummyData()
    {
        //item 0
        {
            GameObject infoViewObj = Instantiate(seasonInfoView, content);
            SeasonInfoView infoView = infoViewObj.GetComponent<SeasonInfoView>();
            SeasonInfoView.Param viewParam = new SeasonInfoView.Param();
            viewParam.itemIndex = 0;
            viewParam.headerText = "The World 시즌 1";
            viewParam.seasonTerm = "진행 기간 : 2022.10.01 ~ 2022.10.08";
            viewParam.seasonCalcTerm = "정산 기간 : 2022.10.09 ~ 2022.10.16";
            viewParam.state = SeasonInfoView.State.END;
            infoView.Refresh(viewParam);

            this.seasonInfoScroller.AddChild(infoViewObj);
        }

        //item 1
        {
            GameObject infoViewObj = Instantiate(seasonInfoView, content);
            SeasonInfoView infoView = infoViewObj.GetComponent<SeasonInfoView>();
            SeasonInfoView.Param viewParam = new SeasonInfoView.Param();
            viewParam.itemIndex = 1;
            viewParam.headerText = "The World 시즌 2";
            viewParam.seasonTerm = "진행 기간 : 2022.10.17 ~ 2022.10.24";
            viewParam.seasonCalcTerm = "정산 기간 : 2022.10.24 ~ 2022.10.30";
            viewParam.state = SeasonInfoView.State.ACTIVE;
            infoView.Refresh(viewParam);

            this.seasonInfoScroller.AddChild(infoViewObj);
        }

        this.seasonInfoScroller.StartingScreen = 1;
    }

    private void SetStageData(Params pB)
    {
        int seasonStageBundle = SBDataSheet.Instance.ScoreModeInfoSon[pB.scoreModeInfoCode].SeasonStage;

        var stageDataList = SBDataSheet.Instance.ScoreModeStageSon.Values
            .ToList()
            .FindAll(x => x.Bundle == seasonStageBundle)        //TODO pB.ScoreMode로 변경
            .ToList();

        List<BeforeStartScroeModeStageScroller.Data> data = new List<BeforeStartScroeModeStageScroller.Data>();

        for (int i = 0; i < stageDataList.Count; i++)
        {
            string fileFullPath = AssetPathController.PATH_FOLDER_ASSETS + stageDataList[i].CollectionAddress;
            SubTask(stageDataList[i], fileFullPath, i);
        }

        this.stageViewScroller.scoreModePopup = this;
        this.stageViewScroller.Refresh(data);

        void SubTask(ScoreModeStageSon stageData, string stageFullPath, int dataIndex)
        {
            System.IO.FileInfo fi = null;

            BeforeStartScroeModeStageScroller.Data newData = new BeforeStartScroeModeStageScroller.Data();
            newData.headerAreaStageNameHeaderText = LocaleController
                .GetSystemLocale(411)
                .Replace("{0}", (dataIndex + 1).ToString());

            var stageScoreData = GameStorage.ScoreModeStorage.GetSeasonScoreRankData(pB.scoreModeInfoCode);

            int rank1Score = 0;
            int myScore = 0;
            long playtime = 0;
            bool isLock = false;

            if (stageScoreData != null && stageScoreData.stages != null)
            {
                var stage = stageScoreData.stages.FirstOrDefault(x => x.stage == dataIndex + 1);

                if (stage != null)
                {
                    rank1Score = stage.top1Score;
                    myScore = stage.score;
                    playtime = stage.playtime;
                }
                else
                {
   
                }
            }

            if(dataIndex == 0)
            {
                isLock = false;
            }
            else
            {
                if (stageScoreData != null && stageScoreData.stages != null)
                {
                    var stage = stageScoreData.stages.FirstOrDefault(x => x.stage == dataIndex);

                    if (stage != null)
                    {
                        if (stage.score <= 0)
                        {
                            isLock = true;
                        }
                        else
                        {
                            isLock = false;
                        }
                    }
                    else
                    {
                        isLock = true;
                    }
                }
            }

            newData.rank1ScoreHeaderText = LocaleController.GetSystemLocale(413);
            newData.rank1ScoreText = rank1Score.ConvertCommaString();

            newData.myScoreHeaderText = LocaleController.GetSystemLocale(414);
            newData.myScoreText = myScore.ConvertCommaString();

            newData.startButtonText = LocaleController.GetSystemLocale(415);

            newData.missionValueText = string.Format(LocaleController.GetSystemLocale(412), (Math.Truncate(playtime / 1000d)));

            newData.tweenType = Ease.OutQuint;
            newData.collapsedSize = 140;
            newData.expandedSize = 500;

            newData.isExpanded = false;

            newData.stageData = stageData;

            newData.isNotStart = (GetSeasonInfoViewState() == SeasonInfoCellView.ViewState.Adjust);
            newData.isLock = isLock;

            try
            {
                newData.stageJsonText = System.IO.File.ReadAllText(stageFullPath);

                fi = new System.IO.FileInfo(stageFullPath);
                var fileName = System.IO.Path.GetFileName(fi.FullName);

                string imageFullPath = AssetPathController.PATH_FOLDER_ASSET_THUMBNAILE_IMAGES + System.IO.Path.GetFileNameWithoutExtension(fileName) + ".jpg";
                if (System.IO.File.Exists(imageFullPath))
                {
                    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                        WWWFile.TYPE.Bytes,
                        String.Empty,
                        imageFullPath
                    );

                    TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
                    {
                        newData.thumbnailTexture = texture;
                    });
                }
                else
                {

                }
            }
            catch (System.IO.FileNotFoundException e)
            {
                SBDebug.LogWarning(e.Message);
            }

            data.Add(newData);
        }

    }

    private IEnumerator SetDummyStageData()
    {
        string[] stageFiles = System.IO.Directory.GetFiles(AssetPathController.PATH_FOLDER_SCOREMODE_STAGEFILES.ToString(), "*.json");

        List<BeforeStartScroeModeStageScroller.Data> data = new List<BeforeStartScroeModeStageScroller.Data>();
        Coroutine[] coroutines = new Coroutine[stageFiles.Length];

        for (int i = 0; i < stageFiles.Length; i++)
        {
            string fileFullPath = stageFiles[i];
            coroutines[i] = StartCoroutine(_SubTask(fileFullPath, i));
        }

        foreach (Coroutine routine in coroutines)
        {
            yield return routine;
        }

        this.stageViewScroller.scoreModePopup = this;
        this.stageViewScroller.Refresh(data);

        IEnumerator _SubTask(string stageFullPath, int dataIndex)
        {
            bool isFinished = false;

            System.IO.FileInfo fi = null;

            BeforeStartScroeModeStageScroller.Data newData = new BeforeStartScroeModeStageScroller.Data();
            newData.headerAreaStageNameHeaderText = "레벨 " + dataIndex;
            newData.rank1ScoreText = "Score : 999,999,999";
            newData.myScoreText = "Score : 1,500";

            newData.tweenType = Ease.OutQuint;
            newData.collapsedSize = 120;
            newData.expandedSize = 480;

            newData.isExpanded = false;

            try
            {
                fi = new System.IO.FileInfo(stageFullPath);
                var fileName = System.IO.Path.GetFileName(fi.FullName);

                string imageFullPath = AssetPathController.PATH_FOLDER_ASSET_THUMBNAILE_IMAGES + System.IO.Path.GetFileNameWithoutExtension(fileName) + ".png";
                if (System.IO.File.Exists(imageFullPath))
                {
                    WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                        WWWFile.TYPE.Bytes,
                        String.Empty,
                        imageFullPath
                    );

                    TextureController.GetTexture(downloadPath, false, (boolRes, texture) =>
                    {
                        newData.thumbnailTexture = texture;
                        isFinished = true;
                    });
                }
            }
            catch (System.IO.FileNotFoundException e)
            {
                isFinished = true;
                SBDebug.LogWarning(e.Message);
            }

            yield return new WaitUntil(() => isFinished);

            data.Add(newData);
        }
        yield return null;
    }

    public void OnStartButton(BeforeStartScroeModeStageScroller.Data data)
    {
        BeforeStartScoreModeDetailPopup.Params popupParam = new BeforeStartScoreModeDetailPopup.Params();
        popupParam.scoreModeCode = this.scoreModeInfoCode;
        popupParam.scoreModeStageSon = data.stageData;
        popupParam.thumbnailTexure = data.thumbnailTexture;
        popupParam.stageJsonData = data.stageJsonText;
        popupParam.myHighestScoreStrValue = data.myScoreText;
        popupParam.rank1HighestScoreStrValue = data.rank1ScoreText;
        
        popupParam.parentPopup = this;

        Popup.Load("Ingame/BeforeScoreMode/BeforeStartScoreModeDetailPopup", popupParam, (popup, result) =>
        {
            if (result.isOnOk)
            {
                this.OnTriggerOk();
                InGameController.prevRecordedScoreStrValue = data.myScoreText;
                this.lobbyView.OnScoreModeStartBtn();
            }
        });
    }

    public void SeasonInfoLeft()
    {
        if (this.isTween)
            return;

        if (seasonInfoScrollView.Scroller.IsTweening)
            return;

        if (currentInfoDataIndex == 0)
        {
            return;
        }

        currentInfoDataIndex = 0;
        this.isTween = true;
        seasonInfoScrollView.Scroller.JumpToDataIndex(0, 0, 0, false, EnhancedScroller.TweenType.easeInQuad, 0.2f, loopJumpDirection: EnhancedScroller.LoopJumpDirectionEnum.Up, jumpComplete: () =>
        {
            StartCoroutine(ScorllEnd());
        });

        this.CheckArrowButton(currentInfoDataIndex);
        this.RefreshSeasonInfo(currentInfoDataIndex);
        CommonProcessController.PlayButtonSound();

       // CompleteCallback(this.pageIndex);
    }

    IEnumerator ScorllEnd()
    {
        yield return new WaitForSeconds(0.1f);
        this.isTween = false;
    }

    public void SeasonInfoRight()
    {
        if (this.isTween)
            return;

        if (seasonInfoScrollView.Scroller.IsTweening)
            return;

        if (currentInfoDataIndex == 1)
        {
            return;
        }

        currentInfoDataIndex = 1;
        this.isTween = true;
        seasonInfoScrollView.Scroller.JumpToDataIndex(1, 0, 0, false, EnhancedScroller.TweenType.easeInQuad, 0.2f, loopJumpDirection: EnhancedScroller.LoopJumpDirectionEnum.Down, jumpComplete: () =>
        {
            StartCoroutine(ScorllEnd());
        });

        this.CheckArrowButton(currentInfoDataIndex);
        this.RefreshSeasonInfo(currentInfoDataIndex);
        CommonProcessController.PlayButtonSound();
    }


    public void RefreshSeasonInfo(int index)
    {
        if(!isFirstSeason)
        {
            if(index == 0)
            {
                Params param = new Params();
                param.scoreModeInfoCode = GameStorage.ScoreModeStorage.LastExpiredSeason.Code;
                this.RefreshUserInfoView(param);
            }
            else
            {
                Params param = this.paramBuffer as Params;
                this.RefreshUserInfoView(param);
            }
        }
    }

    public void OnClickShowReward()
    {
        CommonProcessController.PlayButtonSound();
        RewardShowPopup.Params popup = new RewardShowPopup.Params();

        int code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
        var data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);

        popup.itemParam = new List<RewardItemView.Param>();

        bool isBoxItem =((ItemDataItemType)data.GetItemProductionByAllClearReward().ItemType == ItemDataItemType.ItemBox || (ItemDataItemType)data.GetItemProductionByAllClearReward().ItemType == ItemDataItemType.ItemRandomBox);

        if (isBoxItem)
        {
            var boxItems = data.GetItemProductionByAllClearReward().GetBoxBundle();

            for (int i = 0; i < boxItems.Count; i++)
            {
                var item = boxItems[i].GetItemProductionByItemProduction();

                RewardItemView.Param itemParam = new RewardItemView.Param();
                itemParam.itemPath = TextureController.GetTexturePath(item.GetItemResourceByIconImage());
                itemParam.itemName = LocaleController.GetLocale(item.GetItemLocaleByNameLocale());
                itemParam.count = string.Format("X{0}", boxItems[i].ItemQuantity);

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
    public void OnClickSeasonReward()
    {
        Params param = this.paramBuffer as Params;

        var data = GameStorage.ScoreModeStorage.LastExpiredSeason;

        LoadingIndicator.Show();

        var networkManager = GameScene.Instance.NetworkManager;
        
        CodeDto dto = new CodeDto(data.Code);

        RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
        networkManager.SeasonReward(requestDto, (response) =>
        {
            LoadingIndicator.Hide();
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                this.Hide();
                ViewController.OpenRewardPopup(response.data, () =>
                {
                    this.Show();
                    GameStorage.ItemStorage.GetReward(response.data);
                });

                GameStorage.ScoreModeStorage.AddSeasonReward(data.Code);

                this.seasonInfoScrollView.Scroller.RefreshActiveCellViews();
            }
            else
            {

            }
        });
    }

    public void OnClickAllClearReward()
    {
        CommonProcessController.PlayButtonSound();
        Params param = this.paramBuffer as Params;

        LoadingIndicator.Show();

        var networkManager = GameScene.Instance.NetworkManager;

        CodeDto dto = new CodeDto(param.scoreModeInfoCode);

        RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
        networkManager.AllClearReward(requestDto, (response) =>
        {
            LoadingIndicator.Hide();
            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
            {
                this.Hide();
                ViewController.OpenRewardPopup(response.data, () =>
                {
                    this.Show();
                    GameStorage.ItemStorage.GetReward(response.data);
                });

                GameStorage.ScoreModeStorage.AddAllClearReward(param.scoreModeInfoCode);
                this.SetRewardButton(param);
            }
            else
            {
                
            }
        });
    }

    public void OnClickHelp()
    {
        HelpPopup.Params param = new HelpPopup.Params();

        param.Code = 120;
        param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;
        param.helpPath = TextureController.GetTexturePath(SBDataSheet.Instance.PopupInfo[param.Code].GetSystemResourceByDesImage());

        this.Hide();
        var popup = Popup.Load("HelpPopup", param, (popup, result) =>
        {
            this.Show();
        });
    }

    public override void OnTriggerOk()
    {
        base.OnTriggerOk();
    }

    public override void Close()
    {
        base.Close();

        DOTween.Kill("popupFade");
    }

    private void InitBg()
    {
        float screenHeight = GetComponent<RectTransform>().rect.height;
        float textureRatio = bgTextureHeight / bgTextureWidth;

        float targetWidth = screenHeight / textureRatio;
        this.bgRect.sizeDelta = new Vector2(targetWidth, screenHeight);
    }
}
