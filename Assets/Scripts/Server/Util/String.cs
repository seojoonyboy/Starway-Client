using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Snowballs.Network.Dto;

namespace Snowballs.Util
{
    public static class SBString
    {
        private const string glyphs = "abcdefghijklmnopqrstuvwxyz0123456789";

        public static string RandomString(int len)
        {
            string str = "";
            for (int i = 0; i < len; i++)
            {
                str += glyphs[UnityEngine.Random.Range(0, glyphs.Length)];
            }
            return str;
        }

        public static string GetHash(string input)
        {
            SHA256 sha256Hash = SHA256.Create();

            // Convert the input string to a byte array and compute the hash.
            byte[] data = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            var sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }

        public static int versionDiff(string left, string right)
        {
            string[] leftSplits = left.Split('.');
            string[] rightSplits = right.Split('.');
            int major = Math.Max(-1, Math.Min(1,
                (leftSplits.Length == 0 ? 0 : int.Parse(leftSplits[0])) -
                (rightSplits.Length == 0 ? 0 : int.Parse(rightSplits[0]))));
            int minor = Math.Max(-1, Math.Min(1,
                (leftSplits.Length == 1 ? 0 : int.Parse(leftSplits[1])) -
                (rightSplits.Length == 1 ? 0 : int.Parse(rightSplits[1]))));
            int patch = Math.Max(-1, Math.Min(1,
                (leftSplits.Length == 2 ? 0 : int.Parse(leftSplits[2])) -
                (rightSplits.Length == 2 ? 0 : int.Parse(rightSplits[2]))));
            if (major != 0) return major;
            if (minor != 0) return minor;
            return patch;
        }
    }
}
