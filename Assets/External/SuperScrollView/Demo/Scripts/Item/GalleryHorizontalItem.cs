using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView
{
    public class GalleryHorizontalItem : MonoBehaviour
    {
        // public Text mNameText;
        // public Image mIcon;
        public Image mStarIcon;
        // public Text mStarCount;
        // public Text mDesc;
        // public Color32 mRedStarColor = new Color32(236, 217, 103, 255);
        // public Color32 mGrayStarColor = new Color32(215, 215, 215, 255);
        
        public GameObject mContentRootObj;
        ItemData mItemData;
        public int mItemDataIndex = -1;
        
        
        
        public void Init()
        {
            ClickEventListener listener = ClickEventListener.Get(mStarIcon.gameObject);
            listener.SetClickEventHandler(OnStarClicked);
        }

        void OnStarClicked(GameObject obj)
        {
            SBDebug.Log("클릭?" + mItemDataIndex);
            
            if (mItemData.mStarCount == 5)
            {
                mItemData.mStarCount = 0;
            }
            else
            {
                mItemData.mStarCount = mItemData.mStarCount + 1;
            }
            SetStarCount(mItemData.mStarCount);
        }

        public void TestSay()
        {
            SBDebug.Log("클릭?" + mItemDataIndex);
            SBDebug.Log("이름?" + mItemData.mName);
        }
        
        public void SetStarCount(int count)
        {
            // mStarCount.text = count.ToString();
            // if (count == 0)
            // {
            //     mStarIcon.color = mGrayStarColor;
            // }
            // else
            // {
            //     mStarIcon.color = mRedStarColor;
            // }
        }

        public void SetItemData(ItemData itemData, int itemIndex)
        {
            mItemData = itemData;
            mItemDataIndex = itemIndex;
            //mNameText.text = itemData.mName;
            //mDesc.text = itemData.mDesc;
            //mIcon.sprite = ResManager.Get.GetSpriteByName(itemData.mIcon);
            SetStarCount(itemData.mStarCount);
        }
    }
}
