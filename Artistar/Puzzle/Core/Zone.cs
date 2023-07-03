using Newtonsoft.Json.Linq;

namespace Artistar.Puzzle.Core
{
    // 중력효과가 적용하는 영역
    // 존을 넣는 이유는 워프인-아웃을 서로 다른 존에 위시시켜서 셀의 이동이 되어야
    // 중력효과를 정확히 구현할 수 있기 때문이다.
    public class Zone : Base
    {
        public int left;
        public int top;
        public int right;
        public int bottom;

        public Zone()
        {
            this.left = 0;
            this.top = 0;
            this.right = 1;
            this.bottom = 1;
        }

        public Zone(int left, int top, int right, int bottom)
        {
            this.left = left;
            this.top = top;
            this.right = right;
            this.bottom = bottom;
        }

        public override JObject ToJObject()
        {
            JObject obj = new JObject();
            obj.Add("left", this.left);
            obj.Add("top", this.top);
            obj.Add("right", this.right);
            obj.Add("bottom", this.bottom);
            return obj;
        }

        public override void FromJObject(JObject obj)
        {
            this.left = (int)obj["left"];
            this.top = (int)obj["top"];
            this.right = (int)obj["right"];
            this.bottom = (int)obj["bottom"];
        }
    }
}
