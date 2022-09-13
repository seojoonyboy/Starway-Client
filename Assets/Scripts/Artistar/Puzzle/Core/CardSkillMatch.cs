using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;

using Snowballs.Sheets;

namespace Artistar.Puzzle.Core
{
    public class OffsetCell {
        public int or;
        public int oc;
    }

    public class CardSkill {
        public int code;
        public int type;
        public List<OffsetCell> cells = null;
        public int randomSize = 0;
    }

    public class CardSkillMatchResult 
    {
        public CardSkillType type = CardSkillType.None;
        public Cell me = null;
        public List<Cell> cells = null;
    }

    public class CardSkillMatch
    {
        private static System.Random randomIdx = new System.Random();
        private Stage s;
        private HashSet<Block> uniq = new HashSet<Block>();

        public CardSkillMatch(Stage stage, List<Block> excludedBlocks = null) {
            this.s = stage;
            // 매칭에 포함 안되어야 할 블록들
            if (null != excludedBlocks)
                foreach (Block block in excludedBlocks)
                    if (null != block)
                        this.uniq.Add(block);
        }

        private static Dictionary<int, CardSkill> cardSkills = null;

        private void LoadFromDataSheet()
        {
            // Debug.Log("LoadFromDataSheet()");
            var result = new Dictionary<int, CardSkill>();
            foreach (var value in SBDataSheet.Instance.CardSkill.Values) {
                CardSkill cskill = new CardSkill();
                cskill.code = value.Code;
                cskill.type = value.Type;
                if (1 == cskill.type) {
                    // Debug.Log("Code = " + cskill.code + ", Type = " + cskill.type + ", Cells = " + value.Cells);
                    cskill.cells = new List<OffsetCell>();
                    JObject obj = JObject.Parse("{\"cells\":[" + value.Cells + "]}");
                    JArray cells = obj["cells"] as JArray;
                    foreach (JArray o in cells) {
                        OffsetCell ocell = new OffsetCell();
                        ocell.or = 0 < o.Count ? (int)o[0] : 0;
                        ocell.oc = 1 < o.Count ? (int)o[1] : 0;
                        cskill.cells.Add(ocell);
                    }
                } else {
                    // Debug.Log("Code = " + cskill.code + ", Type = " + cskill.type + ", RandomSize = " + value.RandomSize);
                    cskill.randomSize = value.RandomSize;
                }
                result.Add(value.Code, cskill);
            }
            cardSkills = result;
        }

        public CardSkillMatchResult Analyse3(Cell me)
        {
#if AUTOPLAY_IN_SCENE
            CardSkillType type = CardSkillType.Emerald_Horizontal_3;
            var result = this.Analyse(type, me);
            return result;
#else
            // TODO: 카드스킬번호로부터 카드스킬타입을 얻고
            int skillBlockNo = me.block.cardSkillNo;
            var skillSet = SBDataSheet.Instance.CardInfo[me.block.cardSkillNo].GetCardSkillSet();
            CardSkillType type = (CardSkillType)skillSet[me.block.cardGrade - 1].SkillType;
            var result = this.Analyse2(type, me);
            return result;
#endif
        }

        public CardSkillMatchResult Analyse2(CardSkillType type, Cell me = null)
        {
            List<Cell> cells = null;
            // DataSheet로부터 값을 얻는다.
            if (null == cardSkills)
                this.LoadFromDataSheet();
            int code = (int)type;
            CardSkill cskill = cardSkills[code];
            if (null == cskill)
                return null;
            if (1 == cskill.type) {
                int width;
                int height;
                getWH(out width, out height);
                // Debug.Log("CODE = " + code + ", W=" + width + ", H=" + height);
                if (null == me)
                    me = this.getMe(width, height);
                cells = new List<Cell>();
                foreach (var o in cskill.cells)
                    A(o.or, o.oc);
            } else {
                // me = null;
                cells = this.getCellsRandomly(cskill.randomSize);
            }
            CardSkillMatchResult result = new CardSkillMatchResult();
            result.type = type;
            result.me = me;
            result.cells = cells;
            return result;


            void getWH(out int width, out int height) {
                int minW = 999, maxW = -999;
                int minH = 999, maxH = -999;
                foreach (OffsetCell offset in cskill.cells) {
                    minW = Math.Min(minW, offset.oc);
                    maxW = Math.Max(maxW, offset.oc);
                    minH = Math.Min(minH, offset.or);
                    maxH = Math.Max(maxH, offset.or);
                }
                width = Math.Min(5, 1 + maxW - minW);
                height = Math.Min(5, 1 + maxH - minH);
                // width = 1 + maxW - minW;
                // height = 1 + maxH - minH;
            }
            void A(int offsetRow, int offsetCol) {
                if (0 <= me.row + offsetRow &&
                    me.row + offsetRow < this.s.rowCount &&
                    0 <= me.col + offsetCol &&
                    me.col + offsetCol < this.s.colCount)
                {
                    Cell tmpCell = this.s.cells[me.row+offsetRow, me.col+offsetCol];
                    if (CellType.Alive == tmpCell.type && null != tmpCell.block && !this.uniq.Contains(tmpCell.block)) {
                        cells.Add(tmpCell);
                        this.uniq.Add(tmpCell.block);
                    }
                }
            }
        }

        public CardSkillMatchResult Analyse(CardSkillType type, Cell me = null)
        {
            // Cell me = null;
            List<Cell> cells = new List<Cell>();
            switch (type) {
                // 1.가로 제거 (기준+1), 3칸
                case CardSkillType.Emerald_Horizontal_3:
                    if (null == me)
                        me = this.getMe(3, 1);
                    A(0,-1); A(0,0); A(0,1);
                    break;
                // 2.세로 제거 (기준+1), 3칸
                case CardSkillType.Emerald_Vertical_3:
                    if (null == me)
                        me = this.getMe(1,3);
                    A(-1,0);
                    A(0,0);
                    A(1,0);
                    break;
                // 3./모양 제거 (기준+1) 3칸
                case CardSkillType.Emerald_Right_Diagonal_3:
                    if (null == me)
                        me = this.getMe(3,3);
                            A(-1,1);
                        A(0,0);
                    A(1,-1);
                    break;
                // 4.\모양 제거 (기준+1), 3칸
                case CardSkillType.Emerald_Left_Diagonal_3:
                    if (null == me)
                        me = this.getMe(3,3);
                    A(-1,-1);
                        A(0,0);
                            A(1,1);
                    break;
                // 5.랜덤 셀 3개 SpecialAttack, 3칸
                case CardSkillType.Emerald_Random_3:
                    // me = null;
                    cells = this.getCellsRandomly(3);
                    break;
                // 6.가로 제거 (기준+2), 5칸
                case CardSkillType.Sapphire_Horizontal_5:
                    if (null == me)
                        me = this.getMe(5, 1);
                    A(0,-2); A(0,-1); A(0,0); A(0,1); A(0,2);
                    break;
                // 7.세로 제거 (기준+2), 5칸
                case CardSkillType.Sapphire_Vertical_5:
                    if (null == me)
                        me = this.getMe(1, 5);
                    A(-2,0);
                    A(-1,0);
                    A(0,0);
                    A(1,0);
                    A(2,0);
                    break;
                // 8./모양 제거 (기준+2), 5칸
                case CardSkillType.Sapphire_Right_Diagonal_5:
                    if (null == me)
                        me = this.getMe(5, 5);
                                    A(-2,2);
                                A(-1,1);
                            A(0,0);
                        A(1,-1);
                    A(2,-2);
                    break;
                // 9.\모양 제거 (기준+2), 5칸
                case CardSkillType.Sapphire_Left_Diagonal_5:
                    if (null == me)
                        me = this.getMe(5, 5);
                    A(-2,-2);
                        A(-1,-1);
                            A(0,0);
                                A(1,1);
                                    A(2,2);
                    break;
                // 10.X자 제거 (기준+1), 5칸
                case CardSkillType.Sapphire_Cross_5:
                    if (null == me)
                        me = this.getMe(3,3);
                    A(-1,-1); A(-1,1);
                        A(0,0);
                    A(1,-1); A(1,1);
                    break;
                // 11.+자 제거 (기준+1), 5칸
                case CardSkillType.Sapphire_Plus_5:
                    if (null == me)
                        me = this.getMe(3,3);
                             A(-1,0);
                    A(0,-1); A(0,0); A(0,1);
                             A(1,0);
                    break;
                // 12.랜덤 셀 5개 SpecialAttack, 5칸
                case CardSkillType.Sapphire_Random_5:
                    // me = null;
                    cells = this.getCellsRandomly(5);
                    break;
                // 13.가로 제거 (기준+4), 9칸
                case CardSkillType.Ruby_Horizontal_9:
                    if (null == me)
                        me = this.getMe(9, 1);
                    A(0,-4); A(0,-3); A(0,-2); A(0,-1); A(0,0); A(0,1); A(0,2); A(0,3); A(0,4);
                    break;
                // 14.세로 제거 (기준+4), 9칸
                case CardSkillType.Ruby_Vertical_9:
                    if (null == me)
                        me = this.getMe(1, 9);
                    A(-4,0);
                    A(-3,0);
                    A(-2,0);
                    A(-1,0);
                    A(0,0);
                    A(1,0);
                    A(2,0);
                    A(3,0);
                    A(4,0);
                    break;
                // 15./모양 제거 (기준+4), 9칸
                case CardSkillType.Ruby_Right_Diagonal_9:
                    if (null == me)
                        me = this.getMe(9, 9);
                                                    A(-4,4);
                                                A(-3,3);
                                            A(-2,2);
                                        A(-1,1);
                                    A(0,0);
                                A(1,-1);
                            A(2,-2);
                        A(3,-3);
                    A(4,-4);
                    break;
                // 16.\모양 제거 (기준+4), 9칸
                case CardSkillType.Ruby_Left_Diagonal_9:
                    if (null == me)
                        me = this.getMe(9, 9);
                    A(-4,-4);
                        A(-3,-3);
                            A(-2,-2);
                                A(-1,-1);
                                    A(0,0);
                                        A(1,1);
                                            A(2,2);
                                                A(3,3);
                                                    A(4,4);
                    break;
                // 17.X자 제거 (기준+2), 9칸
                case CardSkillType.Ruby_Cross_9:
                    if (null == me)
                        me = this.getMe(5, 5);
                    A(-2,-2);       A(-2,2);
                        A(-1,-1); A(-1,1);
                            A(0,0);
                        A(1,-1); A(1,1);
                    A(2,-2);        A(2,2);
                    break;
                // 18.+자 제거 (기준+2), 9칸
                case CardSkillType.Ruby_Plus_9:
                    if (null == me)
                        me = this.getMe(5, 5);
                                      A(-2,0);
                                      A(-1,0);
                    A(0,-2); A(0,-1); A(0,0); A(0,1); A(0,2);
                                      A(1,0);
                                      A(2,0);
                    break;
                // 19.3*3 제거 (9칸)
                case CardSkillType.Ruby_3x3_9:
                    if (null == me)
                        me = this.getMe(3, 3);
                    A(-1,-1); A(-1,0); A(-1,1);
                    A(0,-1);  A(0,0);  A(0,1);
                    A(1,-1);  A(1,0);  A(1,1);
                    break;
                // 20.랜덤 셀 9개 SpecialAttack, 9칸
                case CardSkillType.Ruby_Random_9:
                    // me = null;
                    cells = this.getCellsRandomly(9);
                    break;
                // 21.X자 제거 (기준+4), 17칸
                case CardSkillType.Gold_Cross_17:
                    if (null == me)
                        me = this.getMe(9,9);
                    A(-4,-4);                       A(-4,4);
                        A(-3,-3);               A(-3,3);
                            A(-2,-2);       A(-2,2);
                                A(-1,-1); A(-1,1);
                                    A(0,0);
                                A(1,-1);  A(1,1);
                            A(2,-2);        A(2,2);
                        A(3,-3);                A(3,3);
                    A(4,-4);                        A(4,4);
                    break;
                // 22.+자 제거 (기준+4), 17칸
                case CardSkillType.Gold_Plus_17:
                    if (null == me)
                        me = this.getMe(9,9);
                                                        A(-4,0);
                                                        A(-3,0);
                                                        A(-2,0);
                                                        A(-1,0);
                    A(0,-4); A(0,-3); A(0,-2); A(0,-1); A(0,0); A(0,1); A(0,2); A(0,3); A(0,4);
                                                        A(1,0);
                                                        A(2,0);
                                                        A(3,0);
                                                        A(4,0);
                    break;
                // 23.가로 제거 +8칸, 17칸
                case CardSkillType.Gold_Horizontal_Cross_17:
                    if (null == me)
                        me = this.getMe(9,5);
                                      A(-2,-2);                         A(-2,2);
                                               A(-1,-1);        A(-1,1);
                    A(0,-4); A(0,-3); A(0,-2); A(0,-1); A(0,0); A(0,1); A(0,2); A(0,3); A(0,4);
                                               A(1,-1);         A(1,1);
                                      A(2,-2);                          A(2,2);
                    break;
                // 24.세로 제거 +8칸, 17칸
                case CardSkillType.Gold_Vertical_Cross_17:
                    if (null == me)
                        me = this.getMe(5,9);
                                      A(-4,0);
                                      A(-3,0);
                    A(-2,-2);         A(-2,0);          A(-2,2);
                            A(-1,-1); A(-1,0); A(-1,1);
                                      A(0,0);
                            A(1,-1);  A(1,0);  A(1,1);
                    A(2,-2);          A(2,0);           A(2,2);
                                      A(3,0);
                                      A(4,0);
                    break;
                // 25.가로 3*5 제거 +2칸, 17칸
                case CardSkillType.Gold_Horizontal_Elipse_17:
                    if (null == me)
                        me = this.getMe(9,3);
                             A(-1,-3); A(-1,-2); A(-1,-1); A(-1,0); A(-1,1); A(-1,2); A(-1,3);
                    A(0,-4); A(0,-3);  A(0,-2);  A(0,-1);  A(0,0);  A(0,1);  A(0,2);  A(0,3);  A(0,4);
                             A(1,-3);  A(1,-2);  A(1,-1);  A(1,0);  A(1,1);  A(1,2);  A(1,3);
                    break;
                // 26.세로 3*5 제거 +2칸, 17칸
                case CardSkillType.Gold_Vertical_Elipse_17:
                    if (null == me)
                        me = this.getMe(3,9);
                              A(-4,0);
                    A(-3,-1); A(-3,0); A(-3,1);
                    A(-2,-1); A(-2,0); A(-2,1);
                    A(-1,-1); A(-1,0); A(-1,1);
                    A(0,-1);  A(0,0);  A(0,1);
                    A(1,-1);  A(1,0);  A(1,1);
                    A(2,-1);  A(2,0);  A(2,1);
                    A(3,-1);  A(3,0);  A(3,1);
                              A(4,0);
                    break;
                // 27.랜덤 셀 17셀 SpecialAttack
                case CardSkillType.Gold_Random_17:
                    //me = null;
                    cells = this.getCellsRandomly(17);
                    break;
            }
            CardSkillMatchResult result = new CardSkillMatchResult();
            result.type = type;
            result.me = me;
            result.cells = cells;
            return result;
            void A(int offsetRow, int offsetCol)
            {
                if (0 <= me.row + offsetRow &&
                    me.row + offsetRow < this.s.rowCount &&
                    0 <= me.col + offsetCol &&
                    me.col + offsetCol < this.s.colCount)
                {
                    Cell tmpCell = this.s.cells[me.row+offsetRow, me.col+offsetCol];
                    if (CellType.Alive == tmpCell.type && null != tmpCell.block && !this.uniq.Contains(tmpCell.block)) {
                        cells.Add(tmpCell);
                        this.uniq.Add(tmpCell.block);
                    }
                }
            }
        }

        private List<Cell> getCellsRandomly(int count)
        {
            List<Cell> cells = new List<Cell>();
            for (int c = 0; c<s.colCount; c++)
                for (int r = 0; r<s.rowCount; r++)
                    if (CellType.Alive == s.cells[r,c].type && 
                        null != s.cells[r,c].block && 
                        BlockState.Fixed == s.cells[r,c].block.state)
                        cells.Add(s.cells[r,c]);
            List<Cell> result = new List<Cell>();
            for (int i = 0; i < count; i++) {
                if (0 < cells.Count) {
                    int n = randomIdx.Next(0, cells.Count);
                    result.Add(cells[n]);
                    cells.RemoveAt(n);
                } else
                    break;
            }
            return result;
        }

        private Cell getMe(int w, int h)
        {
            int sc = w/2;
            int ec = Math.Max(0, (int)this.s.colCount - sc);
            int sr = h/2;
            int er = Math.Max(0, (int)this.s.rowCount - sr);
            Cell result = null;
            for (int i=0; i<10; i++) {
                int c = randomIdx.Next(Math.Min(sc, ec), Math.Max(sc, ec));
                int r = randomIdx.Next(Math.Min(sr, er), Math.Max(sr, er));
                result = s.cells[r,c];
                if (CellType.Alive == result.type && null != result.block)
                    break;
            }
            // 만약 그래도 null 이라면. 전체 스캔해서 Alive인 셀을 모두 찾아 랜덤으로 리턴한다.
            if (null == result) {
                List<Cell> cells = new List<Cell>();
                for (int r = 0; r < this.s.rowCount; r++)
                    for (int c = 0; c < this.s.colCount; c++)
                        if (CellType.Alive == this.s.cells[r, c].type && null != this.s.cells[r, c].block)
                            cells.Add(this.s.cells[r,c]);
                result = cells[randomIdx.Next(0, cells.Count)];
            }
            return result;
        }

        private bool Check(Cell cell)
        {
            return 
                CellType.Alive == cell.type &&
                null != cell.block &&
                BlockState.Fixed == cell.block.state;
        }
    }
}
