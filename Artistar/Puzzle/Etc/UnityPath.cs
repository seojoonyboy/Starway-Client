using UnityEngine;

public static class UnityPath
{
    public static string DocumentPath
    {
        get
        {
#if (UNITY_IOS || UNITY_IPHONE)
            //return Application.temporaryCachePath;
            return Application.persistentDataPath;
#else// (UNITY_IOS || UNITY_IPHONE)
            return Application.persistentDataPath;
#endif// (UNITY_IOS || UNITY_IPHONE)

        }
    }

    public static string TempPath
    {
        get
        {
#if (UNITY_IOS || UNITY_IPHONE)
            return Application.temporaryCachePath;
#else// (UNITY_IOS || UNITY_IPHONE)
            return Application.temporaryCachePath;
#endif// (UNITY_IOS || UNITY_IPHONE)
        }
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private static string _PublicDownloadsPath;
#endif// UNITY_ANDROID && !UNITY_EDITOR
    public static string PublicDownloadsPath
    {
        get
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                if (string.IsNullOrEmpty(UnityPath._PublicDownloadsPath))
                {
                    AndroidJavaClass androidEnvironmentClass = new AndroidJavaClass("android.os.Environment");
#if LOG_DEBUG
                    Debug.Log("android.os.Environment:" + androidEnvironmentClass);
#endif// LOG_DEBUG

                    string androidEnvironmentStatic_DIRECTORY_DOWNLOADS = androidEnvironmentClass.GetStatic<string>("DIRECTORY_DOWNLOADS");
#if LOG_DEBUG
                    Debug.Log("Environment.DIRECTORY_DOWNLOADS:" + androidEnvironmentStatic_DIRECTORY_DOWNLOADS);
#endif// LOG_DEBUG

                    AndroidJavaObject androidFileObj = androidEnvironmentClass.CallStatic<AndroidJavaObject>("getExternalStoragePublicDirectory", androidEnvironmentStatic_DIRECTORY_DOWNLOADS);
#if LOG_DEBUG
                    Debug.Log("File downloadFolder = Environment.getExternalStoragePublicDirectory(Environment.DIRECTORY_DOWNLOADS):" + androidFileObj);
#endif// LOG_DEBUG

                    string downloadsFolder = androidFileObj.Call<string>("getPath");
#if LOG_DEBUG
                    Debug.Log("downloadFolder.getPath():" + downloadsFolder);
#endif// LOG_DEBUG

                    UnityPath._PublicDownloadsPath = downloadsFolder;
                }
            }
            catch (System.Exception)
            {
                // ...;
            }

            return UnityPath._PublicDownloadsPath;
#else// UNITY_ANDROID && !UNITY_EDITOR
            return UnityPath.DocumentPath;
#endif// UNITY_ANDROID && !UNITY_EDITOR
        }
    }
}