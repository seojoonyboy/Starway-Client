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

    /// <summary>
    /// ex) SBDebug.LogColor(Color.red, Log Message);
    /// </summary>
    /// <param name="color">UnityEngine.Color</param>
    /// <param name="msg">Log Message</param>
    /// <param name="args">Parameter</param>
    [System.Diagnostics.Conditional("SBDebug")]
    public static void LogColor(Color color, string msg, params object[] args)
    {
        string c = ColorUtility.ToHtmlStringRGBA(color);
        string log = string.Format("<color=#{0}>{1}</color>", c , string.Format(msg, args));

        Debug.unityLogger.Log(TAG, log);
    }

    /// <summary>
    ///  ex) SBDebug.LogColor("#9ED6C0", Log Message);
    /// </summary>
    /// <param name="hexColor">Hex Color</param>
    /// <param name="msg">Log Message</param>
    /// <param name="args">Parameter</param>
    [System.Diagnostics.Conditional("SBDebug")]
    public static void LogColor(string hexColor, string msg, params object[] args)
    {
        string log = string.Format("<color={0}>{1}</color>", hexColor, string.Format(msg, args));
        Debug.unityLogger.Log(TAG, log);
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
