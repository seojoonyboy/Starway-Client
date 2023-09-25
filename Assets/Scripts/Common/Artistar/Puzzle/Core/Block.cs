using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Artistar.Puzzle.Core
{

    public class Piece {
        public BlockType blockType;
        public int normalSidePoint;
    }

    public class Block : Base
    {
        public BlockType type;
        public BlockAttr attr;
        public BlockState state;

        // NOTE: 포인트 차감 정책은 SP 차감하려는데 SP가 0이면 HP를 차감하고 HP 가 0이면 NP를 차감하게 된다.
        public int normalPoint;     // 노말포인트, 일반 블럭 매칭대상의 포인트
        public int normalSidePoint; // 노말사이트포인트, 일반 블럭 매칭으로 주변 블럭을 수 있는 포인트
        public int specialPoint;    // 스킬포인트, 특수아이템으로 깎을 수 있는 포인트

        // BlockType이 Random(30002)라면 Components로 부터 임의의 블럭을 가져오게 하기위한 맴버임
        public string componentName = null;

        // Lunchbox, Washer 와 같이 데이지를 공유하는 셀방식의 경우
        // 클리어 조건을 블록에 레퍼로 걸어준다.
        public Clear clear = null;

        // 세탁기의 경우 마스터 블럭이 있는 셀을 레퍼로 걸어준다.
        public Cell masterCell = null;
        public string nick = null;
        public BlockRank rank;

        // 풍선계열 2x2의 내부 풍선들 구현용
        public List<Piece> pieces = new List<Piece>();

        // 매칭 중복용으로 사용됨, 2x2타입용, 풍선, 금고
        public List<int> matchNumbers = new List<int>();

        // 카드 스킬용
        public int cardSkillCode = 0;           //CardSkill Table의 Code 값
        public Int32? skillCardIndex;           //해당 Card의 Index 값
        
        public Texture2D skillBlockTexture;
        public Texture2D skillBlockBeforeRemoveEffectTexture;
        public int cardGrade = 1;
        
        // 맨 처음 만들어진 블록인가?
        public bool isFirstBlock = false;

        public bool IsDead {
            get {
                switch (this.type) {
                    case BlockType.RainbowBalloonBox:
                    case BlockType.RedBalloonBox:
                    case BlockType.YellowBalloonBox:
                    case BlockType.GreenBalloonBox:
                    case BlockType.PurpleBalloonBox:
                        return pieces.Count <= 0;
                    default:
                        return
                            this.normalPoint <= 0 &&
                            this.normalSidePoint <= 0 &&
                            this.specialPoint <= 0;
                }
            }
        }

        private Block() : base()
        {
            this.normalPoint = 0;
            this.normalSidePoint = 0;
            this.specialPoint = 0;
            this.type = BlockType.None;
            this.attr = BlockAttr.None;
            this.state = BlockState.Fixed;
            this.rank = BlockRank.None;
        }

        private Block(BlockType type, BlockAttr attr, BlockState state) : base()
        {
            this.type = type;
            this.attr = attr;
            this.state = state;
            this.rank = BlockRank.None;
        }

        public bool IsNormal {
            get {
                return
                    this.type == BlockType.Red ||
                    this.type == BlockType.Blue ||
                    this.type == BlockType.Green ||
                    this.type == BlockType.Yellow ||
                    this.type == BlockType.Purple ||
                    this.type == BlockType.Pink ||
                    this.type == BlockType.Brown;
            }
        }

        public bool IsSpecial {
            get {
                return
                    // 특수블록
                    this.type == BlockType.Rocket || 
                    this.type == BlockType.PaperPlane ||
                    this.type == BlockType.Bomb || 
                    this.type == BlockType.Mirrorball ||
                    this.type == BlockType.ShootingStar ||
                    // 특수블록 조합
                    this.type == BlockType.RocketRocket || 
                    this.type == BlockType.RocketPaperPlane ||
                    this.type == BlockType.RocketBomb ||
                    this.type == BlockType.RocketMirrorball ||
                    this.type == BlockType.PaperPlanePaperPlane ||
                    this.type == BlockType.PaperPlaneBomb ||
                    this.type == BlockType.PaperPlaneMirrorball ||
                    this.type == BlockType.BombBomb ||
                    this.type == BlockType.BombMirrorball ||
                    this.type == BlockType.MirrorballMirrorball ||
                    // 카드스킬블록은 특수블록으로 취급
                    this.type == BlockType.CardSkill;
            }
        }
        // 스킬 카드
        public bool IsSkill {
            get {
                return
                    this.type == BlockType.CardSkill;
            }
        }
        // 파괴불가능한 오브젝트
        public bool IsNotDestroyAble {
            get {
                return
                    this.type == BlockType.Trophy;
            }
        }

        public bool IsMission {
            get {
                return
                    this.type == BlockType.Trophy ||
                    // this.type == BlockType.Fireworkbox ||
                    this.type == BlockType.Luckyball ||
                    this.type == BlockType.Grass ||
                    this.type == BlockType.TicketBox ||
                    this.type == BlockType.Barricade ||
                    this.type == BlockType.Gemstone ||
                    // this.type == BlockType.Popcornbox ||
                    this.type == BlockType.RedCarpet ||
                    this.type == BlockType.Woodbox ||
                    this.type == BlockType.Puddle ||
                    this.type == BlockType.Stand || 
                    
                    this.type == BlockType.IceCube ||
                    this.type == BlockType.TopiarySpring ||
                    this.type == BlockType.TopiaryWinter ||
                    this.type == BlockType.FloorLamp ||

                    // 동일기능, 럭키볼타입 추가 = Lockyball(703)
                    this.type == BlockType.TeaCup ||
                    this.type == BlockType.Vase ||
                    this.type == BlockType.Pumpkin ||
                    this.type == BlockType.Lantern ||

                    // 동일기능, 보석타입 추가 = Gemstone(707)
                    this.type == BlockType.Coconut ||
                    this.type == BlockType.CannedSoda ||
                    this.type == BlockType.CannedFood ||
                    this.type == BlockType.JewelStash ||

                    // 동일기능, 잔디타입 추가 = Grass(704)
                    this.type == BlockType.Snow ||

                    // 동일기능, 2x2 관중석타입 추가 = Stand(712)
                    this.type == BlockType.Pizza ||
                    this.type == BlockType.Fridge ||
                    this.type == BlockType.Fishbowl ||

                    // 신규기능, 2x2 풍선타입
                    this.type == BlockType.RainbowBalloonBox ||
                    this.type == BlockType.RedBalloonBox ||
                    this.type == BlockType.YellowBalloonBox ||
                    this.type == BlockType.GreenBalloonBox ||
                    this.type == BlockType.PurpleBalloonBox ||

                    // 신규기능, 색깔나무상자
                    this.type == BlockType.RedWoodbox ||
                    this.type == BlockType.YellowWoodbox ||
                    this.type == BlockType.GreenWoodbox ||
                    this.type == BlockType.PurpleWoodbox ||

                    // 신규기능, 2x2 금고
                    this.type == BlockType.Vault ||

                    // 신규기능, 금속상자
                    this.type == BlockType.IronBox
                    ;
            }
        }

        public bool IsMovable {
            get {
                return
                    // 일반블록
                    this.type == BlockType.Red ||
                    this.type == BlockType.Blue ||
                    this.type == BlockType.Green ||
                    this.type == BlockType.Yellow ||
                    this.type == BlockType.Purple ||
                    this.type == BlockType.Pink ||
                    this.type == BlockType.Brown ||
                    // 특수블록
                    this.type == BlockType.PaperPlane ||
                    this.type == BlockType.Rocket||
                    this.type == BlockType.Bomb ||
                    this.type == BlockType.Mirrorball ||
                    this.type == BlockType.ShootingStar ||
                    // 특수블록조합
                    // this.type == BlockType.RocketRocket ||
                    // this.type == BlockType.RocketPaperPlane ||
                    // this.type == BlockType.RocketBomb ||
                    // this.type == BlockType.RocketMirrorball ||
                    // this.type == BlockType.PaperPlanePaperPlane ||
                    // this.type == BlockType.PaperPlaneBomb ||
                    // this.type == BlockType.PaperPlaneMirrorball ||
                    // this.type == BlockType.BombBomb ||
                    // this.type == BlockType.BombMirrorball ||
                    // this.type == BlockType.MirrorballMirrorball ||
                    // 미션블록
                    this.type == BlockType.Trophy ||
                    this.type == BlockType.Luckyball ||
                    this.type == BlockType.Gemstone ||
                    this.type == BlockType.TeaCup ||
                    this.type == BlockType.Vase ||
                    this.type == BlockType.Pumpkin ||
                    this.type == BlockType.Lantern ||
                    this.type == BlockType.Coconut ||
                    this.type == BlockType.CannedSoda ||
                    this.type == BlockType.CannedFood ||
                    this.type == BlockType.JewelStash ||
                    // 기타
                    this.type == BlockType.CardSkill
                    ;
            }
        }

        private static uint _uniqKey = 0;
        private uint uniqKey = 0;

        public static Block Factory(JObject obj)
        {
            Block block = new Block();
            block.FromJObject(obj);
            block.uniqKey = Block._uniqKey++;
            return block;
        }

        public static Block FactorySpecial(BlockType type)
        {
            Block block = new Block(type, BlockAttr.Movable, BlockState.Fixed);
            block.specialPoint = 1;
            block.uniqKey = Block._uniqKey++;
            return block;
        }

        public static Block FactoryWeeds()
        {
            Block block = new Block(BlockType.Puddle, BlockAttr.Fixable, BlockState.Fixed);
            block.normalPoint = 1;
            block.uniqKey = Block._uniqKey++;
            return block;
        }

        public static Block Factory(Block block)
        {
            JObject obj = block.ToJObject();
            return Block.Factory(obj);
        }

        public static Block FactoryBySpecialMatch(MatchType matchType)
        {
            BlockType blockType = BlockType.None;
            switch (matchType) {
                case MatchType.SpecialTargetRightBottom:                 // 2x2, 기준블럭이 우하단 기준
                case MatchType.SpecialTargetLeftBottom:                  // 2x2, 기준블럭이 좌하단 기준
                case MatchType.SpecialTargetLeftTop:                     // 2x2, 기준블럭이 좌상단 기준
                case MatchType.SpecialTargetRightTop:                    // 2x2, 기준블럭이 우상단 기준
                    blockType = BlockType.PaperPlane;
                    break;
                case MatchType.SpecialCrossHorizontalLeft:               // 1x4, 수평모양 좌측기준블록
                case MatchType.SpecialCrossHorizontalRight:              // 1x4, 수평모양 우측기준블록
                case MatchType.SpecialCrossVerticalTop:                  // 4x1, 수직모양 윗쪽기준블록
                case MatchType.SpecialCrossVerticalBottom:               // 4x1, 수직모양 아랫쪽기준블록
                    blockType = BlockType.Rocket;
                    break;
                case MatchType.SpecialBombSickleRightTop:                // ㄱ자 모양, 우상단 기준블록
                case MatchType.SpecialBombSickleRightBottom:             // 90도 돌린 ㄱ자 모양, 우하단 기준블록
                case MatchType.SpecialBombSickleLeftBottom:              // 180도 돌린 ㄱ자 모양 => ㄴ자 모양, 좌하단 기준블록
                case MatchType.SpecialBombSickleLeftTop:                 // 270도 돌린 ㄱ자 모양, 좌상단 기준블록
                case MatchType.SpecialBombTeeTop:                        // T자모양 : 기준블록이 윗쪽
                case MatchType.SpecialBombTeeLeft:                       // T자모양 : 기준블록이 왼쪽
                case MatchType.SpecialBombTeeBottom:                     // T자모양 : 기준블록이 아랫쪽
                case MatchType.SpecialBombTeeRight:                      // T자모양 : 기준블록이 오른쪽
                    blockType = BlockType.Bomb;
                    break;
                case MatchType.SpecialLaserHorizontal:                   // 5x1, 특수블럭/레이져 : 수직모양 I
                case MatchType.SpecialLaserVertical:                     // 1x5, 특수블럭/레이져 : 수평모양 I
                    blockType = BlockType.Mirrorball;
                    break;
                case MatchType.SpecialFinaleTeeTop:                      // 특수블럭/피날레 : 기준블록이 윗쪽
                case MatchType.SpecialFinaleTeeLeft:                     // 특수블럭/피날레 : 기준블록이 왼쪽
                case MatchType.SpecialFinaleTeeBottom:                   // 특수블럭/피날레 : 기준블록이 아랫쪽
                case MatchType.SpecialFinaleTeeRight:                    // 특수블럭/피날레 : 기준블록이 오른쪽
                    blockType = BlockType.ShootingStar;
                    break;
                case MatchType.SpecialBombTeeTop4MatchLeft:              // T자모양 : 기준블록 상단 4Match 좌측
                case MatchType.SpecialBombTeeTop4MatchRight:             // T자모양 : 기준블록 상단 4Match 우측
                case MatchType.SpecialBombTeeLeft4MatchTop:              // T자모양 : 기준블록 좌측 4Match 상단
                case MatchType.SpecialBombTeeLeft4MatchBottom:           // T자모양 : 기준블록 좌측 4Match 하단
                case MatchType.SpecialBombTeeBottom4MatchLeft:           // T자모양 : 기준블록 하단 4Match 좌측
                case MatchType.SpecialBombTeeBottom4MatchRight:          // T자모양 : 기준블록 하단 4Match 우측
                case MatchType.SpecialBombTeeRight4MatchTop:             // T자모양 : 기준블록 우측 4Match 상단
                case MatchType.SpecialBombTeeRight4MatchBottom:          // T자모양 : 기준블록 우측 4Match 하단
                    blockType = BlockType.Bomb;
                    break;
                case MatchType.SpecialTargetRightBottom3MatchHorizontal: // 2x2+1, 기준블록 우하단+수평3매치
                case MatchType.SpecialTargetRightBottom3MatchVertical:   // 2x2+1, 기준블록 우하단+수직3매치
                case MatchType.SpecialTargetLeftBottom3MatchHorizontal:  // 2x2+1, 기준블록 좌하단+수평3매치
                case MatchType.SpecialTargetLeftBottom3MatchVertical:    // 2x2+1, 기준블록 좌하단+수직3매치
                case MatchType.SpecialTargetLeftTop3MatchHorizontal:     // 2x2+1, 기준블록 좌상단+수평3매치
                case MatchType.SpecialTargetLeftTop3MatchVertical:       // 2x2+1, 기준블록 좌상단+수직3매치
                case MatchType.SpecialTargetRightTop3MatchHorizontal:    // 2x2+1, 기준블록 우상단+수평3매치
                case MatchType.SpecialTargetRightTop3MatchVertical:      // 2x2+1, 기준블럭 우상단+수직3매치
                    blockType = BlockType.PaperPlane;
                    break;
                default:
                    return null;
            }
            Block block = new Block(blockType, BlockAttr.Movable, BlockState.Fixed);
            block.uniqKey = Block._uniqKey++;
            return block;
        }

        // 블럭의 기본 속성을 얻는다.
        public static BlockAttr GetInitAttrOf(BlockType type)
        {
            switch (type) {
                case BlockType.Red: 
                case BlockType.Blue:
                case BlockType.Green:
                case BlockType.Yellow:
                case BlockType.Purple:
                case BlockType.Pink:
                case BlockType.Brown:
                case BlockType.PaperPlane:
                case BlockType.Rocket:
                case BlockType.Bomb:
                case BlockType.Mirrorball:
                case BlockType.ShootingStar:
                case BlockType.Trophy:
                case BlockType.Luckyball:
                case BlockType.TeaCup:
                case BlockType.Vase:
                case BlockType.Pumpkin:
                case BlockType.Lantern:
                case BlockType.Gemstone:
                case BlockType.Coconut:
                case BlockType.CannedSoda:
                case BlockType.CannedFood:
                case BlockType.JewelStash:
                case BlockType.CardSkill:
                    return BlockAttr.Movable;
                default:
                    return BlockAttr.Fixable;
            }
        }

        // for HashSet & etc
        public override string ToString()
        {
            return this.uniqKey.ToString();
        }

        public override JObject ToJObject()
        {
            var obj = new JObject();
            obj.Add("type", (int)this.type);
            if (BlockAttr.Movable != this.attr) obj.Add("attr", (int)this.attr);
            // if (BlockState.Fixed != this.state) obj.Add("state", (int)this.state);
            if (this.IsNormal && 1 != this.normalPoint)
                obj.Add("normalPoint", (int)this.normalPoint);
            else
                obj.Add("normalPoint", (int)this.normalPoint);
            if (0 < this.normalSidePoint) obj.Add("normalSidePoint", (int)this.normalSidePoint);
            if (0 < this.specialPoint) obj.Add("specialPoint", (int)this.specialPoint);
            if (!String.IsNullOrEmpty(this.componentName))
                obj.Add("componentName", this.componentName);
            if (!String.IsNullOrEmpty(this.nick))
                obj.Add("nick", this.nick);
            if (BlockRank.None != this.rank)
                obj.Add("rank", (int)this.rank);
            if (0 < this.pieces.Count) {
                JArray pieces = new JArray();
                foreach (Piece p in this.pieces) {
                    var pobj = new JObject();
                    pobj.Add("blockType", (int)p.blockType);
                    pobj.Add("normalSidePoint", (int)p.normalSidePoint);
                    pieces.Add(pobj);
                }
                obj.Add("pieces", pieces);
            }
            if (0 < this.cardSkillCode)
                obj.Add("cardSkillNo", this.cardSkillCode);
            return obj;
        }

        public override void FromJObject(JObject obj)
        {
            // Enum.GetName(typeof(BlockType), 3)
            if (JTokenType.String == obj["type"].Type)
                this.type = (BlockType)Enum.Parse(typeof(BlockType), (string)obj["type"]);
            else
                this.type = (BlockType)(int)obj["type"];
            this.attr = null != obj["attr"] ? (BlockAttr)(int)obj["attr"] : BlockAttr.Movable;
            // this.state = null != obj["state"] ? (BlockState)(int)obj["state"] : BlockState.Fixed;
            this.normalPoint = (int)(obj["normalPoint"] ?? (this.IsNormal ? 1 : 0));
            this.normalSidePoint = (int)(obj["normalSidePoint"] ?? 0);
            this.specialPoint = (int)(obj["specialPoint"] ?? 0);
            this.componentName = null != obj["componentName"] ? (string)obj["componentName"] : null;
            this.nick = null != obj["nick"] ? (string)obj["nick"] : null;
            if (null != obj["rank"]) {
                if (JTokenType.String == obj["rank"].Type) 
                    this.rank = (BlockRank)Enum.Parse(typeof(BlockRank), (string)obj["rank"]);
                else
                    this.rank = (BlockRank)(int)obj["rank"];
            } else 
                this.rank = BlockRank.None;
            // for Bolloon (2x2)
            this.pieces.Clear();
            JArray pieces = obj["pieces"] as JArray;
            if (null != pieces)
                foreach (JObject o in pieces) {
                    Piece p = new Piece();
                    p.blockType = (BlockType)(int)o["blockType"];
                    p.normalSidePoint = (int)(o["normalSidePoint"] ?? 0);
                    this.pieces.Add(p);
                }
            this.cardSkillCode = (int)(obj["cardSkillNo"] ?? 0);
        }
    }
}
