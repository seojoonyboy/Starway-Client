using EnhancedUI.EnhancedScroller;
using NaughtyAttributes;
using Snowballs.Sheets.Data;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RhythmRankingPopup : Popup
{

    private List<Item> _data;
    public float cellViewSize;

    [Space(10)]
    [Header("팝업 설명")]
    [Space(10)]
    [InfoBox("리듬 로비->곡 랭킹 버튼 클릭시 // 랭킹 팝업입니다.")]
    [HorizontalLine(color: EColor.Red)]
    [Header("특이 사항")]
    [Space(10)]
    [InfoBox("RankingItem을 사용 해 같이 수정 해야 합니다.", EInfoBoxType.Warning)]
    [HorizontalLine(color: EColor.Blue)]
    [Space(20)]

    [SerializeField] private EnhancedScrollerCellView cellViewPrefab;
    [SerializeField] private EnhancedScroller scroller;

    [SerializeField] private TextMeshProUGUI songTitle;
    [SerializeField] private Image albumImage;
    [SerializeField] private Image[] difficulty;
    [SerializeField] private Sprite[] difficultyBG;

    public new class Params : Popup.Params
    {
        public string headerText;
        public string songTitleText;
        public int RhythmAlbumSong;
        public int difficultyLock;
    }

    public override void OnOpen()
    {
        Params pB = (Params)this.paramBuffer;
        this.headerText.text = pB.headerText;
        this.songTitle.text = pB.songTitleText;

        switch(pB.RhythmAlbumSong)
        {
            case 0:
                albumImage.sprite = Resources.Load<Sprite>("NewUI_StarWay/XRhytmLobby/iKON_TAKE_OFF_album");
                break;
            case 1:
                albumImage.sprite = Resources.Load<Sprite>("NewUI_StarWay/XRhytmLobby/iKON_PANORAMA_album");
                break;
            default:
                albumImage.sprite = Resources.Load<Sprite>("NewUI_StarWay/XRhytmLobby/Rhythm_bg_11");
                break;
        }

        difficulty[0].gameObject.SetActive((0 <= pB.difficultyLock - 1));
        difficulty[1].gameObject.SetActive((1 <= pB.difficultyLock - 1));
        difficulty[2].gameObject.SetActive((2 <= pB.difficultyLock - 1));
        difficulty[3].gameObject.SetActive((3 <= pB.difficultyLock - 1));

        difficulty[0].sprite = difficultyBG[0];
        difficulty[1].sprite = difficultyBG[1];
        difficulty[2].sprite = difficultyBG[1];
        difficulty[3].sprite = difficultyBG[1];

    }

    public class Item
    {

    }

    public void OnDifficulty(int number)
    {
        switch(number)
        {
            case 0:
                difficulty[0].sprite = difficultyBG[0];
                difficulty[1].sprite = difficultyBG[1];
                difficulty[2].sprite = difficultyBG[1];
                difficulty[3].sprite = difficultyBG[1];
                break;
            case 1:
                difficulty[0].sprite = difficultyBG[1];
                difficulty[1].sprite = difficultyBG[0];
                difficulty[2].sprite = difficultyBG[1];
                difficulty[3].sprite = difficultyBG[1];
                break;
            case 2:
                difficulty[0].sprite = difficultyBG[1];
                difficulty[1].sprite = difficultyBG[1];
                difficulty[2].sprite = difficultyBG[0];
                difficulty[3].sprite = difficultyBG[1];
                break;
            case 3:
                difficulty[0].sprite = difficultyBG[1];
                difficulty[1].sprite = difficultyBG[1];
                difficulty[2].sprite = difficultyBG[1];
                difficulty[3].sprite = difficultyBG[0];
                break;
        }
    }
}
