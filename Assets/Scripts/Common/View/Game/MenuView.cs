using UnityEngine;
using System;
using Snowballs.Client.Model;
using Snowballs.Client.Type;
using DG.Tweening;
using UnityEngine.UI;

namespace Snowballs.Client.View
{
    
    public class MenuView : View
    {
        public enum EVENT
        {
            ArtBook,
            MyCard,
            SelectLobby,
            RhythmLobby,
            PuzzleLobby,
            SelectCard,
            Shop,
        }
        
        [SerializeField] private MenuItemView artBookItem;
        [SerializeField] private MenuItemView myCardItem;
        [SerializeField] private MenuItemView lobbyItem;
        [SerializeField] private MenuItemView selectCardItem;
        [SerializeField] private MenuItemView shopItem;
        [SerializeField] private GameObject selectMode;
        [SerializeField] private GameObject touchPanel;
        [SerializeField] private Sprite[] selectLobbyOnOff;
        [SerializeField] private Sprite[] puzzleLobbyOnOff;
        [SerializeField] private Sprite[] rhythmLobbyOnOff;

        [SerializeField] private GameObject selectLobbyParticle;
        [SerializeField] private GameObject puzzleLobbyParticle;
        [SerializeField] private GameObject rhythmLobbyParticle;


        [SerializeField] private Image puzzleLobby;
        [SerializeField] private Image selectLobby;
        [SerializeField] private Image rhythmLobby;

        [SerializeField] private Canvas canvas;
        
        private const string menuSoundName = "menu_button";

        private bool active = false;
        
        public void SceneChangeRefresh(SceneController.Scene scene)
        {
            switch (scene)
            {
                case SceneController.Scene.ArtBook:
                    if (this.gameObject.activeInHierarchy)
                        this.gameObject.SetActive(false);
                    this.artBookItem.RefreshState(MenuItemView.STATE.On);
                    this.myCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.lobbyItem.RefreshState(MenuItemView.STATE.Off);
                    this.selectCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.shopItem.RefreshState(MenuItemView.STATE.Off);
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);
                    break;

                case SceneController.Scene.MyCard:
                    if (this.gameObject.activeInHierarchy)
                        this.gameObject.SetActive(false);
                    this.artBookItem.RefreshState(MenuItemView.STATE.Off);
                    this.myCardItem.RefreshState(MenuItemView.STATE.On);
                    this.lobbyItem.RefreshState(MenuItemView.STATE.Off);
                    this.selectCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.shopItem.RefreshState(MenuItemView.STATE.Off);
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.None);
                    break;

                case SceneController.Scene.SelectLobby:
                    this.gameObject.SetActive(true);
                    this.artBookItem.RefreshState(MenuItemView.STATE.Off);
                    this.myCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.lobbyItem.RefreshState(MenuItemView.STATE.On);
                    this.selectCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.shopItem.RefreshState(MenuItemView.STATE.Off);
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.GoldDial);
                    this.selectLobby.sprite = selectLobbyOnOff[0];
                    this.puzzleLobby.sprite = puzzleLobbyOnOff[1];
                    this.rhythmLobby.sprite = rhythmLobbyOnOff[1];
                    this.selectLobbyParticle.SetActive(true);
                    this.puzzleLobbyParticle.SetActive(false);
                    this.rhythmLobbyParticle.SetActive(false);
                    break;

                case SceneController.Scene.SelectCard:
                    if (this.gameObject.activeInHierarchy)
                        this.gameObject.SetActive(false);
                    this.artBookItem.RefreshState(MenuItemView.STATE.Off);
                    this.myCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.lobbyItem.RefreshState(MenuItemView.STATE.Off);
                    this.selectCardItem.RefreshState(MenuItemView.STATE.On);
                    this.shopItem.RefreshState(MenuItemView.STATE.Off);
                    break;

                case SceneController.Scene.Shop:
                    if (this.gameObject.activeInHierarchy)
                        this.gameObject.SetActive(false);
                    this.artBookItem.RefreshState(MenuItemView.STATE.Off);
                    this.myCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.lobbyItem.RefreshState(MenuItemView.STATE.Off);
                    this.selectCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.shopItem.RefreshState(MenuItemView.STATE.On);
                    break;

                case SceneController.Scene.PuzzleLobby:
                    this.gameObject.SetActive(true);
                    
                    // 퍼즐씬으로 돌아올 때 원복
                    this.artBookItem.RefreshState(MenuItemView.STATE.Off);
                    this.myCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.lobbyItem.RefreshState(MenuItemView.STATE.Off);
                    this.selectCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.shopItem.RefreshState(MenuItemView.STATE.Off);
                    
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.HeartGoldDia);
                    this.selectLobby.sprite = selectLobbyOnOff[1];
                    this.puzzleLobby.sprite = puzzleLobbyOnOff[0];
                    this.rhythmLobby.sprite = rhythmLobbyOnOff[1];
                    this.selectLobbyParticle.SetActive(false);
                    this.puzzleLobbyParticle.SetActive(true);
                    this.rhythmLobbyParticle.SetActive(false);
                    break;

                case SceneController.Scene.RhythmLobby:
                    this.gameObject.SetActive(true);
                    this.artBookItem.RefreshState(MenuItemView.STATE.Off);
                    this.myCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.lobbyItem.RefreshState(MenuItemView.STATE.Off);
                    this.selectCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.shopItem.RefreshState(MenuItemView.STATE.Off);
                    GoodsView.Instance.ChangeTopView(GoodsView.ViewMode.GoldDial);
                    this.selectLobby.sprite = selectLobbyOnOff[1];
                    this.puzzleLobby.sprite = puzzleLobbyOnOff[1];
                    this.rhythmLobby.sprite = rhythmLobbyOnOff[0];
                    this.selectLobbyParticle.SetActive(false);
                    this.puzzleLobbyParticle.SetActive(false);
                    this.rhythmLobbyParticle.SetActive(true);
                    break;

                case SceneController.Scene.InGame:
                    this.gameObject.SetActive(false);
                    break;
            }
        }

        public void SetText()
        {
            this.artBookItem.SetText(LocaleController.GetSystemLocale(4));
            this.myCardItem.SetText(LocaleController.GetSystemLocale(5));
            this.lobbyItem.SetText(LocaleController.GetSystemLocale(6));
            this.selectCardItem.SetText(LocaleController.GetSystemLocale(7));
            this.shopItem.SetText(LocaleController.GetSystemLocale(8));
        }


        public void OnCollection(GameObject go)
        {
            this.DoEvent(EVENT.ArtBook, go);

            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_magazine", 1);

            CommonProcessController.PlayEffectSound("Lobby", 1);

            artBookItem.transform.DOPunchScale(new Vector3(0.2f, -0.2f, -0.2f), 0.35f, 1, 0.1f).OnComplete(() =>
            {

            });
        }

        public void OnMyCard(GameObject go)
        {
            this.DoEvent(EVENT.MyCard, go);

            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_mycard", 1);

            CommonProcessController.PlayEffectSound("Lobby", 1);

            myCardItem.transform.DOPunchScale(new Vector3(0.2f, -0.2f, -0.2f), 0.35f, 1, 0.1f).OnComplete(() =>
            {

            });
        }

        public void OnLobby(GameObject go)
        {
            this.DoEvent(EVENT.SelectLobby, go);

            this.selectMode.SetActive(false);
            this.touchPanel.SetActive(false);
            active = false;

            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_lobby", 1);
            
            CommonProcessController.PlayEffectSound("Lobby", 1);

            lobbyItem.transform.DOPunchScale(new Vector3(0.2f, -0.2f, -0.2f), 0.35f, 1, 0.1f).OnComplete(() =>
            {                

            });
        }

        public void OnSelectCard(GameObject go)
        {
            this.DoEvent(EVENT.SelectCard, go);

            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_cardgatcha", 1);

            CommonProcessController.PlayEffectSound("Lobby", 1);

            selectCardItem.transform.DOPunchScale(new Vector3(0.2f, -0.2f, -0.2f), 0.35f, 1, 0.1f).OnComplete(() =>
            {
                
            });
        }

        public void OnShop(GameObject go)
        {
            var onClickShopTime = DateTime.Now; // tweenAdd

            this.DoEvent(EVENT.Shop, go);

            GameStorage.ShopPageType = ShopPageType.Recommend;
            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_shop", 1);

            CommonProcessController.PlayEffectSound("Lobby", 1);

            shopItem.transform.DOPunchScale(new Vector3(0.2f, -0.2f, -0.2f), 0.35f, 1, 0.1f).OnComplete(() =>
            {

            });
        }

        public void OnRhythmLobby(GameObject go)
        {
            this.DoEvent(EVENT.RhythmLobby, go);

            this.selectMode.SetActive(false);
            this.touchPanel.SetActive(false);
            active = false;

            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_lobby", 1);

            CommonProcessController.PlayEffectSound("Lobby", 1);

            lobbyItem.transform.DOPunchScale(new Vector3(0.2f, -0.2f, -0.2f), 0.35f, 1, 0.1f).OnComplete(() =>
            {

            });
        }

        public void OnPuzzleLobby(GameObject go)
        {
            this.DoEvent(EVENT.PuzzleLobby, go);

            this.selectMode.SetActive(false);
            this.touchPanel.SetActive(false);
            active = false;

            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_lobby", 1);

            CommonProcessController.PlayEffectSound("Lobby", 1);

            lobbyItem.transform.DOPunchScale(new Vector3(0.2f, -0.2f, -0.2f), 0.35f, 1, 0.1f).OnComplete(() =>
            {

            });
        }

        public void OnSelectMode()
        {
            this.selectMode.SetActive(!active);
            this.touchPanel.SetActive(!active);

            

            active = !active;
        }

       

    }
}

