using Snowballs.Client.Model;
using Snowballs.Client.Scene;
using Snowballs.Client.Type;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.Foundation;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LocaleController : MonoBehaviour
{
    public static string GetLanguageString(Language lang)
    {
        switch(lang)
        {
            case Language.ko:
                return "한국어";

            case Language.en:
                return "ENGLISH";

            case Language.jp:
                return "日本語";

            case Language.th:
                return "ไทย";

            default:
                return string.Empty;
        }
    }

    public static string GetSystemLocale(SystemLocale locale)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (locale == null)
            {
                return string.Empty;
            }

            if (GameStorage.PlayerStorage != null)
            {
                switch (GameStorage.PlayerStorage.Locale)
                {
                    case "ko":
                        result = locale.KoKR;
                        break;
                    case "en":
                        result = locale.EnUS;
                        break;
                    case "jp":
                        result = locale.JaJP;
                        break;
                    case "th":
                        result = locale.ThTH;
                        break;
                }
            }
            else
            {
                if (Application.systemLanguage == SystemLanguage.Korean)
                {
                    result = locale.KoKR;
                }
                else if(Application.systemLanguage == SystemLanguage.English)
                {
                    result = locale.EnUS;
                }
                else if(Application.systemLanguage == SystemLanguage.Japanese)
                {
                    result = locale.JaJP;
                }
                else
                {
                    result = locale.ThTH;
                }
            }
        }

        return result;
    }

    public static string GetSystemLocale(int code)
    {
        var systemLocale = SBDataSheet.Instance.SystemLocale[code];
        return GetSystemLocale(systemLocale);
    }
    
    public static string GetStoreLocale(int code)
    {
        var storeLocale = SBDataSheet.Instance.StoreLocale[code];
        return GetStoreLocale(storeLocale);
    }

    public static string GetCardProfileLocale(int code)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                if (SBDataSheet.Instance.CardProfileLocale.ContainsCode(code))
                {
                    switch (GameStorage.PlayerStorage.Locale)
                    {
                        case "ko":
                            result = SBDataSheet.Instance.CardProfileLocale[code].KoKR;
                            break;
                        case "en":
                            result = SBDataSheet.Instance.CardProfileLocale[code].EnUS;
                            break;
                        case "jp":
                            result = SBDataSheet.Instance.CardProfileLocale[code].JaJP;
                            break;
                        case "th":
                            result = SBDataSheet.Instance.CardProfileLocale[code].ThTH;
                            break;
                    }
                }
            }
        }

        return result;
    }
    public static string GetIdCardLocale(int code)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                if (SBDataSheet.Instance.ItemLocale.ContainsCode(code))
                {
                    switch (GameStorage.PlayerStorage.Locale)
                    {
                        case "ko":
                            result = SBDataSheet.Instance.ItemLocale[code].KoKR;
                            break;
                        case "en":
                            result = SBDataSheet.Instance.ItemLocale[code].EnUS;
                            break;
                        case "jp":
                            result = SBDataSheet.Instance.ItemLocale[code].JaJP;
                            break;
                        case "th":
                            result = SBDataSheet.Instance.ItemLocale[code].ThTH;
                            break;
                    }
                }
            }
        }

        return result;
    }
    public static string GetMagazineLocale(int code)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                if (SBDataSheet.Instance.MagazineLocale.ContainsCode(code))
                {
                    switch (GameStorage.PlayerStorage.Locale)
                    {
                        case "ko":
                            result = SBDataSheet.Instance.MagazineLocale[code].KoKR;
                            break;
                        case "en":
                            result = SBDataSheet.Instance.MagazineLocale[code].EnUS;
                            break;
                        case "jp":
                            result = SBDataSheet.Instance.MagazineLocale[code].JaJP;
                            break;
                        case "th":
                            result = SBDataSheet.Instance.MagazineLocale[code].ThTH;
                            break;
                    }
                }
            }
        }

        return result;
    }


    public static string GetExtraLocale(int code)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                if (SBDataSheet.Instance.ExtraLocale.ContainsCode(code))
                {
                    switch (GameStorage.PlayerStorage.Locale)
                    {
                        case "ko":
                            result = SBDataSheet.Instance.ExtraLocale[code].KoKR;
                            break;
                        case "en":
                            result = SBDataSheet.Instance.ExtraLocale[code].EnUS;
                            break;
                        case "jp":
                            result = SBDataSheet.Instance.ExtraLocale[code].JaJP;
                            break;
                        case "th":
                            result = SBDataSheet.Instance.ExtraLocale[code].ThTH;
                            break;
                    }
                }
            }
        }

        return result;
    }

    public static string GetItemAddress(int code)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                if (SBDataSheet.Instance.ItemResource.ContainsCode(code))
                {
                    switch (GameStorage.PlayerStorage.Locale)
                    {
                        case "ko":
                            result = SBDataSheet.Instance.ItemResource[code].KoKRAddress;
                            break;
                        
                        default:
                            result = SBDataSheet.Instance.ItemResource[code].EnUSAddress;
                            break;
                    }
                }
            }
        }

        return result;
    }
    public static string GetTutorialLocale(int code)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                if (SBDataSheet.Instance.TutorialLocale.ContainsCode(code))
                {
                    switch (GameStorage.PlayerStorage.Locale)
                    {
                        case "ko":
                            result = SBDataSheet.Instance.TutorialLocale[code].KoKR;
                            break;
                        case "en":
                            result = SBDataSheet.Instance.TutorialLocale[code].EnUS;
                            break;
                        case "jp":
                            result = SBDataSheet.Instance.TutorialLocale[code].JaJP;
                            break;
                        case "th":
                            result = SBDataSheet.Instance.TutorialLocale[code].ThTH;
                            break;
                    }
                }
            }
        }

        return result;
    }

    public static string GetMissionLocale(int code)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                if (SBDataSheet.Instance.MissionLocale.ContainsCode(code))
                {
                    switch (GameStorage.PlayerStorage.Locale)
                    {
                        case "ko":
                            result = SBDataSheet.Instance.MissionLocale[code].KoKR;
                            break;
                        case "en":
                            result = SBDataSheet.Instance.MissionLocale[code].EnUS;
                            break;
                        case "jp":
                            result = SBDataSheet.Instance.MissionLocale[code].JaJP;
                            break;
                        case "th":
                            result = SBDataSheet.Instance.MissionLocale[code].ThTH;
                            break;
                    }
                }
            }
        }

        return result;
    }

    public static string GetMissionResourceLocale(int code)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                if (SBDataSheet.Instance.MissionResource.ContainsCode(code))
                {
                    switch (GameStorage.PlayerStorage.Locale)
                    {
                        case "ko":
                            result = SBDataSheet.Instance.MissionResource[code].KoKRAddress;
                            break;
                        case "en":
                            result = SBDataSheet.Instance.MissionResource[code].EnUSAddress;
                            break;                       
                    }
                }
            }
        }

        return result;
    }



    public static string GetLocale(CardProfileLocale locale)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                switch (GameStorage.PlayerStorage.Locale)
                {
                    case "ko":
                        result = locale.KoKR;
                        break;
                    case "en":
                        result = locale.EnUS;
                        break;
                    case "jp":
                        result = locale.JaJP;
                        break;
                    case "th":
                        result = locale.ThTH;
                        break;
                }
            }
        }

        return result;
    }

    public static string GetLocale(CardFrameLocale locale)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                switch (GameStorage.PlayerStorage.Locale)
                {
                    case "ko":
                        result = locale.KoKR;
                        break;
                    case "en":
                        result = locale.EnUS;
                        break;
                    case "jp":
                        result = locale.JaJP;
                        break;
                    case "th":
                        result = locale.ThTH;
                        break;
                }
            }
        }

        return result;
    }

    public static string GetLocale(ProductLocale locale)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                switch (GameStorage.PlayerStorage.Locale)
                {
                    case "ko":
                        result = locale.KoKR;
                        break;
                    case "en":
                        result = locale.EnUS;
                        break;
                    case "jp":
                        result = locale.JaJP;
                        break;
                    case "th":
                        result = locale.ThTH;
                        break;
                }
            }
        }

        return result;
    }

    public static string GetLocale(ItemLocale locale)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                switch (GameStorage.PlayerStorage.Locale)
                {
                    case "ko":
                        result = locale.KoKR;
                        break;
                    case "en":
                        result = locale.EnUS;
                        break;
                    case "jp":
                        result = locale.JaJP;
                        break;
                    case "th":
                        result = locale.ThTH;
                        break;
                }
            }
        }

        return result;
    }

    public static string GetLocale(MagazineLocale locale)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                switch (GameStorage.PlayerStorage.Locale)
                {
                    case "ko":
                        result = locale.KoKR;
                        break;
                    case "en":
                        result = locale.EnUS;
                        break;
                    case "jp":
                        result = locale.JaJP;
                        break;
                    case "th":
                        result = locale.ThTH;
                        break;
                }
            }
        }

        return result;
    }

    public static string GetLocale(RhythmSongLocale locale)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                switch (GameStorage.PlayerStorage.Locale)
                {
                    case "ko":
                        result = locale.KoKR;
                        break;
                    case "en":
                        result = locale.EnUS;
                        break;
                    case "jp":
                        result = locale.JaJP;
                        break;
                    case "th":
                        result = locale.ThTH;
                        break;
                }
            }
        }

        return result;
    }


    public static string GetLocale(ThemeLocaleSon locale)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                switch (GameStorage.PlayerStorage.Locale)
                {
                    case "ko":
                        result = locale.KoKR;
                        break;
                    case "en":
                        result = locale.EnUS;
                        break;
                    case "jp":
                        result = locale.JaJP;
                        break;
                    case "th":
                        result = locale.ThTH;
                        break;
                }
            }
        }

        return result;
    }

    public static string GetLocale(ArtistLocaleSon locale)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                switch (GameStorage.PlayerStorage.Locale)
                {
                    case "ko":
                        result = locale.KoKR;
                        break;
                    case "en":
                        result = locale.EnUS;
                        break;
                    case "jp":
                        result = locale.JaJP;
                        break;
                    case "th":
                        result = locale.ThTH;
                        break;
                }
            }
        }

        return result;
    }

    public static string GetLocale(EventLocale locale)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                switch (GameStorage.PlayerStorage.Locale)
                {
                    case "ko":
                        result = locale.KoKR;
                        break;
                    case "en":
                        result = locale.EnUS;
                        break;
                    case "jp":
                        result = locale.JaJP;
                        break;
                    case "th":
                        result = locale.ThTH;
                        break;
                }
            }
        }

        return result;
    }

    public static string GetLocale(MissionLocale locale)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                switch (GameStorage.PlayerStorage.Locale)
                {
                    case "ko":
                        result = locale.KoKR;
                        break;
                    case "en":
                        result = locale.EnUS;
                        break;
                    case "jp":
                        result = locale.JaJP;
                        break;
                    case "th":
                        result = locale.ThTH;
                        break;
                }
            }
        }

        return result;
    }

    public static string GetLocale(RhythmAlbumLocale locale)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage != null)
            {
                switch (GameStorage.PlayerStorage.Locale)
                {
                    case "ko":
                        result = locale.KoKR;
                        break;
                    case "en":
                        result = locale.EnUS;
                        break;
                    case "jp":
                        result = locale.JaJP;
                        break;
                    case "th":
                        result = locale.ThTH;
                        break;
                }
            }
        }

        return result;
    }

    public static string GetEventLocale(int eventLocaleCode)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            if (playerStorage.Locale == "ko")
            {
                result = SBDataSheet.Instance.EventLocale[eventLocaleCode].KoKR;
            }
            else if (playerStorage.Locale == "en")
            {
                result = SBDataSheet.Instance.EventLocale[eventLocaleCode].EnUS;
            }
            else if (playerStorage.Locale == "jp")
            {
                result = SBDataSheet.Instance.EventLocale[eventLocaleCode].JaJP;
            }
            else if (playerStorage.Locale == "th")
            {
                result = SBDataSheet.Instance.EventLocale[eventLocaleCode].ThTH;
            }
        }
        return result;
    }

    
  

    public static string GetEventResource(int eventResourceCode)
    {
        string result = String.Empty;

        if (SBDataSheet.Instance != null)
        {
            string locale = GameStorage.PlayerStorage.Locale;
            if (locale == "ko")
                result = SBDataSheet.Instance.EventResource[eventResourceCode].KoKRAddress;
            else if (locale == "en")
                result = SBDataSheet.Instance.EventResource[eventResourceCode].EnUSAddress;
            else if (locale == "jp")
                result = SBDataSheet.Instance.EventResource[eventResourceCode].JaJPAddress;
            else
                result = SBDataSheet.Instance.EventResource[eventResourceCode].EnUSAddress;
        }

        return result;
    }

    public static string GetPlayerLocale()
    {
        return GameStorage.PlayerStorage.Locale;
    }

    public static string GetBuiltInLocale(int code)
    {
        List<Dictionary<string, object>> data = CSVReader.Read("Locale");

        if (GameStorage.UserAccountLanguage == Language.ko)
        {
            string text = data.Find(x => x["code"].ToString() == code.ToString())["ko"].ToString();

            text = text.Replace("\"\"", "\"");

            return text;
        }
        else if(GameStorage.UserAccountLanguage == Language.en)
        {
            return data.Find(x => x["code"].ToString() == code.ToString())["en"].ToString();
        }
        else if(GameStorage.UserAccountLanguage == Language.jp)
        {
            return data.Find(x => x["code"].ToString() == code.ToString())["jp"].ToString();
        }
        else
        {
            return data.Find(x => x["code"].ToString() == code.ToString())["th"].ToString();
        }
    }

    public static string GetItemResourceLocale(ItemResource itemResource)
    {
        string result = String.Empty;

        if (SBDataSheet.Instance != null)
        {
            if (GameStorage.PlayerStorage.Locale == "ko")
                result = itemResource.KoKRAddress;
            else
            {
                result = itemResource.EnUSAddress;
            }    
        }

        return result;
    }
    
    public static string GetFrameLocale(int frameCode)
    {
        string result = string.Empty;

        if (SBDataSheet.Instance != null)
        {
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            if (playerStorage.Locale == "ko")
            {
                result = SBDataSheet.Instance.CardFramePartsSon[frameCode].GetCardFrameLocaleByNameLocale().KoKR;
            }
            else if (playerStorage.Locale == "en")
            {
                result = SBDataSheet.Instance.CardFramePartsSon[frameCode].GetCardFrameLocaleByNameLocale().EnUS;
            }
            else if (playerStorage.Locale == "jp")
            {
                result = SBDataSheet.Instance.CardFramePartsSon[frameCode].GetCardFrameLocaleByNameLocale().JaJP;
            }
            else if (playerStorage.Locale == "th")
            {
                result = SBDataSheet.Instance.CardFramePartsSon[frameCode].GetCardFrameLocaleByNameLocale().ThTH;
            }
        }
        return result;
    }

    public static string GetLocalePrice(PopUpStore popupStore)
    {
        string result = String.Empty;
        string sku = string.Empty;
#if UNITY_ANDROID
        sku = popupStore.PopUpGoogleSku;
#elif UNITY_IOS
        sku = popupStore.PopUpAppleSku;      
#endif
        if (SBDataSheet.Instance != null)
        {
            if (PurchaseController.GetProductInfo(sku) != null)
            {
                result = PurchaseController.GetProductInfo(sku).CurrencyString;
            }
            else
            {
                result = "₩ " + popupStore.PopUpInAppPriceKo.ConvertCommaString();
            }
        }
        return result;
    }

    public static string GetIndicatorInfoLocalePath(IndicatorInfoSon indicatorInfoSon)
    {
        string result = String.Empty;
        if (SBDataSheet.Instance == null) return result;
        if (SBDataSheet.Instance.IndicatorInfoSon == null) return result;
        if (SBDataSheet.Instance.TutorialResource == null) return result;
        
        int tutorialResourceCode = indicatorInfoSon.Image;

        if (GameStorage.PlayerStorage.Locale == "ko")
        {
            result = AssetPathController.PATH_FOLDER_ASSETS +
                     SBDataSheet.Instance.TutorialResource[tutorialResourceCode].KoKRAddress;
        }
        else
        {
            result = AssetPathController.PATH_FOLDER_ASSETS +
                     SBDataSheet.Instance.TutorialResource[tutorialResourceCode].EnUSAddress;
        }
        
        return result;
    }

    public static string GetStoreResourceLocalePath(StoreResource storeResource)
    {
        string result = String.Empty;
        if (SBDataSheet.Instance == null) return result;
        if (SBDataSheet.Instance.StoreResource == null) return result;
        
        if (GameStorage.PlayerStorage.Locale == "ko")
        {
            result = AssetPathController.PATH_FOLDER_ASSETS +
                     SBDataSheet.Instance.StoreResource[storeResource.Code].KoKRAddress;
        }
        else if(GameStorage.PlayerStorage.Locale == "jp")
        {
            result = AssetPathController.PATH_FOLDER_ASSETS +
                    SBDataSheet.Instance.StoreResource[storeResource.Code].JaJPAddress;
        }
        else {
            result = AssetPathController.PATH_FOLDER_ASSETS +
                     SBDataSheet.Instance.StoreResource[storeResource.Code].EnUSAddress;
        }

        return result;
    }

    public static string GetRhythmPlayBackgoundResourceLocalePath(RhythmPlayBackgoundResource rhythmPlayBackgoundResource)
    {
        string result = String.Empty;
        if (SBDataSheet.Instance == null) return result;
        if (SBDataSheet.Instance.RhythmPlayBackgoundResource == null) return result;

        if (GameStorage.PlayerStorage.Locale == "ko")
        {
            result = SBDataSheet.Instance.RhythmPlayBackgoundResource[rhythmPlayBackgoundResource.Code].KoKRAddress;
        }
        else
        {
            result = SBDataSheet.Instance.RhythmPlayBackgoundResource[rhythmPlayBackgoundResource.Code].EnUSAddress;
        }

        return result;
    }


    public static string GetTutorialTextLocale(Int32 tutorialLocaleCode)
    {
        string result = String.Empty;
        if (SBDataSheet.Instance == null) return result;
        if (SBDataSheet.Instance.TutorialLocale == null) return result;
        if (!SBDataSheet.Instance.TutorialLocale.ContainsCode(tutorialLocaleCode)) return "텍스트가 존재하지 않습니다.";
        
        string locale = GameStorage.PlayerStorage.Locale;
        if (locale == "ko")
        {
            result = SBDataSheet.Instance.TutorialLocale[tutorialLocaleCode].KoKR;
        }
        else if (locale == "en")
        {
            result = SBDataSheet.Instance.TutorialLocale[tutorialLocaleCode].EnUS;
        }
        else if (locale == "jp")
        {
            result = SBDataSheet.Instance.TutorialLocale[tutorialLocaleCode].JaJP;
        }
        else if (locale == "th")
        {
            result = SBDataSheet.Instance.TutorialLocale[tutorialLocaleCode].ThTH;
        }
        else
        {
            result = SBDataSheet.Instance.TutorialLocale[tutorialLocaleCode].EnUS;
        }

        if (string.IsNullOrEmpty(result)) result = "Context Empty";
        return result;
    }

    public static string GetStoreLocale(StoreLocale storeLocale)
    {
        string result = String.Empty;
        if (SBDataSheet.Instance == null) return result;
        if (SBDataSheet.Instance.StoreLocale == null) return result;
        
        string locale = GameStorage.PlayerStorage.Locale;
        if (locale == "ko")
        {
            result = storeLocale.KoKR;
        }
        else if (locale == "en")
        {
            result = storeLocale.EnUS;
        }
        else if (locale == "jp")
        {
            result = storeLocale.JaJP;
        }
        else if (locale == "th")
        {
            result = storeLocale.ThTH;
        }
        else
        {
            result = result = storeLocale.EnUS;
        }
        return result;
    }

    public static string GetRhythmPlayPreviewMusicLocale(Int32 musicCode)
    {
        string result = String.Empty;

        if (!SBDataSheet.Instance.RhythmPlayPreviewMusic.ContainsCode(musicCode)) return result;
        
        var previewMusic = SBDataSheet.Instance.RhythmPlayPreviewMusic[musicCode];
        string locale = GameStorage.PlayerStorage.Locale;
        if (locale == "ko")
        {
            result = AssetPathController.PATH_FOLDER_ASSETS + previewMusic.KoKRAddress;
        }
        else if (locale == "en")
        {
            result = AssetPathController.PATH_FOLDER_ASSETS + previewMusic.EnUSAddress;
        }
        else
        {
            result = AssetPathController.PATH_FOLDER_ASSETS + previewMusic.EnUSAddress;
        }

        return result;
    }
}
