using System.Collections;
using System.Collections.Generic;
using Snowballs.Sheets.Data;
using UnityEngine;

namespace Snowballs.Client.Etc
{
    public class SkillLog : MonoBehaviour
    {
        private static SkillLog _instance = null;
        public static SkillLog Instance => SkillLog._instance;
        
        private bool IsOpened => SkillLog.Instance != null;
        
        private void Awake()
        {
            SkillLog._instance = this;
        }
    
        private void OnDestroy()
        {
            SkillLog._instance = null;
        }

        public void UseCard(CardSkillSetSon cardSkillSet)
        {
            if(!this.IsOpened) return;
            
        }
    }
}
