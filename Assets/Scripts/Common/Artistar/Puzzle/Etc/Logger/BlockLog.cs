using System;
using System.Collections.Generic;
using System.IO;
using Artistar.Puzzle.Core;
using Newtonsoft.Json;
using Snowballs.Network.Dto;
using UnityEngine;

namespace Snowballs.Client.Etc
{
    public class BlockLog : MonoBehaviour
    {
        private static BlockLog _instance = null;
        public static BlockLog Instance => BlockLog._instance; 
        
        private Dictionary<BlockType, int> blockAddsLog = new Dictionary<BlockType, int>();
        private Dictionary<BlockType, int> blockRemovesLog = new Dictionary<BlockType, int>();
        private int swapCount = 0;

        private bool IsOpened => BlockLog.Instance != null;
        
        private void Awake()
        {
            BlockLog._instance = this;
        }
    
        private void OnDestroy()
        {
            BlockLog._instance = null;
        }
        
        //블록 Swap 횟수 누적
        public void AddSwapBlock(Block block1, Block block2)
        {
            if(!this.IsOpened) return;
            
            SBDebug.Log("BlockLog Block Swapped");
            swapCount++;
        }
    
        //블록, 미션 제거 시 호출
        public void RemoveBlock(Block block)
        {
            if(block == null) return;
            if(!this.IsOpened) return;
            
            SBDebug.Log("BlockLog Block Removed : " + block.type);
    
            if (blockRemovesLog.ContainsKey(block.type))
            {
                blockRemovesLog[block.type] += 1;
            }
            else
            {
                blockRemovesLog.Add(block.type, 1);
            }
        }

        public void RemoveBlocks(Block[] blocks)
        {
            foreach (Block block in blocks)
            {
                this.RemoveBlock(block);
            }
        }
    
        //특수 타일 생성 시 호출
        public void CreateBlock(Block block)
        {
            if(!this.IsOpened) return;
            
            if (block.IsSpecial)
            {
                SBDebug.Log("BlockLog Block Created : " + block.type);
                
                if (blockAddsLog.ContainsKey(block.type))
                {
                    blockAddsLog[block.type] += 1;
                }
                else
                {
                    blockAddsLog.Add(block.type, 1);
                }
            }
        }
        
        public Dictionary<BlockType, int> GetBlockAddsLogDict()
        {
            return this.blockAddsLog;
        }
        
        public Dictionary<BlockType, int> GetBlockRemovesLogDict()
        {
            return this.blockRemovesLog;
        }

        public StageBlockDto[] GetRemovedBlocks()
        {
            StageBlockDto[] blockDtos = new StageBlockDto[this.blockRemovesLog.Count];

            int index = 0;
            foreach (var keyValuePair in this.blockRemovesLog)
            {
                blockDtos[index] = new StageBlockDto((int)keyValuePair.Key, keyValuePair.Value);
                index++;
            }

            return blockDtos;
        }
    
        public int GetBlockSwapCount()
        {
            return this.swapCount;
        }

        public void ExportReportToFile()
        {
            if(!this.IsOpened) return;
            
            try
            {
                string json = JsonConvert.SerializeObject(this.blockRemovesLog);
                string filePath = AssetPathController.PATH_INGAME_BLOCK_REMOVE_LOG_FILE_PATH.ToString();
                File.WriteAllText(filePath, json);
                
                json = JsonConvert.SerializeObject(this.blockAddsLog);
                filePath = AssetPathController.PATH_INGAME_BLOCK_ADD_LOG_FILE_PATH.ToString();
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex) { }
        }
    }
}
