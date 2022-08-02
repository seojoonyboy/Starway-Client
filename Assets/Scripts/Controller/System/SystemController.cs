using System.Text;
using UnityEngine;

public class SystemController : MonoBehaviour
{
    private bool _isOpened = false;
    private bool _errorPopupExist = false;
    
    public void OnOpenDebugErrorPopup()
    {
        Application.logMessageReceived += this.LogCallback;
        this._errorPopupExist = false;
        this._isOpened = true;
    }

    private void LogCallback(string logString, string stackTrace, LogType type)
    {
        if(!this._isOpened) return;
        
        switch (type)
        {
            case LogType.Error:
            case LogType.Exception:
                if (!_errorPopupExist)
                {
                    DebugErrorPopup.Params p = new DebugErrorPopup.Params();
                    p.debugHeaderText = "DeBug Error";
                    p.debugContext = new StringBuilder()
                        .Append(logString)
                        .Append("\n")
                        .Append(stackTrace)
                        .ToString();
                    
                    Popup.Load("System/DebugErrorPopup", p, ((popup, result) =>
                    {
                        this._errorPopupExist = false;
                    }));
                }
                break;
            case LogType.Assert:
                break;
            case LogType.Warning:
                break;
            case LogType.Log:
                break;
        }
    }
}
