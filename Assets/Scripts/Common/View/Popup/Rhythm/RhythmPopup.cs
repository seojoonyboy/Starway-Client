using NaughtyAttributes;
using Snowballs.Client.Model;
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
    [SerializeField] private TextMeshProUGUI songAlbum;
    [SerializeField] private TextMeshProUGUI difficultyName;
    [SerializeField] private TextMeshProUGUI songSpeed;
    [SerializeField] private TextMeshProUGUI claerRank;
    [SerializeField] private TextMeshProUGUI heighScore;

    private int songCode;

    public new class Params : Popup.Params
    {
        public string Title;
        public int code;
        public string albumName;
        public string difficultyLock;
        public string rank;
        public string score;
    }

    // Start is called before the first frame update
    void Start()
    {
        Params pB = this.paramBuffer as RhythmPopup.Params;
        titleSong.text = pB.Title;
        songCode = pB.code;
        songAlbum.text = pB.albumName;
        difficultyName.text = pB.difficultyLock;
        songSpeed.text = GameStorage.RhythmNoteSpeed.ToString("F1");
        if(pB.rank != null) claerRank.text = pB.rank;
        else claerRank.text = "-";
        if (pB.score != null) heighScore.text = pB.score;
        else heighScore.text = "-";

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
