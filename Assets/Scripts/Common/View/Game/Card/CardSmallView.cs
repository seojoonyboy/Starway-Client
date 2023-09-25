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
    }
}