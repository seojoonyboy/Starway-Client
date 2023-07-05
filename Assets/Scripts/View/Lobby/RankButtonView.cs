using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEditor.VersionControl;
using UnityEngine;

namespace com.snowballs.SWHJ.client.view
{
    public class RankButtonView : View
    {
        [SerializeField] 
        private LobbyView lobbyView;
        
        [SerializeField] 
        private Animator bt_rank_rank_1;

        [SerializeField] 
        private Animator bt_rank_rank_2;

        [SerializeField] 
        private GameObject bt_rank_effect_act_02;

        [SerializeField]
        private float animDuration = 2.0f;

        private void Start()
        {
            this.SetDefaultState();
        }

        private bool isClicked = false;
        
        public void OnClickRankButton()
        {
            _OnClickRankButton();
        }

        private async UniTaskVoid _OnClickRankButton()
        {
            if(this.isClicked) return;

            this.SetClickedState();
            this.isClicked = true;
            
            await UniTask.Delay(TimeSpan.FromSeconds(2.0f));
            
            this.SetDefaultState();
            this.lobbyView.OnRankingBtn();
            this.isClicked = false;
        }

        private void SetDefaultState()
        {
            this.bt_rank_rank_1.enabled = false;
            this.bt_rank_rank_2.enabled = true;
            
            this.bt_rank_rank_2.Rebind();
            this.bt_rank_rank_2.Update(0);
            
            this.bt_rank_effect_act_02.SetActive(false);
        }

        private void SetClickedState()
        {
            this.bt_rank_rank_1.enabled = true;
            this.bt_rank_rank_2.enabled = false;
            
            this.bt_rank_rank_1.Rebind();
            this.bt_rank_rank_1.Update(0);
            
            this.bt_rank_effect_act_02.SetActive(true);
        }
    }
}