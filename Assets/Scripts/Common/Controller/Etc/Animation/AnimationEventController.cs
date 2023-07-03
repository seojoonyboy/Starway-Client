using System;
using UnityEngine;

public class AnimationEventController : MonoBehaviour
{
    private Action _beginCallback = null;
    private Action _endCallback = null;

    public void AddBeginEventCallback(Action callback)
    {
        this._beginCallback = callback;
    }

    public void AddEndEventCallback(Action callback)
    {
        this._endCallback = callback;
    }

    // Animation 연결용 함수
    public void OnBeginEvent()
    {
        this._beginCallback?.Invoke();
    }
    
    // Animation 연결용 함수
    public void OnEndEvent()
    {
        this._endCallback?.Invoke();
    }
}
