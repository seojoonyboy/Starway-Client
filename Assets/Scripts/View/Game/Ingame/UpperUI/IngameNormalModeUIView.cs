using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using Artistar.Puzzle.Core;
using com.snowballs.SWHJ.Foundation;
using TMPro;

namespace com.snowballs.SWHJ.client.view.ingame
{
    public class IngameNormalModeUIView : IngameUpperUIView
    {
        [SerializeField] private TextMeshProUGUI moveCountHeaderText;

        [SerializeField] private Image moveCountLeftValue;
        [SerializeField] private Image moveCountRightValue;
        
        public override void InitMissionIcons(Stage stageData)
        {
            base.InitMissionIcons(stageData);
        }
    }
}
