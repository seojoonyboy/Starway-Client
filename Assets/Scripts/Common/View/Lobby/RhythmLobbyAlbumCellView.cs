using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Snowballs.Client.View.Lobby
{
    public class RhythmLobbyAlbumCellView : View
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
            public string albumTitle;
            public WWWFile.DownloadPath texture;
        }

        [SerializeField] private GameObject mainIcon;
        public GameObject MainIcon => this.mainIcon;
        public TextMeshProUGUI albumTitle;
        public Image albumBG;
        public Image albumTitleBG;

        public int code = 0;

        private Params albumData;
        
        // 데이터 인덱스 일단 더미
        private int mItemDataIndex = -1;
        public int di => mItemDataIndex;
        
        public void SetData(Params data, int itemIndex)
        {
            albumData = data;
            mItemDataIndex = itemIndex;
            albumTitle.text = data.albumTitle;
            code = data.code;
            MainIcon.GetComponent<RawImage>().SetTexture(data.texture);
        }
        
        public void OnClick(GameObject go)
        {
            this.DoEvent(EVENT.Click, go);
        }       
    }
}
