using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Artistar.Puzzle.Core;
using com.snowballs.Etc;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.presenter;
using com.snowballs.SWHJ.type;
using DG.Tweening;
using Snowballs.Network.API;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Util;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameNormalAndTimeModeResultView : IngameResultView
    {
        [SerializeField] private Transform[] subPanels;
        
        [SerializeField] private TextMeshProUGUI levelHeaderText, levelValueText;
        [SerializeField] private TextMeshProUGUI decoBonusHeaderText, decoBonusValueText;
        [SerializeField] private TextMeshProUGUI finishTimeHeaderText, finishTimeValueText;
        [SerializeField] private TextMeshProUGUI themeBonusHeaderText, themeBonusValueText;
        
        [SerializeField] private TextMeshProUGUI finalScoreHeaderText, finalScoreValueText;
        [SerializeField] private TextMeshProUGUI goldBonusHeaderText, goldValueText;
        [SerializeField] private TextMeshProUGUI buffCardApplyHeaderText;
        
        [SerializeField] private TextMeshProUGUI touchToExitText;
        
        [SerializeField] private Image backgroundImage;

        [SerializeField] private GameObject buffCardPanelObj;       //버프카드 점수 적용 영역 GameObject

        [SerializeField] private GameObject leftTopImage;

        [SerializeField] private RawImage goldIconImage;
        
        private Action onClickToExitCallback;
        private Coroutine scoreCoroutine;

        public Stage stage;
        
        public class Params
        {
            public int scoreModeInfoCode;
            
            public double normalBlockScore;
            
            public int decoBonusScore;
            public int themeBonusScore;
            
            public string finishTime;

            public int finalScore;
            public int goldReward;

            public InGameController ingameController;
            
            public Action onClickToExitCallback;
            public StageScoreState resultKind;

            public Stage stage;

            public bool isBuffCardExist;
        }
        
        private Params parm;
        private VariationItemDto[] acquiredItems;

        public void Refresh(Params p)
        {
            this.parm = p;
            this.scoreCoroutine = CoroutineTaskManager.AddTask(this.Task(p));

            int itemProductionCode = 1;
            int itemResourceCode = SBDataSheet.Instance.ItemProduction[itemProductionCode].IconImage;
            ItemResource itemResource = SBDataSheet.Instance.ItemResource[itemResourceCode];
            WWWFile.DownloadPath iconPath = TextureController.GetTexturePath(itemResource);
            this.goldIconImage.SetTexture(iconPath);
        }
        
        IEnumerator Task(Params p)
        {
            LoadingIndicator.Show();
            
            this.stage = this.parm.stage;
            yield return ScoreModeSuccessRequest();
            yield return new WaitForSeconds(1.0f);
            
            LoadingIndicator.Hide();
            this.leftTopImage.SetActive(true);
            
            this.onClickToExitCallback = p.onClickToExitCallback;
            this.InitLocales();

            bool isFinishedImageLoad = false;
            this.InitBackgroundImage(p.scoreModeInfoCode, () =>
            {
                LoadingIndicator.Hide();
                this.uiParentObj.SetActive(true);

                isFinishedImageLoad = true;
            });
            yield return new WaitUntil(() => isFinishedImageLoad);
            
            this.EnableScreenButton();
            
            CommonProcessController.PlayVoice(AudioController.VoiceBundle.StageClear);
            yield return InitScores(p);
            
            touchToExitText
                .DOColor(
                    new Color32(255, 255, 255, 0), 1.0f)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Yoyo);
            
            if(this.buffCardPanelObj == null) yield break;
            this.buffCardPanelObj.SetActive(p.isBuffCardExist);
        }

        IEnumerator ScoreModeSuccessRequest()
        {
            bool isFinished = false;
            
            Int64 playTime = 0;
            if (DateTime.MinValue == this.stage.startDate) { playTime = 0; }
            else { playTime = (long)this.stage.lastSeconds; }

            var usedTurn = this.stage.turn;
            var remainTurn = this.stage.remainTurn;
            var stageRetryCount = this.stage.retryCount;
            var stageChanceMove = 5 * stageRetryCount;
            var totalTurn = this.stage.totalTurn - stageChanceMove;
            
            //this.parm.ingameController.CardViews
            
            StageScoreResultDto stageScoreResultDto = new StageScoreResultDto(
                stageStartNo: InGameController.selectedStageNo.Value,
                resultKind : StageScoreState.COMPLETE,
                score: this.parm.finalScore,
                move: usedTurn,
                BlockLog.Instance.GetRemovedBlocks(),
                playTime : playTime * 1000      //ms
            );
        
            RequestDto<StageScoreResultDto> requestDto = new RequestDto<StageScoreResultDto>(
                0, 
                stageScoreResultDto, 
                Guid.NewGuid().ToString(), 
                SBTime.Instance.ISOServerTime
            );
            
            GameStage.ScoreSubmit(requestDto, responseDto =>
            {
                if (responseDto.code == (int)ResponseCode.OK)
                {
                    HistoryDto dto = new HistoryDto("StageRewardInfo", InGameController.selectedScoreStageDto.stage);
                    RequestDto<HistoryDto> historyRequestDto = new RequestDto<HistoryDto>(
                        0, 
                        dto, 
                        Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime
                    );

                    var networkManager = GameScene.Instance.NetworkManager;
                    networkManager.Ack(historyRequestDto, (ackResponse) =>
                    {
                        if (ackResponse != null && (ResponseCode)ackResponse.code == ResponseCode.OK)
                        {
                            isFinished = true;
                            this.acquiredItems = responseDto.data.item.acquiredItems;
                            GameStorage.ItemStorage.GetReward(responseDto.data.item);

                            var gold = this.acquiredItems.ToList().Find(
                                x => x.code == (int)PaymentItem.Gold
                            );
                            
                            this.parm.goldReward = gold != null ? (int)gold.count : 0;
                        }
                        //ack 오류
                        else
                        {
                            isFinished = true;
                        }
                    });
                }
                else
                {
                    isFinished = true;
                }
            });
            yield return new WaitUntil(() => isFinished);
            
            SBDebug.Log("ScoreModeSuccessRequest finished");
        }
        
        public void InitBackgroundImage(int scoreModeInfoCode, Action cb)
        {
            string imagePath = GameStorage.ScoreModeStorage.GetResultBackgroundTexturePath(scoreModeInfoCode);

            if (imagePath != null)
            {
                WWWFile.DownloadPath downloadPath = 
                    new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, imagePath);
                TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
                {
                    this.backgroundImage.enabled = true;
                    this.backgroundImage.sprite = Sprite.Create(
                        texture, 
                        new Rect(0, 0, texture.width, texture.height), 
                        new Vector2(0.5f, 0.5f), 100f);

                    this.backgroundImage.mainTexture.wrapMode = TextureWrapMode.Clamp;
                    
                    float screenHeight = PopupRoot.Instance.GetHeight();
                    float textureRatio = 1920.0f / 1661.0f;

                    float targetWidth = screenHeight / textureRatio;
                    this.backgroundImage.GetComponent<RectTransform>().sizeDelta = new Vector2(targetWidth, screenHeight);
                    
                    cb?.Invoke();
                });
            }
            else
            {
                cb?.Invoke();
            }
        }

        public void InitLocales()
        {
            this.levelHeaderText.text = LocaleController.GetSystemLocale(470);
            this.themeBonusHeaderText.text = LocaleController.GetSystemLocale(471);
            this.decoBonusHeaderText.text = LocaleController.GetSystemLocale(472);
            this.themeBonusHeaderText.text = LocaleController.GetSystemLocale(471);

            this.finishTimeHeaderText.text = LocaleController.GetSystemLocale(473);
            this.finalScoreHeaderText.text = LocaleController.GetSystemLocale(474);
            this.goldBonusHeaderText.text = LocaleController.GetSystemLocale(475);

            this.buffCardApplyHeaderText.text = LocaleController.GetSystemLocale(476);

            this.touchToExitText.text = LocaleController.GetSystemLocale(477);
        }

        IEnumerator InitScores(Params p)
        {
            //일반 블록 점수
            {
                this.TextIncreaseEffect(0, (int)p.normalBlockScore, 2.0f, (amount) =>
                {
                    this.levelValueText.text = "+" + amount;
                }, () =>
                {
                    this.levelValueText.text = "+" + p.normalBlockScore.ConvertCommaString(1);
                });
            }
            yield return new WaitForSeconds(0.1f);
            
            //꾸미기 점수
            {
                this.TextIncreaseEffect(0, p.decoBonusScore, 2.0f, (amount) =>
                {
                    this.decoBonusValueText.text = "+" + amount;
                }, () =>
                {
                    this.decoBonusValueText.text = "+" + p.decoBonusScore.ConvertCommaString();
                });
                this.decoBonusValueText.text = "+" + p.decoBonusScore;
            }
            yield return new WaitForSeconds(0.1f);
            
            //테마 보너스 점수
            {
                this.TextIncreaseEffect(0, p.themeBonusScore, 2.0f, (amount) =>
                {
                    this.themeBonusValueText.text = "+" + amount;
                }, () =>
                {
                    this.themeBonusValueText.text = "+" + p.themeBonusScore.ConvertCommaString();
                });
                this.themeBonusValueText.text = "+" + p.themeBonusScore;
            }
            yield return new WaitForSeconds(0.1f);
            
            //최종 점수
            {
                this.TextIncreaseEffect(0, p.finalScore, 2.0f, (amount) =>
                {
                    this.finalScoreValueText.text = "+" + amount;
                }, () =>
                {
                    this.finalScoreValueText.text = "+" + p.finalScore.ConvertCommaString();
                });
                this.finalScoreValueText.text = "+" + p.decoBonusScore;
            }
            yield return new WaitForSeconds(0.1f);
            
            //골드 획득
            {
                this.TextIncreaseEffect(0, p.goldReward, 2.0f, (amount) =>
                {
                    this.goldValueText.text = "+" + amount;
                }, () =>
                {
                    this.goldValueText.text = "+" + p.goldReward.ConvertCommaString();
                });
                this.goldValueText.text = "+" + p.goldReward;
            }
            yield return new WaitForSeconds(0.1f);

            //달성 시간
            this.finishTimeValueText.text = p.finishTime;
        }

        public override void OnClickToExit()
        {
            base.OnClickToExit();
            
            this.onClickToExitCallback?.Invoke();
        }
        
        private void OnDestroy()
        {
            touchToExitText.DOKill();
            if(this.scoreCoroutine != null)
                CoroutineTaskManager.RemoveTask(this.scoreCoroutine);
        }
    }
}
