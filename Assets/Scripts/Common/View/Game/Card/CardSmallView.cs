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
        
            this.background.material = materialGray;
            this.backgroundSub.material = materialGray;
            this.artist.material = materialGray;
            this.decoration.material = materialGray;
            this.LT.material = materialGray;
            this.RT.material = materialGray;
            this.LB.material = materialGray;
            this.RB.material = materialGray;
        }
    }
}