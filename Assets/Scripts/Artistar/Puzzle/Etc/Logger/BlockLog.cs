using System.Collections;
using System.Collections.Generic;
using Artistar.Puzzle.Core;
using UnityEngine;

public class BlockLog : MonoBehaviour
{
    private Dictionary<BlockType, int> blockAddsLog = new Dictionary<BlockType, int>();
    private Dictionary<BlockType, int> blockRemovesLog = new Dictionary<BlockType, int>();
    private int swapCount = 0;

    public void RemoveBlock(Cell cell)
    {
        
    }
    
    //클릭에 의한 특수블록 제거 횟수 누적
    public void AddClickedExplodeBlock(Block block)
    {
        
    }
    
    //블록 Swap 횟수 누적
    public void AddSwapBlock(Block block1, Block block2)
    {
        SBDebug.Log("Block swapped");
        swapCount++;
    }

    //블록, 미션 제거 시 호출
    public void RemoveBlock(Block block)
    {
        if(block.type == BlockType.Mirrorball) SBDebug.Log("Mirrorball removed");

        if (blockRemovesLog.ContainsKey(block.type))
        {
            blockRemovesLog[block.type] += 1;
        }
        else
        {
            blockRemovesLog.Add(block.type, 1);
        }
    }

    //특수 타일 생성 시 호출
    //Genesis 를 통한 일반 블록 생성은 해당되지 않음
    public void AddBlock(Block block)
    {
        if(block.type == BlockType.Mirrorball) SBDebug.Log("Mirrorball added");
        
        if (blockAddsLog.ContainsKey(block.type))
        {
            blockAddsLog[block.type] += 1;
        }
        else
        {
            blockAddsLog.Add(block.type, 1);
        }
    }
    
    public Dictionary<BlockType, int> GetBlockAddsLog()
    {
        return this.blockAddsLog;
    }
    
    public Dictionary<BlockType, int> GetBlockRemovesLog()
    {
        return this.blockRemovesLog;
    }

    public int GetBlockSwapCount()
    {
        return this.swapCount;
    }
}
