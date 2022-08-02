using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Artistar.Puzzle.Core
{
    // 새로운 블럭 생성을 담당하는 클래스이다.
    // Block 클래스에 이 제네시스를 넣어서 새로운 블럭 생성하는 기능을 추가한다.
    public class Genesis : Base
    {
        public int row;
        public int col;

        public GenesisType type { get; private set; }

        // 미리 채워서 블럭을 생성 시키는 블록목록
        // Type이 Randomable일 경우 랜덤으로 생성할 선택목록으로 사용된다.
        // Type이 Stackable일 경우 1회용이고
        // Type이 RepeatedlyStackable일 경우 반복적으로 추출된다.
        // Type은 인스턴스 생성됭 후 변경되지 않는다.
        public List<Block> blocks = new List<Block>();

        public Genesis() : base()
        {
            this.type = GenesisType.None;
        }

        public Genesis(GenesisType type) : base()
        {
            this.type = type;
        }

        public void ClearBlocks()
        {
            this.blocks.Clear();
        }

        // 배열의 끝에 블록 한 개를 넣는다.
        public void push(Block block)
        {
            this.blocks.Add(block);
        }

        // 배열의 첫 블록 한 개를 가져온다.
        public Block shift()
        {
            if (null != this.blocks && 0 < this.blocks.Count) {
                Block block = this.blocks[0];
                this.blocks.RemoveAt(0);
                return block;
            } else
                return null;
        }

        public override JObject ToJObject()
        {
            var obj = new JObject();
            obj.Add("row", this.row);
            obj.Add("col", this.col);
            obj.Add("type", (int)this.type);
            var blocks = new JArray();
            foreach (Block b in this.blocks)
                blocks.Add(b.ToJObject());
            obj.Add("blocks", blocks);
            return obj;
        }

        public override void FromJObject(JObject obj)
        {
            this.row = (int)obj["row"];
            this.col = (int)obj["col"];
            // this.type = (GenesisType)(int)obj["type"];
            if (null != obj["type"]) {
                if (JTokenType.String == obj["type"].Type)
                    this.type = (GenesisType)Enum.Parse(typeof(GenesisType), (string)obj["type"]);
                else
                    this.type = (GenesisType)(int)obj["type"];
            } else 
                this.type = GenesisType.None;
            this.blocks.Clear();
            JArray blocks = obj["blocks"] as JArray;
            foreach (JObject o in blocks) {
                Block block = Block.Factory(o);
                this.blocks.Add(block);
            }
        }
    }
}
