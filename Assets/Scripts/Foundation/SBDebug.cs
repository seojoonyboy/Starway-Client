using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SBDebug
{
    const string TAG = "[SnowBalls]";

    #region Log
    [System.Diagnostics.Conditional("SBDebug")]
    public static void Log(object msg)
    {
        Debug.unityLogger.Log(TAG, msg);
    }

    [System.Diagnostics.Conditional("SBDebug")]
    public static void Log(string msg)
    {
        Debug.unityLogger.Log(TAG, msg);
    }

    [System.Diagnostics.Conditional("SBDebug")]
    public static void Log(string msg, params object[] args)
    {
        Debug.unityLogger.Log(TAG, string.Format(msg, args));
    }
    #endregion


    #region Warning
    [System.Diagnostics.Conditional("SBDebug")]
    public static void LogWarning(string msg)
    {
        Debug.unityLogger.LogWarning(TAG, msg);
    }

    [System.Diagnostics.Conditional("SBDebug")]
    public static void LogWarning(string msg, params object[] args)
    {
        Debug.unityLogger.LogWarning(TAG, string.Format(msg, args));
    }
    #endregion


    #region Error
    [System.Diagnostics.Conditional("SBDebug")]
    public static void LogError(string msg)
    {
        Debug.unityLogger.LogError(TAG, msg);
    }

    [System.Diagnostics.Conditional("SBDebug")]
    public static void LogError(string msg, params object[] args)
    {
        Debug.unityLogger.LogError(TAG, string.Format(msg, args));
    }
    #endregion

}
