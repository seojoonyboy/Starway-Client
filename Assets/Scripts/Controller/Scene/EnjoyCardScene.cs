using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.client.view;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace com.snowballs.SWHJ.presenter
{
    public class EnjoyCardScene : Scene
    {
        [SerializeField] private ResolutionControllerBase resolutionController;
        EnjoyCardView enjoyCardView;

        Scene preScene;

        public enum STATE
        {
            None = 0,
            ResizingCanvas = 1,  //runtime 캔버스 해상도 대응
            ResizingCanvasFinished = 2,
            Main = 3,
        }

        private void Awake()
        {
            this.enjoyCardView = (EnjoyCardView)this.mainSceneView;

            preScene = SceneController.SceneInstance;

            SceneController.SetSceneInstance(this);

            this.StateChange(STATE.ResizingCanvas);

        }
        private void StateChange(STATE to)
        {
            this.SetState(to);

            switch (to)
            {
                case STATE.ResizingCanvas:
                    resolutionController.Open(() =>
                    {
                        this.StateChange(STATE.ResizingCanvasFinished);
                    });
                    break;

                case STATE.ResizingCanvasFinished:

                    this.enjoyCardView.Init();

                    this.SetCard();

                    this.SetState(STATE.Main);
                    break;
            }
        }

        protected override void OnBack()
        {
            switch ((STATE)this.State)
            {
                case STATE.Main:
                    OnClickClose();
                    break;
            }
        }

        void SetCard()
        {
            EnjoyCardView.Params param = new EnjoyCardView.Params();

            MyCardStorage.CardItem cardItem = null;

            switch (GameStorage.EnjoyCardType)
            {
                case type.EnjoyCardType.Mine:
                    cardItem = GameStorage.MyCardStorage.selectedCard;
                    break;

                case type.EnjoyCardType.MineDeco:
                    cardItem = GameStorage.MyCardStorage.selectedDecoCard;
                    break;

                case type.EnjoyCardType.Yours:
                    cardItem = GameStorage.MyCardStorage.enjoyCard;
                    break;
            }
            //var cardItem = (GameStorage.EnjoyCardType == type.EnjoyCardType.Mine) ? GameStorage.MyCardStorage.selectedCard : GameStorage.MyCardStorage.enjoyCard;

            param.cardParam = ViewController.GetLargeCardView(cardItem);

            param.signPath = TextureController.GetTexturePath(cardItem.CardData.GetArtistInfoSonByArtistCode().GetArtistResourceSonBySignImage());

            param.grade = cardItem.grade;
            param.name = cardItem.CardName;
            param.createdAt = cardItem.AcquiredAt;
            param.message = cardItem.Message;
            param.editionNumber = cardItem.UniqueNo;

            param.isKorean = (LocaleController.GetPlayerLocale().Equals("ko"));

            this.enjoyCardView.Refresh(param);
        }

        public void OnClickClose()
        {
            var scene = SceneManager.GetActiveScene();

            var myCardScene = SceneManager.GetSceneByName("MyCard");

            CommonProcessController.PlayButtonSound();

            SceneController.SetSceneInstance(preScene);

            StartCoroutine(UnLoadScene());
        }

        public IEnumerator UnLoadScene()
        {
            yield return null;

            AsyncOperation asyncLoad = UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(10);

            do
            {
                yield return null;
            }
            while (!asyncLoad.isDone);
        }
    }
}