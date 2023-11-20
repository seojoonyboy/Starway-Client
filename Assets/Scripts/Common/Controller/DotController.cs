using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DotController
{
    [System.Serializable]
    public class JsonListWrapper<T>
    {
        public List<T> list;
        public JsonListWrapper(List<T> list) => this.list = list;
    }


    /// <summary>
    /// 코드 정리 필요!!!!!!!!!.
    /// </summary>

    // 없애는게 목적.
    public static List<int> CardList;

    // 채우는게 목적.
    public static List<int> PackageList;

    // 없애는게 목적.
    public static List<int> MagazineList;

    // 없애는게 목적.
    public static List<int> PictureList;
    
    public static List<int> FrameList;


    // 없애는게 목적.
    public static List<int> SpecialMagazineList;

    // 없애는게 목적.
    public static List<int> SpecialPictureList;

    public static void AddCard(int code)
    {
        if(CardList == null)
        {
            LoadJsonCardData();
        }

        if (!CardList.Contains(code))
        {
            CardList.Add(code);
            SaveJsonCardData();
        }
    }

    public static void RemoveCard(int code)
    {
        if (CardList == null)
        {
            LoadJsonCardData();
            return;
        }

        if (CardList.Contains(code))
        {
            CardList.Remove(code);
            SaveJsonCardData();
        }
    }

    public static bool ContainsCard(int code)
    {
        if (CardList == null)
        {
            LoadJsonCardData();
        }

        if (CardList.Contains(code))
        {
            return true;
        }
        return false;
    }


    static void SaveJsonCardData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }
        
        FileStream fo = new FileStream(path + "/" + GameStorage.PlayerStorage.PlayerUID + "card.txt", FileMode.Create);
        StreamWriter sw = new StreamWriter(fo, System.Text.Encoding.UTF8);

        sw.Write(JsonUtility.ToJson(new JsonListWrapper<int>(CardList)));
        sw.Flush();
        sw.Close();
    }

    static void LoadJsonCardData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        if (File.Exists(path + "/" + GameStorage.PlayerStorage.PlayerUID + "card.txt"))
        {
            StreamReader sr = new StreamReader(path + "/" + GameStorage.PlayerStorage.PlayerUID + "card.txt");
            CardList = JsonUtility.FromJson<JsonListWrapper<int>>(sr.ReadToEnd()).list;
            sr.Close();
        }
        else
        {
            CardList = new List<int>();
        }     
    }

    /////////////////////////////////////////////    /////////////////////////////////////////////
    /////////////////////////////////////////////    /////////////////////////////////////////////
    /////////////////////////////////////////////    /////////////////////////////////////////////

    public static void AddPackage(int code)
    {
        if (PackageList == null)
        {
            LoadJsonPackageData();
        }

        if (!PackageList.Contains(code))
        {
            PackageList.Add(code);
            SaveJsonPackageData();
        }
    }

    /*public static void RemovePackage(int code)
    {
        if (PackageList == null)
        {
            LoadJsonPackageData();
            return;
        }

        if (PackageList.Contains(code))
        {
            PackageList.Remove(code);
            SaveJsonPackageData();
        }
    }*/

    public static bool ContainsPackage(int code)
    {
        if (PackageList == null)
        {
            LoadJsonPackageData();
        }

        if (PackageList.Contains(code))
        {
            return true;
        }
        return false;
    }

    static void SaveJsonPackageData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        FileStream fo = new FileStream(path + "/" + GameStorage.PlayerStorage.PlayerUID + "Package.txt", FileMode.Create);
        StreamWriter sw = new StreamWriter(fo, System.Text.Encoding.UTF8);

        sw.Write(JsonUtility.ToJson(new JsonListWrapper<int>(PackageList)));
        sw.Flush();
        sw.Close();
    }

    static void LoadJsonPackageData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        if (File.Exists(path + "/" + GameStorage.PlayerStorage.PlayerUID + "Package.txt"))
        {
            StreamReader sr = new StreamReader(path + "/" + GameStorage.PlayerStorage.PlayerUID + "Package.txt");
            PackageList = JsonUtility.FromJson<JsonListWrapper<int>>(sr.ReadToEnd()).list;
            sr.Close();
        }
        else
        {
            PackageList = new List<int>();
        }
    }


    /////////////////////////////////////////////    /////////////////////////////////////////////
    /////////////////////////////////////////////    /////////////////////////////////////////////
    /////////////////////////////////////////////    /////////////////////////////////////////////



    public static void AddMagazine(int code)
    {
        if (MagazineList == null)
        {
            LoadJsonMagazineData();
        }

        if (!MagazineList.Contains(code))
        {
            MagazineList.Add(code);
            SaveJsonMagazineData();
        }
    }

    public static void RemoveMagazine(int code)
    {
        if (MagazineList == null)
        {
            LoadJsonMagazineData();
            return;
        }

        if (MagazineList.Contains(code))
        {
            MagazineList.Remove(code);
            SaveJsonMagazineData();
        }
    }

    public static bool ContainsMagazine(int code)
    {
        if (MagazineList == null)
        {
            LoadJsonMagazineData();
        }

        if (MagazineList.Contains(code))
        {
            return true;
        }
        return false;
    }

    public static int GetMagazineListCount()
    {
        if (MagazineList == null)
        {
            LoadJsonMagazineData();
        }

        return MagazineList.Count;
    }


    static void SaveJsonMagazineData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        FileStream fo = new FileStream(path + "/" + GameStorage.PlayerStorage.PlayerUID + "Magazine.txt", FileMode.Create);
        StreamWriter sw = new StreamWriter(fo, System.Text.Encoding.UTF8);

        sw.Write(JsonUtility.ToJson(new JsonListWrapper<int>(MagazineList)));
        sw.Flush();
        sw.Close();
    }

    static void LoadJsonMagazineData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        if (File.Exists(path + "/" + GameStorage.PlayerStorage.PlayerUID + "Magazine.txt"))
        {
            StreamReader sr = new StreamReader(path + "/" + GameStorage.PlayerStorage.PlayerUID + "Magazine.txt");
            MagazineList = JsonUtility.FromJson<JsonListWrapper<int>>(sr.ReadToEnd()).list;
            sr.Close();
        }
        else
        {
            MagazineList = new List<int>();
        }
    }

    /////////////////////////////////////////////    /////////////////////////////////////////////
    /////////////////////////////////////////////    /////////////////////////////////////////////
    /////////////////////////////////////////////    /////////////////////////////////////////////


    public static void AddPicture(int code)
    {
        if (PictureList == null)
        {
            LoadJsonPictureData();
        }

        if (!PictureList.Contains(code))
        {
            PictureList.Add(code);
            SaveJsonPictureData();
        }
    }

    public static void RemovePicture(int code)
    {
        if (PictureList == null)
        {
            LoadJsonPictureData();
            return;
        }

        if (PictureList.Contains(code))
        {
            PictureList.Remove(code);
            SaveJsonPictureData();
        }
    }

    public static bool ContainsPicture(int code)
    {
        if (PictureList == null)
        {
            LoadJsonPictureData();
        }

        if (PictureList.Contains(code))
        {
            return true;
        }
        return false;
    }


    static void SaveJsonPictureData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        FileStream fo = new FileStream(path + "/" + GameStorage.PlayerStorage.PlayerUID + "Picture.txt", FileMode.Create);
        StreamWriter sw = new StreamWriter(fo, System.Text.Encoding.UTF8);

        sw.Write(JsonUtility.ToJson(new JsonListWrapper<int>(PictureList)));
        sw.Flush();
        sw.Close();
    }

    static void LoadJsonPictureData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        if (File.Exists(path + "/" + GameStorage.PlayerStorage.PlayerUID + "Picture.txt"))
        {
            StreamReader sr = new StreamReader(path + "/" + GameStorage.PlayerStorage.PlayerUID + "Picture.txt");
            PictureList = JsonUtility.FromJson<JsonListWrapper<int>>(sr.ReadToEnd()).list;
            sr.Close();
        }
        else
        {
            PictureList = new List<int>();
        }
    }


    /////////////////////////////////////////////    /////////////////////////////////////////////
    /////////////////////////////////////////////    /////////////////////////////////////////////
    /////////////////////////////////////////////    /////////////////////////////////////////////
    ///

    public static void AddSpecialMagazine(int code)
    {
        if (SpecialMagazineList == null)
        {
            LoadJsonSpecialMagazineData();
        }

        if (!SpecialMagazineList.Contains(code))
        {
            SpecialMagazineList.Add(code);
            SaveJsonSpecialMagazineData();
        }
    }

    public static void RemoveSpecialMagazine(int code)
    {
        if (SpecialMagazineList == null)
        {
            LoadJsonSpecialMagazineData();
            return;
        }

        if (SpecialMagazineList.Contains(code))
        {
            SpecialMagazineList.Remove(code);
            SaveJsonSpecialMagazineData();
        }
    }

    public static bool ContainsSpecialMagazine(int code)
    {
        if (SpecialMagazineList == null)
        {
            LoadJsonSpecialMagazineData();
        }

        if (SpecialMagazineList.Contains(code))
        {
            return true;
        }
        return false;
    }

    public static int GetSpecialMagazineListCount()
    {
        if (SpecialMagazineList == null)
        {
            LoadJsonSpecialMagazineData();
        }

        return SpecialMagazineList.Count;
    }
    static void SaveJsonSpecialMagazineData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        FileStream fo = new FileStream(path + "/" + GameStorage.PlayerStorage.PlayerUID + "SpecialMagazine.txt", FileMode.Create);
        StreamWriter sw = new StreamWriter(fo, System.Text.Encoding.UTF8);

        sw.Write(JsonUtility.ToJson(new JsonListWrapper<int>(SpecialMagazineList)));
        sw.Flush();
        sw.Close();
    }

    static void LoadJsonSpecialMagazineData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        if (File.Exists(path + "/" + GameStorage.PlayerStorage.PlayerUID + "SpecialMagazine.txt"))
        {
            StreamReader sr = new StreamReader(path + "/" + GameStorage.PlayerStorage.PlayerUID + "SpecialMagazine.txt");
            SpecialMagazineList = JsonUtility.FromJson<JsonListWrapper<int>>(sr.ReadToEnd()).list;
            sr.Close();
        }
        else
        {
            SpecialMagazineList = new List<int>();
        }
    }

    /////////////////////////////////////////////    /////////////////////////////////////////////
    /////////////////////////////////////////////    /////////////////////////////////////////////
    /////////////////////////////////////////////    /////////////////////////////////////////////
 

    public static void AddSpecialPicture(int code)
    {
        if (SpecialPictureList == null)
        {
            LoadJsonSpecialPictureData();
        }

        if (!SpecialPictureList.Contains(code))
        {
            SpecialPictureList.Add(code);
            SaveJsonSpecialPictureData();
        }
    }

    public static void RemoveSpecialPicture(int code)
    {
        if (SpecialPictureList == null)
        {
            LoadJsonSpecialPictureData();
            return;
        }

        if (SpecialPictureList.Contains(code))
        {
            SpecialPictureList.Remove(code);
            SaveJsonSpecialPictureData();
        }
    }

    public static bool ContainsSpecialPicture(int code)
    {
        if (SpecialPictureList == null)
        {
            LoadJsonSpecialPictureData();
        }

        if (SpecialPictureList.Contains(code))
        {
            return true;
        }
        return false;
    }


    static void SaveJsonSpecialPictureData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        FileStream fo = new FileStream(path + "/" + GameStorage.PlayerStorage.PlayerUID + "SpecialPicture.txt", FileMode.Create);
        StreamWriter sw = new StreamWriter(fo, System.Text.Encoding.UTF8);

        sw.Write(JsonUtility.ToJson(new JsonListWrapper<int>(SpecialPictureList)));
        sw.Flush();
        sw.Close();
    }

    static void LoadJsonSpecialPictureData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        if (File.Exists(path + "/" + GameStorage.PlayerStorage.PlayerUID + "SpecialPicture.txt"))
        {
            StreamReader sr = new StreamReader(path + "/" + GameStorage.PlayerStorage.PlayerUID + "SpecialPicture.txt");
            SpecialPictureList = JsonUtility.FromJson<JsonListWrapper<int>>(sr.ReadToEnd()).list;
            sr.Close();
        }
        else
        {
            SpecialPictureList = new List<int>();
        }
    }
    
    public static void AddFrame(int code)
    {
        if(FrameList == null)
        {
            LoadJsonFrameData();
        }
        
        FrameList.Add(code);
        SaveJsonFrameData();
    }
    
    public static void RemoveFrameList()
    {
        if (FrameList == null)
        {
            LoadJsonFrameData();
            return;
        }
        
        FrameList.Clear();
        SaveJsonFrameData();
    }

    public static bool IsFrameNew()
    {
        return FrameList != null && FrameList.Count != 0;
    }
    
    public static void LoadFrame()
    {
        if (FrameList == null)
        {
            LoadJsonFrameData();
        }
    }

    public static bool ContainsFrame(int code)
    {
        if (FrameList == null)
        {
            LoadJsonFrameData();
        }

        return FrameList.Contains(code);
    }


    static void SaveJsonFrameData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }
        
        FileStream fo = new FileStream(path + "/" + GameStorage.PlayerStorage.PlayerUID + "frame.txt", FileMode.Create);
        StreamWriter sw = new StreamWriter(fo, System.Text.Encoding.UTF8);

        sw.Write(JsonUtility.ToJson(new JsonListWrapper<int>(FrameList)));
        sw.Flush();
        sw.Close();
    }

    static void LoadJsonFrameData()
    {
        string path = Application.persistentDataPath + "/dot";

        DirectoryInfo di = new DirectoryInfo(path);
        if (di.Exists == false)
        {
            di.Create();
        }

        if (File.Exists(path + "/" + GameStorage.PlayerStorage.PlayerUID + "frame.txt"))
        {
            StreamReader sr = new StreamReader(path + "/" + GameStorage.PlayerStorage.PlayerUID + "frame.txt");
            FrameList = JsonUtility.FromJson<JsonListWrapper<int>>(sr.ReadToEnd()).list;
            sr.Close();
        }
        else
        {
            FrameList = new List<int>();
        }     
    }


}
