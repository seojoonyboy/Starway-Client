using System;
using System.Collections;
using System.Collections.Generic;
using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.Foundation;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameTimeAttackModeResultView : IngameResultView
    {
        [SerializeField] private TextMeshProUGUI levelHeaderText, levelValueText;
        [SerializeField] private TextMeshProUGUI decoBonusHeaderText, decoBonusValueText;
        
        [SerializeField] private TextMeshProUGUI finalScoreHeaderText, finalScoreValueText;
        [SerializeField] private TextMeshProUGUI goldBonusRewardHeaderText, goldBonusRewardValueText;
        [SerializeField] private TextMeshProUGUI buffApplyHeaderText;
        
        [SerializeField] private TextMeshProUGUI touchToExitText;

        [SerializeField] private Image backgroundImage;

        private Action onClickToExitCallback;
        private Coroutine scoreCoroutine;
        
        public class Params
        {
            public int scoreModeInfoCode;
            
            public double normalBlockScore;
            public int decoBonusScore;
            
            public int finalScore;
            public int goldReward;

            public Action onClickToExitCallback;
        }
        
        public void Refresh(Params p)
        {
            this.onClickToExitCallback = p.onClickToExitCallback;
            this.InitLocales();
            
            LoadingIndicator.Show();
            this.InitBackgroundImage(p.scoreModeInfoCode, () =>
            {
                LoadingIndicator.Hide();
                this.scoreCoroutine = 
                    CoroutineTaskManager.AddTask(this.InitScores(p));
            });
            
            touchToExitText
                .DOColor(
                    new Color32(255, 255, 255, 0), 1.0f)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Yoyo);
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
            this.decoBonusHeaderText.text = LocaleController.GetSystemLocale(472);
            this.finalScoreHeaderText.text = LocaleController.GetSystemLocale(473);

            this.finalScoreHeaderText.text = LocaleController.GetSystemLocale(474);
            this.goldBonusRewardHeaderText.text = LocaleController.GetSystemLocale(475);

            this.buffApplyHeaderText.text = LocaleController.GetSystemLocale(476);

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
                    this.goldBonusRewardValueText.text = "+" + amount;
                }, () =>
                {
                    this.goldBonusRewardValueText.text = "+" + p.goldReward.ConvertCommaString();
                });
                this.goldBonusRewardValueText.text = "+" + p.goldReward;
            }
            yield return new WaitForSeconds(0.1f);
        }
        
        public override void OnClickToExit()
        {
            base.OnClickToExit();
            
            this.onClickToExitCallback?.Invoke();
        }
        
        private void OnDestroy()
        {
            touchToExitText.DOKill();
        }
    }
}
