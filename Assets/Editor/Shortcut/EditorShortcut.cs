#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class EditorShortcut : EditorWindow
{

    [MenuItem("Shortcuts/Select BuildNumberAsset &_`", false, 0)]
    static void SelectBuildNumberAsset()
    {
        Object obj = AssetDatabase.LoadAssetAtPath<Object>("Assets/BuildNumber.asset");

        Selection.activeObject = obj;
    }

    // 게임플레이 할때 시작씬인 EntryScene 씬 으로 빠르게 가기위해 설정.
    [MenuItem("Shortcuts/Open EntryScene &1", false, 1)]
    static void OpenScene()
    {
        if (EditorSceneManager.GetActiveScene().name.CompareTo("EntryScene") != 0)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/EntryScene.unity");
        }
    }

    // 게임플레이 할때 시작씬인 InGameLoading 씬 으로 빠르게 가기위해 설정.
    [MenuItem("Shortcuts/Open RhythmInGameLoading &Q", false, 1)]
    static void OpenRhythmScene()
    {
        if (EditorSceneManager.GetActiveScene().name.CompareTo("RhythmInGameLoading") != 0)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Rhythm/RhythmInGameLoading.unity");
        }
    }

    // 게임플레이 할때 RhythmInGame 씬 으로 빠르게 가기위해 설정.
    [MenuItem("Shortcuts/Open RhythmInGame &W", false, 1)]
    static void OpenRhythmInGameScene()
    {
        if (EditorSceneManager.GetActiveScene().name.CompareTo("RhythmInGame") != 0)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Rhythm/RhythmInGame.unity");
        }
    }

    // 씬 수정 작업을 할때 빠르게 프로젝트뷰에 Scenes 폴더로 가기위해 설정.
    [MenuItem("Shortcuts/Foucs Scenes Folder &2", false, 2)]
    private static void SelectFolder()
    {
        EditorUtility.FocusProjectWindow();

        Object obj = AssetDatabase.LoadAssetAtPath<Object>("Assets/Scenes/Game.unity");

        Selection.activeObject = obj;
    }

    // PersistentDataPath 폴더를 빠르게 띄우기위해 설정.
    [MenuItem("Shortcuts/Open PersistentDataPath &3", false, 3)]
    static void OpenPersistentDataPath()
    {
        System.Diagnostics.Process.Start(Application.persistentDataPath);
    }


    // PlayerPrefs.DeleteAll(); 진행 단축키.
    [MenuItem("Shortcuts/Delete All PlayerPrefs &0", false, 4)]
    static void DeleteAllPlayerPrefs()
    {
        if (EditorUtility.DisplayDialog("", "모든 PlayerPrefs 삭제를 진행하시겠습니까?", "OK", "CANCEL"))
        {

            int currentVersion = 0;
            if (PlayerPrefs.HasKey("AssetVersion"))
            {
                currentVersion = PlayerPrefs.GetInt("AssetVersion");
            }

            PlayerPrefs.DeleteAll();
            EditorUtility.DisplayDialog("성공", "모든 PlayerPrefs 삭제 완료.", "OK");

            PlayerPrefs.SetInt("AssetVersion", currentVersion);
        }
    }

    // Application.persistentDataPath 폴더 삭제.
    [MenuItem("Shortcuts/Delete PersistentDataPath Folder", false, 100)]
    static void DeletePersistentDataPath()
    {
        if (EditorUtility.DisplayDialog("", "PersistentDataPath 폴더 삭제를 진행하시겠습니까?", "OK", "CANCEL"))
        {
            if (Directory.Exists(Application.persistentDataPath))
            {
                Directory.Delete(Application.persistentDataPath, true);
                if (PlayerPrefs.HasKey("AssetVersion"))
                {
                    PlayerPrefs.DeleteKey("AssetVersion");
                }
                EditorUtility.DisplayDialog("성공", "PersistentDataPath 폴더 삭제 완료.", "OK");
            }
        }
    }


    // Application.persistentDataPath 폴더 삭제.
    [MenuItem("Shortcuts/Save Prefabs in Scene", false, 100)]
    static void SavePrefabs()
    {
        if (EditorUtility.DisplayDialog("", "프리팹을 저장하시겠습니까?", "OK", "CANCEL"))
        {
            var rootObject = EditorSceneManager.GetActiveScene().GetRootGameObjects();

            foreach (GameObject gameObject in rootObject)
            {
                var prefabPath = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(gameObject);

                // Create the new Prefab and log whether Prefab was saved successfully.
                bool prefabSuccess;

                PrefabUtility.SaveAsPrefabAssetAndConnect(gameObject, prefabPath, InteractionMode.AutomatedAction, out prefabSuccess);
                if (prefabSuccess == true)
                    Debug.Log("Prefab was saved successfully");
                else
                    Debug.Log("Prefab failed to save" + prefabSuccess);
            }

        }
    }

    // 텍스쳐 셋팅 변경을 위해.
    [MenuItem("Shortcuts/Auto Texture Setting &4", false, 3)]
    private static void AutoTextureSetting()
    {
        if (EditorUtility.DisplayDialog("", "이미지 설정을 변경하시겠습니까? ", "OK", "CANCEL"))
        {
            EditorUtility.FocusProjectWindow();

            for (int i = 0; i < Selection.objects.Length; i++)
            {
                if (Selection.objects[i] is Texture2D)
                {
                    string sAssetPath = AssetDatabase.GetAssetPath(Selection.objects[i].GetInstanceID());
                    TextureImporter importer = AssetImporter.GetAtPath(sAssetPath) as TextureImporter;

                    int width = ((Texture2D)Selection.objects[i]).width;
                    int height = ((Texture2D)Selection.objects[i]).height;

                    int textureSize = 2048;

                    if(IsMaxTextureSize(1024, width, height, ref textureSize)) { }
                    else if (IsMaxTextureSize(512, width, height, ref textureSize)) { }
                    else if (IsMaxTextureSize(256, width, height, ref textureSize)) { }
                    else if (IsMaxTextureSize(128, width, height, ref textureSize)) { }
                    else if (IsMaxTextureSize(64, width, height, ref textureSize)) { }
                    else if (IsMaxTextureSize(32, width, height, ref textureSize)) { }
                    else if (IsMaxTextureSize(16, width, height, ref textureSize)) { }
                 
                    importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                    {
                        overridden = true,
                        name = "Android",
                        maxTextureSize = textureSize,
                        format = TextureImporterFormat.ASTC_6x6,
                        textureCompression = TextureImporterCompression.Compressed,
                        resizeAlgorithm = TextureResizeAlgorithm.Mitchell
                    });

                    importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                    {
                        overridden = true,
                        name = "iPhone",
                        maxTextureSize = textureSize,
                        format = TextureImporterFormat.ASTC_6x6,
                        textureCompression = TextureImporterCompression.Compressed,
                        resizeAlgorithm = TextureResizeAlgorithm.Mitchell
                    });

                    importer.SaveAndReimport();
                }
            }
        }    
    }

    private static bool IsMaxTextureSize(int size, int width, int height, ref int maxSize)
    {
        if (width > size || height > size)
        {
            maxSize = size * 2;
            return true;
        }

        return false;
    }
}
#endif
