using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EnhancedUI.EnhancedScroller;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BeforeStartTestStageRowGroupView : EnhancedScrollerCellView
{
    private const float MAX_SLOT_NUM = 4;
    
    public class Params
    {
        public List<string> filePaths;
        public Action<BeforeStartTestStagePopup.STAGEMODE, string> onClick;
        
        public BeforeStartTestStagePopup.STAGEMODE stageMode;
        
        public Params()
        {
            this.filePaths = new List<string>();
        }
    }

    public void SetData(Params data)
    {
        for (int i = 0; i < data.filePaths.Count; i++)
        {
            if (i <= MAX_SLOT_NUM - 1)
            {
                GameObject slotObj = this.transform.GetChild(i).gameObject;
                if(slotObj == null) continue;
                
                slotObj.SetActive(true);

                Button button = slotObj.transform.GetComponent<Button>();
                var i1 = i;
                
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() =>
                {
                    data.onClick?.Invoke(data.stageMode, data.filePaths[i1]);
                });
                TextMeshProUGUI buttonText = slotObj.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
                buttonText.text = Path.GetFileNameWithoutExtension(data.filePaths[i]);
            }
        }
    }
}
