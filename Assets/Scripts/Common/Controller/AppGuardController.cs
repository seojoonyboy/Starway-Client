using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppGuardController : MonoBehaviour
{
    public static AppGuardUnityManager AppGuardUnityManager;
    public const string AppGuardString = "AppGuardUnityManager";

    private void Awake()
    {
#if APP_GUARD
        if (GameObject.Find(AppGuardString) == null)
        {
            GameObject go = Instantiate(new GameObject());
            go.name = AppGuardString;

            AppGuardUnityManager = go.AddComponent<AppGuardUnityManager>();

            DontDestroyOnLoad(AppGuardUnityManager);

            AppGuardUnityManager.Instance.start();
        }
        else
        {
            SBDebug.Log("################## Already Exist [" + AppGuardString + "] GameObject ##################");
        }
#endif
    }
}
