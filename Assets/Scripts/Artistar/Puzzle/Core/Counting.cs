using System;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Util;

namespace Artistar.Puzzle.Core
{
    //ActionKind 가 발생할 때마다 타임라인 작성
    public class BlockCounting
    {
        private List<BufferLog> timeline;
        private BufferLog bufferLog;

        private bool isInit = false;
        public BlockCounting()
        {
            if(this.isInit) return;
            
            this.timeline = new List<BufferLog>();
            this.bufferLog = new BufferLog();
            this.bufferLog.generateBlocks = new Dictionary<BlockType, StageBlockDto>();
            this.bufferLog.removeBlocks = new Dictionary<BlockType, StageBlockDto>();

            this.isInit = true;
        }

        public List<BufferLog> GetReports()
        {
            return this.timeline;
        }

        /// <summary>
        /// 보고서를 만든다. [1개의 TimeLine]
        /// </summary>
        public void MakeReport()
        {
            //이전 로그부터 현재까지 턴 수 소모량 계산
            int deltaMove = Stage.singleton.turn - this.bufferLog.move;
            
            BufferLog tmp = new BufferLog();

            tmp.kind = this.bufferLog.kind;
            
            tmp.move = deltaMove;
            
            //현재 Skill 게이지 입력하고
            tmp.skillGage = Stage.singleton.skillFever;
            
            //현재 시간을 입력하고
            tmp.time = SBTime.Instance.ISOServerTime;

            tmp.generateBlocks = this.bufferLog.generateBlocks;
            tmp.removeBlocks = this.bufferLog.removeBlocks;

            tmp.start = this.bufferLog.start;
            tmp.end = this.bufferLog.end;

            //타임라인에 추가하고
            this.timeline.Add(tmp);
            
            this.bufferLog = new BufferLog();
            this.bufferLog.generateBlocks = new Dictionary<BlockType, StageBlockDto>();
            this.bufferLog.removeBlocks = new Dictionary<BlockType, StageBlockDto>();
            this.bufferLog.end = tmp.end;
            this.bufferLog.start = tmp.start;
        }

        /// <summary>
        /// 블록 생성(특수 타일)에 대한 로그
        /// </summary>
        /// <param name="type"></param>
        /// <param name="count"></param>
        public void AddBlockCountLog(BlockType type, int count = 1)
        {
            if (this.bufferLog.generateBlocks.ContainsKey(type))
                this.bufferLog.generateBlocks[type].count += count;
            else 
                this.bufferLog.generateBlocks.Add(type, new StageBlockDto((int)type, count));
            
            switch (type)
            {
                case BlockType.Bomb:
                    this.bufferLog.kind = ActionKind.BLOCK_BOMB_EFFECT;
                    break;
                //로켓
                case BlockType.Rocket:
                    this.bufferLog.kind = ActionKind.BLOCK_ROCKET_EFFECT;
                    break;
                //비행기
                case BlockType.PaperPlane:
                    this.bufferLog.kind = ActionKind.BLOCK_AIRPLANE_EFFECT;
                    break;
                //미러볼
                case BlockType.Mirrorball:
                    this.bufferLog.kind = ActionKind.BLOCK_MIRRORBALL_EFFECT;
                    break;
                //슈팅스타
                case BlockType.ShootingStar:
                    this.bufferLog.kind = ActionKind.BLOCK_SHOOTINGSTAR_EFFECT;
                    break;
                case BlockType.PaperPlanePaperPlane:
                    this.bufferLog.kind = ActionKind.BLOCK_AIRPLANE_AIRPLANE_EFFECT;
                    break;
                case BlockType.BombBomb:
                    this.bufferLog.kind = ActionKind.BLOCK_BOMB_BOMB_EFFECT;
                    break;
                case BlockType.RocketBomb:
                    this.bufferLog.kind = ActionKind.BLOCK_ROCKET_BOMB_EFFECT;
                    break;
                case BlockType.RocketMirrorball:
                    this.bufferLog.kind = ActionKind.BLOCK_MIRRORBALL_ROCKET_EFFECT;
                    break;
                case BlockType.RocketPaperPlane:
                    this.bufferLog.kind = ActionKind.BLOCK_AIRPLANE_ROCKET_EFFECT;
                    break;
                case BlockType.PaperPlaneBomb:
                    this.bufferLog.kind = ActionKind.BLOCK_AIRPLANE_BOMB_EFFECT;
                    break;
                case BlockType.PaperPlaneMirrorball:
                    this.bufferLog.kind = ActionKind.BLOCK_MIRRORBALL_AIRPLANE_EFFECT;
                    break;
                case BlockType.BombMirrorball:
                    this.bufferLog.kind = ActionKind.BLOCK_MIRRORBALL_BOMB_EFFECT;
                    break;
                case BlockType.RocketRocket:
                    this.bufferLog.kind = ActionKind.BLOCK_ROCKET_ROCKET_EFFECT;
                    break;
                case BlockType.MirrorballMirrorball:
                    this.bufferLog.kind = ActionKind.BLOCK_MIRRORBALL_MIRRORBALL_EFFECT;
                    break;
            }
            
            this.MakeReport();
        }

        /// <summary>
        /// 블록 제거에 대한 로그 입력
        /// </summary>
        /// <param name="type"></param>
        /// <param name="count"></param>
        public void RemoveBlockCountLog(Cell[] cells)
        {
            try
            {
                this.bufferLog.kind = ActionKind.MOVE;
                foreach (Cell cell in cells)
                {
                    if (this.bufferLog.removeBlocks.ContainsKey(cell.block.type))
                        this.bufferLog.removeBlocks[cell.block.type].count += 1;
                    else
                    {
                        this.bufferLog.removeBlocks.Add(
                            cell.block.type, new StageBlockDto(
                                (int)cell.block.type, 
                                1
                            )
                        );
                    }
                }
                this.MakeReport();
            }
            catch (Exception ex) { }
            
        }

        /// <summary>
        /// 시작 Cell에 대한 로그 입력
        /// </summary>
        /// <param name="cell"></param>
        public void SetStartCellLog(Cell cell)
        {
            try
            {
                this.bufferLog.start = new StageCoordDto(
                    (int)cell.block.type, 
                    cell.col, 
                    cell.row
                );
            }
            catch (Exception ex) { }
        }

        /// <summary>
        /// 종료 Cell에 대한 로그 입력
        /// </summary>
        /// <param name="cell"></param>
        public void SetEndCellLog(Cell cell)
        {
            try
            {
                this.bufferLog.end = new StageCoordDto(
                    (int)cell.block.type, 
                    cell.col, 
                    cell.row
                );
            }
            catch (Exception ex) { }
        }
    }

    public class BufferLog
    {
        public string time;
        
        public ActionKind kind;
        public Int32 move;
        public StageCoordDto start;
        public StageCoordDto end;
        public Int32 skillGage;
        public Dictionary<BlockType, StageBlockDto> generateBlocks;
        public Dictionary<BlockType, StageBlockDto> removeBlocks;
    }
}