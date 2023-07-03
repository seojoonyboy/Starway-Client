using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EnhancedUI.EnhancedScroller;
using TMPro;
using System;
using com.snowballs.SWHJ.type;

namespace com.snowballs.SWHJ.client.view
{
    public class CellViewHeader : CellView
    {

        private HeaderData _headerData;

        [SerializeField] private TMP_Text title;

        public override void SetData(Data data, Action<FilterType, int, bool, int> callback = null)
        {
            // call the base SetData to link to the underlying _data
            base.SetData(data);

            // cast the data as headerData and store the reference
            _headerData = data as HeaderData;

            // update the Category UI Text field with the data
            title.text = _headerData.title;
        }
    }
}
