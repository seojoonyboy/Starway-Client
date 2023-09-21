using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace com.snowballs.SWHJ.client.view
{
    public class RankButtonView : View
    {
        [SerializeField] 
        private PuzzleLobbyView lobbyView;
        
        private bool isClicked = false;
        
        public void OnClickRankButton()
        {
            _OnClickRankButton();
        }

        private async UniTaskVoid _OnClickRankButton()
        {
            if(this.isClicked) return;
            
            this.isClicked = true;
            
            this.lobbyView.OnRankingBtn();
            this.isClicked = false;
        }
        
    }
}