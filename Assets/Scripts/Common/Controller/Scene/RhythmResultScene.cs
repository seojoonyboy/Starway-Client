using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;
using EnhancedUI;

using Snowballs.Util;

using Snowballs.Sheets;
using Snowballs.Network.Dto;
using Snowballs.Sheets.Data;

using Snowballs.Client.Type;
using Snowballs.Client.View;
using Snowballs.Client.Foundation;
using Snowballs.Client.Model;
using Snowballs.Client.Controller;
using Artistar.Rhythm.Core;

namespace Snowballs.Client.Scene
{
    public class RhythmResultScene : Scene
    {
        [SerializeField] private ResolutionControllerLandScapeBase resolutionController;

        RhythmResultView rhythmResultView;
        
        STATE previousState;

        public enum STATE
        {
            None = 0,
            ResizingCanvas = 1,  //runtime 캔버스 해상도 대응
            ResizingCanvasFinished = 2,


            Main = 3,

        }

      
        private void Awake()
        {
            this.rhythmResultView = (RhythmResultView)this.mainSceneView;

            SceneController.SetSceneInstance(this);

            this.StateChange(STATE.ResizingCanvas);

            Application.targetFrameRate = 60;

           
        }

        private void Start()
        {
            this.BindMainViewEvents();
        }

        private void BindMainViewEvents()
        {
            this.rhythmResultView.BindEvent(RhythmResultView.EVENT.Back, (evt, arg) => { this.OnMainBack((GameObject)arg); });
            this.rhythmResultView.BindEvent(RhythmResultView.EVENT.Retry, (evt, arg) => { this.OnRetry((GameObject)arg); });
            this.rhythmResultView.BindEvent(RhythmResultView.EVENT.RhythmLobby, (evt, arg) => { this.OnRhythmLobby((GameObject)arg); });
        }


        private void RemoveMainViewEvents()
        {
            this.rhythmResultView.RemoveEvent(RhythmResultView.EVENT.Back);
            this.rhythmResultView.RemoveEvent(RhythmResultView.EVENT.Retry);
            this.rhythmResultView.RemoveEvent(RhythmResultView.EVENT.RhythmLobby);
        }

        protected override void OnBack()
        {
            switch ((STATE)this.State)
            {
                case STATE.Main:

                    LoadingIndicator.Show();
                    SceneController.nextSceneSceneId = SceneController.Scene.RhythmLobby;
                    SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                    {
                        LoadingIndicator.Hide();
                    });
                    break;

            }
        }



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

                    if (GameScene.Instance != null)
                    {
                        GameScene.Instance.RefreshMenuUI(false);
                    }

                    break;

                case STATE.ResizingCanvasFinished:

                    this.rhythmResultView.SetTitleText(this.GetTitle());
                    this.rhythmResultView.SetTitleTransform();
                    this.StateChange(STATE.Main);

                    BlackNormalFade.FadeIn(() =>
                    {

                    });

                    break;

                case STATE.Main:

                    SetMain();

                    break;

            }
        }

        private string GetTitle()
        {
            var song = SBDataSheet.Instance.RhythmSongList[GameStorage.RhythmGameStorage.StartStageInfo.musicCode];

            if(song == null)
            {
                return "";
            }

            return LocaleController.GetLocale(song.GetRhythmSongLocaleByRhythmSongLocale());
        }


        private void SetMain()
        {
            this.rhythmResultView.ScoreView.Refresh(this.GetScoreViewParam());
            this.rhythmResultView.JudgmentView.Refresh(this.GetJudgmentViewParam());
        }

        private void OnMainBack(GameObject go)
        {
            if (!this.rhythmResultView.ScoreView.IsComplete)
                return;

            CommonProcessController.PlayButtonSound();

            LoadingIndicator.Show();
            BlackNormalFade.FadeOut(() =>
            {
                SceneController.nextSceneSceneId = SceneController.Scene.RhythmLobby;
                SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                {
                    LoadingIndicator.Hide();
                });
            });
        }


        private void OnRetry(GameObject go)
        {
            if (!this.rhythmResultView.ScoreView.IsComplete)
                return;

            if (InGameLoadingScene.IsTestPlay)
            {
                BlackNormalFade.FadeOut(() =>
                {
                    SceneController.nextSceneSceneId = SceneController.Scene.RhythmInGameLoading;
                    SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                    {
                        LoadingIndicator.Hide();
                    });
                });
            }
            else
            {
                CommonProcessController.PlayButtonSound();

                var data = SBDataSheet.Instance.RhythmHPInfo[1];

                RhythmRetryConfirmPopup.Params param = new RhythmRetryConfirmPopup.Params();

                param.dummyHeaderText = LocaleController.GetSystemLocale(40522);
                param.dummyContext = string.Format(LocaleController.GetSystemLocale(40523), data.RhythmRestartItemCnt);

                param.dummyYesBtnContext = LocaleController.GetSystemLocale(40522);
                param.dummyNoBtnContext = LocaleController.GetSystemLocale(40527);

                param.needTitle = LocaleController.GetSystemLocale(40524);
                param.needValue = data.RhythmRestartItemCnt.ToString();

                param.haveTitle = LocaleController.GetSystemLocale(40525);
                param.haveValue = GameStorage.PlayerStorage.RhythmTicket.ToString();

                param.isRetryAvaliable = GameStorage.PlayerStorage.RhythmTicket >= data.RhythmRestartItemCnt;

                Popup.Load("RhythmRetryConfirmPopup", param, (popup, result) =>
                {
                    if (result.isOnOk)
                    {
                        var networkManager = GameScene.Instance.NetworkManager;

                        RhythmStartDto dto = new RhythmStartDto(
                            GameStorage.RhythmGameStorage.StartStageInfo.musicCode,
                            (int)GameStorage.RhythmGameStorage.StartStageInfo.difficulty,
                            false,
                            (int)GameStorage.PlayerStorage.RhythmTicket,
                            GameStorage.RhythmNoteSpeed);

                        RequestDto<RhythmStartDto> requestDto = new RequestDto<RhythmStartDto>(0, dto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);

                        LoadingIndicator.Show();

                        networkManager.RhythmStart(requestDto, (response) =>
                        {
                            if (response != null && (ResponseCode)response.code == ResponseCode.OK)
                            {
                                GameStorage.PlayerStorage.UpdateItem(response.data.item.items);

                                TextureController.ClearTextures();
                                Resources.UnloadUnusedAssets();
                                GC.Collect();

                                GameStorage.RhythmGameStorage.StartStageInfo.rhythmStartNo = response.data.rhythmStartNo;

                                BlackNormalFade.FadeOut(() =>
                                {
                                    SceneController.nextSceneSceneId = SceneController.Scene.RhythmInGameLoading;
                                    SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                                    {
                                        LoadingIndicator.Hide();
                                    });
                                });
                            }
                            else
                            {
                                LoadingIndicator.Hide();
                            // 실패.
                        }
                        });
                    }
                    else
                    {

                    }
                });
            }
        }


        private void OnRhythmLobby(GameObject go)
        {
            if (!this.rhythmResultView.ScoreView.IsComplete)
                return;

            CommonProcessController.PlayButtonSound();

            LoadingIndicator.Show();
            BlackNormalFade.FadeOut(() =>
            {
                SceneController.nextSceneSceneId = SceneController.Scene.RhythmLobby;
                SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                {
                    LoadingIndicator.Hide();
                });
            });
        }

        protected override void OnClose()
        {
            this.RemoveMainViewEvents();
        }


        RhythmResultScoreView.Param GetScoreViewParam()
        {
            RhythmResultScoreView.Param param = new RhythmResultScoreView.Param();

            param.grade = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.grade;
            param.score = Convert.ToInt32(Math.Truncate(GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.totalScore));
            param.isNew = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.isNewRecord;

            return param;
        }

        RhythmResultJudgmentView.Param GetJudgmentViewParam()
        {
            RhythmResultJudgmentView.Param param = new RhythmResultJudgmentView.Param();


            param.perfectTitle = LocaleController.GetSystemLocale(40670);
            param.greatTitle = LocaleController.GetSystemLocale(40671);
            param.goodTitle = LocaleController.GetSystemLocale(40672);
            param.badTitle = LocaleController.GetSystemLocale(40673);
            param.missTitle = LocaleController.GetSystemLocale(40674);
            param.maxComboTitle = LocaleController.GetSystemLocale(40675);

            param.retryTitle = LocaleController.GetSystemLocale(40676);
            param.lobbyTitle = LocaleController.GetSystemLocale(40677);

            param.perfect = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.perfectCount.ConvertCommaString();
            param.great = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.greatCount.ConvertCommaString();
            param.good = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.goodCount.ConvertCommaString();
            param.bad = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.badCount.ConvertCommaString();
            param.miss = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.missCount.ConvertCommaString();

            param.maxCombo = GameStorage.RhythmGameStorage.RhythmGameResultData.resultData.maxComboCount.ConvertCommaString();

            return param;
        }
    }
}
