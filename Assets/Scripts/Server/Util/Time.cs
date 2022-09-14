using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Snowballs.Network.Dto;

namespace Snowballs.Util
{
    public class SBTime
    {
        private static SBTime instance;
        public static SBTime Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new SBTime();
                }
                return instance;
            }
        }
        private SBTime() { }

        private int timezone = int.MinValue;
        public void SetTimezone(int offset)
        {
            this.timezone = Math.Min(23, Math.Max(-23, offset));
        }

        private long timeOffset = long.MinValue;
        public void SetTimeOffset(long offset)
        {
            this.timeOffset = offset;
        }
        public DateTime ServerTime
        {
            get
            {
                return DateTime.UtcNow
                    .AddHours(timezone == int.MinValue ? 0 : timezone)
                    .AddMilliseconds(timeOffset == long.MinValue ? 0 : timeOffset);
            }
        }
        public DateTime UTCServerTime
        {
            get
            {
                return ServerTime
                    .AddHours(timezone == int.MinValue ? 0 : -timezone)
                    .AddMilliseconds(timeOffset == long.MinValue ? 0 : -timeOffset);
            }
        }


        public String ISOServerTime
        {
            get
            {
                return ServerTime.ToString("o");
            }
        }
        public DateTime dtoTimeToServerTime(string time)
        {
            var _time = time.Split('.')[0] + 'Z';
            var datetime = DateTime.Parse(_time, null, System.Globalization.DateTimeStyles.RoundtripKind);
            return datetime.AddHours(timezone == int.MinValue ? 0 : timezone);
        }

        public DateTime localTimeToUTC(DateTime localTime)
        {
            return localTime
                .AddHours(timezone == int.MinValue ? 0 : -timezone)
                .AddMilliseconds(timeOffset == long.MinValue ? 0 : -timeOffset);
        }
        
        public DateTime stringToDateTime(string time)
        {
            return DateTime.Parse(time, null, System.Globalization.DateTimeStyles.RoundtripKind);
        }
        
        public DateTime ecma262ToServerTime(UInt64 milliseconds)
        {
            var baseTime = this.dtoTimeToServerTime("1970-01-01T00:00:00");
            return baseTime.AddMilliseconds(milliseconds);
        }
        public bool IsSetTimeOffset { get { return timeOffset != long.MinValue; } }

        public int CompareDateTime(DateTime right)
        {
            return SBTime.CompareDateTime(ServerTime, right);
        }

        public int CompareDate(DateTime right)
        {
            return SBTime.CompareDate(ServerTime, right);
        }

        public static int CompareDateTime(DateTime left, DateTime right)
        {
            int compareDateRes = CompareDate(left, right);
            if (compareDateRes != 0) return compareDateRes;
            if (left.Hour < right.Hour) return 1;
            if (left.Hour > right.Hour) return -1;
            if (left.Minute < right.Minute) return 1;
            if (left.Minute > right.Minute) return -1;
            if (left.Second < right.Second) return 1;
            if (left.Second > right.Second) return -1;
            if (left.Millisecond < right.Millisecond) return 1;
            if (left.Millisecond > right.Millisecond) return -1;
            return 0;
        }

        public static int CompareDate(DateTime left, DateTime right)
        {
            if (left.Year < right.Year) return 1;
            if (left.Year > right.Year) return -1;
            if (left.Month < right.Month) return 1;
            if (left.Month > right.Month) return -1;
            if (left.Day < right.Day) return 1;
            if (left.Day > right.Day) return -1;
            return 0;
        }
    }
}
