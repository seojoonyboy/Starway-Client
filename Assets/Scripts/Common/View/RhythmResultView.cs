using Snowballs.Client.Scene;
using EnhancedScrollerDemos.GridSelection;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

        public enum EVENT
        {
            Back,
            Retry,
            RhythmLobby,
        }

        public void OnBack(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Back, go);
        }

        public void OnRetry(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Retry, go);
        }

        public void OnRhythmLobby(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.RhythmLobby, go);
        }

    }
}
