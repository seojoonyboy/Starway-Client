using System.Collections.Generic;
using UnityEngine;
using Artistar.Rhythm.Core;

namespace Artistar.Rhythm.Controller
{

    /// <summary>
    /// 게임내 Effect 와 관련된 부분을 관리하고 제어하는 StageController.
    /// </summary>
    public partial class StageController : BaseController
    {


        #region SerializeField

        [Header("StageEffectController")]

        // 게임내 효과를 컨트롤 하는 컨트롤러.
        [SerializeField]
        private GameEffectController gameEffectController;

        [SerializeField]
        private GameObject effectFlower;

        [SerializeField]
        private GameObject effectFirework;

        #endregion



        #region Private Variables

     

        #endregion



        #region Enum


        #endregion



        #region Property

        public GameEffectController GameEffectController
        {
            get
            {
                return gameEffectController;
            }
        }

        #endregion



        #region Private Methods

        private void PlayFlowerEffect()
        {
            this.effectFlower.SetActive(true);
        }

        private void PlayFireworkEffect()
        {
            this.effectFirework.SetActive(true);
        }

      
        // 프로토 타입때 사용하던 함수. 수정필요.
        public void EndNoteParticle()
        {

        }
        #endregion
    }
}
