using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Artistar.Puzzle.Core;
using com.snowballs.SWHJ.client.model;
using TMPro;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameUpperUIView : View
    {
        [SerializeField] protected IngameMissionUIView[] missionViews;

        private const int MAX_MISSION_COUNT = 3;
        
        public virtual void InitLocales() { }
        public virtual void SetPrevScore() { }

        public virtual void InitMissionIcons(Stage stageData)
        {
            if(missionViews.Length == 0) return;
            
            for (int i = 0; i < MAX_MISSION_COUNT; i++)
            {
                if(i > missionViews.Length) return;
                
                if (stageData.clears[i].total != 0)
                {
                    missionViews[i].gameObject.SetActive(true);
                    
                    IngameMissionUIView.Param missionUIViewParam = new IngameMissionUIView.Param();
                    missionUIViewParam.iconSpriteImage = Resources.Load<Sprite>(
                        "Blocks/MissionIcon/" + 
                        GameStorage.StageStorage.GetClearIconName(stageData.clears[i].type)
                    );
                    missionUIViewParam.amount = stageData.clears[i].total;
                    missionUIViewParam.iconType = ((int)stageData.clears[i].type).ToString();
                
                    missionViews[i].Refresh(missionUIViewParam);
                }
                else
                {
                    missionViews[i].gameObject.SetActive(false);
                }
            }
        }
        
        public virtual void TimeEnd(){ }

        public IngameMissionUIView[] GetMissionViews()
        {
            return this.missionViews;
        }

        public virtual void UpdateMissionCount(Stage stage)
        {
            if(missionViews.Length == 0) return;

            for (int i = 0; i < MAX_MISSION_COUNT; i++)
            {
                missionViews[i].UpdateAmount(stage.clears[i].remain);
            }
        }

        public virtual void UpdateScoreValue(double newScore) { } 
        public virtual void UpdateRemainMoveCount(int remainMoveCount) { }

        protected const int countFPS = 30;

        private Coroutine textIncreaseEffectCoroutine;
        protected virtual void TextIncreaseEffect(
            int prev, 
            int next, 
            float duration, 
            Action<int> onUpdate,
            Action onComplete)
        {
            int previousValue = prev;
            int stepAmount = 0;
            
            if(this.textIncreaseEffectCoroutine != null) CoroutineTaskManager.RemoveTask(this.textIncreaseEffectCoroutine);
            this.textIncreaseEffectCoroutine = CoroutineTaskManager.AddTask(_Task());
            
            IEnumerator _Task()
            {
                WaitForSeconds Wait = new WaitForSeconds(1f / countFPS);
                if (next - previousValue < 0)
                    stepAmount = Mathf.FloorToInt((next - previousValue) / (countFPS * duration));
                else
                    stepAmount = Mathf.CeilToInt((next - previousValue) / (countFPS * duration));

                if (previousValue < next)
                {
                    while (previousValue < next)
                    {
                        previousValue += stepAmount;

                        if (previousValue > next) 
                            previousValue = next;

                        onUpdate?.Invoke(previousValue);
                        yield return Wait;
                    }
                    onComplete?.Invoke();
                }
                else
                {
                    while (previousValue > next)
                    {
                        previousValue += stepAmount;

                        if (previousValue > next)
                            previousValue = next;

                        onUpdate?.Invoke(previousValue);
                        yield return Wait;
                    }
                    onComplete?.Invoke();
                }
            }
        }
    }
}
