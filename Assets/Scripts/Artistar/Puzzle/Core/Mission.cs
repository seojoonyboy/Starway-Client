using System;
using UnityEngine;
using UnityEngine.UI;

public class Mission
{
    /// <summary>
    /// Tail 이펙트 처리
    /// </summary>
    /// <param name="targetObject">도착점 GameObject</param>
    /// <param name="onFinished">이펙트 완료 Callback</param>
    public static void OnTweenEffect(GameObject tailObj, Transform self, GameObject missionObj, Image image, Action onFinished)
    {
        // SBDebug.Log("IngameMissionBlockEffectController 호출!");
                                    
        IngameMissionBlockEffectController effectController =
            tailObj.GetComponent<IngameMissionBlockEffectController>();
        IngameMissionBlockEffectController.Params effectParams =
            new IngameMissionBlockEffectController.Params();
        
        effectParams.mainImage = image.sprite;
        effectParams.from = self.transform.localPosition;
        effectParams.to = new Vector3(
            missionObj.transform.position.x, 
            missionObj.transform.position.y - 45f, 
            0
        );
        effectParams.isLeftSide = true;
        effectParams.moveDuration = 1.0f;
        effectParams.backStepDuration = 0.3f;
        effectParams.backStepStrength = 1.0f;

        effectController.BeginEffect(effectParams);
    }
}
