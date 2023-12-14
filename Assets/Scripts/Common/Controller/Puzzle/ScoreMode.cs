using DG.Tweening;
using EnhancedUI.EnhancedScroller;
using Snowballs.Client.Foundation;
using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using Snowballs.Client.View;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;


namespace Snowballs.Client.View.Puzzle
{
    public class ScoreMode : View
    {
        [SerializeField] private HorizontalScrollSnap seasonInfoScroller;
        [SerializeField] private BeforeStartScroeModeStageScroller stageViewScroller;
        [SerializeField] private SeasonInfoScrollView seasonInfoScrollView;
        [SerializeField] private GameObject arrowObj;
        [SerializeField] private GameObject leftButton;
        [SerializeField] private GameObject rightButton;
        [SerializeField] private GameObject stageObj;
        [SerializeField] private GameObject footerObj;
        [SerializeField] private TextMeshProUGUI finishText;
        [SerializeField] private Button allClearRewardButton;
        [SerializeField] private GameObject allClearReceivedButton;
        [SerializeField] private TextMeshProUGUI rightTopHeaderText;
        [SerializeField] private TextMeshProUGUI footerMissionText;
        [SerializeField] private TextMeshProUGUI footerMissionButtonText;
        [SerializeField] private TextMeshProUGUI ReceivedText;


        [SerializeField] private PuzzleLobbyView mainSceneView;
        [SerializeField] private PuzzleLobbyScene puzzleScene;

        bool isFirstSeason = false;
        private int currentInfoDataIndex = 0;
        bool isTween = false;


        public void SetSeasconInit()
        {
            var pB = GameStorage.ScoreModeStorage.NotExpiredSeasons[0];


            if (SBTime.Instance.ServerTime >= pB.DT_StartAt && SBTime.Instance.ServerTime <= pB.DT_AdjustEndAt)
            {
                var networkManager = GameScene.Instance.NetworkManager;

                LoadingIndicator.Show();

                CommonProcessController.SeasonRank(pB.Code, (success) =>
                {

                });
            }
            else
            {
                ViewController.OpenConfirmPopup("알림", "시즌중이 아닙니다.\n다음 시즌을 기다려주세요.", (isOk) =>
                {
                    //진행중인 스코어모드 다시 계산하고 View Refresh.
                    GameStorage.ScoreModeStorage.UpdateDisplayList();
                    //this.CheckScoreModeButtonState();
                });

                return;
            }
        }

        public void SetSeasonData()
        {

            //안전장치.
            if (SBDataSheet.Instance.GameConfig.ContainsCode(18))
            {
                int state = SBDataSheet.Instance.GameConfig[18].integerValue;
                //신규 모드 활성화 / 비활성화
                //(1 - 활성화 / 2 - 잠금 / 3 - 제거)

                if (state == 2 || state == 3)
                {
                    return;
                }
            }

            ScoreModeInfoSon pB = null;
            if (GameStorage.ScoreModeStorage.NotExpiredSeasons.Count >0)
            {
                pB = GameStorage.ScoreModeStorage.NotExpiredSeasons[0];
                if (SBTime.Instance.ServerTime >= pB.DT_StartAt && SBTime.Instance.ServerTime <= pB.DT_AdjustEndAt)
                {
                    var networkManager = GameScene.Instance.NetworkManager;

                    LoadingIndicator.Show();

                    CommonProcessController.SeasonRank(pB.Code, (success) =>
                    {
                        if (success)
                        {
                            if (GameStorage.ScoreModeStorage.LastExpiredSeason == null)
                            {
                                LoadingIndicator.Hide();

                                //GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.HeartGoldDia);
                                GameScene.Instance.GoodsView.gameObject.SetActive(true);

                                this.SetStageData(pB.Code);
                                this.SetRewardButton(pB.Code);
                                this.InitLocales(pB.Code);
                            }
                            else
                            {
                                CommonProcessController.SeasonRank(GameStorage.ScoreModeStorage.LastExpiredSeason.Code, (success) =>
                                {
                                    LoadingIndicator.Hide();

                                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.CloverGoldDia);
                                    if (success)
                                    {
                                        this.SetStageData(pB.Code);
                                        this.SetRewardButton(pB.Code);
                                        this.InitLocales(pB.Code);
                                        GameScene.Instance.GoodsView.gameObject.SetActive(true);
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
                        //this.CheckScoreModeButtonState();
                    });

                    return;
                }

                LoadingIndicator.Hide();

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

                this.seasonInfoScrollView.SetData(seasonCount, 1161,
                    (cell, dataIndex) => { return this.GetSeasonInfoParam(dataIndex); },
                    (cell, dataIndex) => { this.OnClickSeasonReward(); }, (cell, dataIndex) =>
                    {
                        ScoreModeStorage scoreModeStorage = GameStorage.Instance.GetStorage<ScoreModeStorage>();

                        ScoreModeInfoSon scoreModeInfoSon = scoreModeStorage.NotExpiredSeasons.Find(x => x.Code == pB.Code);
                        OnClickSeasonDetailButton(scoreModeInfoSon);
                    }, (dataIndex) =>
                    {
                        currentInfoDataIndex = dataIndex;
                        this.CheckArrowButton(currentInfoDataIndex);
                    //this.RefreshSeasonInfo(currentInfoDataIndex);
                });

                var networkManager2 = GameScene.Instance.NetworkManager;
                CodeDto dto = new CodeDto(pB.Code);
                RequestDto<CodeDto> requestDto =
                   new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
                networkManager2.GetScoreRank100(requestDto, (response) =>
                {
                    LoadingIndicator.Hide();
                    if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                    {
                        GameStorage.ScoreModeStorage.SeasonRank100 = response.data;
                    }
                });

                this.CheckArrowButton(currentInfoDataIndex);


                StartCoroutine(JumpIndex());
            }
            else
            {
                //ViewController.OpenConfirmPopup("알림", "시즌중이 아닙니다.\n다음 시즌을 기다려주세요.", (isOk) =>
                //{
                //    //진행중인 스코어모드 다시 계산하고 View Refresh.
                //    GameStorage.ScoreModeStorage.UpdateDisplayList();
                //    //this.CheckScoreModeButtonState();
                //});
            }                                              
        }

        public void SetRewardButton(int p)
        {
            var stageDataList = SBDataSheet.Instance.ScoreModeInfoSon[p].GetSeasonStage();

            //SetSeasconInit();


            //var stageScoreData = GameStorage.ScoreModeStorage.GetSeasonScoreRankData(p);
            var stageScoreData = GameStorage.ScoreModeStorage.GetSeasonScoreRankData(p);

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
                        if (stage.score <= 0)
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

            if (isAllClearReward)
            {
                if (GameStorage.ScoreModeStorage.CheckAllClearReward(p))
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

        public void InitLocales(int p)
        {
            this.rightTopHeaderText.text = LocaleController.GetSystemLocale(400);

            int eventLocaleCode = GameStorage.ScoreModeStorage.GetScoreModeInfo(p).AllClearLocale;
            this.footerMissionText.text = LocaleController.GetEventLocale(eventLocaleCode);
            this.footerMissionButtonText.text = LocaleController.GetSystemLocale(416);
            this.finishText.text = LocaleController.GetSystemLocale(406);
            this.ReceivedText.text = LocaleController.GetEventLocale(21002);

        }

        public void SetStageData(int pB)
        {
            int seasonStageBundle = SBDataSheet.Instance.ScoreModeInfoSon[pB].SeasonStage;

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

            //this.stageViewScroller.scoreModePopup = this;
            //PuzzleLobbyView puzzleLobbyView = this.mainSceneView as PuzzleLobbyView;
            this.stageViewScroller.Refresh(data/*, puzzleScene*/);

            void SubTask(ScoreModeStageSon stageData, string stageFullPath, int dataIndex)
            {
                System.IO.FileInfo fi = null;

                BeforeStartScroeModeStageScroller.Data newData = new BeforeStartScroeModeStageScroller.Data();
                newData.headerAreaStageNameHeaderText = LocaleController
                    .GetSystemLocale(411)
                    .Replace("{0}", (dataIndex + 1).ToString());

                var stageScoreData = GameStorage.ScoreModeStorage.GetSeasonScoreRankData(pB);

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

                if (dataIndex == 0)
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
                newData.expandedSize = 720;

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

        private IEnumerator JumpIndex()
        {
            yield return null;

            if (!isFirstSeason)
            {
                this.seasonInfoScrollView.Scroller.JumpToDataIndex(1, 0, 0, false);

                currentInfoDataIndex = 1;
                this.CheckArrowButton(currentInfoDataIndex);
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

            if (!isFirstSeason)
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

        SeasonInfoCellView.Params GetSeasonInfoParam(int dataIndex)
        {
            //Params pB = this.paramBuffer as Params;

            SeasonInfoCellView.Params param = new SeasonInfoCellView.Params();

            int code = 0;
            ScoreModeInfoSon data = null;
            if (GameStorage.ScoreModeStorage.NotExpiredSeasons.Count > 0)
            {
                code = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
                data = GameStorage.ScoreModeStorage.GetScoreModeInfo(code);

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

                            var lastRankingData =
                                GameStorage.ScoreModeStorage.GetSeasonScoreRankData(GameStorage.ScoreModeStorage
                                    .LastExpiredSeason.Code);

                            if (!GameStorage.ScoreModeStorage.CheckSeasonReward(GameStorage.ScoreModeStorage
                                    .LastExpiredSeason.Code) && (lastRankingData != null && lastRankingData.rank != -1))
                            {
                                param.viewState = SeasonInfoCellView.ViewState.Reward;
                            }
                        }
                        else if (SBTime.Instance.ServerTime > data.DT_StartAt &&
                                 SBTime.Instance.ServerTime < data.DT_AdjustEndAt)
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
                    else if (SBTime.Instance.ServerTime > data.DT_StartAt &&
                             SBTime.Instance.ServerTime < data.DT_AdjustEndAt)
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

                param.playPeriod = LocaleController.GetSystemLocale(401) + data.DT_StartAt.ToString("yyyy.MM.dd HH:mm") +
                                   " ~ " + data.DT_EndAt.ToString("yyyy.MM.dd HH:mm");
                param.adjustPeriod = LocaleController.GetSystemLocale(402) + data.DT_EndAt.ToString("yyyy.MM.dd HH:mm") +
                                     " ~ " + data.DT_AdjustEndAt.ToString("yyyy.MM.dd HH:mm");

                param.adjustText = LocaleController.GetSystemLocale(407);
                param.receiveText = LocaleController.GetSystemLocale(404);
                param.finishText = LocaleController.GetSystemLocale(406);
                param.infoText = LocaleController.GetSystemLocale(403);

            }
            else
            {
                param = null;
            }
            
            return param;
        }

        public void OnClickSeasonReward()
        {
            //Params param = this.paramBuffer as Params;

            var data = GameStorage.ScoreModeStorage.LastExpiredSeason;

            LoadingIndicator.Show();

            var networkManager = GameScene.Instance.NetworkManager;

            CodeDto dto = new CodeDto(data.Code);

            RequestDto<CodeDto> requestDto =
                new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
            networkManager.SeasonReward(requestDto, (response) =>
            {
                LoadingIndicator.Hide();
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    //this.Hide();
                    ViewController.OpenRewardPopup(response.data, () =>
                    {
                        //this.Show();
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
            RequestDto<CodeDto> requestDto =
                new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
            //this.Hide();
            networkManager.GetScoreRank100(requestDto, (response) =>
            {
                LoadingIndicator.Hide();
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    GameStorage.ScoreModeStorage.SeasonRank100 = response.data;

                    SeasonDetailPopup.Params p = new SeasonDetailPopup.Params();
                    p.scoreModeInfoCode = scoreModeInfo.Code;
                    p.data = scoreModeInfo;
                    //p.parentPopup = mainSceneView.gameObject;
                    p.seasonBackgroundTextureDownloadPath = seasonBackgroundTextureDownloadPath;
                    p.rewardBannerTextureDownloadPath = bannerTextureFilePath;                    

                    Popup.Load("Ingame/SeasonDetail/SeasonDetailPopup", p, (popup, result) =>
                    {
                        //this.Show();
                    });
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
            //this.RefreshSeasonInfo(currentInfoDataIndex);
            CommonProcessController.PlayButtonSound();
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
            //this.RefreshSeasonInfo(currentInfoDataIndex);
            CommonProcessController.PlayButtonSound();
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

        public void OnClickAllClearReward()
        {
            CommonProcessController.PlayButtonSound();
            //Params param = this.paramBuffer as Params;

            LoadingIndicator.Show();

            var networkManager = GameScene.Instance.NetworkManager;
            var param = GameStorage.ScoreModeStorage.NotExpiredSeasons[0].Code;
            CodeDto dto = new CodeDto(param);

            RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
            networkManager.AllClearReward(requestDto, (response) =>
            {
                LoadingIndicator.Hide();
                if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                {
                    //this.Hide();
                    ViewController.OpenRewardPopup(response.data, () =>
                    {
                        //this.Show();
                        GameStorage.ItemStorage.GetReward(response.data);
                    });

                    GameStorage.ScoreModeStorage.AddAllClearReward(param);
                    this.SetRewardButton(param);
                }
                else
                {

                }
            });
        }
    }
}
