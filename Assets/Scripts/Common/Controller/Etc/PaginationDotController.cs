using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Snowballs.Client.View.Etc;
using UnityEditor.Localization.Plugins.XLIFF.V12;
using UnityEngine;

namespace Snowballs.Client.Controller.Etc
{
    public class PaginationDotController : MonoBehaviour
    {
        [SerializeField] 
        private PaginationItemView paginationItemPref;
        
        private List<PaginationItemView> paginationItemViews;
        
        public class Param
        {
            public int itemCount;
        }

        private const int MAX_DOT_NUM = 4;            //가시적으로 보여줄 Dot 갯수
        private int itemTotalCount;                   //전체 Item 수
        private int prevIndex = 0;
        public void OnOpen(Param p)
        {
            this.ClearItems();
            this.paginationItemViews = new List<PaginationItemView>();
            this.itemTotalCount = p.itemCount;

            if (this.itemTotalCount > MAX_DOT_NUM)
            {
                for (int i = 0; i < MAX_DOT_NUM; i++)
                {
                    PaginationItemView pagintionItemView = Instantiate(this.paginationItemPref.gameObject, transform.GetChild(0))
                        .GetComponent<PaginationItemView>();
                
                    this.paginationItemViews.Add(pagintionItemView);
                }
            }
            else
            {
                for (int i = 0; i < this.itemTotalCount; i++)
                {
                    PaginationItemView pagintionItemView = Instantiate(this.paginationItemPref.gameObject, transform.GetChild(0))
                        .GetComponent<PaginationItemView>();
                
                    this.paginationItemViews.Add(pagintionItemView);
                }
            }
        }

        public void OnIndexChanged(int itemIndex)
        {
            if(this.paginationItemViews == null) return;
            bool[] isOnArr = Enumerable.Repeat(false, MAX_DOT_NUM).ToArray();

            int endIndex = this.itemTotalCount - 1;
            
            //오른쪽으로 진행중...
            if (this.prevIndex < itemIndex)
            {
                if (endIndex <= MAX_DOT_NUM - 1)
                {
                    isOnArr[itemIndex] = true;
                }
                else
                {
                    if (endIndex < MAX_DOT_NUM - 1)
                    {
                        isOnArr[itemIndex] = true;
                    }
                    else
                    {
                        if (itemIndex > 1)
                        {
                            if (itemIndex < endIndex - 1)
                            {
                                isOnArr[MAX_DOT_NUM - 2] = true;
                            }
                            else
                            {
                                isOnArr[MAX_DOT_NUM - 1] = true;
                            }
                        }
                        else
                        {
                            if (itemIndex == 1)
                            {
                                isOnArr[1] = true;
                            }
                        }
                    }
                }
            }
            //왼쪽으로 진행중...
            else if (this.prevIndex > itemIndex)
            {
                if (endIndex < MAX_DOT_NUM - 1)
                {
                    isOnArr[itemIndex] = true;
                }
                else
                {
                    if (itemIndex >= 2)
                    {
                        if (itemIndex == endIndex - 1)
                        {
                            isOnArr[MAX_DOT_NUM - 2] = true;
                        }
                        else
                        {
                            isOnArr[1] = true;
                        }
                    }
                    else
                    {
                        isOnArr[itemIndex] = true;
                        if (itemIndex == 1)
                        {
                            isOnArr[1] = true;
                        }
                        if (itemIndex == 0)
                        {
                            isOnArr[0] = true;
                        }
                    }
                }
            }
            else
            {
                //좌측 끝점
                if (itemIndex == 0)
                {
                    isOnArr[0] = true;
                }
                //우측 끝점
                else if (itemIndex == endIndex)
                {
                    isOnArr[MAX_DOT_NUM - 1] = true;
                }
            }

            for (int i = 0; i < this.paginationItemViews.Count; i++)
            {
                if (isOnArr[i])
                {
                    this.paginationItemViews[i].DoActive();
                }
                else
                {
                    this.paginationItemViews[i].DoDeactive();
                }
            }

            //플러스 아이콘 세팅
            {
                if (endIndex > MAX_DOT_NUM - 1)
                {
                    if (itemIndex < this.itemTotalCount - 2)
                    {
                        this.paginationItemViews[MAX_DOT_NUM - 1].DoActivePlusIcon();
                    }
                    else
                    {
                        this.paginationItemViews[MAX_DOT_NUM - 1].DoDeactivePlusIcon();
                    }
                }
            }
            
            this.prevIndex = itemIndex;
        }

        private void ClearItems()
        {
            foreach (Transform child in this.transform.GetChild(0)) { Destroy(child.gameObject); }
        }
    }
}
