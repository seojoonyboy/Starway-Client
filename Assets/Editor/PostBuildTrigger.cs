using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEditor.Callbacks;
using System.Xml;
using System;
#if UNITY_IPHONE || UNITY_IOS
using UnityEditor.iOS.Xcode;
#endif
public static class PostBuildTrigger
{
    private const string KEY_SK_ADNETWORK_ITEMS = "SKAdNetworkItems";
    private const string KEY_SK_ADNETWORK_ID = "SKAdNetworkIdentifier";
    private const string SKADNETWORKS_RELATIVE_PATH = "IronSource/Resources/SKAdNetworkItems.xml";


    [PostProcessBuild(100)]
    public static void OnPostProcessBuild(BuildTarget target, string path)
    {
#if UNITY_IPHONE || UNITY_IOS
        string projPath = PBXProject.GetPBXProjectPath(path);
        PBXProject proj = new PBXProject();
        proj.ReadFromString(File.ReadAllText(projPath));

        //https://forum.unity.com/threads/2019-3-validation-on-upload-to-store-gives-unityframework-framework-contains-disallowed-file.751112/ 참고
        string unityFrameworkTarget = proj.GetUnityFrameworkTargetGuid();
        proj.SetBuildProperty(unityFrameworkTarget, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "NO");
        proj.SetBuildProperty(unityFrameworkTarget, "ENABLE_BITCODE", "NO");

        string projectTarget = proj.GetUnityMainTargetGuid();

        proj.AddFrameworkToProject(projectTarget, "Security.framework", false);
        proj.AddFrameworkToProject(projectTarget, "UserNotifications.framework", false);
#if APP_GUARD
        proj.AddBuildProperty(projectTarget, "OTHER_LDFLAGS", "-lstdc++");
        proj.AddBuildProperty(projectTarget, "OTHER_LDFLAGS", "-lz");
#endif
        proj.AddCapability(projectTarget, PBXCapabilityType.PushNotifications);

        proj.SetBuildProperty(projectTarget, "ENABLE_BITCODE", "NO");

        File.WriteAllText(projPath, proj.WriteToString());


        string plistPath = path + "/Info.plist";
        PlistDocument plist = new PlistDocument();
        plist.ReadFromString(File.ReadAllText(plistPath));

        var appTransportSecurity = plist.root.CreateDict("NSAppTransportSecurity");
        if (appTransportSecurity != null)
        { 
            appTransportSecurity.SetBoolean("NSAllowsArbitraryLoads", true);   
        }

        plist.root.CreateArray("UIBackgroundModes").AddString("remote-notification");

        plist.root.SetString("NSUserTrackingUsageDescription", "Requests for the user permission to access the app-related data in order to track the user or the device.");

        plist.WriteToFile(plistPath);


        List<string> skNetworkIds = ReadSKAdNetworkIdentifiersFromXML();
        if (skNetworkIds.Count > 0)
        {
            AddSKAdNetworkIdentifier(plist, skNetworkIds);
        }

        File.WriteAllText(plistPath, plist.WriteToString());

#if APP_GUARD
        PostBuildTrigger.AddAppGuardFile(target, path);
        SetUpPlayerSettingIosSdkVersion(target, projectTarget, path);
#endif
        proj.AddFileToBuild(projectTarget, proj.AddFile("Unity-iPhone/Images.xcassets", "Images.xcassets"));
        proj.WriteToFile(projPath);
#endif

    }


    public static void AddAppGuardFile(BuildTarget target, string path)
    {
#if UNITY_IPHONE || UNITY_IOS
        if (target == BuildTarget.iOS)
        {
           string projPath = PBXProject.GetPBXProjectPath(path);

            PBXProject proj = new PBXProject();

			proj.ReadFromString (File.ReadAllText (projPath));

            string targetProject = proj.GetUnityMainTargetGuid ();

			FileUtil.CopyFileOrDirectory ("Assets/Plugins/iOS/AppGuard/appguard106000" , path + "/" + "appguard106000");
			proj.AddFileToBuild (targetProject, proj.AddFile ("appguard106000", "appguard106000", UnityEditor.iOS.Xcode.PBXSourceTree.Source));

            
			FileUtil.CopyFileOrDirectory ("Assets/Plugins/iOS/AppGuard/appguard" , path + "/" + "appguard");
			proj.AddFileToBuild (targetProject, proj.AddFile ("appguard", "appguard", UnityEditor.iOS.Xcode.PBXSourceTree.Source));

            
			FileUtil.CopyFileOrDirectory ("Assets/Plugins/iOS/AppGuard/appguard.crt" , path + "/" + "appguard.crt");
			proj.AddFileToBuild (targetProject, proj.AddFile ("appguard.crt", "appguard.crt", UnityEditor.iOS.Xcode.PBXSourceTree.Source));

            
			FileUtil.CopyFileOrDirectory ("Assets/Plugins/iOS/AppGuard/appguard.mf" , path + "/" + "appguard.mf");
			proj.AddFileToBuild (targetProject, proj.AddFile ("appguard.mf", "appguard.mf", UnityEditor.iOS.Xcode.PBXSourceTree.Source));

			File.WriteAllText (projPath, proj.WriteToString ());
        }
#endif
    }

#if UNITY_IPHONE || UNITY_IOS
    private static List<string> ReadSKAdNetworkIdentifiersFromXML()
    {
        List<string> skAdNetworkItems = new List<string>();

        string path = Path.Combine(Application.dataPath, SKADNETWORKS_RELATIVE_PATH);

        try
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException();
            }
            using (FileStream fs = File.OpenRead(path))
            {
                XmlDocument document = new XmlDocument();
                document.Load(fs);

                XmlNode root = document.FirstChild;

                XmlNodeList nodes = root.SelectNodes(KEY_SK_ADNETWORK_ID);
                foreach (XmlNode node in nodes)
                {
                    skAdNetworkItems.Add(node.InnerText);
                }
            }
        }
#pragma warning disable 0168
        catch (FileNotFoundException e)
#pragma warning restore 0168
        {
            Debug.LogWarning("SKAdNetworkItems.xml not found");
        }
        catch (IOException e)
        {
            Debug.LogWarning("Failed to read SKAdNetworkIds.xml: " + e.Message);
        }

        return skAdNetworkItems;
    }


    private static void AddSKAdNetworkIdentifier(PlistDocument document, List<string> skAdNetworkIds)
    {
        PlistElementArray array = GetSKAdNetworkItemsArray(document);
        if (array != null)
        {
            foreach (string id in skAdNetworkIds)
            {
                if (!ContainsSKAdNetworkIdentifier(array, id))
                {
                    PlistElementDict added = array.AddDict();
                    added.SetString(KEY_SK_ADNETWORK_ID, id);
                }
            }
        }
        else
        {
            Debug.LogWarning("SKAdNetworkItems element already exists in Info.plist, but is not an array.");
        }
    }

    private static PlistElementArray GetSKAdNetworkItemsArray(PlistDocument document)
    {
        PlistElementArray array;
        if (document.root.values.ContainsKey(KEY_SK_ADNETWORK_ITEMS))
        {
            try
            {
                PlistElement element;
                document.root.values.TryGetValue(KEY_SK_ADNETWORK_ITEMS, out element);
                array = element.AsArray();
            }
#pragma warning disable 0168
            catch (Exception e)
#pragma warning restore 0168
            {
                // The element is not an array type.
                array = null;
            }
        }
        else
        {
            array = document.root.CreateArray(KEY_SK_ADNETWORK_ITEMS);
        }
        return array;
    }

    private static bool ContainsSKAdNetworkIdentifier(PlistElementArray skAdNetworkItemsArray, string id)
    {
        foreach (PlistElement elem in skAdNetworkItemsArray.values)
        {
            try
            {
                PlistElementDict elemInDict = elem.AsDict();
                PlistElement value;
                bool identifierExists = elemInDict.values.TryGetValue(KEY_SK_ADNETWORK_ID, out value);

                if (identifierExists && value.AsString().Equals(id))
                {
                    return true;
                }
            }
#pragma warning disable 0168
            catch (Exception e)
#pragma warning restore 0168
            {
                // Do nothing
            }
        }

        return false;
    }



    /** 
     * set up AppGuard SDK for PlayerSetting.ios.sdkversion
     */
    private static void SetUpPlayerSettingIosSdkVersion(BuildTarget target, string targetGuid, string path)
    {
        string projPath = PBXProject.GetPBXProjectPath(path);

        PBXProject pBXProject = new PBXProject();

        pBXProject.ReadFromString(File.ReadAllText(projPath));

        string unityProPath = Application.dataPath;
        int isUsedAppGuardSdkType = 0x00;
        var fileName = "Plugins/iOS/AppGuard/AppGuardCore.framework";

        Debug.Log("AA :" + Path.Combine(unityProPath, fileName));

        if (Directory.Exists(Path.Combine(unityProPath, fileName)) == true)
        {
            isUsedAppGuardSdkType |= 0x01;
        }
        fileName = "Plugins/iOS/AppGuard/AppGuardCore.xcframework/ios-arm64_armv7/AppGuardCore.framework";
        if (Directory.Exists(Path.Combine(unityProPath, fileName)) == true)
        {
            isUsedAppGuardSdkType |= 0x02;
        }
        fileName = "Plugins/iOS/AppGuard/AppGuardCore.xcframework/ios-arm64/AppGuardCore.framework";
        if (Directory.Exists(Path.Combine(unityProPath, fileName)) == true)
        {
            isUsedAppGuardSdkType |= 0x04;
        }
        if (isUsedAppGuardSdkType == 0x00)
        {
            Debug.LogError("AppGuard SDK does not exist in your Unity project's Plugins Folder");
            return;
        }
        if (isUsedAppGuardSdkType == 0x03 || isUsedAppGuardSdkType > 0x04)
        {
            Debug.LogError("Duplicate AppGuard SDK were found in your Unity project's Plugins Folder");
            return;
        }

        if (isUsedAppGuardSdkType == 0x01)
        {
            string xcframeworkPath = $"Frameworks/Plugins/iOS/AppGuardCore.xcframework";
            string removeSdk = $"{xcframeworkPath}/ios-arm64";

            SearchAndRemoveUnUsedAppGuardSDK(pBXProject, targetGuid, path, removeSdk);
            removeSdk = $"{xcframeworkPath}/ios-arm64_x86_64-simulator";
            SearchAndRemoveUnUsedAppGuardSDK(pBXProject, targetGuid, path, removeSdk);
            removeSdk = $"{xcframeworkPath}/ios-arm64_armv7";
            SearchAndRemoveUnUsedAppGuardSDK(pBXProject, targetGuid, path, removeSdk);
            removeSdk = $"{xcframeworkPath}/ios-arm64_i386_x86_64-simulator";
            SearchAndRemoveUnUsedAppGuardSDK(pBXProject, targetGuid, path, removeSdk);

        }
        else if (isUsedAppGuardSdkType == 0x02)
        {
            string xcframeworkPath = $"Frameworks/Plugins/iOS/AppGuardCore.xcframework";

            string usedSimulatorPath = $"{xcframeworkPath}/ios-arm64_i386_x86_64-simulator";
            string usedDevicePath = $"{xcframeworkPath}/ios-arm64_armv7";
            string unusedSDKPath = string.Empty;
            if (PlayerSettings.iOS.sdkVersion == iOSSdkVersion.DeviceSDK)
            {
                unusedSDKPath = usedSimulatorPath;
            }
            else
            {
                unusedSDKPath = usedDevicePath;
            }
            SearchAndRemoveUnUsedAppGuardSDK(pBXProject, targetGuid, path, unusedSDKPath);

            string removeSdk = $"{xcframeworkPath}/ios-arm64";
            SearchAndRemoveUnUsedAppGuardSDK(pBXProject, targetGuid, path, removeSdk);
            removeSdk = $"{xcframeworkPath}/ios-arm64_x86_64-simulator";
            SearchAndRemoveUnUsedAppGuardSDK(pBXProject, targetGuid, path, removeSdk);
            removeSdk = $"Frameworks/Plugins/iOS/AppGuardCore.framework";
            SearchAndRemoveUnUsedAppGuardSDK(pBXProject, targetGuid, path, removeSdk);

        }
        else if (isUsedAppGuardSdkType == 0x04)
        {
            string xcframeworkPath = $"Frameworks/Plugins/iOS/AppGuardCore.xcframework";

            string usedSimulatorPath = $"{xcframeworkPath}/ios-arm64_x86_64-simulator";
            string usedDevicePath = $"{xcframeworkPath}/ios-arm64";
            string unusedSDKPath = string.Empty;
            if (PlayerSettings.iOS.sdkVersion == iOSSdkVersion.DeviceSDK)
            {
                unusedSDKPath = usedSimulatorPath;
            }
            else
            {
                unusedSDKPath = usedDevicePath;
            }
            SearchAndRemoveUnUsedAppGuardSDK(pBXProject, targetGuid, path, unusedSDKPath);

            string removeSdk = $"{xcframeworkPath}/ios-arm64_armv7";
            SearchAndRemoveUnUsedAppGuardSDK(pBXProject, targetGuid, path, removeSdk);
            removeSdk = $"{xcframeworkPath}/ios-arm64_i386_x86_64-simulator";
            SearchAndRemoveUnUsedAppGuardSDK(pBXProject, targetGuid, path, removeSdk);
            removeSdk = $"Frameworks/Plugins/iOS/AppGuardCore.framework";
            SearchAndRemoveUnUsedAppGuardSDK(pBXProject, targetGuid, path, removeSdk);
        }
    }

    /** 
     * search and remove unused AppGuard Sdk
     */
    private static void SearchAndRemoveUnUsedAppGuardSDK(PBXProject pBXProject, string targetGuid, string path, string removeSdk)
    {
        if (Directory.Exists($"{path}/{removeSdk}"))
        {
            Directory.Delete($"{path}/{removeSdk}", true);
            var frameworkPath = $@"{removeSdk}/AppGuardCore.framework";
            var guid = pBXProject.FindFileGuidByProjectPath(frameworkPath);

            pBXProject.RemoveFileFromBuild(targetGuid, guid);
            pBXProject.RemoveFrameworkFromProject(targetGuid, frameworkPath);

            string removeFrameworkSearchPaths = $@"$(PROJECT_DIR)/{removeSdk}";
            pBXProject.UpdateBuildProperty(targetGuid, "FRAMEWORK_SEARCH_PATHS", new string[] { "$(inherited)" }, new string[] { removeFrameworkSearchPaths });

#if UNITY_2019_3_OR_NEWER
            var unityFrameworkGuid = pBXProject.GetUnityFrameworkTargetGuid();
            if (unityFrameworkGuid != null)
            {
                pBXProject.RemoveFileFromBuild(unityFrameworkGuid, guid);
                pBXProject.RemoveFrameworkFromProject(unityFrameworkGuid, frameworkPath);
                pBXProject.UpdateBuildProperty(unityFrameworkGuid, "FRAMEWORK_SEARCH_PATHS", new string[] { "$(inherited)" }, new string[] { removeFrameworkSearchPaths });
            }
#endif
        }
    }
#endif



    enum Position { Begin, End, Pause, Return };
    static string rn = "\n";

    private static void InsertIntoControllerClass(string projectPath)
    {
        string filepath = projectPath + "/Classes/UnityAppController.mm";

        string[] import = { "#import <AppGuardCore/AppGuard.h>" + rn + "#import <AppGuardCore/AppGuardDefine.h>" };
        var methodSignatures = new string[]
        {
            "- (BOOL)application:(UIApplication*)application didFinishLaunchingWithOptions:(NSDictionary*)launchOptions",
        };
        var valuesToAppend = new string[]
        {
            rn + "     APPGUARD_INIT(APPGUARDAPPCALLBACK);" + rn
        };
        var positionsInMethod = new Position[]
        {
            Position.Begin,
        };

        PostBuildTrigger.InsertCodeIntoClass(filepath, import, methodSignatures, valuesToAppend, positionsInMethod);
    }

    private static void InsertIntoControllerClass2(string projectPath)
    {
        string filepath = projectPath + "/Classes/UnityAppController.mm";

        string[] import = { };
        var methodSignatures = new string[]
        {
            "- (void)applicationDidEnterBackground:(UIApplication*)application",
        };
        var valuesToAppend = new string[]
        {
            rn + "     APPGUARD_DIDENTERBACKGROUND;" + rn
        };
        var positionsInMethod = new Position[]
        {
            Position.Begin,
        };

        PostBuildTrigger.InsertCodeIntoClass(filepath, import, methodSignatures, valuesToAppend, positionsInMethod);
    }


    private static void UserAddmethods(string projectPath)
    {
        string filepath = projectPath + "/Classes/UnityAppController.mm";

        var beforeCode = new string[]
        {
            "- (void)applicationDidEnterBackground:(UIApplication*)application",
        };
        var afterCode = new string[]
        {
            "static void APPGUARDAPPCALLBACK(int type,  int code,  const char *desc) {" + rn + "if (type == APPGUARD_TYPE_KILL) {" + rn + "}" + rn +
            "}" + rn +rn +

             "- (void) applicationDidEnterBackground:(UIApplication*) application"
         };

        PostBuildTrigger.ReplaceCode(filepath, beforeCode, afterCode);
    }


    private static void InsertCodeIntoClass(string filePath, string[] imports, string[] methodSignatures, string[] valuesToAppend, Position[] positionsInMethod)
    {
        if (!File.Exists(filePath))
            return;

        string fileContent = File.ReadAllText(filePath);
        List<int> ignoredIndices = new List<int>();

        for (int n = 0; n < valuesToAppend.Length; ++n)
        {
            string val = valuesToAppend[n];

            if (fileContent.Contains(val))
                ignoredIndices.Add(n);
        }

        string[] fileLines = File.ReadAllLines(filePath);
        List<string> newContents = new List<string>();
        bool found = false;
        int foundIndex = -1;
        int braceCount = 0;

        if (imports != null)
        {
            for (int i = 0; i < imports.Length; i++)
                newContents.Add(imports[i]);
        }

        foreach (string line in fileLines)
        {
            if (imports != null)
            {
                string targetSTR = line.Trim();
                bool isContinue = false;
                for (int i = 0; i < imports.Length; i++)
                {
                    if (targetSTR.Contains(imports[i].Trim()))
                    {
                        isContinue = true;
                        break;
                    }
                }

                if (isContinue)
                    continue;
            }

            newContents.Add(line + rn);
            for (int n = 0; n < methodSignatures.Length; ++n)
            {
                if ((line.Trim().Equals(methodSignatures[n])) && !ignoredIndices.Contains(n))
                {
                    foundIndex = n;
                    found = true;
                    braceCount = 0;
                }
            }

            if (found)
            {
                if (line.Trim().Equals("{"))
                    braceCount += 1;

                if ((positionsInMethod[foundIndex] == Position.Begin) && line.Trim().Equals("{"))
                {
                    newContents.Add(valuesToAppend[foundIndex] + rn);
                    found = false;
                }
                else if ((positionsInMethod[foundIndex] == Position.End) && line.Trim().Equals("}"))
                {
                    if (1 < braceCount)
                    {
                        braceCount -= 1;
                    }
                    else
                    {
                        newContents = newContents.GetRange(0, newContents.Count - 1);
                        newContents.Add(valuesToAppend[foundIndex] + rn + "}" + rn);
                        found = false;
                    }
                }
                else if ((positionsInMethod[foundIndex] == Position.Pause) && line.Trim().Equals("UnitySetPlayerFocus(1);"))
                {
                    newContents.Add(valuesToAppend[foundIndex] + rn);
                    found = false;
                }
                else if ((positionsInMethod[foundIndex] == Position.Return) && (line.Trim().Equals("return;") || line.Trim().Equals("return YES;") || line.Trim().Equals("return NO;")))
                {
                    newContents = newContents.GetRange(0, newContents.Count - 1);
                    newContents.Add(valuesToAppend[foundIndex] + rn + line + rn);
                    found = false;
                }
            }
        }

        string output = string.Join("", newContents.ToArray());
        File.WriteAllText(filePath, output);
    }


    private static void ReplaceCode(string filePath, string[] beforeString, string[] afterString)
    {
        if (!File.Exists(filePath))
            return;

        string fileContent = File.ReadAllText(filePath);

        for (int i = 0; i < beforeString.Length; i++)
        {
            fileContent = fileContent.Replace(beforeString[i], afterString[i]);
        }

        File.WriteAllText(filePath, fileContent);
    }
}
