using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using com.snowballs.SWHJ.client.view;
using SA.CrossPlatform.App;
using UnityEngine.SceneManagement;

#if UNITY_ANDROID
using UnityEngine.Android;
#elif UNITY_IOS
using UnityEngine.iOS;
using Unity.Advertisement.IosSupport;
#endif

//1. SelectServerScene (서버선택)
//2. EntryScene (디바이스 언어 체크, 접근 권한 체크, CI 보여주기)
//3. TitleScene (네트워크 체크, 서버점검 체크, 빌드 버전 체크, 데이터 체크, 데이터 다운로드)
//4. LobbyScene
namespace com.snowballs.SWHJ.presenter
{
    public class EntryScene : Scene
    {
        [SerializeField] private EntrySceneResolutionController resolutionController;
        
        public enum STATE
        {
            None,
            SelectServer,                   //서버 선택 (Live 빌드가 아닌 경우)
            ResizingCanvas,                 
            DeviceLanguageCheck,            //디바이스 언어 체크
            MobileAccessPermissionCheck,    //접근 권한 체크
            Done
        }

        private void Awake()
        {
#if SBDebug
#else
            Debug.unityLogger.logEnabled = false;
#endif
        }

        public void SelectServer(string accessUrl)
        {
            SBDebug.Log("<color=blue>SelectServer : " + accessUrl + "</color>");
            GameScene.Instance.NetworkManager.SetAccessInfoURL(accessUrl);
            PlayerPrefs.SetString("SelectServer", accessUrl);
        }

        // Start is called before the first frame update
        void Start()
        {
            this.mainSceneView.BindEvent(EntryView.EVENT.OnSelectServer, (evt, arg) =>
            {
                this.SelectServer((string)arg);
                
                this.SetState(STATE.ResizingCanvas);
                this.ResizingCanvas();
            });

            AssetPathController.Open();
#if UNITY_IOS
            this.CheckAppTrackingTransparency(() =>
            {
                SceneManager.LoadScene("Game", LoadSceneMode.Additive);

                StartCoroutine(LoadSceneWait());

                IEnumerator LoadSceneWait()
                {
                    yield return new WaitUntil(() => GameScene.Instance == null);

                    this.SetState(STATE.SelectServer);
                    this.WaitSelectServer();
                }
            });
#else
            SceneManager.LoadScene("Game", LoadSceneMode.Additive);

            StartCoroutine(LoadSceneWait());

            IEnumerator LoadSceneWait()
            {
                yield return new WaitUntil(() => GameScene.Instance == null);
                
                this.SetState(STATE.SelectServer);
                this.WaitSelectServer();
            }
#endif
        }


#if UNITY_IOS
        public Action AppTrackingTransparencyCallback;

        public void CheckAppTrackingTransparency(Action callback)
        {
            // check with iOS to see if the user has accepted or declined tracking
            ATTrackingStatusBinding.AuthorizationTrackingStatus status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();
            Version currentVersion = new Version(Device.systemVersion);
            Version ios14 = new Version("14.5");

            SBDebug.Log("status : " + status);
            SBDebug.Log("currentVersion : " + currentVersion.ToString());

            if (status == ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED && currentVersion >= ios14)
            {
                this.AppTrackingTransparencyCallback = callback;
                Debug.Log("Unity iOS Support: Requesting iOS App Tracking Transparency native dialog.");
                ATTrackingStatusBinding.RequestAuthorizationTracking(AuthorizationTrackingReceived);
            }
            else
            {
                callback();
            }
        }

        public void AuthorizationTrackingReceived(int status)
        {
            Debug.LogFormat("Tracking status received: {0}", status);
            if (this.AppTrackingTransparencyCallback != null)
            {
                this.AppTrackingTransparencyCallback.Invoke();
                this.AppTrackingTransparencyCallback = null;
            }
        }
#endif


        private void WaitSelectServer()
        {
#if ENABLE_SELECT_SERVER
            string selectServer = PlayerPrefs.GetString("SelectServer", String.Empty);

            if (string.IsNullOrEmpty(selectServer))
            {
                EntryView entryView = this.mainSceneView as EntryView;
                entryView.ActiveSelectServerModal();
            }
            else
            {
                this.SelectServer(selectServer);
                this.SetState(STATE.ResizingCanvas);
                this.ResizingCanvas();
            }
#else       //서버 선택 창이 뜨지 않고 NetworkManager에 있는 값으로 AccessUrl을 세팅합니다...
            this.SetState(STATE.ResizingCanvas);
            this.ResizingCanvas();
#endif
            TextAsset buildInfo = Resources.Load("BuildInfo") as TextAsset;
            if (buildInfo != null) SBDebug.Log("BuildInfo : " + buildInfo.text);
        }

        private void ResizingCanvas()
        {
            this.SetState(STATE.ResizingCanvas);
            
            resolutionController.Open(() =>
            {
                this.DeviceLanguageCheck();
            });
        }

        private void DeviceLanguageCheck()
        {
            this.SetState(STATE.DeviceLanguageCheck);

            CancellationToken token = new CancellationToken();
            this.WaitDeviceLanguageCheck(token);
        }

        private void MobileAccessPermission()
        {
            this.SetState(STATE.MobileAccessPermissionCheck);

            // 카메라 권한 필요없어서 수정. 나중에 필요한 권한 있으면 여기에 추가.
            //StartCoroutine(this.WaitPermission());
            SetStateDone();
        }

        private void SetStateDone()
        {
            this.SetState(STATE.Done);
            StartCoroutine(LoadTitleScene());
        }

        IEnumerator WaitPermission()
        {
            bool isPermissionFinished = false;
            UM_Permissions.Camera.RequestAccess((status) =>
            {
                Debug.Log("RequestAccess Callback : " + status.ToString());
                if (status == UM_AuthorizationStatus.Granted)
                {
                    Debug.Log("Camera Access Granted");
                }
                else
                {
                    Debug.Log("Camera Access Denied");
                }
                isPermissionFinished = true;
            });
            yield return new WaitUntil(() => isPermissionFinished);
            this.SetStateDone();
        }

        private async void WaitDeviceLanguageCheck(CancellationToken token)
        {
            //이전에 설정된 언어가 있는가?
            //없으면 디바이스 설정 언어 가져오기
            var systemLanguage = Application.systemLanguage;
            
            EntryView entryView = (EntryView)this.mainSceneView;
            entryView.UpdateLoadingText(
                string.Format(
                    "systemLanguage : {0}", 
                    systemLanguage
                )
            );
            
            var task = Task.Run(() =>
            {
                Thread.Sleep(1000);
            }, token);

            await task;

            this.MobileAccessPermission();
        }

        private IEnumerator LoadTitleScene()
        {
            EntryView entryView = (EntryView)this.mainSceneView;
            entryView.UpdateLoadingText(string.Format("Loading Title Scene"));
        
            yield return new WaitForSeconds(1.0f);
            
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Title");
            while (! asyncLoad.isDone) {
                yield return null;
            }
        }
    }
}