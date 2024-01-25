using Snowballs.Client.Model;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Snowballs.Util;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public static class TextureController
{
    /// <summary>
    ///  EnhancedScroller v2 에서 스크롤해서 아이템을 셋팅할때마다 Texture를 새로 생성하게 되어, 이때만이라도 사용하게끔 만들어 놓음.
    /// </summary>

    // 텍스쳐를 캐싱하기 위한 딕셔너리.
    public static Dictionary<string, Texture2D> cachingTextures = new Dictionary<string, Texture2D>();


    public static Texture2D AddTexture(string target, Texture2D texture)
    {
        var dict = TextureController.cachingTextures;

        if (!dict.ContainsKey(target))
        {
            dict.Add(target, texture);
        }

        return texture;
    }

    public static Texture2D CheckTexture(string target)
    {
        var dict = TextureController.cachingTextures;

        if (dict.ContainsKey(target))
        {
            return dict[target];
        }

        return null;
    }

    public static void ClearTextures()
    {
        var dict = TextureController.cachingTextures;
        dict.Clear();
    }


    //public static bool IsDone;

    public static int PathCount;
    public static int PathDoneCount;
    static Coroutine _Co;
    public static void PreloadTexture(List<WWWFile.DownloadPath> paths, Action<bool> callback)
    {
        PathCount = paths.Count;
        PathDoneCount = 0;

        if (_Co != null)
        {
            CoroutineTaskManager.RemoveTask(_Co);
        }

        _Co = CoroutineTaskManager.AddTask(ResultTask(callback));

        foreach (WWWFile.DownloadPath path in paths)
        {
            if (null != path)
            {
                CoroutineTaskManager.AddTask(Task(path));
            }
        }
    }
    public static IEnumerator Task(WWWFile.DownloadPath path)
    {
        string image = path.GetFilePath();
#if (UNITY_ANDROID || UNITY_IOS) //&& !UNITY_EDITOR
         image = string.Format("file://{0}", image);
#endif
        if (TextureController.CheckTexture(image) != null)
        {
            PathDoneCount++;
            yield break;
        }
        
        using (var webRequest = UnityWebRequestTexture.GetTexture(image))
        {
            yield return webRequest.SendWebRequest();

            PathDoneCount++;

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Failed to download image [" + image + "]: " + webRequest.error);
            }
            else
            {
                Texture2D texture = ((DownloadHandlerTexture)webRequest.downloadHandler).texture;
                TextureController.AddTexture(image, texture);
            }
        }
    }

    public static IEnumerator ResultTask(Action<bool> callback)
    {
        WaitForEndOfFrame wfef = new WaitForEndOfFrame();
        while (PathCount != PathDoneCount)
        {
            yield return wfef;
        }

        callback(true);

    }


    /// <summary>
    ///  RawImage를 간단하게 이미지를 셋팅하도록 만들어놓은 함수.
    ///  이미지로드, texture 셋팅만 되게끔 1차적으로 로드기능만 만들어놓은거라 보완 및 수정 필요.
    /// </summary>
    /// <param name="target"></param>
    /// <param name="path"></param>
    public static void SetTexture(this RawImage target, WWWFile.DownloadPath path, bool isCaching = false, bool isStreamingAssetPath = false)
    {
        if (path == null)
            return;

        CoroutineTaskManager.AddTask(LoadRemoteImage(target, path, isCaching, isStreamingAssetPath));
    }

    private static string builtinDefaultTexturePath = "NewUI_StarWay/00.Common/Img_Qurd_2px";
    
    private static IEnumerator LoadRemoteImage(RawImage target, WWWFile.DownloadPath path, bool isCaching = false, bool isStreamingAssetPath = false)
    {
        string image = path.GetFilePath();
#if (UNITY_ANDROID || UNITY_IOS) //&& !UNITY_EDITOR
        if(!isStreamingAssetPath)
            image = string.Format("file://{0}", image);
#endif
        // 캐싱하면.
        if (isCaching)
        {
            if (TextureController.CheckTexture(image) != null)
            {
                if(target != null)
                    target.texture = TextureController.CheckTexture(image);
                yield break;
            }

            using (var webRequest = UnityWebRequestTexture.GetTexture(image))
            {
                yield return webRequest.SendWebRequest();

                if (webRequest.result != UnityWebRequest.Result.Success)
                {
                    SBDebug.LogWarning("<color=red>Failed to download image [" + image + "]: " + webRequest.error + "</color>");
                    var defaultTexture = Resources.Load(builtinDefaultTexturePath) as Texture2D;
                    if (target != null)
                    {
                        target.texture = defaultTexture;
                    }
                }
                else
                {
                    Texture2D texture = ((DownloadHandlerTexture)webRequest.downloadHandler).texture;
                    TextureController.AddTexture(image, texture);
                    if (target != null)
                        target.texture = texture;
                }
            }
        }

        // 캐싱하지 않으면.
        else
        {
            using (var webRequest = UnityWebRequestTexture.GetTexture(image))
            {
                yield return webRequest.SendWebRequest();

                if (webRequest.result != UnityWebRequest.Result.Success)
                {
                    SBDebug.LogWarning("<color=red>Failed to download image [" + image + "]: " + webRequest.error + "</color>");
                    var defaultTexture = Resources.Load(builtinDefaultTexturePath) as Texture2D;
                    if (target != null)
                    {
                        target.texture = defaultTexture;
                    }
                }
                else
                {
                    Texture2D texture = ((DownloadHandlerTexture)webRequest.downloadHandler).texture;
                    if (target != null)
                        target.texture = texture;
                }
            }
        }
    }


    public static void GetTexture(WWWFile.DownloadPath path, bool isCaching = false, Action<bool, Texture2D> handleResult = null)
    {
        string image = path.GetFilePath();
#if (UNITY_ANDROID || UNITY_IOS) //&& !UNITY_EDITOR
        image = string.Format("file://{0}", image);
#endif
        CoroutineTaskManager.AddTask(LoadRemoteImage(image, isCaching, handleResult));
    }

    private static IEnumerator LoadRemoteImage(string image, bool isCaching, Action<bool, Texture2D> handleResult = null)
    {
        if (isCaching)
        {
            if (TextureController.CheckTexture(image) != null)
            {
                Texture2D texture = TextureController.CheckTexture(image);
              //  texture.wrapMode = TextureWrapMode.Clamp;
              //  texture.Apply();
                if (null != handleResult)
                    handleResult(true, texture);

                yield break;
            }

            using (var webRequest = UnityWebRequestTexture.GetTexture(image))
            {
                yield return webRequest.SendWebRequest();

                if (webRequest.result != UnityWebRequest.Result.Success)
                {
                    if (null != handleResult)
                        handleResult(false, null);
                }
                else
                {
                    Texture2D texture = ((DownloadHandlerTexture)webRequest.downloadHandler).texture;
                  //  texture.wrapMode = TextureWrapMode.Clamp;
                    //texture.Apply();
                    TextureController.AddTexture(image, texture);

                    if (null != handleResult)
                        handleResult(true, texture);
                }
            }
        }
        else
        {
            using (var webRequest = UnityWebRequestTexture.GetTexture(image))
            {
                yield return webRequest.SendWebRequest();

                if (webRequest.result != UnityWebRequest.Result.Success)
                {
                    if (null != handleResult)
                        handleResult(false, null);
                }
                else
                {
                    Texture2D texture = ((DownloadHandlerTexture)webRequest.downloadHandler).texture;
                    //TextureController.AddTexture(image, texture);
                   // texture.wrapMode = TextureWrapMode.Clamp;
                 //   texture.Apply();
                    if (null != handleResult)
                        handleResult(true, texture);
                }
            }
        }
    }


    public static WWWFile.DownloadPath GetPassMainTexturePathByPassCode(int passCode)
    {
        if (SBDataSheet.Instance.RecommendStore == null) return null;

        RecommendStore recommendStore = SBDataSheet.Instance.RecommendStore.Values.ToList().Find(x => x.PassCode == passCode);
        int storeResourceCode = recommendStore.DesImage;

        StoreResource storeResource = SBDataSheet.Instance.StoreResource[storeResourceCode];
        string path = LocaleController.GetStoreResourceLocalePath(storeResource);
        
        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, path);
    }
    

    public static WWWFile.DownloadPath GetTexturePath(SystemResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.KoKRAddress);
        var pathEnUS = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);        
        var pathJaJP = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.JaJPAddress);        

        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }
            else if(GameStorage.PlayerStorage.Locale.Equals("en"))
            {
                return pathEnUS;
            }
            else if (GameStorage.PlayerStorage.Locale.Equals("jp"))
            {
                return pathJaJP;
            }
        }
        else
        {
            if(Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
            else if(Application.systemLanguage == SystemLanguage.English)
            {
                return pathEnUS;
            }
            else if (Application.systemLanguage == SystemLanguage.Japanese)
            {
                return pathJaJP;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
    }

    public static WWWFile.DownloadPath GetTexturePath(RhythmAlbumCoverResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.KoKRAddress);
        var pathEnUS = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);

        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
            if (Application.systemLanguage == SystemLanguage.English)
            {
                return pathEnUS;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
    }


    public static WWWFile.DownloadPath GetTexturePath(ProfileResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.Address);

        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }           
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.Address);
    }

    public static WWWFile.DownloadPath GetTexturePath(IDCardResourceSon resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.Address);
        return pathKoKR;
    }
    public static WWWFile.DownloadPath GetTexturePath(CardFrameResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.ImageAddress);
        return pathKoKR;
    }


    public static WWWFile.DownloadPath GetTexturePath(ItemResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.KoKRAddress);

        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
    }

    public static WWWFile.DownloadPath GetTexturePath(StoreResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.KoKRAddress);
        var pathEnUS = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
        var pathJaJP = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.JaJPAddress);
        
        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }
            else if (GameStorage.PlayerStorage.Locale.Equals("en"))
            {
                return pathEnUS;
            }
            else if (GameStorage.PlayerStorage.Locale.Equals("jp"))
            {
                return pathJaJP;
            }
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
    }

    public static WWWFile.DownloadPath GetTexturePath(MagazineResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.KoKRAddress);

        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
    }

    public static WWWFile.DownloadPath GetTexturePath(EventResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.KoKRAddress);

        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
    }

    public static WWWFile.DownloadPath GetTexturePath(GachaResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.KoKRAddress);

        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
    }

    public static WWWFile.DownloadPath GetTexturePath(BannerResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.KoKRAddress);
        var pathEnUS = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
        var pathJaJP = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.JaJPAddress);
        
        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }
            else if (GameStorage.PlayerStorage.Locale.Equals("en"))
            {
                return pathEnUS;
            }
            else if (GameStorage.PlayerStorage.Locale.Equals("jp"))
            {
                return pathJaJP;
            }
            
            return pathEnUS;
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
    }

    public static WWWFile.DownloadPath GetTexturePath(ArtistResourceSon resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.KoKRAddress);

        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
    }


    public static WWWFile.DownloadPath GetTexturePath(TutorialResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.KoKRAddress);

        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
    }

    public static WWWFile.DownloadPath GetTexturePath(MissionResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.KoKRAddress);
        var pathEnUS = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
        //var pathJaJP = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.JaJPAddress);

        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }
            else if(GameStorage.PlayerStorage.Locale.Equals("en"))
            {
                return pathEnUS;
            }
            //else if(GameStorage.PlayerStorage.Locale.Equals("jp"))
            //{
            //    return pathJaJP;
            //}
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
    }


    public static WWWFile.DownloadPath GetTexturePath(LobbyIconResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.KoKRAddress);

        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
    }


    public static WWWFile.DownloadPath GetTexturePath(RhythmPlayBackgoundResource resource)
    {
        var pathKoKR = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.KoKRAddress);

        if (GameStorage.PlayerStorage != null)
        {
            if (GameStorage.PlayerStorage.Locale.Equals("ko"))
            {
                return pathKoKR;
            }
        }
        else
        {
            if (Application.systemLanguage == SystemLanguage.Korean)
            {
                return pathKoKR;
            }
        }

        return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + resource.EnUSAddress);
    }


    public static void InitThumbNailImages()
    {
        if(SBDataSheet.Instance == null) return;
        if(SBDataSheet.Instance.ScoreModeInfoSon == null) return;
        if(SBDataSheet.Instance.ScoreModeStageSon == null) return;
        
        RemoveExpiredThumbNailImages();
        WriteThumbNailImages();
    }

    /// <summary>
    /// 직전 만료된 스코어 모드를 제외하고 만료된 썸네일 이미지 파일들을 제거해 준다.
    /// </summary>
    private static void RemoveExpiredThumbNailImages()
    {
        if(SBDataSheet.Instance == null) return;
        if(SBTime.Instance == null) return;
        
        var totalScoreModeInfoList = SBDataSheet.Instance.ScoreModeInfoSon.Values.ToList();
        
        //만료된 신규모드 정보 목록
        var expiredScoreModeInfoList = totalScoreModeInfoList
            .ToList()
            .FindAll(x => x.DT_AdjustEndAt < SBTime.Instance.ServerTime);
        
        var lastExpiredScoreModeInfoSon = expiredScoreModeInfoList
            .OrderBy(x => x.AdjustEndAt)
            .FirstOrDefault();

        //전체 목록에서 가장 마지막에 만료된 ScoreMode를 제외하고 만료된 것은 모두 대상에서 제외해 준다. 
        if (lastExpiredScoreModeInfoSon != null) 
            expiredScoreModeInfoList.Remove(lastExpiredScoreModeInfoSon);

        foreach (ScoreModeInfoSon expiredScoreModeInfo in expiredScoreModeInfoList)
        {
            var expiredStages = SBDataSheet.Instance.ScoreModeStageSon.Values
                .ToList()
                .FindAll(x => x.Bundle == expiredScoreModeInfo.Code);

            foreach (ScoreModeStageSon expiredStage in expiredStages)
            {
                var stageFileName = Path.GetFileName(
                    AssetPathController.PATH_FOLDER_ASSETS + expiredStage.CollectionAddress
                );// xx.json 형태

                string thumbNailImageFullPath = AssetPathController.PATH_FOLDER_ASSET_THUMBNAILE_IMAGES + stageFileName;
                if (File.Exists(thumbNailImageFullPath)) { File.Delete(thumbNailImageFullPath); }
            }
        }
    }

    private static void WriteThumbNailImages()
    {
        if(SBDataSheet.Instance == null) return;
        if(SBTime.Instance == null) return;

        ThumbnailStorage thumbnailStorage = GameStorage.Instance.GetStorage<ThumbnailStorage>();
        var displayScoreModeCodes = thumbnailStorage.GetDisplayedScoreModeCodes();
        foreach (int scoreModeCode in displayScoreModeCodes)
        {
            int bundleCode = SBDataSheet.Instance.ScoreModeInfoSon[scoreModeCode].SeasonStage;
            var targetStages = SBDataSheet.Instance.ScoreModeStageSon.Values
                .ToList()
                .FindAll(x => x.Bundle == bundleCode);
            
            foreach (ScoreModeStageSon scoreModeStage in targetStages)
            {
                string stageFileFullPath = AssetPathController.PATH_FOLDER_ASSETS + scoreModeStage.CollectionAddress;
                string stageFileName = Path.GetFileNameWithoutExtension(stageFileFullPath);
                var stageFileInfo = new FileInfo(stageFileFullPath);
                string thumbNailImageFullPath = AssetPathController.PATH_FOLDER_ASSET_THUMBNAILE_IMAGES + stageFileName + ".jpg";

                if (File.Exists(thumbNailImageFullPath)) File.Delete(thumbNailImageFullPath);
                
                SBDebug.Log("create thumbnail image");
                MakeImage(stageFileInfo.CreationTime, stageFileFullPath);
            }
        }
        
        void MakeImage(DateTime createdDateTime, string stageFileFullPath)
        {
            string path = AssetPathController.PATH_FOLDER_ASSET_THUMBNAILE_IMAGES.ToString();
            string imageName = System.IO.Path.GetFileNameWithoutExtension(stageFileFullPath);
            string imageFullPath = path + imageName + ".jpg";

            SBDebug.Log("MakeImage #01 path : " + path);
            SBDebug.Log("MakeImage #02 imageName : " + imageName);
            SBDebug.Log("MakeImage #03 imageFullPath : " + imageFullPath);

            string rootPath = "Blocks/55/";
            string backgroundImage = "background_9x11";
            
            // 썸네일을 만들어 스프라이트에 할당한다.
            Artistar.Puzzle.Core.StageThumbnail thumbnail = new Artistar.Puzzle.Core.StageThumbnail(rootPath, backgroundImage);

            var watch = new System.Diagnostics.Stopwatch();
            Texture2D texture = null;

            watch.Start();
            try {
                SBDebug.Log("MakeImage #04");
                texture = thumbnail.Make(stageFileFullPath);
                SBDebug.Log("MakeImage #05");
                byte[] bytes = texture.EncodeToJPG();
                SBDebug.Log("MakeImage #06 bytes.Length : " + bytes.Length);
                System.IO.File.WriteAllBytes(
                    imageFullPath, 
                    bytes
                );
                SBDebug.Log("MakeImage #07");
                var fileInfo = new FileInfo(imageFullPath);
                SBDebug.Log("MakeImage #08");
                fileInfo.CreationTime = createdDateTime;
                SBDebug.Log("MakeImage #09 fileInfo.CreationTime : " + fileInfo.CreationTime);
            } catch (Exception e) {
                SBDebug.LogError(e.Message);
            } finally {
                watch.Stop();
            }
            
            //SBDebug.Log("MakeImage #10 Generated Thumbnail Time: " + watch.ElapsedMilliseconds + " ms. " + imageFullPath);
        }
    }
}
