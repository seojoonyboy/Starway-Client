using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EnhancedUI.EnhancedScroller;
using TMPro;

namespace com.snowballs.SWHJ.client.view
{
    public class CellViewRow2 : CellView
    {

        private Row2Data _row2Data;

        [SerializeField] private TMP_Text text1;

        [SerializeField] private TMP_Text text2;

        public override void SetData(Data data)
        {
            // call the base SetData to link to the underlying _data
            base.SetData(data);

            // cast the data as headerData and store the reference
            _row2Data = data as Row2Data;

            // update the Category UI Text field with the data
            if (!string.IsNullOrEmpty(_row2Data.text1))
                text1.text = _row2Data.text1;

            if (!string.IsNullOrEmpty(_row2Data.text2))
                text2.text = _row2Data.text2;
        }
    }
}
