using System.Collections;
using System.Collections.Generic;
using System.Web.DynamicData;
using UnityEngine;
using Artistar.Puzzle.Core;
using com.snowballs.SWHJ.client.model;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameUpperUIView : View
    {
        [SerializeField] protected IngameMissionUIView[] missionViews;

        private const int MAX_MISSION_COUNT = 3;
        
        public virtual void InitLocales() { }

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
                    missionUIViewParam.iconType = stageData.clears[i].type.ToString();
                
                    missionViews[i].Refresh(missionUIViewParam);
                }
                else
                {
                    missionViews[i].gameObject.SetActive(false);
                }
            }
        }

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
    }
}
