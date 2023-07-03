using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public sealed class CoroutineTaskManager : MonoBehaviour
{
    public static Coroutine AddTask(IEnumerator routine)
    {
        try
        {
            if (CoroutineTaskManager.Singleton && CoroutineTaskManager.Singleton.gameObject.activeSelf)
                return CoroutineTaskManager.Singleton.StartCoroutine(routine);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning(e.Message.ToString());    
        }
        return null;
    }

    public static void ClearTasks()
    {
        if (CoroutineTaskManager.Singleton)
            CoroutineTaskManager.Singleton.StopAllCoroutines();
    }

    public static void RemoveTask(Coroutine co)
    {
        try
        {
            if (CoroutineTaskManager.Singleton)
                CoroutineTaskManager.Singleton.StopCoroutine(co);
        }
        catch (System.Exception e) {
            Debug.LogWarning(e.Message.ToString());
        }
    }

    void Awake()
    {
        UnityEngine.Object.DontDestroyOnLoad(this);

        //if (null == CoroutineTaskManager.Singleton || this != CoroutineTaskManager.Singleton)
        //        if (null == CoroutineTaskManager.Singleton)
        CoroutineTaskManager.Singleton = this;
    }

    void OnDestroy()
    {
        if (this == CoroutineTaskManager.Singleton)
            CoroutineTaskManager.Singleton = null;
    }

    private static CoroutineTaskManager Singleton = null;


    public enum STATE
    {
        Sleep = 0,
        Wait,
        Run,
    }
}
