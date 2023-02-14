using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEditor;
#if UNITY_EDITOR
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
#endif
using UnityEngine;

#if UNITY_EDITOR
public class PreBuildTrigger : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public const string FrameworkPath = "/Plugins/iOS/AppGuard";
    public const string FrameworkFolderName = "AppGuardCore.framework";

    public const string BridgePath = "/Plugins/iOS";
    public const string BridgeFileName = "AppGuardClientUnityBridge.mm";

    public const string TempFolderPath = "/Editor";
    
    private static string filePath = "Assets/Resources/BuildInfo.txt";
    
    public void OnPreprocessBuild(BuildReport report)
    {
        var buildTargetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
        string fullSymbolString = PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);

        // 앱가드 디파인 있으면.
        if(fullSymbolString.Contains("APP_GUARD"))
        {
            string frameworkOriginaPath = Path.Combine(Application.dataPath + FrameworkPath, FrameworkFolderName);
            string frameworkTempPath = Path.Combine(Application.dataPath + TempFolderPath, FrameworkFolderName);

            if (Directory.Exists(frameworkTempPath))
            {
                this.DirectoryMove(frameworkTempPath , frameworkOriginaPath);

                File.Delete(frameworkTempPath + ".meta");
            }

            string BridgeOriginaPath = Path.Combine(Application.dataPath + BridgePath, BridgeFileName);
            string BridgeTempPath = Path.Combine(Application.dataPath + TempFolderPath, BridgeFileName);

            if (File.Exists(BridgeTempPath))
            {
                this.FileMove(BridgeTempPath, BridgeOriginaPath);

                File.Delete(BridgeTempPath + ".meta");
            }
        }
        else
        {
            string frameworkOriginaPath = Path.Combine(Application.dataPath + FrameworkPath, FrameworkFolderName);
            string frameworkTempPath = Path.Combine(Application.dataPath + TempFolderPath, FrameworkFolderName);

            if (Directory.Exists(frameworkOriginaPath))
            {
                this.DirectoryMove(frameworkOriginaPath, frameworkTempPath);
                File.Delete(frameworkOriginaPath + ".meta");
            }

            string BridgeOriginaPath = Path.Combine(Application.dataPath + BridgePath, BridgeFileName);
            string BridgeTempPath = Path.Combine(Application.dataPath + TempFolderPath, BridgeFileName);

            if (File.Exists(BridgeOriginaPath))
            {
                this.FileMove(BridgeOriginaPath, BridgeTempPath);

                File.Delete(BridgeOriginaPath + ".meta");
            }
        }
        
        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "git",
                Arguments = "rev-parse HEAD^",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true
            }
        };

        process.Start();
        string gitHash = process.StandardOutput.ReadToEnd().Trim();
        SBDebug.Log("GetGitHash : " + gitHash);
        process.WaitForExit();
        File.WriteAllText(filePath, gitHash);
        AssetDatabase.Refresh();
    }

    public void FileMove(string originalPath, string destinationPath)
    {
        File.Move(originalPath, destinationPath);
    }

    public void DirectoryMove(string originalPath, string destinationPath)
    {
        Directory.Move(originalPath, destinationPath);
    }

}
#endif
