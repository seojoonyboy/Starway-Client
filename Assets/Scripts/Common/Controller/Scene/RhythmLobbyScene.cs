using com.snowballs.SWHJ.client.model;
using Snowballs.Client.view;
using com.snowballs.SWHJ.Foundation;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Client.view;
using Snowballs.Sheets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RhythmLobbyScene : Scene
{

    [SerializeField] private RhythmLobbyResolutionController resolutionController;

    [SerializeField] private RoundPortraitView portraitView;

    [SerializeField] private RawImage lobbyBackground;

    public static RhythmLobbyScene instance = null;

    public static bool lobbySceneGoldEffect = false;

    public enum STATE
    {
        None = 0,
        ResizingCanvas = 1,             //runtime ĵ���� �ػ� ����
        ResizingCanvasFinished = 2,     //�ػ� ���� �Ϸ�
        UpdatePlayerInfo = 3,           //�÷��̾� ���� ������Ʈ        
        CheckStageModeChangeEvent = 4,
        DateCheck = 5,                  //��¥�� �ٲ������ Ȯ��
        UpdateStageButton = 6,
        CheckTutorialVideo = 7,         //Ʃ�丮�� ���� üũ
        Done = 8,                      //��� ó�� �Ϸ�
    }

    void Awake()
    {
        instance = this;
        this.lobbyBackground.texture = Resources.Load<Texture2D>("NewUI_StarWay/06.LobbyUI/default_bg");

        SceneController.SetSceneInstance(this);

        this.StateChange(STATE.ResizingCanvas);
        Application.targetFrameRate = 60;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void StateChange(STATE to)
    {
        this.SetState(to);
        LobbyView lobbyView = (LobbyView)this.mainSceneView;
        switch (to)
        {
            case STATE.ResizingCanvas:
                //lobbyView.HideUI();

                GameScene.Instance.LockBackButton();
                resolutionController.Open((() =>
                {
                    this.StateChange(STATE.ResizingCanvasFinished);
                }));
                break;

            case STATE.ResizingCanvasFinished:
                this.StateChange(STATE.UpdatePlayerInfo);
                break;

            case STATE.UpdatePlayerInfo:
                lobbyView.Refresh();
                this.ProfileInit();
                //this.SetSideMenus();

                GameStorage.ScoreModeStorage.InitImageSetDataDict();
                break;

            case STATE.CheckStageModeChangeEvent:
                //this.PeekStageModeChangeEvents();
                break;

            case STATE.DateCheck:
                this.StateChange(STATE.UpdateStageButton);
                break;

            case STATE.UpdateStageButton:
                //this.InitStartButton(lobbyView);

                break;

            case STATE.CheckTutorialVideo:
                //this.CheckTutorialVideo();
                break;

            case STATE.Done:
                LoadingIndicator.Hide();

                if (!this.IsLocalPushAvailable())
                {
                    GameScene.Instance.HeartAutoCharger.CancelAllNotifications();
                }

                //lobbyView.ShowUI();

                if (SceneController.previousSceneId == SceneController.Scene.Login)
                {
                    CommonProcessController.PlayVoice(AudioController.VoiceBundle.FirstLobby);
                }

                PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

                GameScene.Instance.UnLockBackButton();


                lobbySceneGoldEffect = SceneController.previousSceneId == SceneController.Scene.InGame ? false : true;
                //GoodsView ����
                this.ResourceChanged();

                GameScene.Instance.GoodsView.gameObject.SetActive(true);

                if (GameStorage.PlayerStorage.StageClearHeartCount > 0)
                    StartCoroutine(ShowHeartIngameGainEffect());

                if (GameStorage.PlayerStorage.StageClearGoldCount > 0)
                {
                    StartCoroutine(ShowCoinEffect());
                }

                
                GameScene.Instance.HeartAutoCharger.CheckCondition();
                GameScene.Instance.CloverAutoCharger.CheckCondition();

                if (SceneController.previousSceneId == SceneController.Scene.InGame)
                {
                    if (InGameController.isScoreModeSelected)
                    {
                        lobbyView.OnScoreModeBtn();
                    }
                }
                lobbySceneGoldEffect = true;
                break;
        }
    }


    private bool IsLocalPushAvailable()
    {
        try
        {
            int pushOnOffConfigCode = 12;
            return SBDataSheet.Instance.GameConfig[pushOnOffConfigCode].booleanValue;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    // ������ ���� �ʱ�ȭ
    private void ProfileInit()
    {
        GameStorage.Instance.OpenSubStorage(new ProfileStorage());
        GameStorage.Instance.OpenSubStorage(new ProfileSonStorage());
        GameStorage.Instance.OpenSubStorage(new IDCardInfoStorage());

        RoundPortraitView.Params portraitViewParams = new RoundPortraitView.Params();

        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
        ProfileSonStorage profileStorage = GameStorage.Instance.GetStorage<ProfileSonStorage>();

        int equipedProfile = playerStorage.EquipedProfile;

        LobbyView lobbyView = this.mainSceneView as LobbyView;
        portraitViewParams.onClickCallback = () =>
        {
            lobbyView.OnProfileBtn();
        };

        if (equipedProfile != 0)
        {
            var profileImagePath = profileStorage.GetProfileImagePath(equipedProfile);
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, String.Empty, profileImagePath);
            TextureController.GetTexture(downloadPath, true, (boolRes, texture) =>
            {
                portraitViewParams.mainImage = texture;
                portraitView.Refresh(portraitViewParams);
            });
        }
        else
        {
            portraitViewParams.mainImage = null;
            portraitView.Refresh(portraitViewParams);
        }

    }

    private void ResourceChanged(bool isReload = true)
    {
        GameScene.Instance.RefreshGoodsView();
    }


    //��Ʈ ȹ�� ����Ʈ
    IEnumerator ShowHeartIngameGainEffect()
    {
        yield return new WaitForSeconds(1.0f);
        while (true)
        {
            if (!PopupRoot.Instance.IsPopupExist()) { break; }
            yield return new WaitForSeconds(0.2f);
        }

        int amount = GameStorage.PlayerStorage.StageClearHeartCount;
        if (amount <= 0) yield break;

        string countString = string.Format("+{0}", amount);

        // GameScene.Instance.GoodsView.ShowGetHeart(countString);

        Transform from = GameScene.Instance.GoodsView.NormalButtonPos;
        Transform to = GameScene.Instance.GoodsView.HeartIconPos;

        SBDebug.Log("QQQ 01 PlayerStorage.Heart : " + GameStorage.PlayerStorage.Heart);
        GoodsEffects goodsEffects = GameScene.Instance.GoodsEffects;

        goodsEffects.GoodsAnimate(
            1,
            TailEffectType.Heart,
            2.0f,
            from.position,
            to.position,
            () =>
            {
                GameStorage.PlayerStorage.StageClearHeartCount = 0;
            });
    }

    // ��� ȹ�� ����Ʈ
    IEnumerator ShowCoinEffect()
    {
        yield return new WaitForSeconds(1.0f);
        while (true)
        {
            if (!PopupRoot.Instance.IsPopupExist()) { break; }
            yield return new WaitForSeconds(0.2f);
        }
        string countString = string.Format("+{0}", GameStorage.PlayerStorage.StageClearGoldCount.ConvertCommaString());

        GameScene.Instance.GoodsView.ShowGetGold(countString);

        int count = GameStorage.PlayerStorage.StageClearGoldCount / 100;

        if (GameStorage.PlayerStorage.StageClearGoldCount < 1000 && GameStorage.PlayerStorage.StageClearGoldCount > 0)
        {
            count = 5;
        }
        else if (GameStorage.PlayerStorage.StageClearGoldCount < 10000 && GameStorage.PlayerStorage.StageClearGoldCount > 1000)
        {
            count = 10;
        }

        GameScene.Instance.GoodsEffects.GoodsAnimate(
            count,
            TailEffectType.Gold,
            2.0f,
            GameScene.Instance.GoodsView.NormalButtonPos.position,
            GameScene.Instance.GoodsView.GoldIconPos,
             () =>
             {
                 GameStorage.PlayerStorage.StageClearGoldCount = 0;
             }
        );
        GameStorage.PlayerStorage.StageClearGoldCount = 0;
    }
}
