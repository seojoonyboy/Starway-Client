using System.Collections.Generic;
using Newtonsoft.Json;

namespace Artistar.Network
{
    public class Base
    {
        public string Company;
        public virtual string ToJson()
        {
            return JsonConvert.SerializeObject(this);
        }
    }

    public class Element
    {
        public string key;
        public int value;
    }

    public class Test : Base
    {
        public string Name;
        public int Age;
        public List<Element> Numbers = new List<Element>();
    }

}
