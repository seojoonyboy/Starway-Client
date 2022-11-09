using UnityEngine;
using System.Collections;
using com.snowballs.SWHJ.type;

namespace com.snowballs.SWHJ.client.view
{ 
    public class Data
    {
    }
    public class HeaderData : Data
    {
        public string title;
    }

    public class Row2Data : Data
    {
        public FilterType type1;
        public int index1;
        public string text1; 
        public bool isOn1;
        public int toggleGroup1;

        public FilterType type2;
        public int index2;
        public string text2;
        public bool isOn2;
        public int toggleGroup2;
    }

    public class Row3Data : Data
    {
        public FilterType type1;
        public int index1;
        public string text1;
        public bool isOn1;
        public int toggleGroup1;

        public FilterType type2;
        public int index2;
        public string text2;
        public bool isOn2;
        public int toggleGroup2;

        public FilterType type3;
        public int index3;
        public string text3;
        public bool isOn3;
        public int toggleGroup3;
    }
    public class FooterData : Data
    {

    }
}