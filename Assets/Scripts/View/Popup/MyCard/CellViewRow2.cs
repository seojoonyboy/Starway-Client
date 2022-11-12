using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using com.snowballs.SWHJ.type;

namespace com.snowballs.SWHJ.client.view
{
    public class CellViewRow2 : CellView
    {
        private Row2Data row2Data;

        [SerializeField] private Color normalColor;
        [SerializeField] private Color selectColor;

        [SerializeField] private Toggle toggle1;
        [SerializeField] private TMP_Text text1;

        [SerializeField] private Toggle toggle2;
        [SerializeField] private TMP_Text text2;

        Action<FilterType, int, bool, int> callback;

        public override void SetData(Data data, Action<FilterType, int, bool, int> callback = null)
        {
            // call the base SetData to link to the underlying _data
            base.SetData(data);

            this.callback = callback;

            // cast the data as headerData and store the reference
            this.row2Data = data as Row2Data;

            if (ProfilePopup.profileSortCount == 0)
            {
                toggle1.isOn = true;
                this.row2Data.isOn1 = toggle1.isOn;
            }
            if (ProfilePopup.profileSortCount == 1)
            {
                toggle2.isOn = true;
                this.row2Data.isOn2 = toggle2.isOn;
            }

            this.RefreshCellView();
        }

        public override void RefreshCellView()
        {
            base.RefreshCellView();

            // update the Category UI Text field with the data
            if (!string.IsNullOrEmpty(this.row2Data.text1))
            {
                text1.text = this.row2Data.text1;
                toggle1.gameObject.SetActive(true);

                toggle1.SetIsOnWithoutNotify(this.row2Data.isOn1);

                this.text1.color = (this.row2Data.isOn1) ? this.selectColor : this.normalColor;
            }
            else
            {
                toggle1.gameObject.SetActive(false);
            }

            if (!string.IsNullOrEmpty(this.row2Data.text2))
            {
                text2.text = this.row2Data.text2;
                toggle2.gameObject.SetActive(true);

                toggle2.SetIsOnWithoutNotify(this.row2Data.isOn2);

                this.text2.color = (this.row2Data.isOn2) ? this.selectColor : this.normalColor;
            }
            else
            {
                toggle2.gameObject.SetActive(false);
            }
        }
        public void OnChangeToggle1()
        {
            SBDebug.Log("toggle1");
            SBDebug.Log("toggle1 on =" + toggle1.isOn);
            this.row2Data.isOn1 = toggle1.isOn;

            this.text1.color = (this.row2Data.isOn1) ? this.selectColor : this.normalColor;

            this.callback(this.row2Data.type1, this.row2Data.index1, this.row2Data.isOn1, this.row2Data.toggleGroup1);
        }
        public void OnChangeToggle2()
        {
            SBDebug.Log("toggle2");
            this.row2Data.isOn2 = toggle2.isOn;

            this.text2.color = (this.row2Data.isOn2) ? this.selectColor : this.normalColor;

            this.callback(this.row2Data.type2, this.row2Data.index2, this.row2Data.isOn2, this.row2Data.toggleGroup2);
        }

        public void OnProfileChangeToggle1()
        {
            SBDebug.Log("toggle1 on!! =" + toggle1.isOn);
            this.row2Data.isOn1 = toggle1.isOn;
            if (toggle2.isOn == true)
            {
                toggle2.isOn = !toggle1.isOn;
                this.row2Data.isOn2 = toggle2.isOn;
            }

            this.callback(this.row2Data.type1, this.row2Data.index1, this.row2Data.isOn1, this.row2Data.toggleGroup1);
            this.callback(this.row2Data.type2, this.row2Data.index2, this.row2Data.isOn2, this.row2Data.toggleGroup2);
        }
        public void OnProfileChangeToggle2()
        {
            SBDebug.Log("toggle2 on!! =" + toggle2.isOn);
            this.row2Data.isOn2 = toggle2.isOn;

            if (toggle1.isOn == true)
            {
                toggle1.isOn = !toggle2.isOn;
                this.row2Data.isOn1 = toggle1.isOn;
            }

            this.callback(this.row2Data.type2, this.row2Data.index2, this.row2Data.isOn2, this.row2Data.toggleGroup2);
            this.callback(this.row2Data.type1, this.row2Data.index1, this.row2Data.isOn1, this.row2Data.toggleGroup1);
        }
    }
}
