using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using com.snowballs.SWHJ.client.view;
using Snowballs.Sheets;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class IngameDesPopup : Popup
{
    [SerializeField] private RawImage bgImage;
    
    [SerializeField] private RectTransform bgRect;
    private const float bgTextureWidth = 1661.0f;
    private const float bgTextureHeight = 1920.0f;
    
    public new class Params : Popup.Params
    {
        public float interval = 1.0f;
        public int stageLevel = 0;
        public WWWFile.DownloadPath imagePath;
    }

    private Coroutine _coroutine;
    public override void OnOpen()
    {
        base.OnOpen();
        Params p = (Params)this.paramBuffer;

        this.InitBg();
        
        bgImage.SetTexture(p.imagePath, true);

        if(p.interval >= 0)
        this._coroutine =
            CoroutineTaskManager.AddTask(this.AutoClickAfter(p.interval));
    }

    IEnumerator AutoClickAfter(float interval)
    {
        yield return new WaitForSeconds(interval);
        this.OnTriggerOk();
    }

    public void OnDestroy()
    {
        if(this._coroutine != null)
            CoroutineTaskManager.RemoveTask(this._coroutine);
    }
    
    private void InitBg()
    {
        float screenHeight = PopupRoot.Instance.GetHeight();
        float textureRatio = bgTextureHeight / bgTextureWidth;

        float targetWidth = screenHeight / textureRatio;
        this.bgRect.sizeDelta = new Vector2(targetWidth, screenHeight);
    }
}
