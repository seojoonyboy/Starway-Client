using System;
using com.snowballs.SWHJ.client.view;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class FullImagePopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("웹이 띄워질때 전체 크기의 이미지면 나타납니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Space(20)]
    #endregion
    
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
