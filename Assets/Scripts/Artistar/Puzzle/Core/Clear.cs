using System;
using Newtonsoft.Json.Linq;

namespace Artistar.Puzzle.Core
{
    public class Clear : Base
    {
        public ClearType type;
        public int total;
        public int current; // 클리어한 횟수
        public int remain { get { return Math.Max(0, this.total - this.current); }}

        public Clear() {
            this.type = ClearType.None;
            this.total = 0;
            this.current = 0;
        }

        public Clear(ClearType type, int count) {
            this.type = type;
            this.total = count;
            this.current = 0;
        }

        public bool IsCleared {
            get {
                return ClearType.None == this.type || this.total <= current;
            }
        }

        public bool IsNormal {
            get {
                return 
                    this.type == ClearType.Normal ||
                    this.type == ClearType.Red ||
                    this.type == ClearType.Blue ||
                    this.type == ClearType.Green ||
                    this.type == ClearType.Yellow ||
                    this.type == ClearType.Purple ||
                    this.type == ClearType.Pink ||
                    this.type == ClearType.Brown;
            }
        }

        public bool IsMission {
            get {
                return
                    this.type == ClearType.Throphy ||
                    this.type == ClearType.Luckyball ||
                    this.type == ClearType.Grass ||
                    this.type == ClearType.TicketBox ||
                    this.type == ClearType.Barricade ||
                    this.type == ClearType.Gemstone ||
                    this.type == ClearType.RedCarpet ||
                    this.type == ClearType.Woodbox ||
                    this.type == ClearType.Puddle ||
                    this.type == ClearType.Stand;
            }
        }

        public bool IsSpecial {
            get {
                return 
                    this.type == ClearType.Special ||
                    this.type == ClearType.PaperPlane ||
                    this.type == ClearType.Rocket ||
                    this.type == ClearType.Bomb ||
                    this.type == ClearType.Mirrorball ||
                    this.type == ClearType.ShootingStar;
            }
        }

        public override JObject ToJObject()
        {
            var obj = new JObject();
            obj.Add("type", (int)this.type);
            obj.Add("total", (int)this.total);
            obj.Add("current", (int)this.current);
            return obj;
        }

        public override void FromJObject(JObject obj)
        {
            if (null != obj["type"]) {
                if (JTokenType.String == obj["type"].Type)
                    this.type = (ClearType)Enum.Parse(typeof(ClearType), (string)obj["type"]);
                else
                    this.type = (ClearType)(int)obj["type"];                    
            } else
                this.type = ClearType.None;
            this.total = (int)obj["total"];
            this.current = (int)(obj["current"] ?? 0);
        }
    }
}
