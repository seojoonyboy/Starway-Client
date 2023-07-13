using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using ExcelDataReader;
using UnityEditor;
using UnityEngine;

public class AudioValidationCheckWindow : EditorWindow
{
    private static readonly string windowTitle = "Audio Check Window";
    private static readonly Vector2 windowSize = new Vector2(400, 300);
    
    private static string[] audioSheetDatas;
    private GUIStyle positiveTextFieldStyle;
    private GUIStyle negativeTextFieldStyle;
    
    private int arraySize = 0;
    
    [MenuItem("Window/Audio Validate Check Window")]
    public static void OpenWindow()
    {
        AudioValidationCheckWindow window = GetWindow<AudioValidationCheckWindow>(windowTitle);
        window.minSize = windowSize;
        window.Show();
    }

    private void OnEnable()
    {
        positiveTextFieldStyle = new GUIStyle(EditorStyles.textField);
        negativeTextFieldStyle = new GUIStyle(EditorStyles.textField);
        
        positiveTextFieldStyle.normal.background = MakeTexture(1, 1, new Color(0.0f, 0.7f, 0.0f));
        negativeTextFieldStyle.normal.background = MakeTexture(1, 1, new Color(0.7f, 0.0f, 0.0f));
    }

    private void OnGUI()
    {
        arraySize = EditorGUILayout.IntField("Array Size", arraySize);

        DataSet excelDataSet = this.ExcelConvertToDataSet();

        if (GUILayout.Button("Check Audio Resource"))
        {
            CreateDynamicArray(excelDataSet);
        }

        if (audioSheetDatas != null)
        {
            Validate(excelDataSet);
        }
    }

    private DataSet ExcelConvertToDataSet()
    {
        string filePath = Application.streamingAssetsPath + "/AudioSheets.xlsx";
        var fileStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        IExcelDataReader reader = ExcelReaderFactory.CreateReader(fileStream, new ExcelReaderConfiguration());

        DataSet dataSet = reader.AsDataSet();
        fileStream.Close();
        
        return dataSet;
    }

    private void Validate(DataSet dataSet)
    {
        List<AudioSheetData> tmpList = new List<AudioSheetData>();
        foreach (DataTable table in dataSet.Tables)
        {
            string sheetName = table.TableName;
            if(sheetName.ToLower().Contains("asset_")) continue;
            
            for (int i = 0; i < table.Rows.Count; i++)
            {
                if (i == 0) continue;
                
                string code = table.Rows[i][0].ToString();
                string keyName = table.Rows[i][1].ToString();
                string path = table.Rows[i][2].ToString();
                
                AudioSheetData sheetData = new AudioSheetData(code, keyName, path);
                tmpList.Add(sheetData);
            }
        }
        
        for (int i = 0; i < arraySize; i++)
        {
            bool fileExist = tmpList[i].audioClip != null;
            string fileFindResult = fileExist ? "--- 파일 존재함" : "--- 파일 없음";

            GUIStyle guiStyle = fileExist ? this.positiveTextFieldStyle : this.negativeTextFieldStyle;
            
            audioSheetDatas[i] = EditorGUILayout.TextField(
                "Element : " + i, 
                tmpList[i].path + "   " + fileFindResult,
                guiStyle
            );
        }
    }

    private void CreateDynamicArray(DataSet dataSet)
    {
        int totalCount = 0;
        foreach (DataTable table in dataSet.Tables)
        {
            string sheetName = table.TableName;
            if(sheetName.ToLower().Contains("asset_")) continue;
            
            for (int i = 0; i < table.Rows.Count; i++)
            {
                if (i == 0) continue;
                
                totalCount++;
            }
        }

        arraySize = totalCount;
        audioSheetDatas = new string[arraySize];
        
        for (int i = 0; i < totalCount; i++)
        {
            audioSheetDatas[i] = "";
        }
    }
    
    private Texture2D MakeTexture(int width, int height, Color color)
    {
        Texture2D texture = new Texture2D(width, height);
        Color[] pixels = new Color[width * height];

        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = color;
        }

        texture.SetPixels(pixels);
        texture.Apply();

        return texture;
    }
}
