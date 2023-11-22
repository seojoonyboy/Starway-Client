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

            CommonProcessController.PlayButtonSound();

            LoadingIndicator.Show();
            BlackNormalFade.FadeOut(() =>
            {
                SceneController.nextSceneSceneId = SceneController.Scene.RhythmInGameLoading;
                SceneController.OpenScene(SceneController.Scene.Orientation, () =>
                {
                    LoadingIndicator.Hide();
                });
            });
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
