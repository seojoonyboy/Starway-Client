using System;
using UnityEngine;

using Artistar.Puzzle.Core;

public enum WallControllerType {
    Horizontal,
    Vertical,
}

public class WallController : BaseController
{
    private Block block;
    private WallControllerType type;

    public static WallController Create(Block block, int row, int col, WallControllerType type)
    {
        GameObject prefab = WallControllerType.Horizontal == type 
            ? Resources.Load<GameObject>("Prefabs/wallhPrefab")
            : Resources.Load<GameObject>("Prefabs/wallvPrefab");
        GameObject prefabObject = Instantiate(prefab, BaseController.stageObject.transform);
        prefabObject.name = WallControllerType.Horizontal == type
            ? "WH" + block.ToString()
            : "WV" + block.ToString();

        WallController self = prefabObject.GetComponent<WallController>();
        self.block = block;
        self.type = type;
        prefabObject.transform.localPosition = WallControllerType.Horizontal == type
            ? GetPositionByMatrix(row, col, 0, 55)
            : GetPositionByMatrix(row, col, 55, 0);

        return self;
    }

    public static string GetSpriteName(Block block, WallControllerType type)
    {
        switch (block.type) {
            case BlockType.Fence: {
                if (WallControllerType.Vertical == type)
                    return ((int)block.type).ToString() + "-v";
                else
                    return ((int)block.type).ToString() + "-h";
            }
            default: 
                return ((int)block.type).ToString();
        }
    }

}
