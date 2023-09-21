using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using TMPro;
using Artistar.Puzzle.Core;

namespace Snowballs.Client.view.ingame
{
    public class IngameNormalModeUIView : IngameUpperUIView
    {
        [SerializeField] private TextMeshProUGUI moveCountHeaderText;
        [SerializeField] private TextMeshProUGUI moveCountValueText;

        public override void InitMissionIcons(Stage stageData)
        {
            base.InitMissionIcons(stageData);
        }

        public override void UpdateRemainMoveCount(int remainMoveCount)
        {
            base.UpdateRemainMoveCount(remainMoveCount);
            this.moveCountValueText.text = string.Format("{0:D2}", remainMoveCount);
        }
    }
}
