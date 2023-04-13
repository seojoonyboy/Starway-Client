using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Snowballs.Util;
using System;
using System.Text;

public class LoginWindow : EditorWindow
{
    class JWTHeader
    {
        public string type;
        public string alg;
    }

    class JWTPayload
    {
        public string iss;
        public string sub;
        public UInt64 iat;
        public UInt64 exp;
        public string code;
    }


    bool guestEnabled;
    string GUEST;
    string REFRESH_TOKEN;
    string REFRESH_TOKEN_EXPIRES_IN;


    string D_ACCESS_TOKEN;
    string D_REFRESH_TOKEN;

    [MenuItem("Special/Login")]
    static void Init()
    {
        // 생성되어있는 윈도우를 가져온다. 없으면 새로 생성한다. 싱글턴 구조인듯하다.
        LoginWindow window = (LoginWindow)EditorWindow.GetWindowWithRect(typeof(LoginWindow), new Rect(0, 0, 800, 420));
        window.Show();
    }
    void OnGUI()
    {
        GUILayout.Label("Account Setting (1)", EditorStyles.boldLabel);

        EditorGUIUtility.labelWidth = 240;

        guestEnabled = EditorGUILayout.BeginToggleGroup("GUEST", guestEnabled);

        GUEST = EditorGUILayout.TextField("GUEST", GUEST);

        EditorGUILayout.EndToggleGroup();

        REFRESH_TOKEN = EditorGUILayout.TextField("REFRESH_TOKEN", REFRESH_TOKEN);
        REFRESH_TOKEN_EXPIRES_IN = EditorGUILayout.TextField("REFRESH_TOKEN_EXPIRES_IN", REFRESH_TOKEN_EXPIRES_IN);



        GUILayout.Space(40);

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


        GUILayout.Space(40);

        GUILayout.Label("Account Setting (2)", EditorStyles.boldLabel);

        D_ACCESS_TOKEN = EditorGUILayout.TextField("ACCESS_TOKEN", D_ACCESS_TOKEN);
        D_REFRESH_TOKEN = EditorGUILayout.TextField("REFRESH_TOKEN", D_REFRESH_TOKEN);

        GUILayout.Space(40);

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();

        if (GUILayout.Button("APPLY", GUILayout.Width(400), GUILayout.Height(40)))
        {
            if (string.IsNullOrEmpty(D_ACCESS_TOKEN))
            {
                EditorUtility.DisplayDialog("알림", "[ACCESS_TOKEN] 입력창이 비어있습니다. ", "OK");
            }
            else if (string.IsNullOrEmpty(D_REFRESH_TOKEN))
            {
                EditorUtility.DisplayDialog("알림", "[REFRESH_TOKEN] 입력창이 비어있습니다. ", "OK");
            }
            else
            {
                if (EditorUtility.DisplayDialog("Account Settings", "계정 정보를 변경하시겠습니까? ", "OK", "NO"))
                {
                    string[] idTokens = D_ACCESS_TOKEN.Split('.');
                    string payload = Encoding.UTF8.GetString(Convert.FromBase64String(idTokens[1]));
                    JWTPayload jwtPayload = JsonUtility.FromJson<JWTPayload>(payload);

                    // 5184000 : 현재 60일로 정의되어있는 상태. 혹시 이 값이 서버쪽에서 바뀌면 값을 바꿔줘야한다.
                    DateTime refreshTokenExpiresIn = SBTime.Instance.ecma262ToServerTime((jwtPayload.iat + 5184000) * 1000);

                    PlayerPrefs.SetString("REFRESH_TOKEN", D_REFRESH_TOKEN);
                    PlayerPrefs.SetString("REFRESH_TOKEN_EXPIRES_IN", refreshTokenExpiresIn.ToString("o"));

                    EditorUtility.DisplayDialog("알림", "계정 정보 변경이 완료되었습니다.", "OK");
                }
            }
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }

}
