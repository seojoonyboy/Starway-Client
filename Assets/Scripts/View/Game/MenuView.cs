using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using com.snowballs.SWHJ.presenter;
using System;

namespace com.snowballs.SWHJ.client.view
{
    public class MenuView : View
    {
        public enum EVENT
        {
            ArtBook,
            MyCard,
            Lobby,
            SelectCard,
            Shop,
        }


        [SerializeField] private MenuItemView artBookItem;
        [SerializeField] private MenuItemView myCardItem;
        [SerializeField] private MenuItemView lobbyItem;
        [SerializeField] private MenuItemView selectCardItem;
        [SerializeField] private MenuItemView shopItem;


        #region tweenAdd
        // 리소스 분리
        [SerializeField] private GameObject activeObj;
        [SerializeField] private float loadingTime;
        
        public GameObject _activeObj
        {
            get
            {
                return this.activeObj;
            }
        }
        public float _loadingTime
        {
            get
            {
                return this.loadingTime;
            }
        }

        // 인스턴스 추가
        public static MenuView menuViewInstance
        {
            get; private set;
        }
        private void Awake() => menuViewInstance = this;
        #endregion tweenAdd


        public void SceneChangeRefresh(SceneController.Scene scene)
        {
            switch (scene)
            {
                case SceneController.Scene.ArtBook:
                    if (!this.gameObject.activeInHierarchy)
                        this.gameObject.SetActive(true);
                    this.artBookItem.RefreshState(MenuItemView.STATE.On);
                    this.myCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.lobbyItem.RefreshState(MenuItemView.STATE.Off);
                    this.selectCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.shopItem.RefreshState(MenuItemView.STATE.Off);

                    break;

                case SceneController.Scene.MyCard:
                    if (!this.gameObject.activeInHierarchy)
                        this.gameObject.SetActive(true);
                    this.artBookItem.RefreshState(MenuItemView.STATE.Off);
                    this.myCardItem.RefreshState(MenuItemView.STATE.On);
                    this.lobbyItem.RefreshState(MenuItemView.STATE.Off);
                    this.selectCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.shopItem.RefreshState(MenuItemView.STATE.Off);

                    break;

                case SceneController.Scene.Lobby:
                    this.gameObject.SetActive(true);
                    this.artBookItem.RefreshState(MenuItemView.STATE.Off);
                    this.myCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.lobbyItem.RefreshState(MenuItemView.STATE.On);
                    this.selectCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.shopItem.RefreshState(MenuItemView.STATE.Off);
                    break;

                case SceneController.Scene.SelectCard:
                    if (!this.gameObject.activeInHierarchy)
                        this.gameObject.SetActive(true);
                    this.artBookItem.RefreshState(MenuItemView.STATE.Off);
                    this.myCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.lobbyItem.RefreshState(MenuItemView.STATE.Off);
                    this.selectCardItem.RefreshState(MenuItemView.STATE.On);
                    this.shopItem.RefreshState(MenuItemView.STATE.Off);
                    break;

                case SceneController.Scene.Shop:
                    if (!this.gameObject.activeInHierarchy)
                        this.gameObject.SetActive(true);
                    this.artBookItem.RefreshState(MenuItemView.STATE.Off);
                    this.myCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.lobbyItem.RefreshState(MenuItemView.STATE.Off);
                    this.selectCardItem.RefreshState(MenuItemView.STATE.Off);
                    this.shopItem.RefreshState(MenuItemView.STATE.On);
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
            var onClickCollectionTime = DateTime.Now;
            DateTime onCompleteCollectionTime;
         
            this.DoEvent(EVENT.ArtBook, go);

            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_magazine", 1);

            

            CommonProcessController.PlayButtonSound();

            artBookItem.transform.DOPunchScale(new Vector3(0.2f, -0.2f, -0.2f), 0.35f, 1, 0.1f).OnComplete(() =>
            {
            });

            
            //if(!LoadingIndicator.ActiveCheck())
            //{
            //    onCompleteCollectionTime = DateTime.Now;
            //    TimeSpan intervalTime = onClickCollectionTime - onCompleteCollectionTime;
            //    loadingTime = intervalTime.Milliseconds;
            //    SBDebug.Log("콜렉션!!" + loadingTime);
            //}
            //SBDebug.Log("콜렉션!!" + loadingTime);
            
        }

        public void OnMyCard(GameObject go)
        {
            this.DoEvent(EVENT.MyCard, go);

            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_mycard", 1);

            CommonProcessController.PlayButtonSound();

            myCardItem.transform.DOPunchScale(new Vector3(0.2f, -0.2f, -0.2f), 0.35f, 1, 0.1f).OnComplete(() =>
            {

            });
        }

        public void OnLobby(GameObject go)
        {
            this.DoEvent(EVENT.Lobby, go);

            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_lobby", 1);

            CommonProcessController.PlayButtonSound();

            lobbyItem.transform.DOPunchScale(new Vector3(0.2f, -0.2f, -0.2f), 0.35f, 1, 0.1f).OnComplete(() =>
            {

            });
        }

        public void OnSelectCard(GameObject go)
        {
            this.DoEvent(EVENT.SelectCard, go);

            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_cardgatcha", 1);

            CommonProcessController.PlayButtonSound();

            selectCardItem.transform.DOPunchScale(new Vector3(0.2f, -0.2f, -0.2f), 0.35f, 1, 0.1f).OnComplete(() =>
            {
                
            });
        }

        public void OnShop(GameObject go)
        {
            var onClickShopTime = DateTime.Now; // tweenAdd

            this.DoEvent(EVENT.Shop, go);

            TapjoyUnity.Tapjoy.TrackEvent("UserAction", "click_to_shop", 1);

            CommonProcessController.PlayButtonSound();

            shopItem.transform.DOPunchScale(new Vector3(0.2f, -0.2f, -0.2f), 0.35f, 1, 0.1f).OnComplete(() =>
            {

            });
        }

       

    }
}

