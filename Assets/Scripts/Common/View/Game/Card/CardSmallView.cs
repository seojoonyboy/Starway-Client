namespace Snowballs.Client.view
{
    public class CardSmallView : CardView
    {
        new public class Params : CardView.Params
        {
            //public int index;
        }

        //[SerializeField] private Text Index;

        public void OnRefresh(Params p)
        {
            base.OnRefresh();
        }
    }
}