using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using ICSharpCode.SharpZipLib.GZip;
using UnityEngine;

namespace Snowballs.Util
{
  public static class SBCrypto
  {
    private static readonly int BLOCK_SIZE = 256;
    private static readonly int SIZE = 245; // RSA는 패딩 및 헤더 데이터(11바이트)를 뺀 크기까지만 암호화 가능
    private static readonly string PUBLIC_KEY =
@"MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAsoXhfUbNFvXm2nfhyAlS
UmC01qT/53/7TTyedv4KATw+XVOoxDQoOwVueVZUcyEB3+lSG02cjziRuUETyMtl
BYzbDs//0OrjITEnxvP4tCWQKA+lPU3NuM9L1C40VRNdvGw1XdJzZPCRK+X9funp
d1g3rhb+A3r50/Mbgbdu85VOY73z5MDG1DelCo5RT2Phi1NJVRyX5ms3YQMVi/4u
5wAuLdTybBpKu8068sztS9dRz0lhpBVstY0lT9XdvhPhlrJVjqEDzGJ+RPfJ3dNp
IujIayBr3E0H/k7biIed5QxiMY2AisLKXVxj272Uxh+5InUKn6mn6nQJnshs+Ro3
iwIDAQAB
";

    private static readonly string PRIVATE_KEY =
@"MIIEowIBAAKCAQEA9dC5ryc8+R0SQMKQOoPCFh/T4XF9tgGccwKDvAhitnfQG6Hp
mygUfBpe+K9hOlT1gvWdqgz9ftnFlFrJUS/Z2IWB9eyIX9HtAM86oEPvbd9UOY+i
+WaejCs4rZ2yhMmV3mMOoayjN0IFFOhiSxSV+B7FCGYq9VJaI2A3qecWPApyYkX0
ZsUmhXKXvmR7ElCnWyBPpR5nHmwBtbf1Z9u9+7tlgAK7Pyn3v1xOBM31beTD1SLn
2Rz4BtVa7HRDmuRWqs0bkIQdqxmL1PLFRHR+HwBrgnUsy6VN/l57iEU2L4hKlsFV
QQuTsCMF1qo6/ExoGLuixISsWGX8nR7/RpxiawIDAQABAoIBACjYmCI8uOsEI6ZT
Ljgq8LNQcprBiwwVVHPf9RfnpM+BNTmCPBkmHdFJaIKWUeepempaeepp4i2T7jrq
ow00kFRkSuYcecTCU0mRJcK/xydQtuQhtAkRPkM4Y2CmFaXvAVJEz4eZ8j0aYVHK
E5s6PnlOU5tDrtu45XV/ZYB7/7vWBS6DO+Ul4F60RsCFVNqmgjXbDvf19gKVE+0m
4jQxS/ibF6R9H8EWQFYvzoOq6V1yW147W7bHFU2zI5Nbbg09ePltQXQUBuxfCp6V
TFrB+rhqsC6jPZHofMhvq45GklIE0LAbb00og+5GVUdZC7n7TgjjURdO02TQwKtO
J8fp1rECgYEA/wVOskQnzz2NskDgdp+8K3O3E3gXpdNykxXrWztsGoFNTYJnT3Lg
ZT3TmW1xEvMGswqAivYfxh7PZUAcjMFEWygy8GCMg//qp4GUIDA31jTKueIz6HlQ
5rrI9SCuR6+2726PFnEmVc+bJjcYTpDo5sK7O5h2lH2gX8X4jNr3LGUCgYEA9sJe
ZqhJDaQHj0q8o4yAJyxaZ+BefKMmagLjm6ccjuM/9y8Ao9Xs6watyMX4Aw2oHpms
hPzgOz55fnobOBSL8uKaSf+NpoqmMbjg2yVLtpMOhAllOpwAdtn581dRtez2Gw2V
IhJVNRELbwdHYOZngEwMrLGIyZT/UBwOQWGv3o8CgYB8kQ8brIb1h8+K3n3F88hq
QR+P9v02Fs7EYdSQv7nSSI6F6cik2iwZx9VwADFXXDZNhje7qPVkRPBxOJu5dT36
eOxI1iBM6dio8XZ1MphTnX3YxlEsoPWPfnVipw/6HC5zTcG+6I4dJEdYp1jMJ6Rb
84qZVaO2bJbFsWHzC5HosQKBgQCZsAF/yryFRG547sGC05VV0KgWHoZ69lqMmHQO
lAyTajKCz8GESU8gKq6+Z57KuAzH0krDIYS/IXAmOAMP8KwhgMU75XDiE2TjfxR9
KUN42SqnTfrAgD1ByQ2GZBI+TvIRc2o5KFXtkUofwtbQIXDBVZxnSsO5WZWS3YZ7
bk5NPQKBgEWqwEba9L+U7XdCMeQO0yBUt7HccdYPLRHy2ZPpl49BvCnnRdZ3aOAS
KmxjskCZnRdMWH7aPAvqTZBya6Pc0jopVjFtuJyWDhcpJjggvgTjoY0QnAwl17W3
xVhfa8H7QB4Lw9W6kyfk9s1SEAKE52p5mWKtAupuW8F0XAXaEsGH
";
    
    private static bool CompareBytearrays(byte[] a, byte[] b)
    {
      if (a.Length != b.Length)
        return false;
      int i = 0;
      foreach (byte c in a)
      {
        if (c != b[i])
          return false;
        i++;
      }
      return true;
    }

    private static int GetIntegerSize(BinaryReader binr)
    {
      byte bt = binr.ReadByte();
      if (bt != 0x02)     //expect integer
        return 0;
      bt = binr.ReadByte();

      int count;
      if (bt == 0x81)
        count = binr.ReadByte();    // data size in next byte
      else if (bt == 0x82)
      {
        byte highbyte = binr.ReadByte();
        byte lowbyte = binr.ReadByte();
        byte[] modint = { lowbyte, highbyte, 0x00, 0x00 };
        count = BitConverter.ToInt32(modint, 0);
      }
      else
      {
        count = bt;     // we already have the data size
      }

      while (binr.ReadByte() == 0x00)
      {   //remove high order zeros in data
        count -= 1;
      }
      binr.BaseStream.Seek(-1, SeekOrigin.Current);     //last ReadByte wasn't a removed zero, so back up a byte
      return count;
    }

    //--------   Get the binary RSA PUBLIC key   --------
    private static byte[] DecodeOpenSSLPublicKey(String instr)
    {
      String pemstr = instr.Trim();
      StringBuilder sb = new StringBuilder(pemstr);

      String pubstr = sb.ToString().Trim();
      return Convert.FromBase64String(pubstr);
    }

    //-----  Get the binary RSA PRIVATE key, decrypting if necessary ----
    private static byte[] DecodeOpenSSLPrivateKey(String instr)
    {
      String pemstr = instr.Trim();
      StringBuilder sb = new StringBuilder(pemstr);

      String pvkstr = sb.ToString().Trim();   //get string after removing leading/trailing whitespace
      return Convert.FromBase64String(pvkstr);
    }

    private static RSACryptoServiceProvider DecodeX509PublicKey(byte[] x509Key)
    {
      // encoded OID sequence for  PKCS #1 rsaEncryption szOID_RSA_RSA = "1.2.840.113549.1.1.1"
      byte[] seqOid = { 0x30, 0x0D, 0x06, 0x09, 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x0D, 0x01, 0x01, 0x01, 0x05, 0x00 };
      // ---------  Set up stream to read the asn.1 encoded SubjectPublicKeyInfo blob  ------
      var mem = new MemoryStream(x509Key);
      var binr = new BinaryReader(mem);    //wrap Memory Stream with BinaryReader for easy reading

      try
      {
        var twobytes = binr.ReadUInt16();
        switch (twobytes)
        {
          case 0x8130:
            binr.ReadByte();    //advance 1 byte
            break;
          case 0x8230:
            binr.ReadInt16();   //advance 2 bytes
            break;
          default:
            return null;
        }

        var seq = binr.ReadBytes(15);
        if (!CompareBytearrays(seq, seqOid))  //make sure Sequence for OID is correct
          return null;

        twobytes = binr.ReadUInt16();
        if (twobytes == 0x8103) //data read as little endian order (actual data order for Bit String is 03 81)
          binr.ReadByte();    //advance 1 byte
        else if (twobytes == 0x8203)
          binr.ReadInt16();   //advance 2 bytes
        else
          return null;

        var bt = binr.ReadByte();
        if (bt != 0x00)     //expect null byte next
          return null;

        twobytes = binr.ReadUInt16();
        if (twobytes == 0x8130) //data read as little endian order (actual data order for Sequence is 30 81)
          binr.ReadByte();    //advance 1 byte
        else if (twobytes == 0x8230)
          binr.ReadInt16();   //advance 2 bytes
        else
          return null;

        twobytes = binr.ReadUInt16();
        byte lowbyte = 0x00;
        byte highbyte = 0x00;

        if (twobytes == 0x8102) //data read as little endian order (actual data order for Integer is 02 81)
          lowbyte = binr.ReadByte();  // read next bytes which is bytes in modulus
        else if (twobytes == 0x8202)
        {
          highbyte = binr.ReadByte(); //advance 2 bytes
          lowbyte = binr.ReadByte();
        }
        else
          return null;
        byte[] modint = { lowbyte, highbyte, 0x00, 0x00 };   //reverse byte order since asn.1 key uses big endian order
        int modsize = BitConverter.ToInt32(modint, 0);

        byte firstbyte = binr.ReadByte();
        binr.BaseStream.Seek(-1, SeekOrigin.Current);

        if (firstbyte == 0x00)
        {   //if first byte (highest order) of modulus is zero, don't include it
          binr.ReadByte();    //skip this null byte
          modsize -= 1;   //reduce modulus buffer size by 1
        }

        byte[] modulus = binr.ReadBytes(modsize); //read the modulus bytes

        if (binr.ReadByte() != 0x02)            //expect an Integer for the exponent data
          return null;
        int expbytes = binr.ReadByte();        // should only need one byte for actual exponent data (for all useful values)
        byte[] exponent = binr.ReadBytes(expbytes);

        // ------- create RSACryptoServiceProvider instance and initialize with public key -----
        RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
        RSAParameters rsaKeyInfo = new RSAParameters
        {
          Modulus = modulus,
          Exponent = exponent
        };
        rsa.ImportParameters(rsaKeyInfo);
        return rsa;
      }
      catch (Exception)
      {
        return null;
      }
    }

    //------- Parses binary ans.1 RSA private key; returns RSACryptoServiceProvider  ---
    static RSACryptoServiceProvider DecodeRSAPrivateKey(byte[] privkey)
    {
      byte[] MODULUS, E, D, P, Q, DP, DQ, IQ;

      // ---------  Set up stream to decode the asn.1 encoded RSA private key  ------
      MemoryStream mem = new MemoryStream(privkey);
      BinaryReader binr = new BinaryReader(mem);    //wrap Memory Stream with BinaryReader for easy reading
      try
      {
        ushort twobytes = binr.ReadUInt16();
        if (twobytes == 0x8130) //data read as little endian order (actual data order for Sequence is 30 81)
          binr.ReadByte();    //advance 1 byte
        else if (twobytes == 0x8230)
          binr.ReadInt16();   //advance 2 bytes
        else
          return null;

        twobytes = binr.ReadUInt16();
        if (twobytes != 0x0102) //version number
          return null;
        byte bt = binr.ReadByte();
        if (bt != 0x00)
          return null;


        //------  all private key components are Integer sequences ----
        int elems = GetIntegerSize(binr);
        MODULUS = binr.ReadBytes(elems);

        elems = GetIntegerSize(binr);
        E = binr.ReadBytes(elems);

        elems = GetIntegerSize(binr);
        D = binr.ReadBytes(elems);

        elems = GetIntegerSize(binr);
        P = binr.ReadBytes(elems);

        elems = GetIntegerSize(binr);
        Q = binr.ReadBytes(elems);

        elems = GetIntegerSize(binr);
        DP = binr.ReadBytes(elems);

        elems = GetIntegerSize(binr);
        DQ = binr.ReadBytes(elems);

        elems = GetIntegerSize(binr);
        IQ = binr.ReadBytes(elems);

        // ------- create RSACryptoServiceProvider instance and initialize with public key -----
        RSACryptoServiceProvider RSA = new RSACryptoServiceProvider();
        RSAParameters RSAparams = new RSAParameters
        {
          Modulus = MODULUS,
          Exponent = E,
          D = D,
          P = P,
          Q = Q,
          DP = DP,
          DQ = DQ,
          InverseQ = IQ
        };
        RSA.ImportParameters(RSAparams);
        return RSA;
      }
      catch (Exception)
      {
        return null;
      }
      finally { binr.Close(); }
    }

    private static string ByteBlockEncrypt(byte[] byteText)
    {
      byte[] pemkey = DecodeOpenSSLPublicKey(PUBLIC_KEY);
      RSACryptoServiceProvider rsa = DecodeX509PublicKey(pemkey);
      
      byte[] byteEntry = rsa.Encrypt(byteText, false);

      return Convert.ToBase64String(byteEntry);
    }

    private static string BlockEncrypt(string strText)
    {
      byte[] pemkey = DecodeOpenSSLPublicKey(PUBLIC_KEY);
      RSACryptoServiceProvider rsa = DecodeX509PublicKey(pemkey);

      byte[] byteText = Encoding.UTF8.GetBytes(strText);
      byte[] byteEntry = rsa.Encrypt(byteText, false);

      return Convert.ToBase64String(byteEntry);
    }

    private static byte[] BlockDecrypt(string strEntryText)
    {
      byte[] pemkey = DecodeOpenSSLPrivateKey(PRIVATE_KEY);
      RSACryptoServiceProvider rsa = DecodeRSAPrivateKey(pemkey);

      byte[] byteEntry = Convert.FromBase64String(strEntryText);
      byte[] byteText = rsa.Decrypt(byteEntry, false);

      return byteText;
    }

    private static byte[] BlockDecryptData(byte[] byteEntry)
    {
      byte[] pemkey = DecodeOpenSSLPrivateKey(PRIVATE_KEY);
      RSACryptoServiceProvider rsa = DecodeRSAPrivateKey(pemkey);

      return rsa.Decrypt(byteEntry, false);
    }

    public static string Encrypt(string str)
    {
      byte[] byteText = Encoding.UTF8.GetBytes(str);
      string encoded = "";
      int len = (int) Math.Ceiling((double) byteText.Length / (double) SIZE);
      for (int i = 0; i < len; i++)
      {
        if (i > 0) encoded += ".";
        int begin = i * SIZE;
        int length = Math.Min(byteText.Length - begin, SIZE);
        byte[] arr = new byte[length];
        Array.Copy(byteText, begin, arr, 0, length);
        encoded += ByteBlockEncrypt(arr);
      }
      return encoded;
    }

    public static string Decrypt(string str)
    {
      List<byte> decodedList = new List<byte>();
      foreach (string block in str.Split('.'))
      {
        decodedList.AddRange(BlockDecrypt(block));
      }
      byte[] decodedBytes = decodedList.ToArray();
      return (new UTF8Encoding()).GetString(decodedBytes, 0, decodedBytes.Length);
    }
        
    public static byte[] DecryptData(byte[] data)
    {
      List<byte> decodedList = new List<byte>();
      double count = Math.Ceiling((double)data.Length / BLOCK_SIZE);
      for (int i = 0; i < count; i++)
      {
        int start = i * BLOCK_SIZE;
        var splitData = data.Skip(start).Take(BLOCK_SIZE).ToArray();
        decodedList.AddRange(BlockDecryptData(splitData));
      }
      return decodedList.ToArray();
    }
  }
}