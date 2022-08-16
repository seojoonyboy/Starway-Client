using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Unity.VisualScripting;

namespace com.snowballs.SWHJ.client.view
{
    public class LobbySubMenuButtonView : View
    {
        [SerializeField] private Image gauge;
        [SerializeField] private RawImage bgImage;
        [SerializeField] private RawImage mainImage;
        [SerializeField] private RawImage timerImage;
        [SerializeField] private GameObject particleEffectObj;

        private int code;
        private Action<int> callback = null;
        private LobbyIcon lobbyIconData;

        public class Params
        {
            public LobbyIcon lobbyIconData;
            
            //타이머가 존재한다면 담기는 값
            public Func<DateTime> timeFunc;
            public DateTime startAt;
            public DateTime endAt;
            
            public Action<int> callback;
        }
        
        public void Refresh(Params p)
        {
            this.callback = p.callback;
            this.lobbyIconData = p.lobbyIconData;
            particleEffectObj.SetActive(lobbyIconData.FxUseBool);
            
            this.SetBackground();
            this.SetMainIconImage();
            this.SetTimerIconImage();
            this.ToggleGauge();
        }

        private void SetBackground()
        {
            int bgResCode = this.lobbyIconData.IconBgImage;
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            
            string bgResAddress = String.Empty;
            if (playerStorage.Locale == "ko")
                bgResAddress = SBDataSheet.Instance.LobbyIconResource[bgResCode].KoKRAddress;
            else 
                bgResAddress = SBDataSheet.Instance.LobbyIconResource[bgResCode].EnUSAddress;

            string filePath = AssetPathController.PATH_FOLDER_ASSETS + bgResAddress;
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, 
                String.Empty, 
                filePath
            );
            TextureController.GetTexture(downloadPath, false, ((isSuccess, texture) =>
            {
                if (isSuccess)
                {
                    this.bgImage.texture = texture;
                }
            }));
        }

        private void SetMainIconImage()
        {
            int iconResCode = this.lobbyIconData.IconImage;
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            
            string iconResAddress = String.Empty;
            if (playerStorage.Locale == "ko")
                iconResAddress = SBDataSheet.Instance.LobbyIconResource[iconResCode].KoKRAddress;
            else
                iconResAddress = SBDataSheet.Instance.LobbyIconResource[iconResCode].EnUSAddress;
            
            string filePath = AssetPathController.PATH_FOLDER_ASSETS + iconResAddress;
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, 
                String.Empty, 
                filePath
            );
            TextureController.GetTexture(downloadPath, false, ((isSuccess, texture) =>
            {
                if (isSuccess)
                {
                    this.mainImage.gameObject.SetActive(true);
                    this.gauge.gameObject.SetActive(this.lobbyIconData.ExpUseBool);
                    this.GetComponent<RawImage>().enabled = true;
                    this.mainImage.texture = texture;
                }
            }));
        }

        private void SetTimerIconImage()
        {
            int timerIconResCode = this.lobbyIconData.TimerImage;

            //code 0은 없는 경우라고 생각하면 됨
            if(timerIconResCode == 0) return;
            
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            string iconResAddress = String.Empty;
            if (playerStorage.Locale == "ko")
                iconResAddress = SBDataSheet.Instance.LobbyIconResource[timerIconResCode].KoKRAddress;
            else
                iconResAddress = SBDataSheet.Instance.LobbyIconResource[timerIconResCode].EnUSAddress;

            string filePath = AssetPathController.PATH_FOLDER_ASSETS + iconResAddress;
            WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
                WWWFile.TYPE.Bytes, 
                String.Empty, 
                filePath
            );
            
            TextureController.GetTexture(downloadPath, false, ((isSuccess, texture) =>
            {
                if (isSuccess)
                {
                    this.timerImage.texture = texture;
                }
            }));
        }

        private void ToggleGauge()
        {
            this.gauge.gameObject
                .SetActive(this.lobbyIconData.ExpUseBool);
        }

        public void OnClick()
        {
            callback?.Invoke(this.lobbyIconData.Code);
        }

        public void BeginTimer()
        {
            
        }

        public void UpdateGauge(int currExp, int maxExp)
        {
            this.gauge.fillAmount = (float)currExp / maxExp;
        }
    }
}

