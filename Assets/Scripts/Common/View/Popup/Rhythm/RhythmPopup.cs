using NaughtyAttributes;
using Snowballs.Client.View;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RhythmPopup : Popup
{

    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("리듬로비->곡 선택 버튼 클릭시 // 게임준비 팝업입니다.")]


    [SerializeField] private TextMeshProUGUI titleSong;

    private int songCode;

    public new class Params : Popup.Params
    {
        public string Title;
        public int code;
    }

    // Start is called before the first frame update
    void Start()
    {
        Params pB = this.paramBuffer as RhythmPopup.Params;
        titleSong.text = pB.Title;
        songCode = pB.code;        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnRhythmStart()
    {
        /*LoadingIndicator.Show();

        // 이거때문에 안됨. 공용으로 호출하게 수정필요.
        GoodsView.Instance.canChangeView = true;

        SceneController.OpenScene(SceneController.Scene.RhythmInGameLoading, () =>
        {
            this.Close();
            LoadingIndicator.Hide();
        });*/

        Debug.Log("곡 코드 : " + songCode);
        Debug.Log("곡 명 : " + titleSong.text);

        DownloadCheckPopup.Params param = new DownloadCheckPopup.Params();
        param.rhythmPopup = this;
        Popup.Load("DownloadCheckPopup", param, (popup, result) => { });
    }
}
