using Snowballs.Client.Scene;
using EnhancedScrollerDemos.GridSelection;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Snowballs.Client.Foundation;

namespace Snowballs.Client.View
{
    public class RhythmResultView : View
    {

        [SerializeField]
        private RhythmResultScoreView scoreView;

        public RhythmResultScoreView ScoreView
        {
            get
            {
                return this.scoreView;
            }
        }

        [SerializeField]
        private RhythmResultJudgmentView judgmentView;

        public RhythmResultJudgmentView JudgmentView
        {
            get
            {
                return this.judgmentView;
            }
        }

        [SerializeField]
        private Transform title;

        [SerializeField]
        private TMP_Text titleText;

        [SerializeField]
        private RectTransform tempTitle;

        public enum EVENT
        {
            Back,
            Retry,
            RhythmLobby,
        }


        public void SetTitleTransform()
        {
            StartCoroutine(SetTitlePosition());
        }

        public void SetTitleText(string text)
        {
            this.titleText.text = text;
        }

        // 해상도에 따른 타이틀 이미지 위치를 빈 공간 중앙으로 조절하기 위해.
        IEnumerator SetTitlePosition()
        {
            yield return new WaitForEndOfFrame();
            //   this.title.SetAnchors(UIExtention.AnchorPresets.TopCenter, 0f, (tempTitle.rect.height *-1f -50) * 0.5f);
            this.title.SetAnchors(UIExtention.AnchorPresets.TopCenter, 0f, ((tempTitle.rect.height * -1f - 50f) * 0.5f + 58f));
        }


        public void OnBack(GameObject go)
        {
            this.DoEvent(EVENT.Back, go);
        }

        public void OnRetry(GameObject go)
        {
            this.DoEvent(EVENT.Retry, go);
        }

        public void OnRhythmLobby(GameObject go)
        {
            this.DoEvent(EVENT.RhythmLobby, go);
        }

    }
}
