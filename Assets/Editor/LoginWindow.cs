using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
public class LoginWindow : EditorWindow
{
    bool guestEnabled;
    string GUEST;
    string REFRESH_TOKEN;
    string REFRESH_TOKEN_EXPIRES_IN;

    [MenuItem("Special/Login")]
    static void Init()
    {
        // 생성되어있는 윈도우를 가져온다. 없으면 새로 생성한다. 싱글턴 구조인듯하다.
        LoginWindow window = (LoginWindow)EditorWindow.GetWindowWithRect(typeof(LoginWindow), new Rect(0, 0, 800, 260));
        window.Show();
    }
    void OnGUI()
    {
        GUILayout.Label("Account Settings", EditorStyles.boldLabel);

        EditorGUIUtility.labelWidth = 240;

        guestEnabled = EditorGUILayout.BeginToggleGroup("GUEST", guestEnabled);

        GUEST = EditorGUILayout.TextField("GUEST", GUEST);

        EditorGUILayout.EndToggleGroup();

        REFRESH_TOKEN = EditorGUILayout.TextField("REFRESH_TOKEN", REFRESH_TOKEN);
        REFRESH_TOKEN_EXPIRES_IN = EditorGUILayout.TextField("REFRESH_TOKEN_EXPIRES_IN", REFRESH_TOKEN_EXPIRES_IN);

        GUILayout.Space(100);

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();

        if (GUILayout.Button("APPLY", GUILayout.Width(400), GUILayout.Height(40)))
        {
            if (guestEnabled && string.IsNullOrEmpty(GUEST))
            {
                EditorUtility.DisplayDialog("알림", "[GUEST] 입력창이 비어있습니다. ", "OK");
            }
            else if (string.IsNullOrEmpty(REFRESH_TOKEN))
            {
                EditorUtility.DisplayDialog("알림", "[REFRESH_TOKEN] 입력창이 비어있습니다. ", "OK");
            }
            else if (string.IsNullOrEmpty(REFRESH_TOKEN_EXPIRES_IN))
            {
                EditorUtility.DisplayDialog("알림", "[REFRESH_TOKEN_EXPIRES_IN] 입력창이 비어있습니다. ", "OK");
            }
            else
            {
                if (EditorUtility.DisplayDialog("Account Settings", "계정 정보를 변경하시겠습니까? ", "OK", "NO"))
                {
                    if (guestEnabled)
                    {
                        PlayerPrefs.SetString("GUEST", GUEST);
                    }
                    PlayerPrefs.SetString("REFRESH_TOKEN", REFRESH_TOKEN);
                    PlayerPrefs.SetString("REFRESH_TOKEN_EXPIRES_IN", REFRESH_TOKEN_EXPIRES_IN);

                    EditorUtility.DisplayDialog("알림", "계정 정보 변경이 완료되었습니다.", "OK");
                }
            }
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

    }

}
