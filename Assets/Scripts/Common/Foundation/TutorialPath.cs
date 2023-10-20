namespace Snowballs.Client.Etc.Tutorial
{
    public static class TutorialPath
    {
        public static readonly string LOBBY_SCENE_CANVAS = "/LobbyScene/LobbyResizedCanvas";
        public static readonly string LOBBY_VIEW_CANVAS = LOBBY_SCENE_CANVAS + "/RootCanvas/LobbyViewCanvas";
        public static readonly string LOBBY_VIEW_PROFILE_FRAME = LOBBY_VIEW_CANVAS + "/UPPER/Profile/Profile/Frame";
        public static readonly string LOBBY_VIEW_PROFILE_MAIN_IMAGE = LOBBY_VIEW_CANVAS + "/UPPER/Profile/Profile/MainImage";

        public static readonly string GAME_SCENE_CANVAS = "/Game/GameSceneCanvas";
        public static readonly string GAME_SCENE_POPUP_CANVAS = "/Game/PopupRootCanvas";
        public static readonly string GAME_SCENE_UIEFFECT = GAME_SCENE_CANVAS + "/RootCanvas/UIEffect";

        public static readonly string PUZZLE_LOBBY_CANVAS = "/LobbyScene/LobbyResizedCanvas";
        public static readonly string PUZZLE_LOBBY_VIEW_CANVAS = PUZZLE_LOBBY_CANVAS + "/RootCanvas/LobbyViewCanvas";

        public static readonly string ARTBOOK_SCENE_CANVAS = "/ArtBookScene/SampleResizedCanvas";
        public static readonly string ARTBOOK_VIEW_CANVAS = ARTBOOK_SCENE_CANVAS + "/RootCanvas/WideStrechedCanvas";

        public static readonly string MYCARD_SCENE_CANVAS = "/MyCardScene/SampleResizedCanvas";
        public static readonly string MYCARD_VIEW_CANVAS = MYCARD_SCENE_CANVAS + "/RootCanvas/WideStrechedCanvas";

        public static readonly string RHYTHMLOBBY_SCENE_CANVAS = "/LobbyScene/LobbyResizedCanvas";
        public static readonly string RHYTHMLOBBY_VIEW_CANVAS = RHYTHMLOBBY_SCENE_CANVAS + "/RootCanvas/LobbyViewCanvas";
    }
}