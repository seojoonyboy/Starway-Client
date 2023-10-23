using System;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.View.Etc;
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

        public void OnOpen(Param p)
        {
            this.ClearItems();
            this.paginationItemViews = new List<PaginationItemView>();
            
            for (int i = 0; i < p.itemCount; i++)
            {
                PaginationItemView pagintionItemView = Instantiate(this.paginationItemPref.gameObject, transform)
                    .GetComponent<PaginationItemView>();
                
                this.paginationItemViews.Add(pagintionItemView);
            }
        }

        public void OnIndexChanged(int itemIndex)
        {
            if(this.paginationItemViews == null) return;

            for (int i = 0; i < this.paginationItemViews.Count; i++)
            {
                if (i == itemIndex)
                {
                    this.paginationItemViews[i].DoActive();
                }
                else
                {
                    this.paginationItemViews[i].DoDeactive();
                }
            }
        }

        private void ClearItems()
        {
            foreach (Transform child in this.transform) { Destroy(child.gameObject); }
        }
        
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
