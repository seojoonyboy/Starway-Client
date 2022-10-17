using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EnhancedUI.EnhancedScroller;
using TMPro;

namespace com.snowballs.SWHJ.client.view
{
    public class CellViewRow3 : CellView
    {

        private Row3Data _row3Data;

        [SerializeField] private TMP_Text text1;

        [SerializeField] private TMP_Text text2;

        [SerializeField] private TMP_Text text3;

        public override void SetData(Data data)
        {
            // call the base SetData to link to the underlying _data
            base.SetData(data);

            // cast the data as headerData and store the reference
            _row3Data = data as Row3Data;

            // update the Category UI Text field with the data
            if(!string.IsNullOrEmpty(_row3Data.text1))
                text1.text = _row3Data.text1;

            if (!string.IsNullOrEmpty(_row3Data.text2))
                text2.text = _row3Data.text2;

            if (!string.IsNullOrEmpty(_row3Data.text3))
                text3.text = _row3Data.text3;
        }
    }
}
