using UnityEditor;
using UnityEditor.Callbacks;

#if UNITY_IOS
using System.IO;
using UnityEditor.iOS.Xcode;
#endif


public class PostBuildStep
{
    const string TrackingDescription =
        "This identifier will be used to personalize ads. ";

    // sets [NSUserTrackingUsageDescription]
    [PostProcessBuild(0)]
    public static void OnPostprocessBuild(BuildTarget buildTarget, string pathToXcode)
    {
        if (buildTarget == BuildTarget.iOS)
        {
            AddToPList(pathToXcode);
        }
    }

    static void AddToPList(string pathToXcode)
    {
#if UNITY_IOS
        PlistDocument pListObj = new PlistDocument();
        string pListPath = pathToXcode + "/Info.plist";

        pListObj.ReadFromString(File.ReadAllText(pListPath));
        PlistElementDict pListRoot = pListObj.root;

        pListRoot.SetString("NSUserTrackingUsageDescription", TrackingDescription);
        File.WriteAllText(pListPath, pListObj.WriteToString());
#endif
    }
}