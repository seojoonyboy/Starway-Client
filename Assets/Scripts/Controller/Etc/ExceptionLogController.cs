using System;
using System.Collections.Generic;
using System.IO;
using BestHTTP;
using com.snowballs.SWHJ.client.model;
using Newtonsoft.Json;
using Snowballs.Network;
using UnityEngine;

namespace com.snowballs.Controller.LogMonitor
{
    public class ExceptionLogController : MonoBehaviour
    {
        private static ExceptionLogController _instance = null;

        public static ExceptionLogController Instance
        {
            get
            {
                return _instance;
            }
            set
            {
                _instance = value;
            }
        }

        private bool isAlphaServer = false;
        private bool isOpen = false;
        public bool IsOpen
        {
            get
            {
                if (Instance == null) return false;
                if (!this.isAlphaServer) return false;
                
                return isOpen;
            }
        }
        
        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            this.StopStackLog(ExceptionLogController.LogType.INGAME);
            this.Export(ExceptionLogController.LogType.INGAME);
            
            this.Close();
        }

        public enum LogType
        {
            INGAME = 0,
        }
        
        private Stack<CustomLog> ingameLogs = new Stack<CustomLog>();
        private bool ingameLogging = false;

        public void Open()
        {
            this.isOpen = true;
            
            Reset();
            Application.logMessageReceived += HandleLog;
            
            this.isAlphaServer = SBConfigs.Instance.AccessInfoUrl.ToLower().Contains("beta");
        }

        public void Close()
        {
            Reset();
            Application.logMessageReceived -= HandleLog;
            
            Instance = null;
            this.isOpen = false;
        }

        public void Reset()
        {
            Reset(LogType.INGAME);
        }

        public void Reset(ExceptionLogController.LogType type)
        {
            if(!this.IsOpen) return;
            
            switch (type)
            {
                case LogType.INGAME:
                    ingameLogs?.Clear();
                    ingameLogging = false;
                    break;
            }
        }

        public void BeginLog(ExceptionLogController.LogType type)
        {
            if(!this.IsOpen) return;
            
            switch (type)
            {
                case LogType.INGAME:
                    ingameLogging = true;
                    break;
            }
        }

        private void HandleLog(string condition, string stacktrace, UnityEngine.LogType type)
        {
            if (!this.IsOpen)
            {
                //SBDebug.Log("ExceptionLogController not opened");
                return;
            }
            
            if(type == UnityEngine.LogType.Log) return;
            if(type == UnityEngine.LogType.Warning) return;
            if(type == UnityEngine.LogType.Assert) return;

            var currentScene = SceneController.currentSceneSceneId;
            if (currentScene == SceneController.Scene.InGame)
            {
                if(!ingameLogging) return;
                
                string output = condition;
                CustomLog customLog = new CustomLog("Ingame", type, output, stacktrace);
                ingameLogs.Push(customLog);
                
                SBDebug.LogError("Ingame exception reported!");
            }
        }

        public void StopStackLog(LogType logType)
        {
            if(!this.IsOpen) return;
            
            switch (logType)
            {
                case LogType.INGAME:
                    ingameLogging = false;
                    break;
            }
        }

        public void Export(LogType type)
        {
            if(!this.IsOpen) return;
            
            switch (type)
            {
                case LogType.INGAME:
                    FinalReport finalReport = new FinalReport(this.ingameLogs, type.ToString());
                    finalReport.Submit();
                    break;
            }
        }
    }

    public class CustomLog
    {
        public string category;                 //GCS 분류용
        public UnityEngine.LogType logType;     //Unity Log의 Type [예 : Exception, Warning ... ]
        public string message;                  //Error 내용
        public string stackTrace;               //Error 발생 지점 [Line]
        
        public CustomLog(string category, UnityEngine.LogType logType, string message, string stackTrace)
        {
            this.category = category;
            this.logType = logType;
            this.message = message;
            this.stackTrace = stackTrace;
        }
    }

    public class FinalReport
    {
        public string appName;
        public string env;
        
        public UInt32 userID;
        
        public string type;
        
        public string content;

        public string reportTime;
        
        public FinalReport(Stack<CustomLog> customLogs, string logType)
        {
            this.content = JsonConvert.SerializeObject(customLogs);
            this.SetType(logType);
            this.SetAppName();
            this.SetEnv();
            this.SetUID();
            this.SetTime();
        }

        public void Submit(Action<HTTPRequest, HTTPResponse> cb = null)
        {
            // this.SendToServer(cb);
            this.WriteToFile();
        }

        private void WriteToFile()
        {
            SBDebug.Log("<color=yellow>Writing error report file...</color>");
            string sendData = JsonConvert.SerializeObject(this);
            File.WriteAllText(AssetPathController.INGAME_LOG_FILE_PATH.ToString(), sendData);
        }

        private void SendToServer(Action<HTTPRequest, HTTPResponse> cb = null)
        {
            Uri uri = new Uri("https://asia-northeast3-puzzle-336003.cloudfunctions.net/PUSH_LOG");
            string sendData = JsonConvert.SerializeObject(this);
            HTTPRequest request = new HTTPRequest(uri, HTTPMethods.Post, (request, response) =>
            {
                cb?.Invoke(request, response);
            });
            
            request.SetHeader("Content-Type", "application/json");
            request.Tag = DateTime.Now;
            request.ConnectTimeout = new TimeSpan(0, 0, 30);
            request.Timeout = new TimeSpan(0, 0, 30);
            request.RawData = System.Text.Encoding.UTF8.GetBytes(sendData);
        }

        private void SetTime()
        {
            this.reportTime = DateTime.Now.ToString("yyyy’-‘MM’-‘dd’T’HH’:’mm’:’ss");
        }

        private void SetAppName()
        {
            this.appName = Application.productName;
        }

        private void SetEnv()
        {
            string accessInfoUrl = SBConfigs.Instance.AccessInfoUrl.ToLower();
            
            if (accessInfoUrl.Contains("alpha")) { this.env = "Alpha"; }
            else if (accessInfoUrl.Contains("beta")) { this.env = "Beta"; }
            else if (accessInfoUrl.Contains("live")) { this.env = "Live"; }
            else { this.env = "Unknown"; }
        }

        private void SetUID()
        {
            this.userID = GameStorage.PlayerStorage.PlayerDto.uid;
        }

        private void SetType(string logType)
        {
            this.type = logType;
        }
    }
}
