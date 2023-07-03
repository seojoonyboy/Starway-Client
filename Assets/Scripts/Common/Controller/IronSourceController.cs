using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IronSourceController : MonoBehaviour
{
    public static IronSourceManager IronSourceManager;
    public const string IronSourceString = "IronSourceManager";

    private void Awake()
    {
#if !UNITY_EDITOR
        if (GameObject.Find(IronSourceString) == null)
        {
            GameObject go = Instantiate(new GameObject());
            go.name = IronSourceString;

            IronSourceManager = go.AddComponent<IronSourceManager>();

            DontDestroyOnLoad(IronSourceManager);

            IronSourceManager.Instance.Initialize();
        }
        else
        {
            SBDebug.Log("################## Already Exist [" + IronSourceString + "] GameObject ##################");
        }
#endif
    }
}
