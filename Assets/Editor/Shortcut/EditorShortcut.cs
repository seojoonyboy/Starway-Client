#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class EditorShortcut : EditorWindow
{
    // 게임플레이 할때 시작씬인 EntryScene 씬 으로 빠르게 가기위해 설정.
    [MenuItem("Shortcuts/Open EntryScene &1", false, 1)]
    static void OpenScene()
    {
        if (EditorSceneManager.GetActiveScene().name.CompareTo("EntryScene") != 0)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/EntryScene.unity");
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
        if(EditorUtility.DisplayDialog("", "모든 PlayerPrefs 삭제를 진행하시겠습니까?", "OK", "CANCEL"))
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
}
#endif
