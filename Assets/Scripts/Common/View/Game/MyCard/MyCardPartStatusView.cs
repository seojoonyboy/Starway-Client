using com.snowballs.SWHJ.Foundation;
using com.snowballs.SWHJ.type;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.snowballs.SWHJ.client.view
{
    public class MyCardPartStatusView : View
    {
        public enum PartStatus
        {
            On,     //파츠 연 상태.
            Lock,  //파츠 잠금 상태.
            Off,    // 파츠 사용 불가 상태.
        }

        public enum EVENT
        {
            Lock,
            UnLock,
        }

        public class Param
        {
            public PartStatus status;
            public CardPartsType partsType;
            public string partName;

            public string partLockText;


            public string openGradeText;
            public string needText;
        }

        [SerializeField] private GameObject onObj;
        [SerializeField] private GameObject lockObj;
        [SerializeField] private GameObject offObj;


        [SerializeField] private TMP_Text onPartName;
        [SerializeField] private TMP_Text lockPartName;
        [SerializeField] private TMP_Text lockText;

        [SerializeField] private TMP_Text openGradeText;
        [SerializeField] private TMP_Text needText;


        public void Refresh(Param param)
        {
            if(this.lockPartName != null)
            {
                this.lockPartName.text = param.partName;
            }

            if (this.onPartName != null)
            {
                this.onPartName.text = param.partName;
            }

            if(this.lockText != null)
            {
                this.lockText.text = param.partLockText;
            }

            this.openGradeText.text = param.openGradeText;
            this.needText.text = param.needText;

            this.ChangeStatus(param.status);
        }

        public void ChangeStatus(PartStatus status)
        {
            switch (CommonProcessController.GetNameString())
            {
                // 권은비 이후 부터는 제거
                case CommonProcessController.KWONEUNBIINFO:
                    switch (status)
                    {
                        case PartStatus.On:
                            this.onObj.SetActive(true);
                            this.lockObj.SetActive(false);
                            this.offObj.SetActive(false);
                            break;

                        case PartStatus.Lock:
                            this.onObj.SetActive(true);
                            this.lockObj.SetActive(true);
                            this.offObj.SetActive(false);
                            break;

                        case PartStatus.Off:
                            this.onObj.SetActive(false);
                            this.lockObj.SetActive(false);
                            this.offObj.SetActive(true);
                            break;
                    }
                    break;
                // 에이티즈
                default:
                    switch (status)
                    {
                        case PartStatus.On:
                            this.onObj.SetActive(true);
                            this.lockObj.SetActive(false);
                            this.offObj.SetActive(false);
                            break;

                        case PartStatus.Lock:
                            this.onObj.SetActive(false);
                            this.lockObj.SetActive(true);
                            this.offObj.SetActive(false);
                            break;

                        case PartStatus.Off:
                            this.onObj.SetActive(false);
                            this.lockObj.SetActive(false);
                            this.offObj.SetActive(true);
                            break;
                    }
                    break;
            }
        
        }


        public void OnClickLock(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.Lock, go);
        }

        public void OnClickUnLock(GameObject go)
        {
            CommonProcessController.PlayButtonSound();
            this.DoEvent(EVENT.UnLock, go);
        }

    }
}
