using UnityEngine;

namespace Snowballs.Client.View
{
    public class CardSmallView : CardView
    {
        new public class Params : CardView.Params { }

        public void OnRefresh(Params p)
        {
            this.paramBuffer = p;
            
            base.OnRefresh();
        }

        public void SetGrayCard(Material materialGray)
        {
            if(this == null) return;
            
            this.artist.material = materialGray;
            this.border.material = materialGray;
            this.back.material = materialGray;
            this.logo.material = materialGray;
        }
    }
}