using System.Collections.Generic;
using UnityEngine;

namespace Snowballs.Client.View
{
    public class MyCardSelectSkillView : View
    {
        private List<MyCardSkillView> items;

        [SerializeField] private MyCardSkillView tempItem;

        [SerializeField] private GameObject parent;

        public class Params
        {
            public List<MyCardSkillView.Param> itemParams;
        }


        public void Refresh(Params param)
        {
            if (items == null)
            {
                items = new List<MyCardSkillView>();

                for (int i = 0; i < param.itemParams.Count; i++)
                {
                    var go = Instantiate(tempItem.gameObject);
                    go.name = i.ToString();
                    go.transform.gameObject.SetActive(true);
                    go.transform.SetParent(parent.transform);
                    go.transform.localPosition = Vector3.zero;
                    go.transform.localRotation = Quaternion.identity;
                    go.transform.localScale = Vector3.one;

                    items.Add(go.GetComponent<MyCardSkillView>());
                }
            }

            for (int i = 0; i < param.itemParams.Count; i++)
            {
                this.items[i].Refresh(param.itemParams[i]);        
            }
        }
    }
}
