using Snowballs.Client.Controller.Etc;
using UnityEngine;

namespace Snowballs.Client.View.Etc
{
    public class PaginationItemView : MonoBehaviour
    {
        [SerializeField] 
        private GameObject onObj;
        
        [SerializeField] 
        private GameObject offObj;

        [SerializeField] 
        private GameObject plusIconObj;
        
        public void DoActive()
        {
            this.onObj.SetActive(true);
            this.offObj.SetActive(false);
        }

        public void DoDeactive()
        {
            this.onObj.SetActive(false);
            this.offObj.SetActive(true);
        }

        public void DoActivePlusIcon()
        {
            this.plusIconObj.SetActive(true);
        }

        public void DoDeactivePlusIcon()
        {
            this.plusIconObj.SetActive(false);
        }
    }
}
