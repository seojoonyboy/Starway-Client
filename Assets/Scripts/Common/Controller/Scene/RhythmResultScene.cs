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
        }


        private void RemoveMainViewEvents()
        {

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
                    break;

                case STATE.Main:     
                    break;

            }
        }
        private void OnMainBack(GameObject go)
        {
            LoadingIndicator.Show();
            SceneController.nextSceneSceneId = SceneController.Scene.RhythmLobby;
            SceneController.OpenScene(SceneController.Scene.Orientation, () =>
            {
                LoadingIndicator.Hide();
            });
        }


        protected override void OnClose()
        {
            this.RemoveMainViewEvents();
        }
    }
}
