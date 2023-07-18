using System;
using System.Collections;
using UnityEngine;

using Artistar.Puzzle.Core;
using Cysharp.Threading.Tasks;

public class TopController : BaseController
{
    private Block block = null;
    private GameObject blockObject = null;

    // 외부의 공격에 포인트변화를 알기 위한 값들
    private int prevNormalPoint = 0;
    private int prevNormalSidePoint = 0;
    private int prevSpecialPoint = 0;

    public static TopController Create(Block block, int row, int col)
    {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/topPrefab");
        GameObject prefabObject = Instantiate(prefab, BaseController.stageObject.transform);
        prefabObject.name = "TB-" + block.ToString();

        TopController self = prefabObject.GetComponent<TopController>();
        self.blockObject = prefabObject.transform.Find("Block").gameObject;
        self.block = block;
        self.blockObject.GetComponent<SpriteRenderer>().sprite = Resources.Load("Blocks/110/" + GetSpriteName(block), typeof(Sprite)) as Sprite;
        self.transform.localPosition = GetPositionByMatrix(row, col);

        self.prevNormalPoint = block.normalPoint;
        self.prevNormalSidePoint = block.normalSidePoint;
        self.prevSpecialPoint = block.specialPoint;

        return self;
    }

    private void Update()
    {
        int prevPoint = Math.Max(this.prevNormalPoint, this.prevSpecialPoint);
        int point = Math.Max(this.block.normalPoint, this.block.specialPoint);
        if (prevPoint != point) {
            SpriteRenderer sr = this.blockObject.GetComponent<SpriteRenderer>();
            sr.sprite = Resources.Load("Blocks/110/" + GetSpriteName(this.block), typeof(Sprite)) as Sprite;
            this.prevNormalPoint = block.normalPoint;
            this.prevNormalSidePoint = block.normalSidePoint;
            this.prevSpecialPoint = block.specialPoint;
        }
    }

    public async UniTask Remove(float duration)
    {
        Destroy(this.gameObject);
        await UniTask.NextFrame();
        //yield return null;
    }

    public static string GetSpriteName(Block block)
    {
        switch (block.type) {
            case BlockType.Barricade: {
                int point = Math.Max(block.normalPoint, block.specialPoint);
                return ((int)block.type).ToString() + "-" + Math.Max(1, point).ToString();
            }
            default: 
                return ((int)block.type).ToString();
        }
    }

    public void showBarricadeChangeEffect()
    {
        GameObject prefab = IngameEffectPrefabLoader.Instance
            .GetBlockExplosionPrefab(BlockType.Barricade);
        GameObject obj = Instantiate(prefab, this.transform);
        obj.transform.position = this.transform.position;
    }

}
