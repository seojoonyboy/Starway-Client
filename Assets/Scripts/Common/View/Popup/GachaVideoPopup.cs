using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class GachaVideoPopup : Popup
{
    [SerializeField] RawImage mScreen = null;

    public new class Params : Popup.Params
    {
        public VideoPlayer videoPlayer;
    }


    public override void OnOpen()
    {
        Params param = this.paramBuffer as GachaVideoPopup.Params;

        param.videoPlayer.loopPointReached += EndReached;

        StartCoroutine(PrepareVideo(param));
    }

    public override void Close()
    {
        Params param = this.paramBuffer as GachaVideoPopup.Params;
        param.videoPlayer.time = 0;
        param.videoPlayer.Pause();
        param.videoPlayer.loopPointReached -= EndReached;
        base.Close();
    }

    protected IEnumerator PrepareVideo(Params param)
    {
        yield return new WaitForEndOfFrame();

        mScreen.texture = param.videoPlayer.texture;

        param.videoPlayer.Play();
    }


    void EndReached(UnityEngine.Video.VideoPlayer vp)
    {
        OnTriggerOk();
    }
    private void OnDestroy()
    {
        mScreen.texture = null;
    }
}
