using com.snowballs.SWHJ.presenter;
using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.type;
using UnityEngine;
using UnityEngine.SceneManagement;
using Assets.Scripts.Particle;
using DG.Tweening;
using com.snowballs.SWHJ.client.view;
using Unity.VisualScripting;

public class SceneController : MonoBehaviour
{
    public enum Scene
    {
        EntryScene = 0,
        Game = 1,
        Title = 2,
        Login = 3,
        Lobby = 4,
        ArtBook = 5,
        MyCard = 6,
        SelectCard = 7,
        Shop = 8,
        InGame = 9,

    }

    public Dictionary<int, Action<int, object>> Events { set; get; }

    public static com.snowballs.SWHJ.presenter.Scene SceneInstance { private set; get; }

    public static AsyncOperation SceneAsync { private set; get; }

    public delegate void OnOpenComplete();
    public static OnOpenComplete openCallback { private set; get; }

    public static Scene previousSceneId { private set; get; }

    public static Scene currentSceneSceneId { private set; get; }
    public void DoEvent<T>(T key, object go = null)
    {
        if (this.Events == null) return;

        // Action<int, object> action;
    }

    public static void OpenScene(Scene scene, OnOpenComplete callback = null)
    {
        DOTween.Kill("icon");
        DOTween.Kill("sceneChange");

        SceneController.openCallback = callback;

        CoroutineTaskManager.AddTask(LoadScene(scene));
    }

    public static void SetSceneInstance(com.snowballs.SWHJ.presenter.Scene scene)
    {
        SceneInstance = scene;
    }


    public static IEnumerator LoadScene(Scene scene)
    {
        yield return new WaitForSeconds(0.1f);
        // yield return null;
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(scene.ToString());

        /* do
         {
             yield return null;
         }
         while (!asyncLoad.isDone);*/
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

        if (GameScene.Instance != null)
        {
            GameScene.Instance.RefreshGameUI(scene);
            GameScene.Instance.RefreshAudio(scene);
            
            GoodsView.Instance.MailBox.SetActive(scene == Scene.Lobby);
            
            
            
            if (scene == Scene.Lobby)
            {
                GoodsView.Instance.PanelBgRect.sizeDelta = new Vector2(750, 83);
            }
            else
            {
                GoodsView.Instance.PanelBgRect.sizeDelta = new Vector2(620, 83);
            }
        }

        SBDebug.Log("Scene Changed");
        
        if(GameScene.Instance != null && GameScene.Instance.HeartAutoCharger != null)
            GameScene.Instance.HeartAutoCharger.CheckCondition();
        
        if(GameScene.Instance != null && GameScene.Instance.CloverAutoCharger != null)
            GameScene.Instance.CloverAutoCharger.CheckCondition();
        
        SceneController.currentSceneSceneId = scene;

        // 일단 씬 바뀌면 클리어하게끔 설정. 추후 확인해보고 수정 필요할수도.
        //TextureController.ClearTextures();

        if (openCallback != null)
            SceneController.openCallback();
    }
}
