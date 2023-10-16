using Newtonsoft.Json.Linq;

namespace Artistar.Rhythm.Core
{
    public class Base : System.Object
    {
        public virtual void LoadFromJObject(JObject obj)
        {
            throw new System.NotImplementedException();
        }
    }
}
