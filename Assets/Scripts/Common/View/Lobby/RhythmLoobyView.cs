using Snowballs.Client.View;
using Snowballs.Client.View.Lobby;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Snowballs.Client.View.Rhythm
{
    public class RhythmLoobyView : View
    {

        [SerializeField] private RhythmLobbyAlbumView albumView;
        public RhythmLobbyAlbumView AlbumView => this.albumView;

        [SerializeField] private RhythmLobbyMusicView musicView;
        public RhythmLobbyMusicView MusicView => this.musicView;

        public static RhythmLoobyView instance = null;

        [SerializeField] private TextMeshProUGUI normalText;
        [SerializeField] private TextMeshProUGUI scoreText;

        public enum EVENT
        {
            ProfileBtnClicked = 0,
        }

        private void Awake()
        {
            instance = this;
        }
        
        // Start is called before the first frame update
        void Start()
        {
            initLocale();
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void OnProfileBtn()
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.ProfileBtnClicked);
        }

        void initLocale()
        {
            normalText.text = LocaleController.GetSystemLocale(40060);
            scoreText.text = LocaleController.GetSystemLocale(40061);
        }
    }
}
