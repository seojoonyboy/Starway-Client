using System;
using Newtonsoft.Json.Linq;

namespace Artistar.Puzzle.Core
{
    // 행렬 그리드내 하나의 공간을 셀이라고 함
    // 셀내에는 블럭, 제네시스 및 각종 속성이 있게된다.
    public class Cell : Base
    {
        // 블록이 위치한 행값
        public int row;
        // 블록이 위치한 열값
        public int col;
        // 셀 타입, 블럭타입과는 다르다.
        public CellType type;
        // 셀 속성
        public CellAttr attr;
        // 탑 블록 : 감옥창살
        public Block topBlock = null;
        // 매인 블록
        public Block block = null;
        // 버텀 블록
        public Block bottomBlock = null; // 뽁뽁이, 잔디, etc
        // 오른쪽 블록
        public Block rightBlock = null; // 오른쪽 벽
        // 아랫쪽 블록
        public Block belowBlock = null; // 아랫쪽 벽
        // 블럭생성 능력이 있는가?
        // this.Type의 속성이 CellAttr.Genesis일 경우, Ref멤버임(Stage.Genesises의 참조)
        public Genesis genesis = null;
        // 워프넘버 : WrapIn <-> WrapOut 매칭하기 위한 고유번호
        public int wrapNumber = -1;
        // WRAPIN 이라면 매칭되는 WRAPOUT/IN 셀레퍼를 둔다.
        public Cell wrapCell = null;

        public Cell() : base()
        {
            this.row = 0;
            this.col = 0;
            this.type = CellType.None;
            this.attr = CellAttr.None;
        }

        public Cell(int row, int col, CellType type, CellAttr attr) : base()
        {
            this.row = row;
            this.col = col;
            this.type = type;
            this.attr = attr;
        }

        public int getKey() 
        {
            return this.row * 1000 + this.col;
        }

        public override JObject ToJObject()
        {
            var obj = new JObject();
            // obj.Add("row", this.Row);
            // obj.Add("col", this.Col);
            if (CellType.Alive != this.type)
                obj.Add("type", (int)this.type);
            if (CellAttr.None != this.attr)
                obj.Add("attr", (int)this.attr);
            if (null != this.topBlock)
                obj.Add("topBlock", this.topBlock.ToJObject());
            if (null != this.block)
                obj.Add("block", this.block.ToJObject());
            if (null != this.bottomBlock)
                obj.Add("bottomBlock", this.bottomBlock.ToJObject());
            if (null != this.rightBlock)
                obj.Add("rightBlock", this.rightBlock.ToJObject());
            if (null != this.belowBlock)
                obj.Add("belowBlock", this.belowBlock.ToJObject());
            if (-1 != this.wrapNumber)
                obj.Add("wrapNumber", (int)this.wrapNumber);
            return obj;
        }

        public override void FromJObject(JObject obj)
        {
            // this.Row = (int)obj["row"];
            // this.Col = (int)obj["col"];
            this.type = null != obj["type"] ? (CellType)(int)obj["type"] : CellType.Alive;
            if (null != obj["attr"]) {
                if (JTokenType.String == obj["attr"].Type)
                    this.attr = (CellAttr)Enum.Parse(typeof(CellAttr), (string)obj["attr"]);
                else
                    this.attr = (CellAttr)(int)obj["attr"];
            } else 
                this.attr = CellAttr.None;
            this.topBlock = null != obj["topBlock"] ? Block.Factory(obj["topBlock"] as JObject) : null;
            this.block = null != obj["block"] ? Block.Factory(obj["block"] as JObject) : null;
            this.bottomBlock = null != obj["bottomBlock"] ? Block.Factory(obj["bottomBlock"] as JObject) : null;
            this.rightBlock = null != obj["rightBlock"] ? Block.Factory(obj["rightBlock"] as JObject) : null;
            this.belowBlock = null != obj["belowBlock"] ? Block.Factory(obj["belowBlock"] as JObject) : null;
            this.wrapNumber = null != obj["wrapNumber"] ? (int)obj["wrapNumber"] : -1;
        }            
    }
}
