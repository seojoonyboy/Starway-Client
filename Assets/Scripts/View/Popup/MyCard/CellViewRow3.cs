using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using com.snowballs.SWHJ.type;
using Unity.VisualScripting;

namespace com.snowballs.SWHJ.client.view
{
    public class CellViewRow3 : CellView
    {
        private Row3Data row3Data;

        [SerializeField] private Toggle toggle1;
        [SerializeField] private TMP_Text text1;

        [SerializeField] private Toggle toggle2;
        [SerializeField] private TMP_Text text2;

        [SerializeField] private Toggle toggle3;
        [SerializeField] private TMP_Text text3;

        Action<FilterType, int, bool, int> callback;

        public override void SetData(Data data, Action<FilterType, int, bool, int> callback = null)
        {
            // call the base SetData to link to the underlying _data
            base.SetData(data);

            this.callback = callback;

            // cast the data as headerData and store the reference
            this.row3Data = data as Row3Data;

            if (BusinessPopup.sortCount == 0)
            {
                toggle1.isOn = true;
                this.row3Data.isOn1 = toggle1.isOn;
            }
            if (BusinessPopup.sortCount == 1)
            {
                toggle2.isOn = true;
                this.row3Data.isOn2 = toggle2.isOn;
            }

            this.RefreshCellView();
        }

        public override void RefreshCellView()
        {
            base.RefreshCellView();

            // update the Category UI Text field with the data
            if (!string.IsNullOrEmpty(this.row3Data.text1))
            {
                text1.text = this.row3Data.text1;
                toggle1.gameObject.SetActive(true);
                toggle1.SetIsOnWithoutNotify(this.row3Data.isOn1);
            }
            else
            {
                toggle1.gameObject.SetActive(false);
            }

            if (!string.IsNullOrEmpty(this.row3Data.text2))
            {
                text2.text = this.row3Data.text2;
                toggle2.gameObject.SetActive(true);
                toggle2.SetIsOnWithoutNotify(this.row3Data.isOn2);
            }
            else
            {
                toggle2.gameObject.SetActive(false);
            }

            if (!string.IsNullOrEmpty(this.row3Data.text3))
            {
                text3.text = this.row3Data.text3;
                toggle3.gameObject.SetActive(true);
                toggle3.SetIsOnWithoutNotify(this.row3Data.isOn3);
            }
            else
            {
                toggle3.gameObject.SetActive(false);
            }
        }

        public void OnChangeToggle1()
        {
            SBDebug.Log("toggle1");
            SBDebug.Log("toggle1 on =" + toggle1.isOn);
            this.row3Data.isOn1 = toggle1.isOn;
            this.callback(this.row3Data.type1, this.row3Data.index1, this.row3Data.isOn1, this.row3Data.toggleGroup1);
        }
        // «¡∑Œ«  »πµÊ/πÃ»πµÊ ¿Œ«— ºˆ¡§ 
        public void OnProfileChangeToggle1()
        {
            SBDebug.Log("toggle1 on!! =" + toggle1.isOn);
            this.row3Data.isOn1 = toggle1.isOn;
            if (toggle2.isOn == true)
            {
                toggle2.isOn = !toggle1.isOn;
                this.row3Data.isOn2 = toggle2.isOn;
            }

            this.callback(this.row3Data.type1, this.row3Data.index1, this.row3Data.isOn1, this.row3Data.toggleGroup1);
            this.callback(this.row3Data.type2, this.row3Data.index2, this.row3Data.isOn2, this.row3Data.toggleGroup2);
        }
        public void OnProfileChangeToggle2()
        {
            SBDebug.Log("toggle2 on!! =" + toggle2.isOn);
            this.row3Data.isOn2 = toggle2.isOn;

            if (toggle1.isOn == true)
            {
                toggle1.isOn = !toggle2.isOn;
                this.row3Data.isOn1 = toggle1.isOn;
            }

            this.callback(this.row3Data.type1, this.row3Data.index1, this.row3Data.isOn1, this.row3Data.toggleGroup1);
            this.callback(this.row3Data.type2, this.row3Data.index2, this.row3Data.isOn2, this.row3Data.toggleGroup2);
        }

        public void OnChangeToggle2()
        {
            SBDebug.Log("toggle2");
            this.row3Data.isOn2 = toggle2.isOn;
            this.callback(this.row3Data.type2, this.row3Data.index2, this.row3Data.isOn2, this.row3Data.toggleGroup2);
        }

        public void OnChangeToggle3()
        {
            SBDebug.Log("toggle3");
            this.row3Data.isOn3 = toggle3.isOn;
            this.callback(this.row3Data.type3, this.row3Data.index3, this.row3Data.isOn3, this.row3Data.toggleGroup3);

        }
    }
}
