using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.view
{
    public class RoundPortraitView : MonoBehaviour
    {
        [SerializeField] private RawImage mainImage;    //초상화 메인 이미지
        [SerializeField] private RawImage frameImage;   //초상화 프레임 이미지

        [SerializeField] private GameObject lockObj;    //잠금 표시
        [SerializeField] private Button btn;

        private Action onClickCallback = null;
        public class Params
        {
            public Texture2D mainImage;
            public Texture2D frameImage;

            public Action onClickCallback;
        }

        public void Refresh(Params p)
        {
            if (p.mainImage != null)
                this.mainImage.texture = p.mainImage;
            else
                this.mainImage.texture = Resources.Load("NewUI_StarWay/06.LobbyUI/lobby_profile") as Texture2D;

            if (p.frameImage != null)
                this.frameImage.texture = p.frameImage;

            this.onClickCallback = p.onClickCallback;
        }

        public void OnClick()
        {
            this.onClickCallback?.Invoke();
        }
    }
}
