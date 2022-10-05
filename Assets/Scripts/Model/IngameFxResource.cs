using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngameFxResource : MonoBehaviour
{
    private static IngameFxResource _instance;
    public static IngameFxResource Instance => IngameFxResource._instance;

    [SerializeField] private GameObject blockCombinePrefab;
    
    [SerializeField] private GameObject createBombPrefab;
    [SerializeField] private GameObject createRocketPrefab;
    [SerializeField] private GameObject createMirrorBallPrefab;
    [SerializeField] private GameObject createAirplanePrefab;
    [SerializeField] private GameObject createStarRayPrefab;

    [SerializeField] private GameObject rocketMovePrefab;
    [SerializeField] private GameObject mirrorBallRays;

    [SerializeField] private GameObject fxBlockExplosionRed;
    [SerializeField] private GameObject fxBlockExplosionYellow;
    [SerializeField] private GameObject fxBlockExplosionGreen;
    [SerializeField] private GameObject fxBlockExplosionBlue;
    [SerializeField] private GameObject fxBlockExplosionPurple;
    [SerializeField] private GameObject fxBlockExplosionPink;
    [SerializeField] private GameObject fxBlockExplosionBrown;
    
    [SerializeField] private GameObject fxBombSingleActPrefab;
    [SerializeField] private GameObject fxBombMultiActPrefab;
    
    [SerializeField] private GameObject fxBlockPang01Prefab;
    [SerializeField] private GameObject fxStarRayActPrefab;

    [SerializeField] private GameObject fxTouchRed;
    [SerializeField] private GameObject fxTouchYellow;
    [SerializeField] private GameObject fxTouchGreen;
    [SerializeField] private GameObject fxTouchBlue;
    [SerializeField] private GameObject fxTouchPurple;
    [SerializeField] private GameObject fxTouchPink;
    [SerializeField] private GameObject fxTouchBrown;

    [SerializeField] private GameObject fxBlockPang_LuckyBall;
    [SerializeField] private GameObject fxBlockPang_WoodBox;
    [SerializeField] private GameObject fxBlockPang_GemStone;
    [SerializeField] private GameObject fxBlockPang_Stand;
    [SerializeField] private GameObject fxBlockPang_Grass;
    [SerializeField] private GameObject fxBlockPang_Barricade;

    [SerializeField] private GameObject missionTailEffectPrefab;
    void Awake()
    {
        IngameFxResource._instance = this;
    }

    public GameObject GetPrefab(PrefabType prefabType)
    {
        GameObject targetPrefab = null;
        switch (prefabType)
        {
            case PrefabType.BlockCombine:
                targetPrefab = this.blockCombinePrefab;
                break;
            case PrefabType.CreateBomb:
                targetPrefab = this.createBombPrefab;
                break;
            case PrefabType.CreateMissile:
                targetPrefab = this.createRocketPrefab;
                break;
            case PrefabType.CreateAirplane:
                targetPrefab = this.createAirplanePrefab;
                break;
            case PrefabType.CreateMirrorBall:
                targetPrefab = this.createMirrorBallPrefab;
                break;
            case PrefabType.CreateStarRays:
                targetPrefab = this.createStarRayPrefab;
                break;
            case PrefabType.RocketExplosion:
                targetPrefab = this.rocketMovePrefab;
                break;
            case PrefabType.MirrorBallRays:
                targetPrefab = this.mirrorBallRays;
                break;
            case PrefabType.Explosion_Noraml_Block_Red:
                targetPrefab = this.fxBlockExplosionRed;
                break;
            case PrefabType.Explosion_Normal_Block_Green:
                targetPrefab = this.fxBlockExplosionGreen;
                break;
            case PrefabType.Explosion_Normal_Block_Yellow:
                targetPrefab = this.fxBlockExplosionYellow;
                break;
            case PrefabType.Explosion_Normal_Block_Blue:
                targetPrefab = fxBlockExplosionBlue;
                break;
            case PrefabType.Explosion_Normal_Block_Purple:
                targetPrefab = fxBlockExplosionPurple;
                break;
            case PrefabType.Explosion_Normal_Block_Pink:
                targetPrefab = fxBlockExplosionPink;
                break;
            case PrefabType.Explosion_Normal_Block_Brown:
                targetPrefab = fxBlockExplosionBrown;
                break;
            case PrefabType.BombSmallExplosion:
                targetPrefab = fxBombSingleActPrefab;
                break;
            case PrefabType.BombLargeExplosion:
                targetPrefab = fxBombMultiActPrefab;
                break;
            case PrefabType.StarRayExplosion:
                targetPrefab = fxStarRayActPrefab;
                break;
            case PrefabType.NormalExplosion:
                targetPrefab = fxBlockPang01Prefab;
                break;
            case PrefabType.TouchRed:
                targetPrefab = this.fxTouchRed;
                break;
            case PrefabType.TouchBlue:
                targetPrefab = this.fxTouchBlue;
                break;
            case PrefabType.TouchBrown:
                targetPrefab = this.fxTouchBrown;
                break;
            case PrefabType.TouchGreen:
                targetPrefab = this.fxTouchGreen;
                break;
            case PrefabType.TouchPink:
                targetPrefab = this.fxTouchPink;
                break;
            case PrefabType.TouchPurple:
                targetPrefab = this.fxTouchPurple;
                break;
            case PrefabType.TouchYellow:
                targetPrefab = this.fxTouchYellow;
                break;
            case PrefabType.BlockPang_LuckyBall:
                targetPrefab = this.fxBlockPang_LuckyBall;
                break;
            case PrefabType.BlockPang_WoodBox:
                targetPrefab = this.fxBlockPang_WoodBox;
                break;
            case PrefabType.BlockPang_GemStone:
                targetPrefab = this.fxBlockPang_GemStone;
                break;
            case PrefabType.BlockPang_Stand:
                targetPrefab = fxBlockPang_Stand;
                break;
            case PrefabType.BlockPang_Grass:
                targetPrefab = this.fxBlockPang_Grass;
                break;
            case PrefabType.MissionTail:
                targetPrefab = this.missionTailEffectPrefab;
                break;
            case PrefabType.BlockPang_Barricade:
                targetPrefab = this.fxBlockPang_Barricade;
                break;
            default:
                targetPrefab = null;
                break;
        }
        return targetPrefab;
    }
    
    public enum PrefabType
    {
        BlockCombine,
        
        CreateBomb,
        CreateMissile,
        CreateAirplane,
        CreateMirrorBall,
        CreateStarRays,
        
        RocketExplosion,
        MirrorBallRays,
        
        Explosion_Noraml_Block_Red,
        Explosion_Normal_Block_Green,
        Explosion_Normal_Block_Yellow,
        Explosion_Normal_Block_Blue,
        Explosion_Normal_Block_Purple,
        Explosion_Normal_Block_Pink,
        Explosion_Normal_Block_Brown,
        
        BombSmallExplosion,
        BombLargeExplosion,
        StarRayExplosion,
        
        NormalExplosion,
        
        TouchRed,
        TouchYellow,
        TouchGreen,
        TouchBlue,
        TouchPurple,
        TouchPink,
        TouchBrown,
        
        BlockPang_LuckyBall,
        BlockPang_WoodBox,
        BlockPang_GemStone,
        BlockPang_Stand,
        BlockPang_Grass,
        BlockPang_Barricade,
        
        MissionTail
    }
}
