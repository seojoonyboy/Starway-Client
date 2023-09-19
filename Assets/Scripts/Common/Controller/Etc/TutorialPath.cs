public static class TutorialPath
{
    public static readonly string LOBBY_SCENE_CANVAS = "/LobbyScene/LobbyResizedCanvas";
    public static readonly string LOBBY_VIEW_CANVAS = LOBBY_SCENE_CANVAS + "/RootCanvas/LobbyViewCanvas";
    public static readonly string LOBBY_VIEW_PROFILE_FRAME = LOBBY_VIEW_CANVAS + "/UPPER/Profile/Profile/Frame";
    public static readonly string LOBBY_VIEW_PROFILE_MAIN_IMAGE = LOBBY_VIEW_CANVAS + "/UPPER/Profile/Profile/MainImage";

    public static readonly string GAME_SCENE_CANVAS = "/Game/GameSceneCanvas";
    public static readonly string GAME_SCENE_POPUP_CANVAS = "/Game/PopupRootCanvas";
    public static readonly string GAME_SCENE_UIEFFECT = GAME_SCENE_CANVAS + "/RootCanvas/UIEffect";
    // public static readonly string GAME_SCENE_GOODS_PARENT = GAME_SCENE_CANVAS + "/RootCanvas/W"

    public static string GetPath(string sceneName, string keyName)
    {
        switch (sceneName)
        {
            case "Lobby":
                return GetLobbySceneGameObjectPath(keyName);
        }

        return string.Empty;
    }

    private static string GetLobbySceneGameObjectPath(string keyName)
    {
        switch (keyName)
        {
            case "Lobby":
                return LOBBY_VIEW_CANVAS;
            
            case "Profile":
                return LOBBY_VIEW_PROFILE_FRAME;
        }
        return string.Empty;
    }
}