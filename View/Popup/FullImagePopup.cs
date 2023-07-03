using System;
using com.snowballs.SWHJ.client.view;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FullImagePopup : Popup
{
    [SerializeField] private RawImage Image;
    [SerializeField] private Image innerBg;
    
    public new class Params : Popup.Params
    {
        public WWWFile.DownloadPath imagePath;
    }

    protected override void Awake()
    {
        base.Awake();
        
        LoadingIndicator.Show();
    }

    public override void OnOpen()
    {
        base.OnOpen();

        Params param = (Params)this.paramBuffer;
        this.Image.SetTexture(param.imagePath);

        // Note. InnerBg 가 필요하면 활성화
        // this.innerBg.enabled = true;
        StartCoroutine(HideLoadingBarAfterSec(0.2f));

        IEnumerator HideLoadingBarAfterSec(float sec)
        {
            yield return new WaitForSeconds(sec);
            LoadingIndicator.Hide();
        }
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }
}
