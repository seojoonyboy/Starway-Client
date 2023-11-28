using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Snowballs.Client.View;
using UnityEngine.SceneManagement;

using Snowballs.Client.Scene;
using Wappen.Editor;

//1. SelectServerScene (서버선택)
//2. EntryScene (디바이스 언어 체크, 접근 권한 체크, CI 보여주기)
//3. TitleScene (네트워크 체크, 서버점검 체크, 빌드 버전 체크, 데이터 체크, 데이터 다운로드)
//4. LobbyScene
namespace Snowballs.Client.Scene
{
    public class OrientationScene : Scene
    {
        [SerializeField] private ResolutionControllerBase resolutionController;
        
        public enum STATE
        {
            None,
            ResizingCanvas,
            Done
        }

        private void Awake()
        {

        }

      

        // Start is called before the first frame update
        void Start()
        {
            this.SetState(STATE.ResizingCanvas);
            this.ResizingCanvas();
        }


        private void ResizingCanvas()
        {
            this.SetState(STATE.ResizingCanvas);
            
            resolutionController.Open(() =>
            {
                StartCoroutine(WaitSeconds());
            });
        }

        private void SetStateDone()
        {
            this.SetState(STATE.Done);
            StartCoroutine(LoadNextScene());
        }

        private void ChangeOrientation(SceneController.Scene scene)
        {
            switch (scene)
            {
                case SceneController.Scene.RhythmInGameLoading:
                case SceneController.Scene.RhythmInGame:
                case SceneController.Scene.RhythmResult:
      
#if UNITY_EDITOR
                    GameViewUtils.ChangeGameViewLandscape();
#endif
                    // Screen.orientation = ScreenOrientation.LandscapeLeft;

                    Screen.autorotateToLandscapeLeft = true;
                    Screen.autorotateToLandscapeRight = true;
                    Screen.autorotateToPortrait = false;
                    Screen.autorotateToPortraitUpsideDown = false;

                    UnityEngine.Screen.orientation = ScreenOrientation.LandscapeLeft;
                    UnityEngine.Screen.orientation = ScreenOrientation.AutoRotation;

                //    if (scene == SceneController.Scene.RhythmResult)
                //    {
                        GameScene.Instance.RefreshPopupResolutionController(false);
               //     }

                    break;

                case SceneController.Scene.Orientation:
                    break;

                default:
#if UNITY_EDITOR
                    GameViewUtils.ChangeGameViewPortrait();
#endif
                    Screen.autorotateToLandscapeLeft = false;
                    Screen.autorotateToLandscapeRight = false;
                    Screen.autorotateToPortrait = true;
                    Screen.autorotateToPortraitUpsideDown = false;

                    Screen.orientation = ScreenOrientation.Portrait;
                    UnityEngine.Screen.orientation = ScreenOrientation.AutoRotation;

                //    if (scene == SceneController.Scene.RhythmResult)
                //    {
                        GameScene.Instance.RefreshPopupResolutionController(true);
                //    }

                    break;
            }

            this.SetStateDone();

        }
        private IEnumerator WaitSeconds()
        {
            LoadingIndicator.Show();

            yield return new WaitForSeconds(0.65f);

            ChangeOrientation(SceneController.nextSceneSceneId);
        }


        private IEnumerator LoadNextScene()
        {
            yield return new WaitForSeconds(0.65f);

            SceneController.OpenScene(SceneController.nextSceneSceneId, () => { });      
        }
    }
}