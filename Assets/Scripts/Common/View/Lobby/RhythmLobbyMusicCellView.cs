using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View.Lobby
{
    public class RhythmLobbyMusicCellView : View
    {
        public enum EVENT
        {
            Click,
        }
        
        // 더미..
        public class Params
        {
            public int code;
            public string data;
            public AudioClip previewMusic;
            public Sprite image;
            public string title;
            public int backgroundtype;
            public int level;
        }

        [SerializeField] private GameObject mainIcon;
        public GameObject MainIcon => this.mainIcon;

        public AudioSource preview;

        public GameObject selectSong;
        public GameObject ranking;
        public TextMeshProUGUI musicTitle;

        [SerializeField] private GameObject playListOff;
        [SerializeField] private GameObject playListOn;

        public GameObject mvImage;

        //public GameObject lockIcon;

        private Params musicData;

        bool action = true;

        public int difficulty;

        // 데이터 인덱스 일단 더미
        private int mItemDataIndex = -1;
        public int di => mItemDataIndex;

        public int idCode;

        public int bgType;

        public GameObject BG;

        public void SetData(Params data, int itemIndex)
        {
            musicData = data;
            mItemDataIndex = itemIndex;
            preview.clip = data.previewMusic;            
            MainIcon.GetComponent<Image>().sprite = data.image;
            musicTitle.text = data.title;
            idCode = data.code;
            bgType = data.backgroundtype;
            difficulty = data.level;
        }
              
        public void OnClick(GameObject go)
        {
            this.DoEvent(EVENT.Click, go);
        }

        public void OnSelectSong(GameObject go)
        {
            this.DoEvent(EVENT.Click, go);
        }

        public void OnPlayList()
        {            

            playListOff.SetActive(!action);
            playListOn.SetActive(action);
            action = !action;
        }

        public void Refresh(Params data, int itemIndex)
        {
            musicData = data;
            mItemDataIndex = itemIndex;
            preview.clip = null;
        }
    }
}
