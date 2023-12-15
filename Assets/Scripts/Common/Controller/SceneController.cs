using System;

using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;

using DG.Tweening;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.View;
using Snowballs.Client.Scene;
using Unity.VisualScripting;
using Wappen.Editor;

public class SceneController : MonoBehaviour
{
    public enum Scene
    {
        EntryScene = 0,
        Game = 1,
        Title = 2,
        Login = 3,
        SelectLobby = 4,
        RhythmLobby = 5,
        PuzzleLobby = 6,
        ArtBook = 7,
        MyCard = 8,
        SelectCard = 9,
        Shop = 10,
        InGame = 11,

        // 이름 정리 추후예정.
        RhythmInGameLoading = 13,  // RhythmInGameLoading 
        RhythmInGame = 14,             // RhythmInGame
        RhythmResult = 15,       // RhythmGameResult

        Orientation = 16,
    }

    public Dictionary<int, Action<int, object>> Events { set; get; }

    public static Snowballs.Client.Scene.Scene SceneInstance { private set; get; }

    public static AsyncOperation SceneAsync { private set; get; }

    public delegate void OnOpenComplete();
    public static OnOpenComplete openCallback { private set; get; }

    public static Scene previousSceneId { private set; get; }

    public static Scene currentSceneSceneId { private set; get; }

    public static Scene nextSceneSceneId;

    public void DoEvent<T>(T key, object go = null)
    {
        if (this.Events == null) return;

        // Action<int, object> action;
    }

    public static void OpenScene(Scene scene, OnOpenComplete callback = null)
    {
        SceneController.openCallback = callback;

        CoroutineTaskManager.AddTask(PreRequstAPI(scene));
    }

    public static void SetSceneInstance(Snowballs.Client.Scene.Scene scene)
    {
        SceneInstance = scene;
    }

    public static IEnumerator PreRequstAPI(Scene scene)
    {
        switch(scene)
        {
            case Scene.SelectLobby:

                CommonProcessController.UpdateDailyWeeklyMissionInfo(() =>
                {
                    CoroutineTaskManager.AddTask(CommonProcessController.UpdateEventMissionInfo(() =>
                    {
                        CommonProcessController.GetPreloadTextures(scene, () =>
                        {
                            CoroutineTaskManager.AddTask(LoadScene(scene));
                        });
                    }));
                });
               break;

            default:
                CoroutineTaskManager.AddTask(LoadScene(scene));
                break;
        }

        yield return null;
    }



    public static IEnumerator LoadScene(Scene scene)
    {
        yield return new WaitForSeconds(0.1f);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(scene.ToString());

        if (scene != Scene.Orientation)
            SceneController.previousSceneId = SceneController.currentSceneSceneId;

        asyncLoad.allowSceneActivation = false;

        while (!asyncLoad.isDone)
        {
            if (asyncLoad.progress >= 0.9f)
            {
                yield return null;

                asyncLoad.allowSceneActivation = true;
            }

            yield return null;
        }

        //SceneController.ChangeOrientation(scene);


        if (GameScene.Instance != null)
        {
            GameScene.Instance.RefreshGameUI(scene);
            GameScene.Instance.RefreshAudio(scene);

            GoodsView.Instance.MailBox.SetActive(scene == Scene.SelectLobby);
        }

        SBDebug.Log("Scene Changed");
        if (scene != Scene.Orientation && scene != Scene.RhythmInGame)
        {
            if (GameScene.Instance != null && GameScene.Instance.HeartAutoCharger != null)
            GameScene.Instance.HeartAutoCharger.CheckCondition();

            if (GameScene.Instance != null && GameScene.Instance.CloverAutoCharger != null)
            GameScene.Instance.CloverAutoCharger.CheckCondition();

            if (GameScene.Instance != null && GameScene.Instance.RhythmTicketAutoCharger != null)
                GameScene.Instance.RhythmTicketAutoCharger.CheckCondition();
        }

        if (scene != Scene.Orientation)
            SceneController.currentSceneSceneId = scene;

        if (openCallback != null)
            SceneController.openCallback();
        
        BroadcastTunnel<string, Scene>
            .Notify("Snowballs.Client.SceneChanged", SceneController.currentSceneSceneId);
        
        ChangeTopView(scene);

        if (scene != Scene.SelectLobby) { GoodsEffects.instance.StopGoodsEffect(); }
    }

    private static void ChangeTopView(Scene scene)
    {
        switch (scene)
        {
            case Scene.EntryScene:
            case Scene.Game:    
            case Scene.Title:
            case Scene.Login:
            case Scene.ArtBook:
            case Scene.InGame:
            case Scene.RhythmInGameLoading:
            case Scene.RhythmInGame:
            case Scene.RhythmResult:
                GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);
                GoodsView.Instance.PanelBgRect.sizeDelta = new Vector2(620, 83);
                GoodsView.Instance.HidePlusIcon();
                GameScene.Instance.AudioController.ClosePreviewBGM();
                break;
            
            case Scene.MyCard:
                //카드 선택
                if (((MyCardScene)SceneController.SceneInstance).IsTopGoodsViewOn())
                {
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.GoldDial);
                }
                else
                {
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);
                }
                GoodsView.Instance.PanelBgRect.sizeDelta = new Vector2(650, 83);
                GameScene.Instance.AudioController.ClosePreviewBGM();
                break;

            case Scene.SelectCard:

                if (((SelectCardScene)SceneController.SceneInstance).IsEventPage())
                {
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.EventTicketDiaMileage);
                }
                else
                {
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.NormalTicketDiaMileage);
                }
                
                GoodsView.Instance.PanelBgRect.sizeDelta = new Vector2(650, 83);
                GameScene.Instance.AudioController.ClosePreviewBGM();
                break;
            
            case Scene.SelectLobby:
                GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.GoldDial, true);
                GoodsView.Instance.PanelBgRect.sizeDelta = new Vector2(780, 83);
                GoodsView.Instance.ShowPlusIcon();
                GameScene.Instance.AudioController.ClosePreviewBGM();
                break;
            case Scene.Shop:
                ShopScene shopScene = SceneInstance as ShopScene;
                var toggleType = shopScene.GetCurrentToggleType();
                if (toggleType == ShopView.ToggleType.Mileage)
                {
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.HeartGoldMileage);
                }
                else
                {
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.HeartGoldDia);
                }
                GoodsView.Instance.PanelBgRect.sizeDelta = new Vector2(650, 83);
                GoodsView.Instance.ShowPlusIcon();
                GameScene.Instance.AudioController.ClosePreviewBGM();
                break;
            case Scene.PuzzleLobby:
                if(PuzzleLobbyView.instance.isScoeMode)
                {
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.CloverGoldDia, true);
                }
                else
                {
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.HeartGoldDia, true);
                }                
                GoodsView.Instance.PanelBgRect.sizeDelta = new Vector2(780, 83);
                GoodsView.Instance.ShowPlusIcon();
                GameScene.Instance.AudioController.ClosePreviewBGM();
                break;
            case Scene.RhythmLobby:
                GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.RhythmTicketGoldDia, true);
                GoodsView.Instance.PanelBgRect.sizeDelta = new Vector2(780, 83);
                GoodsView.Instance.ShowPlusIcon();
                break;
        }
    }

    private static void ChangeOrientation(Scene scene)
    {
        switch (scene)
        {
            case Scene.RhythmInGameLoading:
            case Scene.RhythmInGame:
            case Scene.RhythmResult:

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


                break;
        }
    }

    public static bool IsLandScapeScene()
    {
        if(currentSceneSceneId == Scene.RhythmInGameLoading || currentSceneSceneId == Scene.RhythmInGame || currentSceneSceneId == Scene.RhythmResult)
        {
            return true;
        }

        return false;
    }

    public static void RefreshTopView()
    {
        ChangeTopView(SceneController.currentSceneSceneId);
    }
}
