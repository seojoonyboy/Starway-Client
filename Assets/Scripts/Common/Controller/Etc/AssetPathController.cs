using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using Control = AssetPathController;

public static class AssetPathController
{
    const int STRING_BUILDER_CAPACITY = 512;
    public static bool IsOpened { private set; get; }

    public static void Open()
    {
        Control.Close();
        Control.IsOpened = true;

        Control.InitBaseFolders();
    }

    private static void InitBaseFolders()
    {
        if (!Directory.Exists(Control.PATH_ASSETDATA_FOLDER.ToString()))
        {
            Directory.CreateDirectory(Control.PATH_ASSETDATA_FOLDER.ToString());
        }

        if(!Directory.Exists(Control.PATH_FOLDER_DOCUMENT.ToString()))
        {
            Directory.CreateDirectory(Control.PATH_FOLDER_DOCUMENT.ToString());
        }

        if (!Directory.Exists(Control.PATH_FOLDER_IMAGE.ToString()))
        {
            Directory.CreateDirectory(Control.PATH_FOLDER_IMAGE.ToString());
        }

        if (!Directory.Exists(Control.PATH_FOLDER_TITLE_IMAGE.ToString()))
        {
            Directory.CreateDirectory(Control.PATH_FOLDER_TITLE_IMAGE.ToString());
        }

        if (!Directory.Exists(Control.PATH_FOLDER_ASSETS.ToString()))
        {
            Directory.CreateDirectory(Control.PATH_FOLDER_ASSETS.ToString());
        }
#if !BUILTIN_RESOURCE
        if (!Directory.Exists(Control.PATH_FOLDER_ASSET_GRADES.ToString()))
        {
            Directory.CreateDirectory(Control.PATH_FOLDER_ASSET_GRADES.ToString());
        }

        if (!Directory.Exists(Control.PATH_FOLDER_ASSET_BACKBOARDS.ToString()))
        {
            Directory.CreateDirectory(Control.PATH_FOLDER_ASSET_BACKBOARDS.ToString());
        }

        if (!Directory.Exists(Control.PATH_FOLDER_ASSET_BACKGROUNDS.ToString()))
        {
            Directory.CreateDirectory(Control.PATH_FOLDER_ASSET_BACKGROUNDS.ToString());
        }

        if (!Directory.Exists(Control.PATH_FOLDER_ASSET_FRAMES_PARTS.ToString()))
        {
            Directory.CreateDirectory(Control.PATH_FOLDER_ASSET_FRAMES_PARTS.ToString());
        }
#endif
        if (!Directory.Exists(Control.PATH_FOLDER_TMP.ToString()))
        {
            Directory.CreateDirectory(Control.PATH_FOLDER_TMP.ToString());
        }

        if (!Directory.Exists(Control.PATH_FOLDER_ASSET_THUMBNAILE_IMAGES.ToString()))
        {
            Directory.CreateDirectory(Control.PATH_FOLDER_ASSET_THUMBNAILE_IMAGES.ToString());
        }
    }

    private static void Close()
    {
        if (AssetPathController.IsOpened)
        {
            Control.IsOpened = false;
        }
    }

    public static readonly StringBuilder PATH_ASSETDATA_FOLDER =
        new StringBuilder(UnityPath.DocumentPath + "/akjnvuw/");


    public static readonly StringBuilder PATH_ASSETDATA_FILE_FOLDER =
    new StringBuilder(
#if BUILTIN_RESOURCE
        Application.streamingAssetsPath
#else
        UnityPath.DocumentPath
#endif
            + "/akjnvuw/");


    public static readonly StringBuilder PATH_FOLDER_DOCUMENT =
    new StringBuilder(
#if BUILTIN_RESOURCE
        Application.streamingAssetsPath
#else
        UnityPath.DocumentPath
#endif
        + "/asiudgasg/", Control.STRING_BUILDER_CAPACITY);         //Base Folder


    public static readonly StringBuilder PATH_FOLDER_IMAGE =
        new StringBuilder(Control.PATH_FOLDER_DOCUMENT + "asodhsg/", Control.STRING_BUILDER_CAPACITY);      //Image
    public static readonly StringBuilder PATH_FOLDER_TITLE_IMAGE =
        new StringBuilder(Control.PATH_FOLDER_IMAGE + "timg/", Control.STRING_BUILDER_CAPACITY);            //Title Image

    public static readonly StringBuilder PATH_FOLDER_ASSETS =
        new StringBuilder(
#if BUILTIN_RESOURCE
        Application.streamingAssetsPath
#else
        UnityPath.DocumentPath
#endif
            + "/agitmg/", Control.STRING_BUILDER_CAPACITY);            //Assets 압축풀고 적용
    public static readonly StringBuilder PATH_TUTORIAL_RECORD_FILE_PATH =
        new StringBuilder(Application.persistentDataPath + "/tutorialRecord.json");

    public static readonly StringBuilder PATH_NEW_TUTORIAL_RECORD_FILE_PATH = 
        new StringBuilder(Application.persistentDataPath + "/newTutorialRecord.json");

    public static readonly StringBuilder PATH_INGAME_BLOCK_REMOVE_LOG_FILE_PATH =
        new StringBuilder(Application.persistentDataPath + "/BlockRemoveLog.json");
    
    public static readonly StringBuilder PATH_INGAME_BLOCK_ADD_LOG_FILE_PATH =
        new StringBuilder(Application.persistentDataPath + "/BlockAddLog.json");

    public static readonly StringBuilder PATH_REDOT_RECORD_FILE_PATH =
        new StringBuilder(Application.persistentDataPath + "/redDotRecord.json");

    public static readonly StringBuilder PATH_FOLDER_ASSET_GRADES =
        new StringBuilder(Control.PATH_FOLDER_ASSETS + "Assets/GRADES/");

    public static readonly StringBuilder PATH_FOLDER_ASSET_PORTRAITS =
    new StringBuilder(Control.PATH_FOLDER_ASSETS + "Assets/CARDS/");

    public static readonly StringBuilder PATH_FOLDER_ASSET_BACKBOARDS =
        new StringBuilder(Control.PATH_FOLDER_ASSET_GRADES + "/BACKBOARDS/");

    public static readonly StringBuilder PATH_FOLDER_ASSET_BACKGROUNDS =
        new StringBuilder(Control.PATH_FOLDER_ASSET_GRADES + "/BACKGROUNDS/");

    public static readonly StringBuilder PATH_FOLDER_ASSET_FRAMES =
        new StringBuilder(Control.PATH_FOLDER_ASSETS + "Assets/FRAMES/");

    public static readonly StringBuilder PATH_FOLDER_ASSET_FRAMES_PARTS =
        new StringBuilder(Control.PATH_FOLDER_ASSET_FRAMES + "PARTS/");

    public static readonly StringBuilder PATH_FOLDER_TMP =
        new StringBuilder(UnityPath.DocumentPath + "/tmp/", Control.STRING_BUILDER_CAPACITY);              //Assets 다운 받을 때 사용할 임시 폴더

    public static readonly StringBuilder PATH_FOLDER_ASSET_TEST =
        new StringBuilder(UnityPath.DocumentPath + "/43dcdc02334d5ec5f6b707f704c96bcf");

    public static readonly StringBuilder PATH_FOLDER_ASSET_EFFECT_VIDEO =
    new StringBuilder(Control.PATH_FOLDER_ASSETS + "Assets/RHYTHMMODE/DISPLAYEFFECT/");

    //Resource 폴더 경로들...Resources.Load 에 활용
    public static readonly string PATH_RESOURCE_ICON_HEART = "UI/Lobby/Ver3/icon_heart";
    public static readonly string PATH_RESOURCE_ICON_DIAMOND = "UI/Lobby/Ver3/icon_diamond";
    public static readonly string PATH_RESOURCE_ICON_COIN = "UI/Lobby/Ver3/icon_coin";
    public static readonly string PATH_RESOURCE_ICON_NORMAL_TICKET = "UI/SelectCard/img_co_icon_ticket_normal";
    public static readonly string PATH_RESOURCE_ICON_EVENT_TICKET = "UI/SelectCard/img_co_icon_ticket_event";
    public static readonly string PATH_RESOURCE_ICON_DECO = "UI/MyCard/icon_ticket_deco";
    public static readonly string PATH_RESOURCE_ICON_MILEAGE = "UI/SelectCard/img_co_icon_mileage";
    public static readonly string PATH_RESOURCE_AD_ICON = "UI/InGame/ver2/pop_img_ad";

    public static readonly StringBuilder PATH_FOLDER_SCOREMODE_STAGEFILES =
        new StringBuilder(Control.PATH_FOLDER_ASSETS + "Assets/STAGES/NORMAL/1_100/");

    public static readonly StringBuilder PATH_FOLDER_ASSET_THUMBNAILE_IMAGES =
        new StringBuilder(Application.persistentDataPath + "/thumbNails/");
    
    public static readonly string commitHashFilePath = "Assets/Scripts/Generated";
    public static readonly string commitHashFileName = "Commit.txt";

    public static readonly StringBuilder INGAME_LOG_FILE_PATH = 
        new StringBuilder(Application.persistentDataPath + "/IngameLog.json");
}
