using System.Collections;
using com.snowballs.SWHJ.client.view;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class IngameDesPopup : Popup
{
    #region Info
    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("인게임 로딩 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("코드로 크기가 제어됩니다.",EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]
    #endregion
    
    [SerializeField] private RawImage bgImage;
    
    [SerializeField] private RectTransform bgRect;
    private const float bgTextureWidth = 1661.0f;
    private const float bgTextureHeight = 1920.0f;
    
    public new class Params : Popup.Params
    {
        public SceneController.Scene nextScene = SceneController.Scene.EntryScene;
        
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

        if (p.nextScene != SceneController.Scene.EntryScene)
        {
            SceneController.OpenScene(p.nextScene, () =>
            {
                this._coroutine = CoroutineTaskManager.AddTask(this.AutoClickAfter(1));
            });
        }
        else
        {
            if(p.interval >= 0)
                this._coroutine = CoroutineTaskManager.AddTask(this.AutoClickAfter(p.interval));
        }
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
