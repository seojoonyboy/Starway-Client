using UnityEngine;
using Artistar.Rhythm.Core;


namespace Artistar.Rhythm.Controller
{
    public partial class StageController : BaseController
    {

        #region SerializeField

        [SerializeField]
        private GameObject statusLeftUI;

        [SerializeField]
        private GameObject statusRightUI;

        #endregion



        #region Private Methods

        private void SetStatusUI()
        {
            this.statusLeftUI.SetActive(InGameLoadingScene.LoadDatas.IsStatusUI);
            this.statusRightUI.SetActive(InGameLoadingScene.LoadDatas.IsStatusUI);
        }

        #endregion

    }
}

