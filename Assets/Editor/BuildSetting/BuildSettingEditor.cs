using Newtonsoft.Json;
using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
public class BuildSettingEditor : EditorWindow
{
    public static BuildSettingEditor window = null;

    [MenuItem("BuildSetting/Build Setting Window &B", false, 1)]
    static void OpenWindow()
    {
        if (window != null)
            return;

        window = CreateInstance<BuildSettingEditor>();

        window.titleContent.text = "Build Setting";
        window.ShowUtility();
    }

    void OnEnable()
    {
        LoadData();
    }

    GUIStyle boxStyle;
    Vector2 helperListPos;
    Vector2 helperDatailPos;
    ReorderableList reorderableList;

    public static GUIStyle bold;
    public static GUIStyle bold2;

    public static BuildSettingItem an;
    public static int selGridInt = 0;
    public string[] selStrings = new string[] { "DEVELOPMENT BUILD", "RELEASE BUIULD" };

    static void LoadData()
    {
        an = new BuildSettingItem();

        if(selGridInt == 0)
        {
            an.Load(DevFilePath);
        } 
        else
        {
            an.Load(ReleaseFilePath);
        }     

        if (bold == null)
        {
            bold = new GUIStyle();
            bold.fontStyle = FontStyle.Bold;
            bold.richText = true;
            bold.fontSize = 28;
        }

        if (bold2 == null)
        {
            bold2 = new GUIStyle();
            bold2.fontStyle = FontStyle.Bold;
            bold2.richText = true;
            bold2.fontSize = 18;
        }
    }

    public static string DevFilePath
    {
        get
        {
            if (EditorUserBuildSettings.selectedBuildTargetGroup == BuildTargetGroup.Android)
            {
                return Application.dataPath + "/Editor/BuildSetting/Data/Dev_Android.json";
            }
            else
            {
                return Application.dataPath + "/Editor/BuildSetting/Data/Dev_iOS.json";
            }
        }
    }

    public static string ReleaseFilePath
    {
        get
        {
            if (EditorUserBuildSettings.selectedBuildTargetGroup == BuildTargetGroup.Android)
            {
                return Application.dataPath + "/Editor/BuildSetting/Data/Release_Android.json";
            }
            else
            {
                return Application.dataPath + "/Editor/BuildSetting/Data/Release_iOS.json";
            }
        }
    }


    void OnGUI()
    {
        if (EditorApplication.isCompiling == true)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontStyle = FontStyle.Bold;
            style.fontSize = 40;
            
            GUILayout.FlexibleSpace();
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            GUILayout.Label("Compiling...", style);
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            GUILayout.FlexibleSpace();
            return;
        }

        if (this.boxStyle == null)
        {
            this.boxStyle = new GUIStyle(GUI.skin.box);
            this.boxStyle.margin = new RectOffset(0, 0, 0, 0);
            this.boxStyle.padding = new RectOffset(0, 0, 0, 0);
        }
        EditorGUILayout.BeginHorizontal();
        {
            this.helperListPos = EditorGUILayout.BeginScrollView(this.helperListPos, GUILayout.Width(240F));
            {
                if (this.reorderableList != null)
                    this.reorderableList.DoLayoutList();

                GUIStyle style = new GUIStyle(GUI.skin.button);
                style.fontStyle = FontStyle.Bold;
                style.fontSize = 15;

                int preSelGridInt = selGridInt;

                selGridInt = GUI.SelectionGrid(new Rect(5, 5, 230, 200), selGridInt, selStrings, 1, style);

                if (preSelGridInt != selGridInt)
                {
                    if (selGridInt == 0)
                    {
                        LoadData();
                    }
                    else
                    {
                        LoadData();
                    }
                }
            }
            EditorGUILayout.EndScrollView();
        }

        _scrollPos = GUILayout.BeginScrollView(_scrollPos);


        an.Update();


        GUILayout.Label("<color=#bfff00>[File Name]</color>", bold2);
        StringBuilder fileName = new StringBuilder();
        fileName.Append(CommonProcessController.GetResourceAppName());
        fileName.Append('_');
        fileName.Append(an.buildData.bundleVersion);
        fileName.Append('.');
        fileName.Append(an.buildData.buildNumber);
        fileName.Append('_');
        fileName.Append(an.buildData.bundleVersionCode);
        fileName.Append('_');
        if (selGridInt == 0)
        {
            fileName.Append("Dev");
        }
        else
        {
            fileName.Append("Release");
        }

        GUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("File Name : ", fileName.ToString());

       // GUILayout.FlexibleSpace();
        if (GUILayout.Button("COPY", GUILayout.Width(100)))
        {
            clipboard = fileName.ToString();
        }
        //GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        GUILayout.EndScrollView();

        EditorGUILayout.EndHorizontal();


        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();

        if (selGridInt == 0)
        {
            GUI.backgroundColor = Color.green;
        }
        else
        {
            GUI.backgroundColor = Color.red;
        }
        if (GUILayout.Button("APPLY", GUILayout.Width(300), GUILayout.Height(50)))
        {
            if (EditorUtility.DisplayDialog("", "빌드 셋팅을 적용하시겠습니까?", "확인", "취소"))
            {
                OnApplyToCurrentSettings();
            }
        }
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        GUILayout.Space(50f);
    }

    protected TextEditor copyText = new TextEditor();
    protected string clipboard
    {
        get
        {
            //copyText.Paste();
            return copyText.text;
        }
        set
        {
            copyText.text = value;
            copyText.OnFocus();
            copyText.Copy();
        }
    }


    Vector2 _scrollPos = Vector2.zero;


    public void OnApplyToCurrentSettings()
    {
        OnDataSave();

        PlayerSettings.bundleVersion = an.buildData.bundleVersion;
        PlayerSettings.productName = an.buildData.productName;

        if (BuildTargetGroup.Android == an.buildData.buildTargetGroup)
        {
            PlayerSettings.Android.bundleVersionCode = an.buildData.bundleVersionCode;

            if (!string.IsNullOrEmpty(an.buildData.keystoreName))
            {
                PlayerSettings.Android.keystoreName = an.buildData.keystoreName;
                PlayerSettings.Android.keystorePass = an.buildData.keystorePass;
                PlayerSettings.Android.keyaliasName = an.buildData.keyaliasName;
                PlayerSettings.Android.keyaliasPass = an.buildData.keyaliasPass;
            }

            SBDebug.Log(string.Format("<color=green>{0} Save Successd</color>", an.buildData.buildTargetGroup.ToString()));
        }

        PlayerSettings.SetScriptingDefineSymbolsForGroup(an.buildData.buildTargetGroup, an.buildData.selectedDefineString);

        if (BuildTargetGroup.iOS == an.buildData.buildTargetGroup)
        {
            PlayerSettings.iOS.buildNumber = string.Format("{0}.{1}", an.buildData.bundleVersion, an.buildData.buildNumber);
            PlayerSettings.iOS.appleDeveloperTeamID = an.buildData.appleDeveloperTeamID;
            PlayerSettings.iOS.iOSManualProvisioningProfileType = an.buildData.provisioningProfileType;
        }
    }

    public void OnDataSave()
    {
        if (selGridInt == 0)
        {
            an.Save(DevFilePath);
        }
        else
        {
            an.Save(ReleaseFilePath);
        }
    }


    public class BuildSettingItem
    {
        public class BuildSettingItemData
        {
            public BuildTargetGroup buildTargetGroup;
            public string name = "BuildSetting";
            public string bundleIdentifier;
            public string bundleVersion;
            public int bundleVersionCode;
            public int buildNumber;

            public string appleDeveloperTeamID;
            public ProvisioningProfileType provisioningProfileType;

            public string productName;

            public string keystoreName;
            public string keystorePass;
            public string keyaliasName;
            public string keyaliasPass;

            public bool isSBDebug;
            public bool isEnableSelectServer;
            public bool isAppGuard;
            public string selectedDefineString;

            [JsonIgnore]
            public MonoScript customBuildPipline;
            public string customBuildPiplineScriptPath;
        }


        public BuildSettingItemData buildData;


        public void Update()
        {
            if (EditorApplication.isCompiling == true)
            {
                return;
            }

            GUILayout.Space(14f);
            GUILayout.Label("<color=yellow>[BASIC SETTING]</color>", bold);
            EditorGUI.indentLevel++;
            GUILayout.Space(6f);
            BuildTargetGroup btg = (BuildTargetGroup)EditorGUILayout.EnumPopup("Build Target Group : ", buildData.buildTargetGroup);
            if (buildData.buildTargetGroup != btg)
            {
                buildData.buildTargetGroup = btg;
            }

            GUILayout.Space(14f);
            GUILayout.Label("<color=white>[Identification]</color>", bold2);
            string bid = EditorGUILayout.TextField("Bundle Identifier : ", buildData.bundleIdentifier);
            if (buildData.bundleIdentifier != bid)
            {
                buildData.bundleIdentifier = bid;
            }

            string pname = EditorGUILayout.TextField("Product Name : ", buildData.productName);
            if (buildData.productName != pname)
            {
                buildData.productName = pname;
            }

            string bver = EditorGUILayout.TextField("Bundle Version : ", buildData.bundleVersion);
            if (buildData.bundleVersion != bver)
            {
                buildData.bundleVersion = bver;
            }

            if (BuildTargetGroup.Android == buildData.buildTargetGroup)
            {
                int bcode = EditorGUILayout.IntField("Bundle Version Code : ", buildData.bundleVersionCode);
                if (buildData.bundleVersionCode != bcode)
                {
                    buildData.bundleVersionCode = bcode;
                }
            }

            int bnum = EditorGUILayout.IntField("Build Number : ", buildData.buildNumber);
            if (buildData.buildNumber != bnum)
            {
                buildData.buildNumber = bnum;
            }

            if (BuildTargetGroup.iOS == buildData.buildTargetGroup)
            {
                string ateam = EditorGUILayout.TextField("TeamID : ", buildData.appleDeveloperTeamID);
                if (buildData.appleDeveloperTeamID != ateam)
                {
                    buildData.appleDeveloperTeamID = ateam;
                }

                ProvisioningProfileType ppt = (ProvisioningProfileType)EditorGUILayout.EnumPopup("Profile Type : ", buildData.provisioningProfileType);
                if (buildData.provisioningProfileType != ppt)
                {
                    buildData.provisioningProfileType = ppt;
                }
            }


            if (BuildTargetGroup.Android == buildData.buildTargetGroup)
            {
                GUILayout.Space(14f);
                GUILayout.Label("<color=white>[Keystore]</color>", bold2);
                GUILayout.BeginHorizontal();
               
                GUI.enabled = false;
                EditorGUILayout.TextField("Keystore Name : ", buildData.keystoreName);
                GUI.enabled = true;
                if (GUILayout.Button("SELECT", GUILayout.Width(100)))
                {
                    string path = EditorUtility.OpenFilePanel("KEYSTORE", buildData.keystoreName, "keystore");
                    if (buildData.keystoreName != path)
                        buildData.keystoreName = path;
                }
                GUILayout.EndHorizontal();

                if (!string.IsNullOrEmpty(buildData.keystoreName))
                {
                    string value;
                    value = EditorGUILayout.TextField("Keystore Pass : ", buildData.keystorePass);
                    if (buildData.keystorePass != value)
                    {
                        buildData.keystorePass = value;
                    }
                    value = EditorGUILayout.TextField("Keyalias Name : ", buildData.keyaliasName);
                    if (buildData.keyaliasName != value)
                    {
                        buildData.keyaliasName = value;
                    }
                    value = EditorGUILayout.TextField("Keyalias Pass : ", buildData.keyaliasPass);
                    if (buildData.keyaliasPass != value)
                    {
                        buildData.keyaliasPass = value;
                    }
                }
            }

          
            GUILayout.Space(14f);
            GUILayout.Label("<color=white>[Script Compilation]</color>", bold2);
            EditorGUIUtility.labelWidth = 200f;
            string sds = EditorGUILayout.TextField("Scripting Define Symbols : ", buildData.selectedDefineString);
            // NOTE : scriptingDefineSymbols을 직접 수정할때 들어옴.


            isSBDebug = EditorGUILayout.Toggle(new GUIContent("- " + "SBDebug", "SBDebug 기능을 사용할지. false 면 모든 기본적인 로그 표시도 안되게 구현함."), buildData.isSBDebug);
            if (isSBDebug)
            {
                if(!sds.Contains("SBDebug;"))
                {
                    sds = sds + "SBDebug;";
                }
            }
            else
            {
                if (sds.Contains("SBDebug;"))
                {
                    sds = sds.Replace("SBDebug;", "");
                }
            }
            buildData.isSBDebug = isSBDebug;

            isEnableSelectServer = EditorGUILayout.Toggle(new GUIContent("- " + "ENABLE_SELECT_SERVER", "설치 된 앱을 처음 실행시, 접속 할 서버 선택창을 띄우는 기능"), buildData.isEnableSelectServer);
            if (isEnableSelectServer)
            {
                if (!sds.Contains("ENABLE_SELECT_SERVER;"))
                {
                    sds = sds + "ENABLE_SELECT_SERVER;";
                }
            }
            else
            {
                if (sds.Contains("ENABLE_SELECT_SERVER;"))
                {
                    sds = sds.Replace("ENABLE_SELECT_SERVER;", "");
                }
            }
            buildData.isEnableSelectServer = isEnableSelectServer;

            isAppGuard = EditorGUILayout.Toggle(new GUIContent("- " + "APP_GUARD", "앱 가드 기능을 사용할지 말지. 사용하면 추가 작업이 필요."), buildData.isAppGuard);
            if (isAppGuard)
            {
                if (!sds.Contains("APP_GUARD;"))
                {
                    sds = sds + "APP_GUARD;";
                }
            }
            else
            {
                if (sds.Contains("APP_GUARD;"))
                {
                    sds = sds.Replace("APP_GUARD;", "");
                }
            }
            buildData.isAppGuard = isAppGuard;

            if (!sds.Contains("UNITY_POST_PROCESSING_STACK_V2;"))
            {
                sds = sds + "UNITY_POST_PROCESSING_STACK_V2;";
            }

            if (buildData.selectedDefineString != sds)
            {
                buildData.selectedDefineString = sds;
            }

            EditorGUILayout.Separator();
            EditorGUILayout.Separator();
        }

        bool isSBDebug;
        bool isEnableSelectServer;
        bool isAppGuard;

        public void Save(string path)
        {
            try
            {
                string dirName = Path.GetDirectoryName(path);
                if (!Directory.Exists(dirName))
                    Directory.CreateDirectory(dirName);

                if (BuildTargetGroup.Android != buildData.buildTargetGroup)
                    buildData.bundleVersionCode = 0;

                string value = ToJson();
                File.WriteAllText(path, value, Encoding.UTF8);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
        public void Load(string path)
        {
            try
            {
                string dirName = Path.GetDirectoryName(path);
                if (!Directory.Exists(dirName))
                    Directory.CreateDirectory(dirName);
                if (File.Exists(path))
                {
                    string value = File.ReadAllText(path, Encoding.UTF8);
                    FromJson(value);
                }
                else
                {
                    buildData = new BuildSettingItemData();
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
        public string ToJson()
        {
            buildData.customBuildPiplineScriptPath = AssetDatabase.GetAssetPath(buildData.customBuildPipline);
            return JsonConvert.SerializeObject(buildData, Formatting.Indented);
        }

        public void FromJson(string jsonString)
        {
            buildData = JsonConvert.DeserializeObject<BuildSettingItemData>(jsonString);
            buildData.customBuildPipline = (MonoScript)AssetDatabase.LoadAssetAtPath(buildData.customBuildPiplineScriptPath, typeof(MonoScript));
        }
    }
}

