using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace com.snowballs.SWHJ.Foundation
{
    public static class StringExtension
    {
        public static string ConvertCommaString(this short value)
        {
            return (value == 0) ? "0" : string.Format("{0:#,###}", value);
        }

        public static string ConvertCommaString(this int value)
        {
            return (value == 0) ? "0" : string.Format("{0:#,###}", value);

        }

        public static string ConvertCommaString(this long value)
        {
            return (value == 0) ? "0" : string.Format("{0:#,###}", value);
        }

        public static string ConvertCommaString(this float value)
        {
            return (value == 0) ? "0" : string.Format("{0:#,###}", value);
        }

        public static string ConvertCommaString(this double value, int digit)
        {
            string format = "{0:#,###}";

            switch (digit)
            {
                case 1:
                    format = "{0:#,###.#}";
                    break;

                case 2:
                    format = "{0:#,###.##}";
                    break;

                case 3:
                    format = "{0:#,###.###}";
                    break;
            }

            return (value == 0) ? "0" : string.Format(format, value);
        }
    }
}
