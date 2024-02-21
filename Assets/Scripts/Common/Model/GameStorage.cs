using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;

using UnityEngine;
using Random = UnityEngine.Random;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using Snowballs.Network.Dto;
using Snowballs.Sheets;
using Snowballs.Sheets.Data;
using Snowballs.Client.Type;
using Snowballs.Client.View;
using Snowballs.Network.API;
using Snowballs.Util;
using Snowballs.Client.Ext.Event;
using Artistar.Rhythm.Core;
using StageMode = Snowballs.Network.Dto.StageMode;
using Snowballs.Client.Controller;

namespace Snowballs.Client.Model
{
    /// <summary>
    /// GameStorage는 Resource Data 에 대한 Storage 개념이다.
    /// Asset Data는 SBSheet를 참고한다!
    /// </summary>
    public class GameStorage : MonoBehaviour
    {
        public static GameStorage Instance = null;
        private Dictionary<string, Storage> storages;

        private bool isOpened = false;
        public bool IsOpened => isOpened;

        public static PlayerStorage PlayerStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<PlayerStorage>();
            }
        }
        public static CardStorage CardStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<CardStorage>();
            }
        }
        public static MyCardStorage MyCardStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<MyCardStorage>();
            }
        }

        public static StoreStorage StoreStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<StoreStorage>();
            }
        }
        public static ItemStorage ItemStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<ItemStorage>();
            }
        }
        public static MagazineStorage MagazineStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<MagazineStorage>();
            }
        }

        public static EventStackStorage EventStackStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<EventStackStorage>();
            }
        }

        public static EventStorage EventStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<EventStorage>();
            }
        }

        public static StageStorage StageStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<StageStorage>();
            }
        }

        public static ADStorage ADStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<ADStorage>();
            }
        }

        public static MailBoxStorage MailBoxStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<MailBoxStorage>();
            }
        }

        public static ScoreModeStorage ScoreModeStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<ScoreModeStorage>();
            }
        }

        public static SeasonBuffStorage SeasonBuffStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<SeasonBuffStorage>();
            }
        }

        public static ArtistStorage ArtistStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<ArtistStorage>();
            }
        }


        public static ThemeStorage ThemeStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<ThemeStorage>();
            }
        }


        public static ProfileSonStorage ProfileSonStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<ProfileSonStorage>();
            }
        }

        public static MissionStorage MissionStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<MissionStorage>();
            }
        }

        public static TutorialProfileStorage TutorialProfileStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<TutorialProfileStorage>();
            }
        }

        public static RhythmGameStorage RhythmGameStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<RhythmGameStorage>();
            }
        }
        
        public static PopupStoreStorage PopupStoreStorage
        {
            get
            {
                return GameStorage.Instance.GetStorage<PopupStoreStorage>();
            }
        }

        public static int EquipProfileArtistCode
        {
            get
            {
                return PlayerPrefs.GetInt("EquipedProfileArtistCode", -1);
            }
            set
            {
                PlayerPrefs.SetInt("EquipedProfileArtistCode", value);
            }
        }

        public static int RhythmSongPos
        {
            get { return PlayerPrefs.GetInt("RhythmSongPos", 1); }
            set { PlayerPrefs.SetInt("RhythmSongPos", value); }
        }

        public static float RhythmNoteSpeed
        {
            get { return PlayerPrefs.GetFloat("RhythmNoteSpeed", 7.0f); }
            set { PlayerPrefs.SetFloat("RhythmNoteSpeed", value); }
        }

        public static int RhythmCode
        {
            get { return PlayerPrefs.GetInt("RhtymCode", 0); }
            set { PlayerPrefs.SetInt("RhtymCode", value); }
        }

        public static string RhythmFavorate
        {
            get { return PlayerPrefs.GetString("" + RhythmGameStorage.rhythmSong.SongList.Code, RhythmGameStorage.rhythmSong.SongList.Code.ToString()); }
            set { PlayerPrefs.SetString("" + RhythmGameStorage.rhythmSong.SongList.Code, value); }
        }

        public static int RhythmAlbum
        {
            get { return PlayerPrefs.GetInt("RhythmAlbum", 1); }
            set { PlayerPrefs.SetInt("RhythmAlbum", value); }
        }

        public static int RhythmDifficulty
        {
            get { return PlayerPrefs.GetInt("RhtymDifficulty", 1); }
            set { PlayerPrefs.SetInt("RhtymDifficulty", value); }
        }

        public static float RhythmNoteTiming
        {
            get { return PlayerPrefs.GetFloat("RhythmNoteTiming", 0.0f); }
            set { PlayerPrefs.SetFloat("RhythmNoteTiming", value); }
        }

        public static float RhythmBGM
        {
            get { return PlayerPrefs.GetFloat("RhythmBGM", 1.0f); }
            set { PlayerPrefs.SetFloat("RhythmBGM", value); }
        }

        public static int LobbyRedDotExist
        {
            get
            {
                return PlayerPrefs.GetInt("LobbyRedDotExist", 0);
            }
            set
            {
                PlayerPrefs.SetInt("LobbyRedDotExist", value);
            }
        }

        //사운드 이펙트 On/Off
        //1 : On
        //0 : Off
        public static int RhythmSoundEffect
        {
            get { return PlayerPrefs.GetInt("RhythmSoundEffect", 1); }
            set { PlayerPrefs.SetInt("RhythmSoundEffect", value); }
        }

        public static int IsFirstSelectProfile
        {
            get
            {
                return PlayerPrefs.GetInt("IsFirstSelectedProfile", 1);
            }
            set
            {
                PlayerPrefs.SetInt("IsFirstSelectedProfile", value);
            }
        } 

        public static int SelectedTutorialVoiceCode
        {
            get { return PlayerPrefs.GetInt("SelectedTutorialVoiceCode", -1); }
            set { PlayerPrefs.SetInt("SelectedTutorialVoiceCode", value); }
        }

        public static int SelectedTutorialVoiceResourceCode
        {
            get { return PlayerPrefs.GetInt("SelectedTutorialVoiceResourceCode", -1); }
            set { PlayerPrefs.SetInt("SelectedTutorialVoiceResourceCode", value); }
        }

        public static string TitleBGMFilePath
        {
            get { return PlayerPrefs.GetString("TitleBGMFilePath", String.Empty); }
            set { PlayerPrefs.SetString("TitleBGMFilePath", value); }
        }

        public static string CardGachaTodayDate
        {
            get { return PlayerPrefs.GetString("CardGachaTodayDate", "0");  }
            set { PlayerPrefs.SetString("CardGachaTodayDate", value); }
        }

        public static string FrameGachaTodayDate
        {
            get { return PlayerPrefs.GetString("FrameGachaTodayDate", "0"); }
            set { PlayerPrefs.SetString("FrameGachaTodayDate", value); }
        }

        public static string EventNoticeTodayDate
        {
            get { return PlayerPrefs.GetString("EventNoticeTodayDate", "0"); }
            set { PlayerPrefs.SetString("EventNoticeTodayDate", value); }
        }

        public static string PassNoticeTodayDate
        {
            get { return PlayerPrefs.GetString("PassNoticeTodayDate", "0"); }
            set { PlayerPrefs.SetString("PassNoticeTodayDate", value); }
        }

        public static int MyCardOrderType
        {
            get { return PlayerPrefs.GetInt("MyCardOrderType", 1); }
            set { PlayerPrefs.SetInt("MyCardOrderType", value); }
        }

        public static int MyCardSortType
        {
            get { return PlayerPrefs.GetInt("MyCardSortType", 1); }
            set { PlayerPrefs.SetInt("MyCardSortType", value); }
        }

        public static int MyCardThemeSortType
        {
            get { return PlayerPrefs.GetInt("MyCardThemeSortType", 6); }
            set { PlayerPrefs.SetInt("MyCardThemeSortType", value); }
        }

        public static int MyCardThemeOrderType
        {
            get { return PlayerPrefs.GetInt("MyCardThemeOrderType", 1); }
            set { PlayerPrefs.SetInt("MyCardThemeOrderType", value); }
        }
        
        public static int MyFrameOrderType
        {
            get { return PlayerPrefs.GetInt("MyFrameOrderType", 1); }
            set { PlayerPrefs.SetInt("MyFrameOrderType", value); }
        }
        
        public static int MyFrameSortType
        {
            get { return PlayerPrefs.GetInt("MyFrameSortType", 2); }
            set { PlayerPrefs.SetInt("MyFrameSortType", value); }
        }
        
        public static int MySongOrderType
        {
            get { return PlayerPrefs.GetInt("MySongOrderType", 1); }
            set { PlayerPrefs.SetInt("MySongOrderType", value); }
        }
        
        public static int MySongSortType
        {
            get { return PlayerPrefs.GetInt("MySongSortType", 2); }
            set { PlayerPrefs.SetInt("MySongSortType", value); }
        }

        public static int UID
        {
            get { return PlayerPrefs.GetInt("UID", 0); }
            set { PlayerPrefs.SetInt("UID", value); }
        }

        public static DateTime SetBirthDate
        {
            get { return DateTime.ParseExact(PlayerPrefs.GetString("SetBirthDate", "197001010000"), "yyyyMMddhhmm", null); }
            set { PlayerPrefs.SetString("SetBirthDate", value.ToString("yyyyMMddhhmm")); }
        }

        // 웹뷰등 한/영 으로만 구분되어있는것을 가져올때 사용.
        public static Language UserAccountLanguage
        {
            get { return (Language)PlayerPrefs.GetInt("UserAccountLanguage", 
                (Application.systemLanguage == SystemLanguage.Korean) ? 1:
                (Application.systemLanguage == SystemLanguage.Japanese) ? 3:
                (Application.systemLanguage == SystemLanguage.Thai) ? 4 : 2); }
            set { PlayerPrefs.SetInt("UserAccountLanguage", (int)value); }
        }


        public static bool IsPushNotification
        {
            get { return PlayerPrefs.GetInt("IsPushNotification", 1) == 1; }
            set { PlayerPrefs.SetInt("IsPushNotification", value ? 1 : 0); }
        }


        public static string SubscriptionExpireDate
        {
            get { return PlayerPrefs.GetString(GameStorage.PlayerStorage.PlayerUID + "_SubscriptionExpireDate", "0"); }
            set { PlayerPrefs.SetString(GameStorage.PlayerStorage.PlayerUID + "_SubscriptionExpireDate", value); }
        }


        public static int TermsVersion
        {
            get { return PlayerPrefs.GetInt("TermsVersion", 1); }
            set { PlayerPrefs.SetInt("TermsVersion", value); }
        }

        public static DateTime TermsAgreeDate
        {
            get { return DateTime.ParseExact(PlayerPrefs.GetString("TermsAgreeDate", "202208040000"), "yyyyMMddhhmm", null); }
            set { PlayerPrefs.SetString("TermsAgreeDate", value.ToString("yyyyMMddhhmm")); }
        }

        public static DateTime DailyDtoUpdatedTime
        {
            get
            {
                return DateTime.ParseExact(PlayerPrefs.GetString("LastDailyReceiveDate", String.Empty), "yyyyMMddhhmm", null);
            }
            set
            {
                PlayerPrefs.SetString("LastDailyReceiveDate", value.ToString("yyyyMMddhhmm"));
            }
        }

        public static int SelectedMagazineCode = 0;
        public static int SelectedPictureDataIndex = 0;

        public static ShopPageType ShopPageType = ShopPageType.Recommend;

        public static MagazineType MagazinePageType = MagazineType.Level;

        public static EnjoyCardType EnjoyCardType = EnjoyCardType.Mine;

        public static MyCardMainView.ViewState MyCardForcedView = MyCardMainView.ViewState.MyCard;

        private void Start()
        {
            this.Open();
            this.OpenSubStorage(new TitleStorage());
            this.OpenSubStorage(new ADStorage());
            //this.OpenSubStorage(new RhythmGameStorage());
        }

        public void Open()
        {
            this.Close();
            Instance = this;
            isOpened = true;
        }

        public void OpenSubStorage<T>(T storage) where T : Storage
        {
            if (!IsValidCondition()) return;

            string key = typeof(T).Name;
            if (storages.ContainsKey(key)) storages[key] = storage;
            else storages.Add(key, storage);
        }

        public T GetStorage<T>() where T : Storage
        {
            if (!IsValidCondition()) return default(T);
            if (!storages.ContainsKey(typeof(T).Name)) return default(T);

            return storages[typeof(T).Name] as T;
        }

        private bool IsValidCondition()
        {
            if (!this.IsOpened) return false;
            if (storages == null) return false;

            return true;
        }

        public void Close()
        {
            if (storages == null)
                storages = new Dictionary<string, Storage>();
            else
                storages.Clear();
        }
    }

    /// <summary>
    /// 새로운 Storage는 여기로 추가합니다.
    /// </summary>
    public class Storage { }
    
    public class CardStorage : Storage
    {
        private Dictionary<string, List<string>> frames;
        private Dictionary<string, string> portraits;
        private Dictionary<string, string> backBoards;
        private Dictionary<string, string> backgrounds;

        public CardStorage()
        {
            this.InitPortraits();
            this.InitBackBoards();
            this.InitBackgrounds();
            this.InitFrames();
        }

        private void InitPortraits()
        {
            this.portraits = new Dictionary<string, string>();

            DirectoryInfo portraitsDirInfo =
                new DirectoryInfo(AssetPathController.PATH_FOLDER_ASSET_PORTRAITS.ToString());

            foreach (FileInfo fileInfo in portraitsDirInfo.GetFiles())
            {
                string key = Path.GetFileNameWithoutExtension(fileInfo.Name);
                string path = fileInfo.FullName;

                this.portraits.Add(key, path);
            }
        }

        private void InitBackBoards()
        {
            this.backBoards = new Dictionary<string, string>();

            DirectoryInfo backboardsDirInfo =
                new DirectoryInfo(AssetPathController.PATH_FOLDER_ASSET_BACKBOARDS.ToString());

            foreach (FileInfo fileInfo in backboardsDirInfo.GetFiles())
            {
                string key = Path.GetFileNameWithoutExtension(fileInfo.Name);
                string path = fileInfo.FullName;

                this.backBoards.Add(key, path);
            }
        }

        private void InitBackgrounds()
        {
            this.backgrounds = new Dictionary<string, string>();

            DirectoryInfo backgroundsDirInfo =
                new DirectoryInfo(AssetPathController.PATH_FOLDER_ASSET_BACKGROUNDS.ToString());

            foreach (FileInfo fileInfo in backgroundsDirInfo.GetFiles())
            {
                string key = Path.GetFileNameWithoutExtension(fileInfo.Name);
                string path = fileInfo.FullName;

                this.backgrounds.Add(key, path);
            }
        }

        private void InitFrames()
        {
            this.frames = new Dictionary<string, List<string>>();

            DirectoryInfo framesDirInfo =
                new DirectoryInfo(AssetPathController.PATH_FOLDER_ASSET_FRAMES_PARTS.ToString());

            foreach (DirectoryInfo subDirInfo in framesDirInfo.GetDirectories())
            {
                string subFolerName = subDirInfo.Name;

                foreach (FileInfo fileInfo in subDirInfo.GetFiles())
                {
                    if (!this.frames.ContainsKey(subFolerName))
                        this.frames[subFolerName] = new List<string>();

                    this.frames[subFolerName].Add(fileInfo.FullName);
                }
            }
        }

        public string GetPortraitPath(int cardId, int size)
        {
            string imageName;

            if (size == 0)
            {
                imageName = string.Format("{0}", cardId);
            }
            else
            {
                imageName = string.Format("{0}-{1}", cardId, size);
            }

            return this.portraits[imageName];
        }

        public List<string> GetFrames(string key)
        {
            return this.frames[key];
        }

        public string GetFrame(int partsId, int cardId, int size)
        {
            string imageName = string.Format("{0}-{1}.{2}", cardId, size, "png");
            //Debug.Log("ImageName : " + imageName);
            //Debug.Log("PartsId : " + partsId);
            return this.frames[partsId.ToString()].Find(x => x.Contains(imageName));
        }


        public string GetBackground(string key, string size)
        {
            string imageName = string.Format("{0}-{1}.{2}", key, size, "png");
            return this.frames[key].Find(x => x.Contains(imageName));
        }

        public string GetBackBoards(string key)
        {
            return this.backBoards[key];
        }
    }

    public class TitleStorage : Storage
    {
        private Dictionary<string, string> backgrounds;

        public TitleStorage()
        {
            this.backgrounds = new Dictionary<string, string>();

            DirectoryInfo dirInfo = new DirectoryInfo(AssetPathController.PATH_FOLDER_TITLE_IMAGE.ToString());
            FileInfo[] fileInfo = dirInfo.GetFiles();
            foreach (var info in fileInfo)
            {
                this.backgrounds.Add(info.Name, info.FullName);
            }
        }

        public int BackgroundCount()
        {
            return this.backgrounds.Count;
        }

        public List<string> GetBackgrounds()
        {
            List<string> filePaths = new List<string>();
            foreach (var pair in backgrounds)
            {
                filePaths.Add(pair.Value);
            }
            return filePaths;
        }
    }

    public class MailBoxStorage : Storage
    {
        public int UnreadMailBoxCount = 0;


        public int LastMailBoxCount
        {
            get
            {
                return PlayerPrefs.GetInt("LastMailBoxCount", 0);
            }
            set
            {
                PlayerPrefs.SetInt("LastMailBoxCount", value);
            }
        }

        public DateTime MessageADViewDate
        {
            get { return DateTime.ParseExact(PlayerPrefs.GetString("MessageADViewDate", "197001010000"), "yyyyMMddhhmm", null); }
            set { PlayerPrefs.SetString("MessageADViewDate", value.ToString("yyyyMMddhhmm")); }
        }
    }

    public class StageStorage : Storage 
    {
        public bool IsADMoveCount = false;

        public int ADMoveCount = 0;

        public string GetClearIconName(Artistar.Puzzle.Core.ClearType type)
        {
            if ((int)type == 0)
            {
                return String.Empty;
            }
            string iconName = ((int)type).ToString();
            return iconName;
        }
    }

    public class ADStorage : Storage
    {
        public bool IsADEnable = false;

        public bool IsEnable(ADType type)
        {
            bool isEnable = false;

            if (SBDataSheet.Instance.Advertisement == null)
                return false;

            switch(type)
            {
                case ADType.Shop:
                    isEnable = (GameStorage.PlayerStorage.GetADinfoCounting((int)ADType.Shop).daily < SBDataSheet.Instance.Advertisement[(int)ADType.Shop].DayValue) && IsADEnable;
                    break;

                case ADType.Message:
                    isEnable = (GameStorage.PlayerStorage.GetADinfoCounting((int)ADType.Message).daily < SBDataSheet.Instance.Advertisement[(int)ADType.Message].DayValue) && IsADEnable;
                    break;

                case ADType.Move:
                    isEnable = (GameStorage.PlayerStorage.GetADinfoCounting((int)ADType.Move).daily < SBDataSheet.Instance.Advertisement[(int)ADType.Move].DayValue) &&
                                    (GameStorage.PlayerStorage.MoveTicket < 1) && IsADEnable;
                    break;

                case ADType.SonGacha:
                    isEnable = (GameStorage.PlayerStorage.GetADinfoCounting((int)ADType.SonGacha).daily < SBDataSheet.Instance.Advertisement[(int)ADType.SonGacha].DayValue) && IsADEnable;
                    break;
            }

            return isEnable;
        }
    }

    public class EventStackStorage : Storage
    {
        private List<EventInfo> eventList;

        public EventStackStorage()
        {
            this.eventList = new List<EventInfo>();
        }

        // public void ResetStageClearEventInfo()
        // {
        //     if(this.eventList == null) return;
        //     this.eventList.RemoveAll(x => x.GetType() == typeof(StageClearEventInfo));
        // }

        public void AddEvent(EventInfo eventInfo)
        {
            this.eventList.Add(eventInfo);
        }
        
        public void RemoveEvent(EventInfo eventInfo)
        {
            this.eventList.Remove(eventInfo);
        }

        public void RemoveEvent(List<EventInfo> eventInfos)
        {
            for (int i = 0; i < eventInfos.Count; i++)
            {
                this.eventList.Remove(eventInfos[i]);
            }
        }

        public void ClearAllPassInfoEvents()
        {
            this.eventList.RemoveAll(x => x.GetType() == typeof(PassStateChangeEventInfo));
        }

        public EventInfo GetEvent(EventType eventType)
        {
            switch (eventType)
            {
                case EventType.StageClear:
                    return this.eventList.Find(x => x.GetType() == typeof(StageClearEventInfo));
                case EventType.StageModeChange:
                    return this.eventList.Find(x => x.GetType() == typeof(OpenNewStageModeEventInfo));
                case EventType.PassChange:
                    return this.eventList.Find(x => x.GetType() == typeof(PassStateChangeEventInfo));
                case EventType.OpenPopupStore:
                    return this.eventList.Find(x => x.GetType() == typeof(OpenPopupStoreEventInfo));
            }

            return null;
        }

        public List<EventInfo> GetEvents(EventType eventType)
        {
            switch (eventType)
            {
                case EventType.StageClear:
                    return this.eventList.FindAll(x => x.GetType() == typeof(StageClearEventInfo));
                case EventType.StageModeChange:
                    return this.eventList.FindAll(x => x.GetType() == typeof(OpenNewStageModeEventInfo));
                case EventType.PassChange:
                    return this.eventList.FindAll(x => x.GetType() == typeof(PassStateChangeEventInfo));
                case EventType.OpenPopupStore:
                    return this.eventList.FindAll(x => x.GetType() == typeof(OpenPopupStoreEventInfo));
            }

            return null;
        }

        public enum EventType
        {
            StageClear,
            StageModeChange,
            PassChange,
            OpenPopupStore,
        }

        public class OpenPopupStoreEventInfo : EventInfo
        {
            public DateTime endAt;
            public int popupStoreCode;
            public int exposurePos;
            public int popUpStoreTypeCnt;   //2순위 정렬을 위함
            
            public OpenPopupStoreEventInfo(int popupStoreCode, DateTime endAt, int exposurePos, int popUpStoreTypeCnt)
            {
                this.popupStoreCode = popupStoreCode;
                this.endAt = endAt;
                this.exposurePos = exposurePos;
                this.popUpStoreTypeCnt = popUpStoreTypeCnt;
            }
        }

        public class StageClearEventInfo : EventInfo
        {
            public int stageNum;
            public StageMode stageMode;

            public StageClearEventInfo(int stageNum, StageMode stageMode)
            {
                this.stageNum = stageNum;
                this.stageMode = stageMode;
            }
        }

        public class OpenNewStageModeEventInfo : EventInfo
        {
            public StageMode newStageMode;

            public OpenNewStageModeEventInfo(StageMode stageMode)
            {
                this.newStageMode = stageMode;
            }
        }

        public class PassStateChangeEventInfo : EventInfo
        {
            public PassDto prevPassDto;     //이전 패스 정보
            public PassDto nextPassDto;     //새롭게 변한 패스 정보

            public int amount;
            
            public PassStateChangeEventInfo(PassDto newPassDto)
            {
                PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                this.prevPassDto = playerStorage.PlayerSubDto.pass;
                this.nextPassDto = newPassDto;
                
                if (this.prevPassDto.bonus == 0)
                {
                    amount = 1;
                }
                else
                {
                    if (this.nextPassDto.bonus - this.prevPassDto.bonus > 0)
                    {
                        amount = 1;
                    }
                    else amount = 0;
                }
            }
        }
        
        public class EventInfo { }
    }
    
    public class PlayerStorage : Storage
    {
        private SonPlayerDto playerDto;
        public SonPlayerDto PlayerDto => this.playerDto;

        private SonPlayerSubDto playerSubDto;
        public SonPlayerSubDto PlayerSubDto => this.playerSubDto;
        
        //리듬 즐겨찾기
        public List<long> rhythmFavorite => this.playerSubDto.rhythmFavorite.ToList();

        public List<FrameItem> myFrame = new List<FrameItem>();
        
        // 플레이어가 가지고 있는 아이템 정보.
        public Dictionary<int, ItemDto> PlayerItem;
        // 내가 들고있는 프로필 정보.
        public Dictionary<int, ProfileSon> MyProfileData = new Dictionary<int, ProfileSon>();
        public Dictionary<int, IDCardInfoSon> MyIdCardData = new Dictionary<int, IDCardInfoSon>();

        public class FrameItem
        {
            public ItemDto Raw { get; private set; }
            
            public CardFramePartsSon FrameData { get; private set; }
            
            public DateTime UpdatedAtDateTime
            {
                get
                {
                    var acquiredAt = SBTime.Instance.dtoTimeToServerTime(this.Raw.updatedAt);
                    return acquiredAt;
                }
            }
            
            public FrameItem(ItemDto frame)
            {
                this.Raw = frame;

                this.FrameData = SBDataSheet.Instance.CardFramePartsSon[frame.connectCode];
            }
        }
        
        // 내 프로필 정보에 획득한 프로필을 추가한다.
        public void AddMyProfile(int code)
        {
            if (!this.MyProfileData.ContainsKey(code))
            {
                this.MyProfileData.Add(code, SBDataSheet.Instance.ProfileSon[code]);
            }
        }

        // 내 프로필 정보에 해당 프로필이 있는지 확인한다.
        public bool CheckMyProfile(int code)
        {
            if (this.MyProfileData.ContainsKey(code))
            {
                return true;
            }

            return false;
        }

        public void AddMyIdCard(int code)
        {
            if (!this.MyIdCardData.ContainsKey(code))
            {
                this.MyIdCardData.Add(code, SBDataSheet.Instance.IDCardInfoSon[code]);
            }
        }

        // 내 명함 정보에 해당 명함이 있는지 확인한다.
        public bool CheckMyIdCard(int code)
        {
            if (this.MyIdCardData.ContainsKey(code))
            {
                return true;
            }

            return false;
        }
        
        public void AddMyFrame()
        {
            this.myFrame.Clear();
            foreach (var data in GameStorage.PlayerStorage.PlayerItem)
            {
                if (data.Value.type == 14 && data.Value.value != 0)
                {
                    FrameItem newCard = new FrameItem(data.Value);
                    this.myFrame.Add(newCard);
                }
            }
        }
        
        public bool IsRedDot
        {
            get
            {
                return DotController.IsFrameNew();
            }
        }
        
        public int GetFrameCount(int frameCode)
        {
            return (int)this.myFrame.Find(x => x.Raw.code == frameCode).Raw.value;
        }
        
        public void FrameListSorting(ref List<FrameItem> frameList, FrameSortType sortType, OrderType orderType)
        {
            switch(sortType)
            {
                case FrameSortType.Acquired:
                    this.OnSortAcquired(ref frameList, orderType);
                    break;
                case FrameSortType.Word:
                    this.OnSortWord(ref frameList, orderType);
                    break;
                case FrameSortType.Count:
                    this.OnSortCount(ref frameList, orderType);
                    break;
            }
        }
        public void OnSortAcquired(ref List<FrameItem> cardList, OrderType orderType)
        {
            if (orderType == OrderType.Asc)
            {
                cardList.Sort((l, r) =>
                {
                    return DateTime.Compare(l.UpdatedAtDateTime, r.UpdatedAtDateTime);
                });
            }
            else
            {
                cardList.Sort((l, r) =>
                {
                    return DateTime.Compare(r.UpdatedAtDateTime, l.UpdatedAtDateTime);
                });
            }
        }
        public void OnSortWord(ref List<FrameItem> cardList, OrderType orderType)
        {
            if (orderType == OrderType.Asc)
            {
                cardList.Sort((l, r) =>
                {
                    return String.CompareOrdinal(LocaleController.GetLocale(l.FrameData.GetCardFrameLocaleByNameLocale()), LocaleController.GetLocale(r.FrameData.GetCardFrameLocaleByNameLocale()));
                });
            }
            else
            {
                cardList.Sort((l, r) =>
                {
                    return String.CompareOrdinal(LocaleController.GetLocale(r.FrameData.GetCardFrameLocaleByNameLocale()), LocaleController.GetLocale(l.FrameData.GetCardFrameLocaleByNameLocale()));
                });
            }
        }
        
        public void OnSortCount(ref List<FrameItem> cardList, OrderType orderType)
        {
            if (orderType == OrderType.Asc)
            {
                cardList.Sort((l, r) =>
                {
                    return (l.Raw.value < r.Raw.value) ? 1 : (l.Raw.value > r.Raw.value) ? -1 : DateTime.Compare(l.UpdatedAtDateTime, r.UpdatedAtDateTime);
                });
            }
            else
            {
                cardList.Sort((l, r) =>
                {
                    return (l.Raw.value > r.Raw.value) ? 1 : (l.Raw.value < r.Raw.value) ? -1 : DateTime.Compare(r.UpdatedAtDateTime, l.UpdatedAtDateTime);
                });
            }
        }
        
        
        // 추후에 PlayerDto에서 받아오도록 변경
        private IDCardInfoSon _idCard;
        public IDCardInfoSon idCard
        {
            get
            {
                return _idCard;
            }
        }

        private ItemDto gold;
        private ItemDto diamond;
        private ItemDto heart;
        private ItemDto clover;
        private ItemDto rhythmTicket;
        private ItemDto mileage;

        private ItemDto eventTicket;            //이벤트 뽑기 티켓
        private ItemDto normalTicket;           //일반 뽑기 티켓
        private ItemDto decoTicket;             //꾸미기 티켓

        private ItemDto slotItem1;
        private ItemDto slotItem2;
        private ItemDto slotItem3;

        private ItemDto moveTicket;             // 이동 횟수 티켓

        private ItemDto infiniteModeTicket;
        
        private ItemDto subscriptionGachaTicket;             //꾸미기 티켓

        private ItemDto star; // 별. (퍼즐 게임 클리어 수집 재화)
        
        private ItemDto frame; // 프레임

        private Dictionary<int, CountingDto> cardGacha;
        private Dictionary<int, CountingDto> diaStore;
        private Dictionary<int, CountingDto> goldStore;
        private Dictionary<int, CountingDto> mileageStore;
        private Dictionary<int, CountingDto> recommendStore;
        private Dictionary<int, CountingDto> stagePurchase;     //스테이지 관련 구매
        private Dictionary<int, CountingDto> passInfo;          //패스 관련 구매
        private Dictionary<int, CountingDto> adInfo;          //광고 관련 정보.
        private Dictionary<int, CountingDto> popupStore;        //팝업 상점 정보
        private Dictionary<int, CountingDto> puzzleStarCollectInfo;          //퍼즐 스타 관련 구매.


        private DateTime mileageInfoSetTime;

        public long changeGoldCount;

        public DateTime MileageInfoSetTime
        {
            get
            {
                return this.mileageInfoSetTime;
            }
        }

        private DateTime adInfoSetTime;

        public DateTime ADInfoSetTime
        {
            get
            {
                return this.adInfoSetTime;
            }
        }

        private DateTime subscriptSetTime;

        public DateTime SubscriptSetTime
        {
            get
            {
                return this.subscriptSetTime;
            }
        }

        public long Gold
        {
            get
            {
                if (this.gold != null)
                {
                    return this.gold.value;
                }
                return 0;
            }
            set
            {
                this.gold.value = value;
                
            }
        }
        public void onGoldChanged(long value)
        {
            changeGoldCount = value;
        }

        public long Diamond
        {
            get
            {
                if (this.diamond != null)
                {
                    return this.diamond.value;
                }
                return 0;
            }
            set
            {
                this.diamond.value = value;
            }
        }

        public long Heart
        {
            get
            {
                if (this.heart != null)
                {
                    return this.heart.value;
                }
                return 0;
            }
            set
            {
                this.heart.value = value;
                Debug.Log(string.Format("<color=red>하트 변경 {0}개</color>", value));
            }
        }

        public long Clover
        {
            get
            {
                if (this.clover != null)
                {
                    return this.clover.value;
                }
                SBDebug.LogWarning("CloverDto 값을 찾을 수 없음!");
                return 0;
            }
            set
            {
                this.clover.value = value;
                SBDebug.Log(string.Format("<color=green>클로버 변경 {0}개</color>", value));
            }
        }


        public long RhythmTicket
        {
            get
            {
                if (this.rhythmTicket != null)
                {
                    return this.rhythmTicket.value;
                }
                SBDebug.LogWarning("RhythmTicketDto 값을 찾을 수 없음!");
                return 0;
            }
            set
            {
                this.rhythmTicket.value = value;
                SBDebug.Log(string.Format("<color=green>리듬티켓 변경 {0}개</color>", value));
            }
        }

        public ItemDto HeartDto => this.heart;
        public ItemDto CloverDto => this.clover;

        public ItemDto RhythmTicketDto => this.rhythmTicket;

        public long Mileage => (this.mileage != null) ? this.mileage.value : 0;

        public StageDto[] StageInfo => this.playerDto.stages;
        
        public Int32 EquipedProfile => this.playerDto.profile;
        public Int32[] Profiles => this.playerSubDto.items.ToList().FindAll(x => x.type == (int)ItemDataItemType.Profile).Select(x => x.code).ToArray();
        
        public string Locale => this.PlayerDto.locale;

     //   public SonCardDto[] DelegateCards => this.playerSubDto.delegateSonCards;
       // public UInt32 DelegatePhoto => this.playerDto.delegatePhoto;
        public UInt32 CollectCard => this.playerDto.collectCount;

        public ItemDto[] ActiveItems => this.playerSubDto.items.ToList().FindAll(x => x.type == (int)ItemDataItemType.ActiveItem).ToArray();//this.playerDto.activeItems;

        // 구독 정보.
        public SubscriptionDto Subscription => this.playerSubDto.subscription;


        public int StageClearGoldCount = 0;
        public int StageClearHeartCount = 0;
        public bool StageClearGetStar = false;

        public int EventTicket
        {
            get
            {
                if (this.eventTicket != null)
                {
                    return (int)this.eventTicket.value;
                }
                //Debug.LogWarning("Event Ticket 정보가 없습니다.");
                return 0;
            }
        }

        public int NormalTicket
        {
            get
            {
                if (this.normalTicket != null)
                {
                    return (int)this.normalTicket.value;
                }
                //Debug.LogWarning("Normal Ticket 정보가 없습니다.");
                return 0;
            }
        }
        
        public int DecoTicket
        {
            get
            {
                if (this.decoTicket != null)
                {
                    return (int)this.decoTicket.value;
                }
                //Debug.LogWarning("Deco Ticket 정보가 없습니다.");
                return 0;
            }
        }

        public int SlotItem1
        {
            get
            {
                return this.slotItem1 != null ? (int)this.slotItem1.value : 0;
            }
        }

        public int SlotItem2
        {
            get
            {
                return this.slotItem2 != null ? (int)this.slotItem2.value : 0;
            }
        }
        
        public int SlotItem3
        {
            get
            {
                return this.slotItem3 != null ? (int)this.slotItem3.value : 0;
            }
        }

        public int MoveTicket
        {
            get
            {
                if (this.moveTicket != null)
                {
                    return (int)this.moveTicket.value;
                }
                //Debug.LogWarning("Move Ticket 정보가 없습니다.");
                return 0;
            }
        }

        public int InfiniteModeTicket
        {
            get
            {
                return this.infiniteModeTicket != null ? (int)this.infiniteModeTicket.value : 0;
            }
            set
            {
                this.infiniteModeTicket.value = value;
            }
        }

        public int SubscriptionGachaTicket
        {
            get
            {
                if (this.subscriptionGachaTicket != null)
                {
                    return (int)this.subscriptionGachaTicket.value;
                }

                return 0;
            }
        }


        public int Star
        {
            get
            {
                if (this.star != null)
                {
                    return (int)this.star.value;
                }
                return 0;
            }
        }

        public void InitDataSetTime(string time)
        {
            this.mileageInfoSetTime = SBTime.Instance.dtoTimeToServerTime(time);
            this.adInfoSetTime = SBTime.Instance.dtoTimeToServerTime(time);
            this.subscriptSetTime = SBTime.Instance.dtoTimeToServerTime(time);
        }

        public CountingDto GetCardGachaCounting(int code)
        {
            if (!this.cardGacha.ContainsKey(code))
            {
                CountingDto dto = new CountingDto("CardGachaSon", code, 0, 0, 0);

                this.cardGacha.Add(code, dto);
            }

            return this.cardGacha[code];
        }

        public CountingDto GetDiaStoreCounting(int code)
        {
            if (!this.diaStore.ContainsKey(code))
            {
                CountingDto dto = new CountingDto("DiaStore", code, 0, 0, 0);

                this.diaStore.Add(code, dto);
            }

            return this.diaStore[code];
        }

        public CountingDto GetGoldStoreCounting(int code)
        {
            if (!this.goldStore.ContainsKey(code))
            {
                CountingDto dto = new CountingDto("GoldStore", code, 0, 0, 0);

                this.goldStore.Add(code, dto);
            }

            return this.goldStore[code];
        }

        public CountingDto GetStagePurchaseCounting(int code)
        {
            if (!this.stagePurchase.ContainsKey(code))
            {
                CountingDto dto = new CountingDto("StagePurchase", code, 0, 0, 0);
                
                this.stagePurchase.Add(code, dto);
            }

            return this.stagePurchase[code];
        }

        public CountingDto GetMileageStoreCounting(int code)
        {
            if (!this.mileageStore.ContainsKey(code))
            {
                CountingDto dto = new CountingDto("MileageStore", code, 0, 0, 0);

                this.mileageStore.Add(code, dto);
            }

            // 날짜변경에 따른 초기화.
            if (this.mileageInfoSetTime.Month != SBTime.Instance.ServerTime.Month)
            {
                foreach(CountingDto dto in mileageStore.Values)
                {
                    dto.inResetCycle = 0;
                }

                this.mileageInfoSetTime = SBTime.Instance.ServerTime;

            }

            return this.mileageStore[code];
        }

        public CountingDto GetRecommendStoreCounting(int code)
        {
            if (!this.recommendStore.ContainsKey(code))
            {
                CountingDto dto = new CountingDto("RecommendStore", code, 0, 0, 0);

                this.recommendStore.Add(code, dto);
            }

            return this.recommendStore[code];
        }

        public CountingDto GetPopupStoreCounting(int code)
        {
            if (!this.popupStore.ContainsKey(code))
            {
                CountingDto dto = new CountingDto("PopUpStore", code, 0, 0, 0);
                
                this.popupStore.Add(code, dto);
            }

            return this.popupStore[code];
        }

        public CountingDto GetPassInfoStoreCounting(int code)
        {
            if (!this.passInfo.ContainsKey(code))
            {
                CountingDto dto = new CountingDto("PassInfo", code, 0, 0, 0);
                
                this.passInfo.Add(code, dto);
            }

            return this.passInfo[code];
        }

        public CountingDto GetADinfoCounting(int code)
        {
            if (!this.adInfo.ContainsKey(code))
            {
                CountingDto dto = new CountingDto("Advertisement", code, 0, 0, 0);

                this.adInfo.Add(code, dto);
            }

            // 날짜변경에 따른 초기화.
            if(adInfoSetTime.Day != SBTime.Instance.ServerTime.Day)
            {
                foreach (CountingDto dto in adInfo.Values)
                {
                    dto.daily = 0;
                }

                this.adInfoSetTime = SBTime.Instance.ServerTime;
            }

            return this.adInfo[code];
        }

        public CountingDto GetPuzzleStatCollectRewardCounting(int code)
        {
            if (!this.puzzleStarCollectInfo.ContainsKey(code))
            {
                CountingDto dto = new CountingDto("PuzzleStarCollectRewardInfo", code, 0, 0, 0);

                this.puzzleStarCollectInfo.Add(code, dto);
            }

            return this.puzzleStarCollectInfo[code];
        }


        public bool IsReNewSubscript
        {
            get
            {
                bool isRenew = this.subscriptSetTime.Day != SBTime.Instance.ServerTime.Day;
                return isRenew;
            }
        }

        public void ResetReNewSubscript()
        {
            this.subscriptSetTime = SBTime.Instance.ServerTime;
        }

        public PlayerStorage(SonPlayerDto playerDto, SonPlayerSubDto playerSubDto)
        {
            this.playerDto = playerDto;
            this.playerSubDto = playerSubDto;

            if (this.playerSubDto.items == null)
                this.playerSubDto.items = new ItemDto[0];

            this.PlayerItem = new Dictionary<int, ItemDto>();

            foreach(var data in this.playerSubDto.items)
            {
                this.PlayerItem.Add(data.code, data);

                switch((ItemDataItemType)data.type)
                {
                    case ItemDataItemType.ProfileSon:
                        this.AddMyProfile(data.connectCode);
                        break;
                    case ItemDataItemType.IdCard:
                        this.AddMyIdCard(data.connectCode);
                        break;
                    case ItemDataItemType.SpecialMagazinePicture:
                        GameStorage.MagazineStorage.SetSpecialMagazinePictureMessage(data.connectCode, data.message);
                        break;
                }

            }

            if (this.playerSubDto.sonThemeRewards != null)
            {
                GameStorage.ThemeStorage.SetThemeRewardList(this.playerSubDto.sonThemeRewards);
            }

            this._idCard = new IDCardInfoSon();
            this.UpdatePlayerResource(this.playerSubDto.items.ToList().FindAll(x => x.type == (int)ItemDataItemType.UsableItem).ToArray());//(this.playerDto.usableItems);
            this.UpdateActiveItemInfo(this.playerSubDto.items.ToList().FindAll(x => x.type == (int)ItemDataItemType.ActiveItem).ToArray());//(this.playerDto.activeItems);
            this.LoadCountings(this.playerSubDto.countings);
            
            //프로필 기본세팅을 튜토리얼에서 선택한 기본 프로필로 세팅
            
        }

        /*public void UpdatePlayerInfo(Action callback = null)
        {
            GamePlayer.GetPlayerInfo((response) =>
            {
                if ((ResponseCode)response.code == ResponseCode.OK)
                {
                    this.playerDto = response.data;
                    this.UpdatePlayerResource(response.data.usableItems);
                    this.UpdateActiveItemInfo(response.data.activeItems);
                    
                    this.BroadCastConsumeEvent(PaymentItem.None);
                    
                    callback?.Invoke();
                }
            });
        }*/

        public void UpdateDailyEventInfo(int dailyEventID, CodeValueDto[] codeValueDto)
        {
            var targetDailyEvent = this.PlayerSubDto.dailyEvents.ToList().Find(x => x.code == dailyEventID);
            if(targetDailyEvent != null) targetDailyEvent.todayReceivedItems = codeValueDto;
        }

        public void UpdatePlayerStageInfo(StageDto stageDto)
        {
            if (this.PlayerDto.stages != null)
            {
                var targetStageIndex = this.PlayerDto.stages.ToList().FindIndex(x => x.mode == stageDto.mode);
                if (targetStageIndex != -1)
                {
                    SBDebug.Log(
                        string.Format(
                            "<color=orange>UpdatePlayerStageInfo...New Mode : {0}, New Level : {1}</color>", 
                            stageDto.mode, 
                            stageDto.level
                        )
                    );
                    this.PlayerDto.stages[targetStageIndex] = stageDto;
                }
            }
            
            Debug.Log("Update Mission Info");
         /*   this.playerDto.collectCount = playerDto.collectCount;
            this.playerDto.delegateCards = playerDto.delegateCards;
            this.playerDto.usableItems = playerDto.usableItems;*/ //위험.
        }

        public StageDto GetStageDto(StageMode stageMode)
        {
            return this.PlayerDto.stages.ToList().Find(x => x.mode == stageMode);
        }
        
        public void UpdatePlayerPassInfo(PassDto passDto)
        {
            this.PlayerSubDto.pass = passDto;
            
            EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();
            eventStorage.UpdatePassEventData(passDto);
        }

        public void UpdateUsableItems(ItemDto[] items)
        {
            this.UpdatePlayerResource(items);
        }
        public void UpdateActiveItems(ItemDto[] items)
        {
            this.UpdateActiveItemInfo(items);
        }

        public void AddProfile(int profileCode)
        {
            var profileList = this.playerSubDto.items.ToList();// this.playerDto.profiles.ToList();
            
            ItemDto newItem = new ItemDto(profileCode, (int)ItemDataItemType.ProfileSon, SBDataSheet.Instance.ItemProduction[profileCode].ConnectCode, 1, String.Empty);

            profileList.Add(newItem);

            this.AddMyProfile(profileCode);

         //   this.playerDto.profiles = profileList.ToArray();
        }
        public void AddIdCard(int idCardCode)
        {
            var profileList = this.playerSubDto.items.ToList();// this.playerDto.profiles.ToList();
            
            ItemDto newItem = new ItemDto(idCardCode, (int)ItemDataItemType.IdCard, SBDataSheet.Instance.ItemProduction[idCardCode].ConnectCode, 1, String.Empty);

            profileList.Add(newItem);

            this.AddMyProfile(idCardCode);

            //   this.playerDto.profiles = profileList.ToArray();
        }

        private const int UnlimitedHeart = 1;
        
        //하트 무제한 아이템 목록 가져오기
        public ItemDto GetHeartUnlimitedItems()
        {
            if (this.playerDto == null) return null;
            
            var query =
                from itemDto in this.ActiveItems
                where (SBDataSheet.Instance.ActiveItemInfo[itemDto.connectCode].InfiniteTargetType == (int)PaymentItem.Heart) 
                      && SBTime.Instance.dtoTimeToServerTime(itemDto.endedAt) >= SBTime.Instance.ServerTime
                select itemDto;
            
            if(query != null && query.ToList().Count > 0)
                return query.ToList().First();
            return null;
        }

        public ActiveItemInfo GetActiveItemInfo(PaymentItem item)
        {
            ActiveItemInfo data = null;
            foreach (ActiveItemInfo info in SBDataSheet.Instance.ActiveItemInfo.Values)
            {
                if (info.InfiniteTargetType == (int)item)
                {
                    data = info;
                    break;
                }
            }

            return data;
        }



            public bool IsUnlimitedState(PaymentItem item)
        {
            ActiveItemInfo data = null;
            foreach (ActiveItemInfo info in SBDataSheet.Instance.ActiveItemInfo.Values)
            {
                if(info.InfiniteTargetType == (int)item)
                {
                    data = info;
                }
            }

            if (data != null && this.ActiveItems != null)
            {
                if (Array.Exists(this.ActiveItems, x => x.connectCode == data.Code))
                {
                    return SBTime.Instance.dtoTimeToServerTime(Array.Find(this.ActiveItems, x => x.connectCode == data.Code).endedAt) > SBTime.Instance.ServerTime;
                }
            }

            return false;
        }

        public DateTime GetUnlimitedDateTime(PaymentItem item)
        {
            ActiveItemInfo data = null;
            foreach (ActiveItemInfo info in SBDataSheet.Instance.ActiveItemInfo.Values)
            {
                if (info.InfiniteTargetType == (int)item)
                {
                    data = info;
                }
            }

            if (data != null && this.ActiveItems != null)
            {
                if (Array.Exists(this.ActiveItems, x => x.connectCode == data.Code))
                {
                    return SBTime.Instance.dtoTimeToServerTime(Array.Find(this.ActiveItems, x => x.connectCode == data.Code).endedAt);
                }
            }

            return DateTime.MinValue;
        }


        public string PlayerUID
        {
            get
            {
                if (this.playerDto == null) return String.Empty;
                return this.playerDto.uid.ToString();
            }
        }

        public string PlayerName
        {
            get
            {
                if (this.playerDto == null) return string.Empty;
                return this.playerDto.name;
            }
        }

        private void ConsumeGold(int amount, Action<bool> callback)
        {
            this.gold.value -= amount;
            this.BroadCastConsumeEvent(PaymentItem.Gold);
            callback?.Invoke(true);
        }

        private void ConsumeHeart(int amount, Action<bool> callback)
        {
            this.heart.value -= amount;
            this.BroadCastConsumeEvent(PaymentItem.Heart);
            callback?.Invoke(true);
        }

        private void ConsumeDiamond(int amount, Action<bool> callback)
        {
            this.diamond.value -= amount;
            this.BroadCastConsumeEvent(PaymentItem.FreeDiamond);
            
            callback?.Invoke(true);
        }
        private void ConsumeMileage(int amount, Action<bool> callback)
        {
            this.mileage.value -= amount;
            
            this.BroadCastConsumeEvent(PaymentItem.Mileage);
            callback?.Invoke(true);
        }

        private void ConsumeNormalTicket(int amount, Action<bool> callback)
        {
            this.normalTicket.value -= amount;
            
            this.BroadCastConsumeEvent(PaymentItem.NormalTicket);
            callback?.Invoke(true);
        }

        private void ConsumeEventTicket(int amount, Action<bool> callback)
        {
            this.eventTicket.value -= amount;
            
            this.BroadCastConsumeEvent(PaymentItem.EventTicket);
            callback?.Invoke(true);
        }

        private void ConsumeDecoTicket(int amount, Action<bool> callback)
        {
            this.decoTicket.value -= amount;
            
            this.BroadCastConsumeEvent(PaymentItem.DecoTicket);
            callback?.Invoke(true);
        }

        private void ConsumeSlotItem1(int amount, Action<bool> callback)
        {
            this.slotItem1.value -= amount;

            this.BroadCastConsumeEvent(PaymentItem.SlotItem1);
            callback?.Invoke(true);
        }

        private void ConsumeSlotItem2(int amount, Action<bool> callback)
        {
            this.slotItem2.value -= amount;

            this.BroadCastConsumeEvent(PaymentItem.SlotItem2);
            callback?.Invoke(true);
        }

        private void ConsumeSlotItem3(int amount, Action<bool> callback)
        {
            this.slotItem3.value -= amount;

            this.BroadCastConsumeEvent(PaymentItem.SlotItem3);
            callback?.Invoke(true);
        }

        private void ConsumeMoveTicket(int amount, Action<bool> callback)
        {
            this.moveTicket.value -= amount;

            callback?.Invoke(true);
        }


        private void ConsumeSubscriptionGachaTicket(int amount, Action<bool> callback)
        {
            this.subscriptionGachaTicket.value -= amount;

        //    this.BroadCastConsumeEvent(PaymentItem.SubscriptionGachaTicket);
            callback?.Invoke(true);
        }

        private void ConsumeInfiniteModeTicket(int amount, Action<bool> callback)
        {
            this.infiniteModeTicket.value -= amount;
            
            callback?.Invoke(true);
        }

        private void ConsumeStar(int amount, Action<bool> callback)
        {
            this.star.value -= amount;

            callback?.Invoke(true);
        }


        private void BroadCastConsumeEvent(PaymentItem itemType)
        {
            BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.ConsumeItem", (int)itemType);
        }

        public void ConsumeGoods(PaymentItem type, int amount, Action<bool> callback = null)
        {
            switch (type)
            {
                case PaymentItem.Gold:
                    ConsumeGold(amount, callback);
                    break;

                case PaymentItem.FreeDiamond:
                    ConsumeDiamond(amount, callback);
                    break;

                case PaymentItem.Mileage:
                    ConsumeMileage(amount, callback);
                    break;

                case PaymentItem.Heart:
                    ConsumeHeart(amount, callback);
                    break;

                case PaymentItem.NormalTicket:
                    ConsumeNormalTicket(amount, callback);
                    break;

                case PaymentItem.EventTicket:
                    ConsumeEventTicket(amount, callback);
                    break;

                case PaymentItem.DecoTicket:
                    ConsumeDecoTicket(amount, callback);
                    break;

                case PaymentItem.SlotItem1:
                    ConsumeSlotItem1(amount, callback);
                    break;

                case PaymentItem.SlotItem2:
                    ConsumeSlotItem2(amount, callback);
                    break;

                case PaymentItem.SlotItem3:
                    ConsumeSlotItem3(amount, callback);
                    break;

                case PaymentItem.MoveTicket:
                    ConsumeMoveTicket(amount, callback);
                    break;

                case PaymentItem.Star:
                    ConsumeStar(amount, callback);
                    break;

                case PaymentItem.InfiniteModeTicket:
                    this.ConsumeInfiniteModeTicket(amount, callback);
                    break;
                
                case PaymentItem.SubscriptionGachaTicket:
                    ConsumeSubscriptionGachaTicket(amount, callback);
                    break;
            }
        }

        public void UpdateItem(ItemDto[] itemDtos)
        {
            this.UpdatePlayerResource(itemDtos);
            this.UpdateActiveItemInfo(itemDtos);
        }

        private void UpdatePlayerItem(ItemDto[] itemDtos)
        {
            foreach (var itemDto in itemDtos)
            {
                if(this.PlayerItem.ContainsKey(itemDto.code))
                {
                    this.PlayerItem[itemDto.code] = itemDto;
                }
                else
                {
                    this.PlayerItem.Add(itemDto.code, itemDto);
                }
            }     
        }

        private void UpdatePlayerItem(ItemDto itemDto)
        {
            if (this.PlayerItem.ContainsKey(itemDto.code))
            {
                this.PlayerItem[itemDto.code] = itemDto;
            }
            else
            {
                this.PlayerItem.Add(itemDto.code, itemDto);
            }
        }


        private void UpdatePlayerResource(ItemDto[] itemDtos)
        {
            if(itemDtos == null) return;

            this.UpdatePlayerItem(itemDtos);

            itemDtos = itemDtos.ToList().FindAll(x => x.type == (int)ItemDataItemType.UsableItem).ToArray();
            
           // const int InfiniteModeTicketCode = 36;
            
            foreach (var itemDto in itemDtos)
            { 
                // 바꾸면 안됨. 위험.
                switch (itemDto.connectCode)
                {
                    case (int)PaymentItem.Gold:
                        if(this.gold!=null && this.gold.value!=itemDto.value)
                            onGoldChanged(this.gold.value);
                        this.gold = itemDto;
                        break;
                    case (int)PaymentItem.FreeDiamond:
                        this.diamond = itemDto;
                        break;
                    case (int)PaymentItem.Heart:
                        this.heart = itemDto;
                        break;
                    
                    case (int)PaymentItem.Clover:
                        this.clover = itemDto;
                        break;

                    case (int)PaymentItem.RhythmTicket:
                        this.rhythmTicket = itemDto;
                        break;

                    case (int)PaymentItem.SlotItem1:
                        this.slotItem1 = itemDto;
                        break;
                    case (int)PaymentItem.SlotItem2:
                        this.slotItem2 = itemDto;
                        break;
                    case (int)PaymentItem.SlotItem3:
                        this.slotItem3 = itemDto;
                        break;
                    
                    case (int)PaymentItem.Mileage:
                        this.mileage = itemDto;
                        break;
                    case (int)PaymentItem.EventTicket:
                        this.eventTicket = itemDto;
                        break;
                    case (int)PaymentItem.NormalTicket:
                        this.normalTicket = itemDto;
                        break;
                    case (int)PaymentItem.DecoTicket:
                        this.decoTicket = itemDto;
                        break;
                    case (int)PaymentItem.MoveTicket:
                        this.moveTicket = itemDto;
                        break;
                    case (int)PaymentItem.InfiniteModeTicket:
                        this.infiniteModeTicket = itemDto;
                        break;
                    case (int)PaymentItem.SubscriptionGachaTicket:
                        this.subscriptionGachaTicket = itemDto;
                        break;
                    case (int)PaymentItem.Star:
                        this.star = itemDto;
                        break;
                }
            }   

            BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.player.ConsumeItem", 0);
            BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.ConsumeItem", 0);
        }
        
        private void UpdateActiveItemInfo(ItemDto[] itemDtos)
        {
            if(itemDtos == null) return;
            
            foreach (ItemDto activeItemDto in itemDtos)
            {
                if (this.playerSubDto.items.ToList().Exists(x => x.code == activeItemDto.code))
                {
                    int index = this.playerSubDto.items.ToList().FindIndex(x => x.code == activeItemDto.code);
                    this.playerSubDto.items[index] = activeItemDto;
                }
                else
                {
                    var item = this.playerSubDto.items.ToList();
                    item.Add(activeItemDto);

                    this.playerSubDto.items = item.ToArray();
                }

                /*if (this.playerSubDto.items.ToList().Exists(x => x.type == (int)ItemDataItemType.ActiveItem && x.code == activeItemDto.code))
                {
                    var data = this.playerSubDto.items.ToList().Find(x => x.type == (int)ItemDataItemType.ActiveItem && x.code == activeItemDto.code);
                    data = activeItemDto;
                }
                else
                {
                    this.playerSubDto.items.ToList().Add(activeItemDto);
                }*/
                /*var targetList = this.playerSubDto.items.ToList().FindAll(x => x.type == (int)ItemDataItemType.ActiveItem).ToArray(); //this.playerSubDto.activeItems.ToList();

                int index = targetList.FindIndex(x => x.code == activeItemDto.code);

                if (index != -1)
                {
                    targetList[index].endedAt = activeItemDto.endedAt;
                }
                else
                {
                    if (targetList.Length == 0)
                    {
                        targetList = new[] { activeItemDto };
                    }
                    else
                    {
                        targetList = targetList.Append(activeItemDto).ToArray();
                    }
                }*/
            }

            this.UpdatePlayerItem(itemDtos);
        }


        public int GetPlayerItemCount(int code)
        {
            if(this.PlayerItem.ContainsKey(code))
            {
               return (int)this.PlayerItem[code].value;
            }
            else
            {
                return 0;
            }
        }


        private void LoadCountings(CountingDto[] countingDto)
        {
            this.cardGacha = new Dictionary<int, CountingDto>();
            this.diaStore = new Dictionary<int, CountingDto>();
            this.goldStore = new Dictionary<int, CountingDto>();
            this.mileageStore = new Dictionary<int, CountingDto>();
            this.recommendStore = new Dictionary<int, CountingDto>();
            this.stagePurchase = new Dictionary<int, CountingDto>();
            this.passInfo = new Dictionary<int, CountingDto>();
            this.adInfo = new Dictionary<int, CountingDto>();
            this.popupStore = new Dictionary<int, CountingDto>();
            this.puzzleStarCollectInfo = new Dictionary<int, CountingDto>();

            foreach (var itemDto in countingDto)
            {
                switch (itemDto.resource)
                {
                    case "CardGachaSon":
                        this.cardGacha.Add(itemDto.code, itemDto);
                        break;

                    case "DiaStore":
                        this.diaStore.Add(itemDto.code, itemDto);

                        Debug.Log("diaStore!!!!!");
                        Debug.Log("itemDto.code = " + itemDto.code);
                        Debug.Log("itemDto.daily = " + itemDto.daily);
                        Debug.Log("itemDto.inResetCycle = " + itemDto.inResetCycle);
                        Debug.Log("itemDto.total = " + itemDto.total);

                        break;

                    case "GoldStore":
                        this.goldStore.Add(itemDto.code, itemDto);
                        break;

                    case "MileageStore":
                        this.mileageStore.Add(itemDto.code, itemDto);
                        break;

                    case "RecommendStore":
                        this.recommendStore.Add(itemDto.code, itemDto);
                        break;
                    
                    case "StagePurchaseInfo":
                        this.stagePurchase.Add(itemDto.code, itemDto);
                        break;
                    
                    case "PassInfo":
                        this.passInfo.Add(itemDto.code, itemDto);
                        break;

                    case "Advertisement":
                        this.adInfo.Add(itemDto.code, itemDto);
                        break;
                    
                    case "PopUpStore":
                        this.popupStore.Add(itemDto.code, itemDto);
                        break;

                    case "":
                        this.puzzleStarCollectInfo.Add(itemDto.code, itemDto);
                        break;
                }
            }
        }

        private List<PaymentItem> ingameSelectedItems;

        /// <summary>
        /// 인게임 진입 직전 팝업에서 선택한 정보 가져오기
        /// </summary>
        /// <returns></returns>
        public List<PaymentItem> GetIngameSelectedItems()
        {
            return this.ingameSelectedItems;
        }

        

        /// <summary>
        /// 인게임 진입 직전 팝업에서 선택한 정보 설정하기
        /// </summary>
        /// <param name="selectedResources"></param>
        public void SetIngameSelectedItems(List<PaymentItem> selectedResources)
        {
            this.ingameSelectedItems = selectedResources;
        }

        public void UpdateGachaCount(int code)
        {
            this.cardGacha[code].total += 1;
            this.cardGacha[code].inResetCycle += 1;
        }
        public void UpdateDiaCount(int code)
        {
            this.diaStore[code].total += 1;
            this.diaStore[code].inResetCycle += 1;
        }
        public void UpdateGoldCount(int code)
        {
            this.goldStore[code].total += 1;
            this.goldStore[code].inResetCycle += 1;
        }

        public void UpdateMileageCount(int code)
        {
            this.mileageStore[code].total += 1;
            this.mileageStore[code].inResetCycle += 1;
        }

        public void UpdateRecommendCount(int code)
        {
            this.recommendStore[code].total += 1;
            this.recommendStore[code].inResetCycle += 1;
            this.recommendStore[code].daily += 1;
        }

        public void UpdateStagePurchaseCount(int code)
        {
            this.stagePurchase[code].total += 1;
        }

        public void UpdateADInfoCount(int code)
        {
            this.adInfo[code].total += 1;
            this.adInfo[code].inResetCycle += 1;
            this.adInfo[code].daily += 1;
        }

        public void UpdatePopupStoreCount(int code)
        {
            this.popupStore[code].total += 1;
            this.popupStore[code].inResetCycle += 1;
            this.popupStore[code].daily += 1;
        }

        public void UpdatePuzzleStartCollectRewardCount(int code)
        {
            this.puzzleStarCollectInfo[code].total += 1;
        }


        public int GetCurrencyItemValue(PaymentItem item)
        {
            switch(item)
            {
                case PaymentItem.Gold:
                    return (int)this.gold.value;

                case PaymentItem.FreeDiamond:
                    return (int)this.diamond.value;

                case PaymentItem.Mileage:
                    return (int)this.mileage.value;

                case PaymentItem.Heart:
                    return (int)this.heart.value;
                
                case PaymentItem.InfiniteModeTicket:
                    return (int)this.infiniteModeTicket.value;

                case PaymentItem.RhythmTicket:
                    return (int)this.rhythmTicket.value;

                case PaymentItem.Star:
                    return (int)this.star.value;

                default:
                    return 0;
            }
        }

        public class LoadNextPlayInfoResult
        {
            public StageMode stageMode;
            public int stageLevel;

            public LoadNextPlayInfoResult(StageMode stageMode, int stageLevel)
            {
                this.stageLevel = stageLevel;
                this.stageMode = stageMode;
            }
        }
        
        public PassOpenPopupAppearInfo PassAppearInfo
        {
            get
            {
                var passAppearInfoStr = PlayerPrefs.GetString("PassAppearInfo", String.Empty);
                if (string.IsNullOrEmpty(passAppearInfoStr)) return null;
                
                var passAppearInfo = JsonConvert.DeserializeObject<PassOpenPopupAppearInfo>(passAppearInfoStr);
                return passAppearInfo;
            }
            set
            {
                var result = JsonConvert.SerializeObject(value);
                PlayerPrefs.SetString("PassAppearInfo", result);
            }
        }
        public class PassOpenPopupAppearInfo
        {
            public int passID;
            public bool isAppeared;
        }
        
        public LoadNextPlayInfoResult LoadNextPlayInfo()
        {
            StageMode stageMode;
            int nextLevel = 1;
            //최종 스테이지가 300 스테이지고, 클리어를 하면 GetCurrentNormalStageLevel 값이 301이 된다!
            
            //현재 레벨이 전체 Table 레벨보다 낮으면 현재 Level로 세팅
            if (GetCurrentNormalStageLevel <= SBDataSheet.Instance.StageInfo.Values.Count)
            {
                nextLevel = GetCurrentNormalStageLevel;
                stageMode = StageMode.NORMAL;
            }
            else
            {
                //일반 스테이지 끝 스테이지 도달하고, 아직 도전모드 정보가 없는 경우
                //예외 상황이라고 할 수 있다. [왜냐하면 클리어 했으면 GetCurrentNormalStageLevel 이 Asset Count + 1이니까..]
                if (!GetCurrentChallengeStageLevel.HasValue)
                {
                    nextLevel = GetCurrentNormalStageLevel;
                    stageMode = StageMode.NORMAL;

                    if (nextLevel == -1) { nextLevel = 1; }
                    else
                    {
                        if (nextLevel > SBDataSheet.Instance.StageInfo.Values.Count)
                            nextLevel = SBDataSheet.Instance.StageInfo.Values.Count;
                    }
                }
                else
                {
                    //챌린지 스테이지 진행정보가 있다면 다시..세부 검사 진행
                    
                    //현재 레벨이 ChallengeStage Table의 길이보다 작다면 현재 Level로 세팅
                    if (GetCurrentChallengeStageLevel.Value <= SBDataSheet.Instance.ChallengeStage.Values.Count)
                    {
                        nextLevel = GetCurrentChallengeStageLevel.Value;
                        stageMode = StageMode.CHALLENGE;
                    }
                    else
                    {
                        //현재 챌린지 스테이지 레벨이 현재 StageInfo Table의 길이와 같거나 길다면
                
                        //스타웨이 스테이지 끝 스테이지 도달하고, 아직 무한모드 정보가 없는 경우
                        //예외 상황이라고 할 수 있다. [왜냐하면 클리어 했으면 GetCurrentInfiniteStageLevel 이 Asset Count + 1이니까..]
                        if (!GetCurrentInfiniteStageLevel.HasValue)
                        {
                            nextLevel = GetCurrentChallengeStageLevel.Value;
                            stageMode = StageMode.CHALLENGE;
                            
                            if (nextLevel == -1) { nextLevel = 1; }
                            else
                            {
                                if (nextLevel > SBDataSheet.Instance.ChallengeStage.Values.Count)
                                    nextLevel = SBDataSheet.Instance.ChallengeStage.Values.Count;
                            }
                        }
                        //무한모드에 대한 StageDto 가 존재하는 경우
                        else
                        {
                            nextLevel = GetCurrentInfiniteStageLevel.Value;
                            stageMode = StageMode.INFINITE;
                        }
                    }
                }
            }

            LoadNextPlayInfoResult result = new LoadNextPlayInfoResult(
                stageMode, 
                nextLevel
            );
            return result;
        }
        
        public void OpenChallengeModeOpenPopup()
        {
            var isPopupAppeared = PlayerPrefs.GetInt("ChallengePopupAppeared", 0);
            if (isPopupAppeared == 1) { return; }
            
            PlayerPrefs.SetInt("ChallengePopupAppeared", 1);
            ChallengeModeOpenPopup.Params p = new ChallengeModeOpenPopup.Params();
            p.Code = 69;
            p.isCloseBtnNeed = true;
            
            int popupLocale = SBDataSheet.Instance.PopupInfo[p.Code].PopUpLocale;
            int yesBtnSystemLocaleCode = SBDataSheet.Instance.GetPopupDesListByBundle(popupLocale)[1].DesLocale;
            p.yesBtnLocaleCode = yesBtnSystemLocaleCode;

            int desImageCode = SBDataSheet.Instance.PopupInfo[p.Code].DesImage;
            string desImageAddress = String.Empty;

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            
            if (playerStorage.Locale == "ko")
            {
                desImageAddress = SBDataSheet.Instance.SystemResource[desImageCode].KoKRAddress;
            }
            else
            {
                desImageAddress = SBDataSheet.Instance.SystemResource[desImageCode].EnUSAddress;
            }

            string imageFilePath = AssetPathController.PATH_FOLDER_ASSETS + desImageAddress;

            WWWFile.DownloadPath downloadPath =
                new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, imageFilePath);

            TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
            {
                p.texture = texture;

                Popup.Load(
                    "Event/StageOpen/ChallengeModeOpenPopup",
                    p,
                    (popup, result) => { }
                );
            });
        }

        public void OpenInfiniteModeOpenPopup()
        {
            var isPopupAppeared = PlayerPrefs.GetInt("InfiniteModePopupAppeared", 0);
            if (isPopupAppeared == 1) { return; }
            
            PlayerPrefs.SetInt("InfiniteModePopupAppeared", 1);
            
            InfiniteModeOpenPopup.Params p = new InfiniteModeOpenPopup.Params();
            p.Code = 70;
            
            int popupLocale = SBDataSheet.Instance.PopupInfo[p.Code].PopUpLocale;
            int yesBtnSystemLocaleCode = SBDataSheet.Instance.GetPopupDesListByBundle(popupLocale)[1].DesLocale;
            p.yesBtnLocaleCode = yesBtnSystemLocaleCode;
            p.isCloseBtnNeed = true;

            int desImageCode = SBDataSheet.Instance.PopupInfo[p.Code].DesImage;
            string desImageAddress = String.Empty;

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            if (playerStorage.Locale == "ko")
            {
                desImageAddress = SBDataSheet.Instance.SystemResource[desImageCode].KoKRAddress;
            }
            else
            {
                desImageAddress = SBDataSheet.Instance.SystemResource[desImageCode].EnUSAddress;
            }

            string imageFilePath = AssetPathController.PATH_FOLDER_ASSETS + desImageAddress;

            WWWFile.DownloadPath downloadPath =
                new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, imageFilePath);

            TextureController.GetTexture(downloadPath, false, (isSuccess, texture) =>
            {
                p.texture = texture;

                Popup.Load(
                    "Event/StageOpen/InfiniteModeOpenPopup",
                    p,
                    (popup, result) => { }
                );
            });
        }
        
        public StageState? prevIngameResult;
        public StageDto newStageInfo = null;

        // 현재 내 Normal 스테이지 레벨
        public int GetCurrentNormalStageLevel
        {
            get
            {
                if (this.playerDto.stages != null)
                {
                    if (this.playerDto.stages.Length > 0)
                    {
                        return Array.Find(this.playerDto.stages, x => x.mode == StageMode.NORMAL).level;
                    }
                }
                return -1;
            }
        }

        // 현재 내 도전 스테이지 레벨
        public int? GetCurrentChallengeStageLevel
        {
            get
            {
                try
                {
                    return Array
                        .Find(
                            this.playerDto.stages, 
                            x => x.mode == StageMode.CHALLENGE
                        ).level;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }
        
        // 현재 내 무한 스테이지 레벨
        public int? GetCurrentInfiniteStageLevel
        {
            get
            {
                try
                {
                    return Array
                        .Find(
                            this.playerDto.stages, 
                            x => x.mode == StageMode.INFINITE
                        ).level;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }

        // 대표 사진.
        public int GetDelegatePicture
        {
            get
            {
                return (int)this.playerDto.lobby;
            }
        }

        public MagazineKind GetDelegatePictureKind
        {
            get
            {
                return (this.playerDto.lobbyKind == EquipKind.LOBBY_STAGE) ? MagazineKind.STAGE : MagazineKind.SPECIAL;
            }
        }

        public void SetDelegatePicture(int pictureCode)
        {
            this.playerDto.lobby = pictureCode;
        }

        public void SetDelegatePictureKind(MagazineKind kind)
        {
            this.playerDto.lobbyKind = (kind == MagazineKind.STAGE) ? EquipKind.LOBBY_STAGE : EquipKind.LOBBY_SPECIAL;
        }

        public void SetPlayerLocale(string locale)
        {
            this.playerDto.locale = locale;
        }

        public Language PlayerLocale
        {
            get
            {
                if (this.playerDto.locale.Equals("ko"))
                {
                    return Language.ko;
                }
                else if (this.playerDto.locale.Equals("en"))
                {
                    return Language.en;
                }
                else if (this.playerDto.locale.Equals("jp"))
                {
                    return Language.jp;
                }
                else if (this.playerDto.locale.Equals("th"))
                {
                    return Language.th;
                }

                return Language.en;
            }
        }


        // 구독쪽 내 정보.

        // 구독 중인지.
        public bool IsSubscription
        {
            get
            {
                if(this.Subscription != null)
                {
                    if (this.Subscription.isMembership)
                    {
                        if (SBTime.Instance.ServerTime <= SubscriptionExpireTime)
                        {
                            return true;
                        }
                    }
                }

                return false;
            }
        }

        public bool IsSubscriptionSelectCardRenew = false;


        public DateTime SubscriptionExpireTime
        {
            get
            {
                if (this.Subscription != null)
                {
                    return SBTime.Instance.dtoTimeToServerTime(this.Subscription.expiredAt);
                }
                return DateTime.MinValue;
            }
        }



        public bool IsReceived1Month
        {
            get
            {
                if (this.Subscription != null)
                {
                    return this.Subscription.isReceived1Month;
                }

                return false;
            }
        }

        public bool IsReceived12Month
        {
            get
            {
                if (this.Subscription != null)
                {
                    return this.Subscription.isReceived12Month;
                }

                return false;
            }
        }

        public int SubscriptionCumMonth
        {
            get
            {
                if (this.Subscription != null)
                {
                    return this.Subscription.cumMonth;
                }

                return 0;
            }
        }

        public int[] SubscriptionRewards
        {
            get
            {
                if (this.Subscription != null)
                {
                    return this.Subscription.rewards;
                }

                return null;
            }
        }

        public void SetSubscriptionData(SubscriptionDto dto)
        {
            this.playerSubDto.subscription = dto;
        }


        // 구독 갱신 팝업 띄울지 말지 체크.
        public bool IsRenewSubscription
        {
            get
            {
                if (IsSubscription && GameStorage.SubscriptionExpireDate != "0")
                {
                    if (!GameStorage.SubscriptionExpireDate.Equals(this.Subscription.expiredAt))
                    {
                        GameStorage.SubscriptionExpireDate = this.Subscription.expiredAt;
                        return true;
                    }
                }
                return false;
            }
        }

        public bool IsRevokeSubscription
        {
            get
            {
                if (!IsSubscription && GameStorage.SubscriptionExpireDate != "0")
                {
                    GameStorage.SubscriptionExpireDate = "0";
                    return true;
                }
                return false;
            }
        }
    }

    public class MyCardStorage : Storage
    {
        // 모든카드가 들어있음.
        private List<CardItem> cardResource;
        public List<CardItem> CardResources => this.cardResource;


        // 내가 들고있는 카드.
        private List<CardItem> myCardResource;
        public List<CardItem> MyCardResource => this.myCardResource;


        // 내카드 메인에 보여지는 필터, 정렬된 카드.
        private List<CardItem> myCardMainCardResource;
        public List<CardItem> MyCardMainCardResource
        {
            get
            {
                return this.myCardMainCardResource;
            }
        }


        // 카드 선택 화면에 보여지는 필터, 정렬된 카드
        private List<CardItem> cardBookMainCardResource;
        public List<CardItem> CardBookMainCardResource
        {
            get
            {
                return this.cardBookMainCardResource;
            }
        }
     


        public Dictionary<int, CardItem> MyCardDictionary { get; private set; }

        private List<CardItem> futureCardResource;

        public List<CardItem> FutureCardResource => this.futureCardResource;

        public List<CardItem> PreLeaderCards { get; private set; }

        public List<CardItem> PreBattleLeaderCards { get; private set; }

        public List<CardItem> PreBestLeaderCards { get; private set; }
        
        
        public List<CardItem> PreRhythmLeaderCards { get; private set; }
                
        public List<CardItem> LeaderCards { get; private set; }

        public List<CardItem> BattleLeaderCards  { get; private set; }

        public List<CardItem> BestLeaderCards { get; private set; }
        
        public List<CardItem> RhythmLeaderCards { get; private set; }

        public CardItem selectedCard { get; private set; }

        public CardItem selectedDecoCard { get; private set; }

        // 남의 카드 감상모드 보기위해 셋팅하는 카드.
        public CardItem enjoyCard { get; private set; }

        #region 필터에 사용 되는 리스트들.
        ///// 선택된 등급 인덱스.
        /*public List<int> GradeSelectedList = new List<int>();

        // 선택된 레벨 구간 인덱스.
        public List<int> LevelSelectedList = new List<int>();

        // 선택된 멤버 인덱스.
        public List<int> MemberSelectedList = new List<int>();

        // 선택된 테마 인덱스.
        public List<int> ThemeSelectedList = new List<int>();*/
        #endregion


        public enum SizeType
        {
            None = 0,
            Small = 1,
            Large = 2,
        }

        public const string SmallImage = "-256.png";
        public const string LargeImage = "";
        public const string Basic = ".png";
        
        public class CardItem
        {
            public SonCardDto Raw { get; private set; }

            public CardInfoSon CardData { get; private set; }

            public ArtistInfoSon ArtistData { get; private set; }

            public ThemeInfoSon ThemeData { get; private set; }

            public List<ArtistLevelUpInfoSon> ArtistLevelUpInfoData { get; private set; }

            public double GetShieldRatio()
            {
                int frameCode = this.GetPartPackageId((CardPartsType)0);
                if (frameCode < 0) return 0;
        
                double value = SBDataSheet.Instance.CardFramePartsSon[frameCode].FrameShieldRatio;
                return value;
            }

            
            public double GetLevelPerNoteScore
            {
                get
                {
                    var dataList = SBDataSheet.Instance.CardExpSon.Values.ToList();

                    return dataList.Find(x => x.Code == this.Level).CardNoteScore;
                }
            }
            
            public int GetMaxLevelPerNoteScore()
            {
                var maxCardNoteScore = SBDataSheet.Instance.CardExpSon.Values.Last().CardNoteScore;
                return maxCardNoteScore;
            }
            
            public double LvScoreRate
            {
                get
                {
                    var dataList = SBDataSheet.Instance.CardExpSon.Values.ToList();

                    if(dataList.Find(x => x.Code == this.Level) != null) return dataList.Find(x => x.Code == this.Level).LvScoreRate;
                    else return 1;
                }
            }

            public int CardNoteScore
            {
                get
                {
                    var data= SBDataSheet.Instance.CardExpSon.Values.FirstOrDefault(x => x.CardLv == this.Level);

                    return data.CardNoteScore;
                }
            }

            public CardGradeType grade
            {
                get
                {
                    return (CardGradeType)this.Raw.rank;
                }
                set
                {
                    this.Raw.rank = (int)value;
                }
            }

            public int cardID
            {
                get
                {
                    return this.CardData.Code;
                }
            }

            
            
            public int Exp
            {
                get
                {
                    return (int)this.Raw.exp;// - this.UpgradeExp();
                }
                set
                {
                    this.Raw.exp =value;
                }
            }

            public string Message
            {
                get
                {
                    return this.Raw.message;
                }
                set
                {
                    this.Raw.message = value;
                }
            }

            public string AcquiredAt
            {
                get
                {
                    var acquiredAt = SBTime.Instance.dtoTimeToServerTime(this.Raw.acquiredAt);
                    return acquiredAt.ToString("yyyy.MM.dd");
                }
            }

            public DateTime AcquiredAtDateTime
            {
                get
                {
                    var acquiredAt = (this.grade > CardGradeType.None) ? SBTime.Instance.dtoTimeToServerTime(this.Raw.acquiredAt) : DateTime.MaxValue;
                    return acquiredAt;
                }
            }

            public string UniqueNo
            {
                get
                {
                    return this.Raw.uniqueNo;
                }
            }

            public string CardName
            {
                get
                {
                    return string.Format("{0} {1}", LocaleController.GetLocale(this.CardData.GetArtistInfoSonByArtistCode().GetArtistLocaleSonByNameLocle()), LocaleController.GetLocale(this.CardData.GetThemeInfoSonByThemeCode().GetThemeLocaleSonByNameLocle()));
                }
            }
            public string Name
            {
                get
                {
                    return string.Format("{0}", LocaleController.GetLocale(this.CardData.GetArtistInfoSonByArtistCode().GetArtistLocaleSonByNameLocle()));
                }
            }
            
            public string Theme
            {
                get
                {
                    return string.Format("{0}", LocaleController.GetLocale(this.CardData.GetThemeInfoSonByThemeCode().GetThemeLocaleSonByNameLocle()));
                }
            }

            public bool IsRedDot
            {
                get
                {
                    return DotController.ContainsCard(this.cardID);
                }
            }

            public bool IsFullSet
            {
                get
                {
                    bool isFullSet = true;

                    if(Raw.parts != null)
                    {
                        if (Raw.parts.Length >= SBDataSheet.Instance.CardPartsInfoSon.Values.Count)
                        {
                            int bundle = 0;
                            foreach(PartDto part in Raw.parts)
                            {
                                if (bundle == 0)
                                {
                                    bundle = SBDataSheet.Instance.CardFrameBundleSon[part.code].Bundle;
                                }
                                else
                                {
                                    if(bundle != SBDataSheet.Instance.CardFrameBundleSon[part.code].Bundle)
                                    {
                                        isFullSet = false;
                                        break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            isFullSet = false;
                        }
                    }
                    else
                    {
                        isFullSet = false;
                    }

                    return isFullSet;
                }
            }

            // 레벨 블럭 제거 점수.
            public int BlockRemoveScore
            {
                get
                { 
                    // 추후 공식 적용 예정. (돌파, 레벨에 따른)
                    return this.CardData.DefaultCardPower + (this.CardData.LvUpPower * (this.Level - 1));
                }
            }

            public int LevelUpBlockRemoveScore(int level)
            {
                return this.CardData.DefaultCardPower + (this.CardData.LvUpPower * (level - 1));
            }
            
            public double GetLevelNoteScore(int level)
            {
                var data = SBDataSheet.Instance.CardExpSon.Values.ToList();
                
                return data.Find(x => x.Code == level).CardNoteScore;
            }

            public double GetGradeRatio(CardGradeType grade)
            {
                // 추후 공식 적용 예정. (돌파, 레벨에 따른)

                if (this.grade == CardGradeType.None)
                {
                    return 0d;
                }

                return this.CardData.GetGradeRatio().Find(x => x.Grade == (int)grade).GradeRatio;

            }
            public double GetGradeStarUpItemCnt(CardGradeType grade)
            {
                // 추후 공식 적용 예정. (돌파, 레벨에 따른)

                if (this.grade == CardGradeType.None)
                {
                    return 0d;
                }

                return this.CardData.GetGradeRatio().Find(x => x.Grade == (int)grade).StarUpItemCnt;
            }
            
            public int GetTotalRankUpItemToReachGrade(CardGradeType grade)
            {
                int sum = 0;

                if (grade == CardGradeType.Rank4)
                {
                    sum = GetTotalRankUpItemCnt();
                }
                else
                {
                    for (int i = 1; i < (int)grade; i++)
                    {
                        sum += SBDataSheet.Instance.CardGradeSon[i].StarUpItemCnt;
                    }
                }
                return sum;
            }

            public int GetTotalRankUpItemCnt()
            {
                int num = 0;
                for (int i = 1; i <= 3; i++)
                {
                    num += SBDataSheet.Instance.CardGradeSon[i].StarUpItemCnt;
                }
                return num;
            }

            public double GradeRatio
            {
                get
                {
                    // 추후 공식 적용 예정. (돌파, 레벨에 따른)

                    if(this.grade == CardGradeType.None)
                    {
                        return 0d;
                    }

                    return this.CardData.GetGradeRatio().Find(x => x.Grade == (int)this.grade).GradeRatio;
                }
            }

            public double NextGradeRatio
            {
                get
                {
                    // 추후 공식 적용 예정. (돌파, 레벨에 따른)

                    if (this.grade == CardGradeType.Rank4)
                    {
                        return this.GradeRatio;
                    }

                    return this.CardData.GetGradeRatio().Find(x => x.Grade == (int)this.grade + 1).GradeRatio;
                }
            }


            public int Level
            {
                get
                {
                    return this.Raw.level;
                }
            }
            // 임시. 레벨 급간.
            public int LevelSection
            {
                get
                {
                    var data = SBDataSheet.Instance.CardLvGradeSon;
                     foreach (CardLvGradeSon gradeData in data.Values)
                    {
                        if(Level >= gradeData.MinLv && Level <= gradeData.MaxLv)
                        {
                            return gradeData.Code;
                        }
                    }

                    return 1;
                }
            }

            public int LevelUpLevelSection(int level)
            {

                var data = SBDataSheet.Instance.CardLvGradeSon;
                foreach (CardLvGradeSon gradeData in data.Values)
                {
                    if (level >= gradeData.MinLv && level <= gradeData.MaxLv)
                    {
                        return gradeData.Code;
                    }
                }

                return 1;
            }

            public int PartOpenCount
            {
                get
                {
                    return SBDataSheet.Instance.CardPartsInfoSon.Values.ToList().FindAll(x => Level >= x.OpenLevel).Count;
                }
            }

            public int DecoScore
            {
                get
                {
                    int score = 0;

                    if(this.CardData.IsFullPartsCard)
                    {
                        return score;
                    }

                    if (Raw.parts != null)
                    {
                        foreach (PartDto part in Raw.parts)
                        {
                            score += SBDataSheet.Instance.CardFramePartsSon[part.code].FrameBonusScore;
                        }

                    }

                    return score;
                }
            }

            public void SetCard(SonCardDto card,bool isRankUp=false)
            {
                //Raw = card;
                if (Raw == null)
                {
                    Raw = card;
                }
                else
                {
                    Raw.exp = card.exp;
                    Raw.rank = card.rank;
                    Raw.level = card.level;
                    //Raw.parts = card.parts;
                    if (Raw.parts != null)
                    {
                        if (card.parts.Length >= Raw.parts.Length)
                        {
                            Raw.parts = card.parts;
                        }
                        else if((card.parts.Length!=0 || Raw.parts.Length > card.parts.Length) && !isRankUp)
                        {
                            Raw.parts = null;
                        }
                    }
                    else
                    {
                        Raw.parts = card.parts;
                    }
                    Raw.message = card.message;
                    Raw.acquiredAt = card.acquiredAt;
                    Raw.uniqueNo = card.uniqueNo;
                    //Raw.delegatePos = card.delegatePos;
                    if (Raw.rewards != null)
                    {
                        if(card.rewards.Length >= Raw.rewards.Length)
                        {
                            Raw.rewards = card.rewards;
                        }
                    }
                    else
                    {
                        Raw.rewards = card.rewards;
                    }
                }
            }

            public void SetUpgradeCard(CardGradeType grade)
            {
                //eowls.
                DotController.AddCard(this.cardID);
                Raw.rank = (int)grade;
            }
            public void SetPartsCard(PartDto[] parts)
            {
                Raw.parts = parts;
            }
            public int UpgradeExp()
            {
                int exp = 0;
                if (this.grade > CardGradeType.Rank1)
                {
                    exp = SBDataSheet.Instance.CardGrade[(int)this.grade].CumExp;
                }
          
                return exp;
            }


            public string GradeText
            {
                get
                {
                    return LocaleController.GetLocale(SBDataSheet.Instance.CardGrade[(int)this.grade].GetCardProfileLocaleByNameLocle());
                }
            }

            public bool IsSkillRewardCheck()
            {
                bool isReward = false;
                
                for (int i = 0; i < GameStorage.MyCardStorage.MaxRankCount; i++)
                {
                    if (this.Raw.rewards != null)
                    {
                        if (i > (int)this.grade - 1)
                        {
                           
                        }              
                        else
                        {
                            if (this.CheckSkillRewardState((CardGradeType)(i + 1)))
                            {
             
                            }
                            else
                            {
                                isReward = true;
                                break;
                            }
                        }
                    }
                }
                return isReward;
            }

            public bool CheckSkillRewardState(CardGradeType type)
            {
                if (this.Raw.rewards != null)
                {
                    return Array.Exists(this.Raw.rewards, x => x.Equals((int)type));
                }
                return false;
            }

            public void ReceiveSkillReward(CardGradeType type)
            {
                if (this.Raw.rewards != null)
                {
                    int origianlLength = this.Raw.rewards.Length;

                    List<int> reward = new List<int>();
                    for (int i = 0; i < origianlLength; i++)
                    {
                        reward.Add(this.Raw.rewards[i]);
                    }

                    reward.Add((int)type);

                    this.Raw.rewards = reward.ToArray();
                }
                else
                {
                    this.Raw.rewards = new int[] {(int)type };
                }
        
            }

            public WWWFile.DownloadPath GetSkillIconPath(CardGradeType grade)
            {
                string stringPath = CardData.GetCardSkillSet().Find(x => x.GradeType == (int)grade).GetCardSkillBySkillType().GetCardExtraResourceByIconImage().Address;
                string path = string.Empty;

                path = AssetPathController.PATH_FOLDER_ASSETS + stringPath;

                return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, path);
            }

            public string GetSkillLocale(CardGradeType grade)
            {
                string locale = LocaleController.GetLocale(CardData.GetCardSkillSet().Find(x => x.GradeType == (int)grade).GetCardSkillBySkillType().GetCardProfileLocaleByDesLocale());

                return locale;
            }

            public WWWFile.DownloadPath GetSkillRewardPath(CardGradeType grade)
            {
                return TextureController.GetTexturePath(CardData.GetGradeRewardBundle().Find(x => x.GradeType == (int)grade).GetItemProductionByItem().GetItemResourceByIconImage());

                /*if(String.IsNullOrEmpty(stringPath))
                {
                    return null;
                }

                string path = string.Empty;

                path = AssetPathController.PATH_FOLDER_ASSETS + stringPath;

                return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, path);*/
            }

            public int GetSkillRewardValue(CardGradeType grade)
            {
                int value = CardData.GetGradeRewardBundle().Find(x => x.GradeType == (int)grade).Value;

                return value;
            }

            public string GetSkillRewardLocale(CardGradeType grade)
            {
                try
                {
                    string locale = LocaleController.GetLocale(CardData.GetGradeRewardBundle().Find(x => x.GradeType == (int)grade).GetItemProductionByItem().GetItemLocaleByNameLocale());
                    return locale;
                }
                catch (Exception ex)
                {
                    Debug.Log("!!!");
                }
                return null;
            }

            public WWWFile.DownloadPath GetArtistPath(SizeType type)
            {
                string stringPath = this.CardData.GetCardResourceByImage().Address;
                string path = string.Empty;

                switch (type)
                {
                    case SizeType.Small:
                        stringPath.Replace(".png", SmallImage);
                        path = AssetPathController.PATH_FOLDER_ASSETS + stringPath.Replace(".png", SmallImage); //stringPath + SmallImage;

                        break;

                    case SizeType.Large:
                        path = AssetPathController.PATH_FOLDER_ASSETS + stringPath + LargeImage;
                        break;
                }

                return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, path);
            }


            public int GetPartPackageId(CardPartsType type)
            {
                if (Raw.parts == null)
                    return -1;

                var parts = Array.Find(Raw.parts, p => p.part == (int)type);
                if (parts == null)
                {
                    return -1;
                }
                else
                    return (int)parts.code;
            }

            public bool GetPartEquip(CardPartsType type)
            {
                if (Raw.parts == null)
                    return false;

                var parts = Array.Find(Raw.parts, p => p.part == (int)type);
                if (parts == null)
                {
                    return false;
                }
                else
                    return true;
            }
            
            public WWWFile.DownloadPath GetFramePath(SizeType type)
            {
                if (Raw.parts == null)
                    return null;

                var parts = Array.Find(Raw.parts, p => p.part == (int)CardPartsType.Frame);

                if (parts != null)
                {
                    // 카드 프레임 셋트 코드.
                    int value = (int)Array.Find(Raw.parts, p => p.part == (int)CardPartsType.Frame).code;
                    // 해당 셋트의 카드 프레임 코드들.
                  //  var cardFrames = SBDataSheet.Instance.GetCardFrameBundleListByBundle(value);
                    //배경 카드 프레임.
                   // var cardFrame = cardFrames.Find(x => x.PartsType == (int)CardPartsType.UpperLeft);
                    var stringPath = SBDataSheet.Instance.CardFramePartsSon[value].GetCardFrameResourceByResource().ImageAddress;// cardFrame.GetCardFramePartsByPartsCode().GetCardFrameResourceByResource().ImageAddress;
                    string path = string.Empty;
                    switch (type)
                    {
                        case SizeType.Small:
                            path = AssetPathController.PATH_FOLDER_ASSETS + stringPath.Replace(".png", SmallImage); //stringPath + SmallImage;

                            break;

                        case SizeType.Large:
                            path = AssetPathController.PATH_FOLDER_ASSETS + stringPath + LargeImage;
                            break;
                    }
                    return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, path);
                }
                else
                {
                    return null;
                }

            }

            /*public int GetPartsCode(CardPartsType type)
            {
                int value;
                switch(type)
                {
                    case CardPartsType.UpperLeft:

                        value = (int)Array.Find(Raw.parts, p => p.code == (ulong)CardPartsType.UpperLeft).value;

                        break;
                }
            }*/

            // 아직 에셋데이터에 없는듯? 그래서 임의로 정의함.
            public int MaxPartsCount
            {
                get
                {
                    int count = 0;

                    foreach (CardPartsInfoSon info in SBDataSheet.Instance.CardPartsInfoSon.Values)
                    {
                        if ((int)this.Level >= info.OpenLevel)
                        {
                            count += 1;
                        }
                    }

                    return count;
                }
            }


            public CardItem(SonCardDto card)
            {
                this.Raw = card;

                this.CardData = SBDataSheet.Instance.CardInfoSon[(int)card.code];
                this.ArtistData = SBDataSheet.Instance.ArtistInfoSon[this.CardData.ArtistCode];
                this.ThemeData = SBDataSheet.Instance.ThemeInfoSon[this.CardData.ThemeCode];

                this.ArtistLevelUpInfoData = this.ArtistData.GetLevelUpInfo();//Values.ToList().FindAll(x => x.ArtistCode == this.ArtistData.Code);

                if(this.CardData.IsFullPartsCard)
                {
                    var frameList = this.CardData.GetCardFrameSetSonByFullPartsCardFrame().GetFrameBundle();

                    List<PartDto> partList = new List<PartDto>();

                    for(int i =0; i < frameList.Count; i++)
                    {
                        PartDto part = new PartDto(frameList[i].PartsType, frameList[i].Code);
                        partList.Add(part);
                    }

                    this.Raw.parts = partList.ToArray();
                }
            }
        }

        
        // 카드 획득해서 추가할때 호출.
        public void AddCard(SonCardDto cardDto)
        {
            // 해당 딕셔너리에 해당카드의 코드가 없으면 추가.
            if (!this.MyCardDictionary.ContainsKey(cardDto.code))
            {
                CardItem newCard = new CardItem(cardDto);
                this.MyCardDictionary.Add(cardDto.code, newCard);
            }
            else
            {
                this.MyCardDictionary[cardDto.code].SetCard(cardDto);
            }

            this.UpdateMyCardDataList();
        }

        public void AddCard(SonCardDto[] cardDto,bool isRankUp)
        {
            if (cardDto != null)
            {
                for (int i = 0; i < cardDto.Length; i++)
                {
                    // 해당 딕셔너리에 해당카드의 코드가 없으면 추가.
                    if (!this.MyCardDictionary.ContainsKey(cardDto[i].code))
                    {
                        CardItem newCard = new CardItem(cardDto[i]);
                        this.MyCardDictionary.Add(cardDto[i].code, newCard);
                    }
                    else
                    {
                        // 새로 얻었을때.
                        if (this.MyCardDictionary[cardDto[i].code].grade == CardGradeType.None)
                        {
                            //eowls.
                            DotController.AddCard(cardDto[i].code);
                        }
                        this.MyCardDictionary[cardDto[i].code].SetCard(cardDto[i],isRankUp);
                    }
                }

                this.UpdateMyCardDataList();
            }
        }

        public int GetCardPreExp(int cardCode)
        {
            if (!this.MyCardDictionary.ContainsKey(cardCode))
            {
                return 0;
            }
            else
            {
                return this.MyCardDictionary[cardCode].Exp;
            }
        }


        public void SetLeaderCard()
        {
            #region 카드 테스트로 넣어놓은 코드 

            /*GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.delegateCards = new CardDto[]
            {
                new CardDto(1, 2, 1 , null, string.Empty, string.Empty, string.Empty),
            };*/

            #endregion

            if (this.LeaderCards == null)
            {
                this.LeaderCards = new List<CardItem>(new CardItem[3]);
            }


            //var cardinfo = SBDataSheet.Instance.CardInfoSon;

            //var code = cardinfo[0].Code;

            //var cardDto = new SonCardDto(1000001, 0, 0, (int)CardGradeType.None, null, null, string.Empty, string.Empty, string.Empty);
            //var cardDto2 = new SonCardDto(1000002, 0, 0, (int)CardGradeType.None, null, null, string.Empty, string.Empty, string.Empty);
            //var cardDto3= new SonCardDto(1000003, 0, 0, (int)CardGradeType.None, null, null, string.Empty, string.Empty, string.Empty);
            //LeaderCards.Clear();
            //LeaderCards[0] = new CardItem(cardDto);
            //LeaderCards[1] = new CardItem(cardDto2);

            //LeaderCards.Add(new CardItem(cardDto));
            //LeaderCards.Add(new CardItem(cardDto2));
            //LeaderCards.Add(new CardItem(cardDto3));

            //SonCardDto newCard = new SonCardDto((int)cardList[i].GetCardInfoSonByCardCode().Code, 0, 0, (int)CardGradeType.None, null, null, string.Empty, string.Empty, string.Empty);

            if (GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.normalModeCard != null)
            {
                for (int i = 0; i < GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.normalModeCard.Length; i++)
                {
                    if (GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.normalModeCard[i].index == -1)
                    {
                        continue;
                    }
                    this.LeaderCards[GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.normalModeCard[i].index - 1] = (cardResource.Find(x => x.cardID == GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.normalModeCard[i].code));
                    //this.LeaderCards[i] = (cardResource.Find(x => x.cardID == GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.normalModeCard[i].code));
                }
            }
        }
        
        public void SetRhythmLeaderCard()
        {
            if (this.RhythmLeaderCards == null)
            {
                this.RhythmLeaderCards = new List<CardItem>(new CardItem[6]);
            }
            
            if (GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.rhythmModeCard != null)
            {
                for (int i = 0; i < GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.rhythmModeCard.Length; i++)
                {
                    if (GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.rhythmModeCard[i].index == -1)
                    {
                        continue;
                    }
                    this.RhythmLeaderCards[GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.rhythmModeCard[i].index - 1] = (cardResource.Find(x => x.cardID == GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.rhythmModeCard[i].code));
                }
            }
        }

        public double BattleLeaderCardTotalLevelScore
        {
            get
            {
                double totalLevelScore = 0;

                for (int i = 0; i < this.BattleLeaderCards.Count; i++)
                {
                    if (this.BattleLeaderCards[i] != null)
                    {
                        totalLevelScore +=(double)this.BattleLeaderCards[i].BlockRemoveScore * this.BattleLeaderCards[i].GradeRatio;
                    }
                }

                return totalLevelScore;
            }
        }

        public double BattleLeaderCardTotalRate
        {
            get
            {
                double totalRate = 1;
                for (int i = 0; i < this.BattleLeaderCards.Count; i++)
                {
                    if (this.BattleLeaderCards[i] != null)
                    {
                        totalRate *= BattleLeaderCards[i].LvScoreRate;
                    }
                }

                return totalRate;
            }
        }

        // 인게임에서 사용하는 최종적인 점수
        public double BattleLeaderCardTotalLevelScoreWithEventScore(int scoreModeInfoCode)
        {
            double totalLevelScore = 0;

            var data = SBDataSheet.Instance.ScoreModeInfoSon[scoreModeInfoCode];
            double buffValue = data.SeasonBuff;

            List<int> buffCardCodeList = new List<int>();

            for (int i = 0; i < data.GetBuffCard().Count; i++)
            {
                var themeData = GameStorage.ThemeStorage.ThemeInfoMap[data.GetBuffCard()[i].BuffTheme];

                for (int j = 0; j < themeData.CardItems.Count; j++)
                {
                    int cardCode = themeData.CardItems[j].CardData.Code;
                    if (!buffCardCodeList.Contains(cardCode))
                    {
                        buffCardCodeList.Add(cardCode);
                    }
                }
            }

            for (int i = 0; i < this.BattleLeaderCards.Count; i++)
            {
                if (this.BattleLeaderCards[i] != null)
                {
                    if (buffCardCodeList.Contains(this.BattleLeaderCards[i].CardData.Code))
                    {
                        totalLevelScore += (double)this.BattleLeaderCards[i].BlockRemoveScore * this.BattleLeaderCards[i].GradeRatio * this.BattleLeaderCards[i].LvScoreRate * buffValue;
                    }
                    else
                    {
                         totalLevelScore += (double)this.BattleLeaderCards[i].BlockRemoveScore * this.BattleLeaderCards[i].GradeRatio * this.BattleLeaderCards[i].LvScoreRate;
                    }
                }
            }

            return totalLevelScore;
        }

        public bool IsBattleLeaderCardBuffCardApply(int scoreModeInfoCode)
        {
            var data = SBDataSheet.Instance.ScoreModeInfoSon[scoreModeInfoCode];

            List<int> buffCardCodeList = new List<int>();

            for (int i = 0; i < data.GetBuffCard().Count; i++)
            {
                var themeData = GameStorage.ThemeStorage.ThemeInfoMap[data.GetBuffCard()[i].BuffTheme];

                for (int j = 0; j < themeData.CardItems.Count; j++)
                {
                    int cardCode = themeData.CardItems[j].CardData.Code;
                    if (!buffCardCodeList.Contains(cardCode))
                    {
                        buffCardCodeList.Add(cardCode);
                    }
                }
            }

            for (int i = 0; i < this.BattleLeaderCards.Count; i++)
            {
                if (this.BattleLeaderCards[i] != null)
                {
                    if (buffCardCodeList.Contains(this.BattleLeaderCards[i].CardData.Code))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public int BattleLeaderCardTotalDecoScore
        {
            get
            {
                int totalDecoScore = 0;

                for (int i = 0; i < this.BattleLeaderCards.Count; i++)
                {
                    if (this.BattleLeaderCards[i] != null)
                    {
                        totalDecoScore += this.BattleLeaderCards[i].DecoScore;
                    }
                }

                return totalDecoScore;
            }
        }

        public int BattleLeaderCardTotalThemeScore
        {
            get
            {
                int score = 0;

                // 테마데이터 , 해당 테마에 총 장착된 카드수
                Dictionary<ThemeInfoSon, int> themeScore = new Dictionary<ThemeInfoSon, int>();

                for (int i = 0; i < this.BattleLeaderCards.Count; i++)
                {
                    if (this.BattleLeaderCards[i] != null)
                    {
                        if (themeScore.ContainsKey(this.BattleLeaderCards[i].ThemeData))
                        {
                            themeScore[this.BattleLeaderCards[i].ThemeData] += 1;
                        }
                        else
                        {
                            themeScore.Add(this.BattleLeaderCards[i].ThemeData, 1);
                        }
                    }
                }

                var enumerator = themeScore.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    try
                    {
                        var data = enumerator.Current;

                        var bonusList = data.Key.GetThemeBonusCount();

                        int bonus = 0;

                        for (int i = 0; i < bonusList.Count; i++)
                        {
                            if (data.Value >= bonusList[i].CardCount)
                            {
                                bonus = bonusList[i].BonusScore;
                            }
                            else
                            {
                                break;
                            }
                        }

                        score += bonus;

                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning(e);
                    }
                }

                return score;
            }
        }

        #region CardScoreFromList
        // List 값에 따른 스코어모드 점수 및 리듬 정보 관련 데이터
        public int GetThemeBounsScore(List<CardItem> list)
        {
            int score = 0;

            // 테마데이터 , 해당 테마에 총 장착된 카드수
            Dictionary<ThemeInfoSon, int> themeScore = new Dictionary<ThemeInfoSon, int>();

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null)
                {
                    if (themeScore.ContainsKey(list[i].ThemeData))
                    {
                        themeScore[list[i].ThemeData] += 1;
                    }
                    else
                    {
                        themeScore.Add(list[i].ThemeData, 1);
                    }
                }
            }

            var enumerator = themeScore.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var data = enumerator.Current;

                    var bonusList = data.Key.GetThemeBonusCount();

                    int bonus = 0;

                    for (int i = 0; i < bonusList.Count; i++)
                    {
                        if (data.Value >= bonusList[i].CardCount)
                        {
                            bonus = bonusList[i].BonusScore;
                        }
                        else
                        {
                            break;
                        }
                    }

                    score += bonus;

                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }

            return score;
        }

        public int GetDecoScore(List<CardItem> list)
        {
            int totalDecoScore = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null)
                {
                    totalDecoScore += list[i].DecoScore;
                }
            }

            return totalDecoScore;
        }
        
        public double GetLevelScore(List<CardItem> list)
        {
            double totalLevelScore = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null)
                {
                    totalLevelScore += list[i].BlockRemoveScore * list[i].GradeRatio;
                }
            }

            return totalLevelScore;
        }

        public double GetShieldScore(List<CardItem> list)
        {
            double totalShieldScore = 0;

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null)
                {
                    totalShieldScore += list[i].GetShieldRatio();
                }
            }

            return totalShieldScore;
        }
        
        public double GetNoteLevelScore(List<CardItem> list)
        {
            double totalLevelPerNoteScore = 0;
            
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null)
                {
                    totalLevelPerNoteScore += list[i].GetLevelPerNoteScore;
                }
            }

            return totalLevelPerNoteScore;
        }
        
        public double GetCriticalRatio(List<CardItem> cards)
        {
            double allCriticalPercent = 0;

            Dictionary<int, List<CardItem>> cardThemeDic = new Dictionary<int, List<CardItem>>();

            for (int i = 0; i < cards.Count; i++)
            {
                if (cards[i] != null)
                {

                    var themeCode = cards[i].ThemeData.Code;

                    if (cardThemeDic.ContainsKey(themeCode))
                    {
                        var cardList = cardThemeDic[themeCode];
                        cardList.Add(cards[i]);
                    }
                    else
                    {
                        List<CardItem> cardList = new List<CardItem>();
                        cardList.Add(cards[i]);
                        cardThemeDic.Add(themeCode, cardList);
                    }
                    // 맞는지 확인 필요.
                    // 1차로 만들어둠.
                    // 2장 이상 장착했을때 부터 크르티컬이 적용 되는거 같음. 수정 필요. - 2차로 수정함.
                    //double value = this.RhythmLeaderCards[i].ThemeData.GetThemeBonusCount()[0].ThemeCriticalRatio;

                    // allCriticalPercent += value;
                }
            }

            foreach (KeyValuePair<int, List<CardItem>> item in cardThemeDic)
            {
                if (item.Value.Count >= 2)
                {
                    foreach (CardItem card in item.Value)
                    {
                        double value = card.ThemeData.GetThemeBonusCount()[0].ThemeCriticalRatio;

                        allCriticalPercent += value;
                    }
                }
            }

            return allCriticalPercent;
        }
        
        #endregion
        
        // 서버아직이라 임시로 사용하는 데이터.
        /*public string BattleCardLeader
        {
            get { return PlayerPrefs.GetString("BattleCardLeader", "0&0&0&0&0&0&0&0"); }
            set { PlayerPrefs.SetString("BattleCardLeader", value); }
        }*/

        public void SetBattleLeaderCard()
        {
            if (this.BattleLeaderCards == null)
            {
                this.BattleLeaderCards = new List<CardItem>(new CardItem[6]); // 바꿔야함. 8
            }

            if (GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.scoreModeCard != null)
            {
                for (int i = 0; i < GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.scoreModeCard.Length; i++)
                {
                    if (GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.scoreModeCard[i].index == -1)
                    {
                        continue;
                    }
                    this.BattleLeaderCards[GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.scoreModeCard[i].index - 1] = (cardResource.Find(x => x.cardID == GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.scoreModeCard[i].code));
                }
            }
        }

        public void SetBestLeaderCard()
        {
            this.BestLeaderCards = new List<CardItem>(new CardItem[6]); // 바꿔야함. 8

            if (this.BestLeaderCards == null)
            {
                this.BestLeaderCards = new List<CardItem>(new CardItem[6]); // 바꿔야함. 8
            }

            if (GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.bestSonCards != null)
            {
                List<CardItem> listInt = new List<CardItem>();


                var bestCards = GameStorage.Instance.GetStorage<PlayerStorage>().PlayerDto.bestSonCards.ToList();

                bestCards.Sort((l, r) =>
                {
                    return (l.index - r.index);
                });

                if(bestCards != null && bestCards.Count > 0)
                {
                    for (int i = 0; i < bestCards.Count; i++)
                    {
                        this.BestLeaderCards[bestCards[i].index - 1] = (cardResource.Find(x => x.cardID == bestCards[i].code));
                    }
                }               
            }
        }

        // 장착한 RhythmLeaderCards 에 대한 등급 값.
        public float RhythmLeaderCardsGradeValue
        {
            get
            {
                float leaderCount = 0;
                float allPlusRank = 0;

                for (int i = 0; i < this.RhythmLeaderCards.Count; i++)
                {
                    if (this.RhythmLeaderCards[i] != null)
                    {
                        float rank = (float)this.RhythmLeaderCards[i].grade;

                        leaderCount++;
                        allPlusRank += rank;
                    }
                }

                if (leaderCount == 0)
                {
                    return 0;
                }

                float leaderCardsGrade = allPlusRank / leaderCount;

                return leaderCardsGrade;
            }
        }


        // 장착한 RhythmLeaderCards 에 대한 등급.
        public RhythmLeaderCardsGrade RhythmLeaderCardsGrade
        {
            get
            {
                float leaderCount = 0;
                float allPlusRank = 0;

                for (int i = 0; i < this.RhythmLeaderCards.Count; i++)
                {
                    if (this.RhythmLeaderCards[i] != null)
                    {
                        float rank = (float)this.RhythmLeaderCards[i].grade;

                        leaderCount++;
                        allPlusRank += rank;
                    }
                }

                if(leaderCount == 0)
                {
                    return RhythmLeaderCardsGrade.D;
                }

                float leaderCardsGrade = allPlusRank / leaderCount;

                return (RhythmLeaderCardsGrade)(((int)Math.Truncate(leaderCardsGrade)) + 1);
            }
        }

        public int ScoreMaxGaugeValue
        {
            get
            {
                if(RhythmLeaderCardsGrade == RhythmLeaderCardsGrade.S)
                {
                    return 0;
                }

                int value = SBDataSheet.Instance.RhythmScoreRank[(int)RhythmLeaderCardsGrade + 1].ScoreMaxGauge;
                return value;
            }
        }


        // 장착한 RhythmLeaderCards 에 대한 등급 추가 배율값.
        public double RhythmLeaderCardsGradeBonusValue
        {
            get
            {
                return SBDataSheet.Instance.RhythmScoreRank[(int)RhythmLeaderCardsGrade].ScoreRank;
            }
        }

        // 장착한 RhythmLeaderCards 에 대한 카드 테두리의 총 Life 감소 % 값.
        public double RhythmLeaderCardsLifeDecreasePercent
        {
            get
            {
                double allLifeDecreasePercent = 0;

                for (int i = 0; i < this.RhythmLeaderCards.Count; i++)
                {
                    if (this.RhythmLeaderCards[i] != null)
                    {                        
                        int frameCode = this.RhythmLeaderCards[i].GetPartPackageId((CardPartsType)0);

                        if (frameCode < 0) continue;
                        double value = SBDataSheet.Instance.CardFramePartsSon[frameCode].FrameShieldRatio;

                        allLifeDecreasePercent += value;
                    }
                }

                return allLifeDecreasePercent;
            }
        }

        /// <summary>
        /// N번째 리더 카드의 실드 퍼센트지 가져온다.
        /// </summary>
        /// <param name="cardIndex"></param>
        /// <returns></returns>
        public double RhythmLeaderCardLifeDecreasePercent(int cardIndex)
        {
            try
            {
                int frameCode = this.RhythmLeaderCards[cardIndex].GetPartPackageId((CardPartsType)0);
                if (frameCode < 0) return 0;
                
                double value = SBDataSheet.Instance.CardFramePartsSon[frameCode].FrameShieldRatio;
                return value;
            }
            catch (Exception ex) { return 0; }
        }

        // 장착한 RhythmLeaderCards 에 대한 카드 크리티컬 총 % 값.
        public double RhythmLeaderCardsAllCriticalPercent
        {
            get
            {
                double allCriticalPercent = 0;

                Dictionary<int, List<CardItem>> cardThemeDic = new Dictionary<int, List<CardItem>>();

                for (int i = 0; i < this.RhythmLeaderCards.Count; i++)
                {
                    if (this.RhythmLeaderCards[i] != null)
                    {

                        var themeCode = this.RhythmLeaderCards[i].ThemeData.Code;

                        if (cardThemeDic.ContainsKey(themeCode))
                        {
                            var cardList = cardThemeDic[themeCode];
                            cardList.Add(this.RhythmLeaderCards[i]);
                        }
                        else
                        {
                            List<CardItem> cardList = new List<CardItem>();
                            cardList.Add(this.RhythmLeaderCards[i]);
                            cardThemeDic.Add(themeCode, cardList);
                        }
                        // 맞는지 확인 필요.
                        // 1차로 만들어둠.
                        // 2장 이상 장착했을때 부터 크르티컬이 적용 되는거 같음. 수정 필요. - 2차로 수정함.
                        //double value = this.RhythmLeaderCards[i].ThemeData.GetThemeBonusCount()[0].ThemeCriticalRatio;

                        // allCriticalPercent += value;
                    }
                }

                foreach (KeyValuePair<int, List<CardItem>> item in cardThemeDic)
                {
                    if (item.Value.Count >= 2)
                    {
                        foreach (CardItem card in item.Value)
                        {
                            double value = card.ThemeData.GetThemeBonusCount()[0].ThemeCriticalRatio;

                            allCriticalPercent += value;
                        }
                    }
                }

                return allCriticalPercent;
            }
        }

        public double RhythmLeaderCardCriticalPercent(int cardIndex)
        {
            if (this.RhythmLeaderCards[cardIndex] == null) return 0;
            
            var themeCode = this.RhythmLeaderCards[cardIndex].CardData.ThemeCode;
            var themeBonusBundleCode = SBDataSheet.Instance.ThemeInfoSon[themeCode].ThemeBonusCount;
            var themeBonusSon = SBDataSheet.Instance.ThemeBonusSon.Values
                .Where(x => x.Bundle == themeBonusBundleCode)
                .ToList()
                .FirstOrDefault();

            if (themeBonusSon == null) return 0;
            return themeBonusSon.ThemeCriticalRatio;
        }

        public int RhythmLeaderCardsAllBonusScore
        {
            get
            {
                int allBonusScore = 0;

                for (int i = 0; i < this.RhythmLeaderCards.Count; i++)
                {
                    if (this.RhythmLeaderCards[i] != null)
                    {
                        // 맞는지 확인 필요.
                        int value = this.RhythmLeaderCards[i].CardNoteScore;                                                
                        allBonusScore += value;
                    }
                }

                return allBonusScore;
            }
        }

        public int RhythmLeaderCardLevelBonusScore(int cardIndex)
        {
            if (this.RhythmLeaderCards[cardIndex] == null) return 0;
            
            var currentCardNoteScore = this.RhythmLeaderCards[cardIndex].CardNoteScore;
            return currentCardNoteScore;
        }

        public int GetMaxCardLeveBonusScore()
        {
            var maxCardNoteScore = SBDataSheet.Instance.CardExpSon.Values.Last().CardNoteScore;
            return maxCardNoteScore;
        }


        public string BestCardLeader
        {
            get { return PlayerPrefs.GetString("BattleCardLeader", "0&0&0&0&0&0&0&0"); }
            set { PlayerPrefs.SetString("BattleCardLeader", value); }
        }        

        public void SetMyCardMainCardResource(List<CardItem> cardList)
        {
            this.myCardMainCardResource = cardList;
        }

        public void SetCardBookMainCardResource(List<CardItem> cardList)
        {
            this.cardBookMainCardResource = cardList;
        }

        /*public void ClearFilterSelectedList()
        {
            this.GradeSelectedList.Clear();
            this.LevelSelectedList.Clear();
            this.MemberSelectedList.Clear();
            this.ThemeSelectedList.Clear();
        }*/

        public MyCardStorage(SonCardDto[] cardDto)
        {
            // 마음대로 소팅하고 가지고노는 DisplayList
            this.cardResource = new List<CardItem>();

            // 내가 가지고 있는 카드 DisplayList
            this.myCardResource = new List<CardItem>();

            // 편하게 클라이언트에서 사용할수있게 만들어놓은 딕셔너리.
            this.MyCardDictionary = new Dictionary<int, CardItem>();

            // 미래에 나와야 할 카드
            this.futureCardResource = new List<CardItem>();

            // 정렬, 필터에 사용하는 내 카드 리스트.
            this.myCardMainCardResource = new List<CardItem>();

        
            this.cardBookMainCardResource = new List<CardItem>();

            this.LeaderCards = new List<CardItem>(new CardItem[3]);

            #region 카드 테스트로 넣어놓은 코드 

            // TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.
            // 1장.
            /*PartDto[] part = new PartDto[]
            {
                new PartDto(6, 2),
                new PartDto(7, 2),
            };

            Int32[] aw = new int[]
                {
                };

            CardDto card = new CardDto(1, 2, (int)CardGradeType.Emerald, aw, part, string.Empty, string.Empty, string.Empty);

            // 2장.
            part = new PartDto[]
            {
                new PartDto(1, 1),
                new PartDto(2, 2),
                new PartDto(3, 1),
                new PartDto(4, 2),
                new PartDto(5, 2),
                new PartDto(6, 2),
                new PartDto(7, 2),
                new PartDto(8, 3),
            };

            CardDto card2 = new CardDto(2, 9, (int)CardGradeType.Gold, aw,part, string.Empty, string.Empty, string.Empty);


            // 2장.
            part = new PartDto[]
            {
                new PartDto(1, 3),
                new PartDto(2, 3),
                new PartDto(3, 3),
                new PartDto(4, 3),
                new PartDto(6, 3),
                new PartDto(7, 3),
            };

            CardDto card3 = new CardDto(3, 13, (int)CardGradeType.Ruby, aw, part, string.Empty, string.Empty, string.Empty);

            cardDto = new CardDto[]
            {
                card,
                card2,
                card3,
            };
            */
            ////////////TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.TEST 로 넣어놓음.
            #endregion



            Dictionary<int, SonCardDto> dic = new Dictionary<int, SonCardDto>();

            if (cardDto != null)
            {
                dic = cardDto.ToDictionary(x => x.code);
            }

            foreach (var item in SBDataSheet.Instance.CardInfoSon.Values)
            {
                CardItem cardItem = null;

                if (dic.ContainsKey(item.Code))
                {
                    cardItem = new CardItem(dic[item.Code]);
                    myCardResource.Add(cardItem);

                    /*if(cardItem.Raw.delegatePos > 0)
                    {
                        this.SetLeaderCard(cardItem, cardItem.Raw.delegatePos);
                    }*/
                }
                else
                {
                    PartDto[] parts = new PartDto[]
                   {
                   };

                    int[] reward = new int[]
                    {

                    };

                    SonCardDto newCard = new SonCardDto((int)item.Code, 0, 0, (int)CardGradeType.None, reward, parts, string.Empty, string.Empty, string.Empty);
                    cardItem = new CardItem(newCard);
                }

                this.MyCardDictionary.Add(item.Code, cardItem);
            }

            var enumerator = this.MyCardDictionary.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var cardItem = enumerator.Current.Value;

                    if (SBTime.Instance.ServerTime >= cardItem.CardData.DT_CardOpen)
                    {
                        this.cardResource.Add(cardItem);

                        GameStorage.ThemeStorage.ThemeInfoMap[cardItem.CardData.ThemeCode].AddCardItem(cardItem);
                    }
                    else
                    {
                        this.futureCardResource.Add(cardItem);
                    }          
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }

            this.UpdateMyCardDataList();
            GameStorage.ThemeStorage.UpdateThemeInfoDataList();

            this.SetLeaderCard();
            this.SetBattleLeaderCard();
            this.SetBestLeaderCard();
            this.SetRhythmLeaderCard();
        }

        public void UpdateMyCardDataList()
        {
            myCardResource.Clear();

            var enumerator = this.MyCardDictionary.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var cardItem = enumerator.Current.Value;

                    if (cardItem.grade > CardGradeType.None)
                    {
                        this.myCardResource.Add(cardItem);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }
        }

        public void SetMySortCardDataList()
        {
            myCardMainCardResource.Clear();

            var enumerator = this.MyCardDictionary.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var cardItem = enumerator.Current.Value;

                    if (cardItem.grade > CardGradeType.None)
                    {
                        this.myCardMainCardResource.Add(cardItem);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }

        }

        public void CardListFilterling(ref List<CardItem> cardList, FilterType type, List<int>filterList)
        {
            if (filterList.Count == 0)
                return; 

            switch(type)
            {
                case FilterType.Grade:
                    cardList = cardList.FindAll(x => filterList.Contains((int)x.grade - 1));
                    break;

                case FilterType.Level:
                    cardList = cardList.FindAll(x => filterList.Contains((int)x.LevelSection -1));
                    break;

                case FilterType.Member:
                    cardList = cardList.FindAll(x => filterList.Contains((int)x.ArtistData.Code - 1));
                    break;

                case FilterType.Theme:

                   cardList = cardList.FindAll(x => filterList.Contains(this.ConvertThemeCodeToIndex((int)x.ThemeData.Code)));
                    break;
            }
        }

        public int ConvertThemeCodeToIndex(int code)
        {
            int index = -1;

            for (int i = 0; i < GameStorage.ThemeStorage.ThemeInfoDisplayList.Count; i++)
            {
                if(GameStorage.ThemeStorage.ThemeInfoDisplayList[i].ThemeData.Code == code)
                {
                    return i;             
                }
            }
            return index;
        }


        public void CheckFutureCard()
        {
            if (this.futureCardResource.Count > 0)
            {
                List<CardItem> newCard = new List<CardItem>();

                for (int i = 0; i < this.futureCardResource.Count; i++)
                {
                    if (SBTime.Instance.ServerTime >= this.futureCardResource[i].CardData.DT_CardOpen)
                    {
                        var item = this.futureCardResource[i];
                        this.cardResource.Add(item);

                        newCard.Add(item);
                    }
                }
                for (int i = 0; i < newCard.Count; i++)
                {
                    this.futureCardResource.Remove(newCard[i]);
                }

            }
        }


        public bool IsEquipCard(CardItem card)
        {
            bool isEquip = false;
            for (int i = 0; i < GameStorage.Instance.GetStorage<MyCardStorage>().LeaderCards.Count; i++)
            {
                if (GameStorage.Instance.GetStorage<MyCardStorage>().LeaderCards[i] == card)
                {
                    isEquip = true;
                }
            }

            return isEquip;
        }

        public bool IsEquipBattleCard(CardItem card)
        {
            bool isEquip = false;
            for (int i = 0; i < GameStorage.Instance.GetStorage<MyCardStorage>().BattleLeaderCards.Count; i++)
            {
                if (GameStorage.Instance.GetStorage<MyCardStorage>().BattleLeaderCards[i] == card)
                {
                    isEquip = true;
                }
            }

            return isEquip;
        }

        public bool IsEquipBestCard(CardItem card)
        {
            bool isEquip = false;
            for (int i = 0; i < GameStorage.Instance.GetStorage<MyCardStorage>().BestLeaderCards.Count; i++)
            {
                if (GameStorage.Instance.GetStorage<MyCardStorage>().BestLeaderCards[i] == card)
                {
                    isEquip = true;
                }
            }

            return isEquip;
        }
        
        public bool IsRhythmEquipCard(CardItem card)
        {
            bool isEquip = false;
            for (int i = 0; i < GameStorage.Instance.GetStorage<MyCardStorage>().RhythmLeaderCards.Count; i++)
            {
                if (GameStorage.Instance.GetStorage<MyCardStorage>().RhythmLeaderCards[i] == card)
                {
                    isEquip = true;
                }
            }

            return isEquip;
        }
        

        public bool IsAllEquip()
        {
            bool isAllEquip = true;

            for (int i = 0; i < this.LeaderCards.Count; i++)
            {
                if (this.LeaderCards[i] == null)
                {
                    isAllEquip = false;
                    break;
                }
            }

            return isAllEquip;
        }

        /*public void SetLeaderCard(CardItem card)
        {
            for (int i = 0; i < this.LeaderCards.Count; i++)
            {
                if (this.LeaderCards[i] == null)
                {
                    this.LeaderCards[i] = card;
                    break;
                }
            }
        }*/
        public void PreSetLeaderCard(CardItem card)
        {
            this.PreLeaderCards = this.LeaderCards.ToList();

            for (int i = 0; i < this.PreLeaderCards.Count; i++)
            {
                if (this.PreLeaderCards[i] == null)
                {
                    this.PreLeaderCards[i] = card;
                    break;
                }
            }
        }

        public void SetLeaderCard(CardItem card)
        {
            for (int i = 0; i < this.LeaderCards.Count; i++)
            {
                if (this.LeaderCards[i] == null)
                {
                    this.LeaderCards[i] = card;
                    break;
                }
            }
        }

        public void SetLeaderCard(List<CardItem> cardList)
        {
            this.LeaderCards = cardList;
          /*  for (int i = 0; i < this.LeaderCards.Count; i++)
            {
                if (this.LeaderCards[i] == null)
                {
                    this.LeaderCards[i] = card;
                    break;
                }
            }*/
        }
        public void SetRhythmLeaderCard(List<CardItem> cardList)
        {
            this.RhythmLeaderCards = cardList;
        }

        public void SetBattleLeaderCard(List<CardItem> cardList)
        {
            this.BattleLeaderCards = cardList;
        }

        public void SetBestLeaderCard(List<CardItem> cardList)
        {
            this.BestLeaderCards = cardList;
        }

        public int GetLeaderCardEmptyIndex()
        {
            for (int i = 0; i < this.LeaderCards.Count; i++)
            {
                if (this.LeaderCards[i] == null)
                {
                    return i + 1;
                }
            }

            return -1;
        }

        public int GetBattleLeaderCardEmptyIndex()
        {
            for (int i = 0; i < this.BattleLeaderCards.Count; i++)
            {
                if (this.BattleLeaderCards[i] == null)
                {
                    return i + 1;
                }
            }

            return -1;
        }
        
        public int GetRhythmLeaderCardEmptyIndex()
        {
            for (int i = 0; i < this.RhythmLeaderCards.Count; i++)
            {
                if (this.RhythmLeaderCards[i] == null)
                {
                    return i + 1;
                }
            }

            return -1;
        }

        public int GetBestLeaderCardEmptyIndex()
        {
            for (int i = 0; i < this.BestLeaderCards.Count; i++)
            {
                if (this.BestLeaderCards[i] == null)
                {
                    return i + 1;
                }
            }

            return -1;
        }

        public int GetLeaderCardCount()
        {
            int count = 0;
            for (int i = 0; i < this.LeaderCards.Count; i++)
            {
                if (this.LeaderCards[i] != null)
                {
                    count += 1;
                }
            }

            return count;
        }
        public int GetBattleLeaderCardCount()
        {
            int count = 0;
            for (int i = 0; i < this.BattleLeaderCards.Count; i++)
            {
                if (this.BattleLeaderCards[i] != null)
                {
                    count += 1;
                }
            }

            return count;
        }

        public int GetBestLeaderCardCount()
        {
            int count = 0;
            for (int i = 0; i < this.BestLeaderCards.Count; i++)
            {
                if (this.BestLeaderCards[i] != null)
                {
                    count += 1;
                }
            }

            return count;
        }
        public int GetRhythmLeaderCardCount()
        {
            int count = 0;
            for (int i = 0; i < this.RhythmLeaderCards.Count; i++)
            {
                if (this.RhythmLeaderCards[i] != null)
                {
                    count += 1;
                }
            }

            return count;
        }


        public int GetLeaderCardIndex(CardItem card)
        {
            for (int i = 0; i < this.LeaderCards.Count; i++)
            {
                if (this.LeaderCards[i] == null)
                {
                    if (this.LeaderCards[i] == card)
                    {
                        return i + 1;
                    }
                }
            }

            return -1;
        }
        public void PreReleaseLeaderCard(CardItem card)
        {
            this.PreLeaderCards = this.LeaderCards.ToList();

            for (int i = 0; i < this.PreLeaderCards.Count; i++)
            {
                if (this.PreLeaderCards[i] != null)
                {
                    if (this.PreLeaderCards[i] == card)
                    {
                        this.PreLeaderCards[i] = null;
                        break;
                    }
                }
            }
        }


        public void ReleaseLeaderCard(CardItem card)
        {
            for (int i = 0; i < this.LeaderCards.Count; i++)
            {
                if (this.LeaderCards[i] != null)
                {
                    if (this.LeaderCards[i] == card)
                    {
                        this.LeaderCards[i] = null;
                        break;
                    }
                }
            }
        }

        public void ReleaseAllLeader()
        {
            this.LeaderCards = new List<CardItem>(new CardItem[3]);
        }

        public void ReleaseAllBattleLeader()
        {
            this.BattleLeaderCards = new List<CardItem>(new CardItem[6]); // 바꿔야함. 8
        }

        public void ReleaseAllBestLeader()
        {
            this.BestLeaderCards = new List<CardItem>(new CardItem[6]); // 바꿔야함. 8
        }
        
        public void ReleaseAllRhythmLeader()
        {
            this.RhythmLeaderCards = new List<CardItem>(new CardItem[6]);
        }


        public void GetSortingCardList(ref List<CardItem> list)
        {
            list.Sort((l, r) =>
            {
                return (l.Level < r.Level) ? 1 : l.Level > r.Level ? -1 : 
                    l.grade < r.grade ? 1 : l.grade > r.grade ? -1 : 
                    l.DecoScore < r.DecoScore ? 1 : l.DecoScore > r.DecoScore ? -1 :
                    l.CardData.ThemeCode > r.CardData.ThemeCode ? 1 : l.CardData.ThemeCode < r.CardData.ThemeCode ? -1 :
                    l.CardData.UpdateIndex.CompareTo(r.CardData.UpdateIndex);
            });
        }

        public bool IsSameLeaderCards(int code)
        {
            switch (code)
            {
                case 1:
                    return IsEqualList(this.LeaderCards, this.PreLeaderCards);
                    break;
                case 2:
                    return IsEqualList(this.BattleLeaderCards, this.PreBattleLeaderCards);
                    break;
                case 3:
                    return IsEqualList(this.RhythmLeaderCards, this.PreRhythmLeaderCards);
                    break;
                default:
                    return false;
            }
        }
        
        public bool IsEqualList<T>(List<T> list1, List<T> list2)
        {
            var set1 = new HashSet<T>(list1);
            var set2 = new HashSet<T>(list2);

            return set1.SetEquals(set2);
        }
        
        public void PreAutoEuqip()
        {
            this.PreLeaderCards = this.LeaderCards.ToList();

            List<CardItem> list = new List<CardItem>();

            foreach (CardItem card in MyCardDictionary.Values)
            {
                list.Add(card);
            }

            this.GetSortingCardList(ref list);

            if (this.PreLeaderCards != null)
            {
                for (int j = 0; j < this.PreLeaderCards.Count; j++)
                {
                    if (list[j].grade > CardGradeType.None)
                    {
                        this.PreLeaderCards[j] = list[j];
                    }
                }
            }
        }


        public void PreAutoBattleEuqip()
        {
            this.PreBattleLeaderCards = this.BattleLeaderCards.ToList();

            List<CardItem> list = new List<CardItem>();

            foreach (CardItem card in MyCardDictionary.Values)
            {
                list.Add(card);
            }

            this.GetSortingCardList(ref list);

            if (this.PreBattleLeaderCards != null)
            {
                for (int j = 0; j < this.PreBattleLeaderCards.Count; j++)
                {
                    if (list[j].grade > CardGradeType.None)
                    {
                        this.PreBattleLeaderCards[j] = list[j];
                    }
                }
            }
        }
        
        public void PreAutoRhythmEquip()
        {
            this.PreRhythmLeaderCards = this.RhythmLeaderCards.ToList();

            List<CardItem> list = new List<CardItem>();

            foreach (CardItem card in MyCardDictionary.Values)
            {
                list.Add(card);
            }

            this.GetSortingCardList(ref list);

            if (this.PreRhythmLeaderCards != null)
            {
                for (int j = 0; j < this.PreRhythmLeaderCards.Count; j++)
                {
                    if (list[j].grade > CardGradeType.None)
                    {
                        this.PreRhythmLeaderCards[j] = list[j];
                    }
                }
            }
        }
        
        public CardDelegateListDto GetCurrnetBattleDelegateListDto()
        {
            List<CardDelegateDto> delegateDto = new List<CardDelegateDto>();

            for (int i = 0; i < PreBattleLeaderCards.Count; i++)
            {
                if (PreBattleLeaderCards[i] != null)
                {
                    CardDelegateDto dtd = new CardDelegateDto(PreBattleLeaderCards[i].cardID, i + 1);

                    delegateDto.Add(dtd);
                }
            }

            CardDelegateListDto listDto = new CardDelegateListDto(delegateDto.ToArray());

            return listDto;
        }


        public void PreAutoBestEuqip()
        {
            this.PreBestLeaderCards = this.BestLeaderCards.ToList();

            List<CardItem> list = new List<CardItem>();

            foreach (CardItem card in MyCardDictionary.Values)
            {
                list.Add(card);
            }

            list.Sort((l, r) =>
            {
                return (l.grade < r.grade) ? 1 : (l.grade > r.grade) ? -1 : l.CardData.UpdateIndex.CompareTo(r.CardData.UpdateIndex);
            });

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].grade > CardGradeType.None)
                {
                    if (!IsEquipBattleCard(list[i]))
                    {
                        if (this.PreBestLeaderCards != null)
                        {
                            for (int j = 0; j < this.PreBestLeaderCards.Count; j++)
                            {
                                if (this.PreBestLeaderCards[j] == null)
                                {
                                    this.PreBestLeaderCards[j] = list[i];
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }

        public void AutoEquip()
        {
            List<CardItem> list = new List<CardItem>();

            foreach (CardItem card in MyCardDictionary.Values)
            {
                list.Add(card);
            }

            this.GetSortingCardList(ref list);

            if (this.LeaderCards != null)
            {
                for (int j = 0; j < this.LeaderCards.Count; j++)
                {
                    if (list[j].grade > CardGradeType.None)
                    {
                        this.LeaderCards[j] = list[j];
                    }
                }
            }
        }

        public void AutoBattleEquip()
        {
            List<CardItem> list = new List<CardItem>();

            foreach (CardItem card in MyCardDictionary.Values)
            {
                list.Add(card);
            }

            this.GetSortingCardList(ref list);

            if (this.BattleLeaderCards != null)
            {
                for (int j = 0; j < this.BattleLeaderCards.Count; j++)
                {
                    if (list[j].grade > CardGradeType.None)
                    {
                        this.BattleLeaderCards[j] = list[j];
                    }
                }
            }
        }

        public void AutoBestEquip()
        {
            List<CardItem> list = new List<CardItem>();

            foreach (CardItem card in MyCardDictionary.Values)
            {
                list.Add(card);
            }

            list.Sort((l, r) =>
            {
                return (l.grade < r.grade) ? 1 : (l.grade > r.grade) ? -1 : l.CardData.UpdateIndex.CompareTo(r.CardData.UpdateIndex);
            });

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].grade > CardGradeType.None)
                {
                    if (!IsEquipBattleCard(list[i]))
                    {
                        if (this.BestLeaderCards != null)
                        {
                            for (int j = 0; j < this.BestLeaderCards.Count; j++)
                            {
                                if (this.BestLeaderCards[j] == null)
                                {
                                    this.BestLeaderCards[j] = list[i];
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }
        
        public void AutoRhythmEquip()
        {
            List<CardItem> list = new List<CardItem>();

            foreach (CardItem card in MyCardDictionary.Values)
            {
                list.Add(card);
            }

            this.GetSortingCardList(ref list);

            if (this.RhythmLeaderCards != null)
            {
                for (int j = 0; j < this.RhythmLeaderCards.Count; j++)
                {
                    if (list[j].grade > CardGradeType.None)
                    {
                        this.RhythmLeaderCards[j] = list[j];
                    }
                }
            }
        }

        public CardDelegateListDto GetAutoEuqipBestCardList()
        {
            List<CardItem> list = new List<CardItem>();

            foreach (CardItem card in MyCardDictionary.Values)
            {
                list.Add(card);
            }

            list.Sort((l, r) =>
            {
                return (l.grade < r.grade) ? 1 : (l.grade > r.grade) ? -1 : l.CardData.UpdateIndex.CompareTo(r.CardData.UpdateIndex);
            });

            List<int> emptyIndex = new List<int>();

            for (int i = 0; i < this.LeaderCards.Count; i++)
            {
                if (this.LeaderCards[i] == null)
                {
                    emptyIndex.Add(i + 1);
                }
            }

            List<CardDelegateDto> delegateDto = new List<CardDelegateDto>();

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].grade > CardGradeType.None)
                {
                    if (!IsEquipCard(list[i]))
                    {

                        CardDelegateDto dto = new CardDelegateDto(list[i].cardID, emptyIndex[0]);
                        delegateDto.Add(dto);

                        emptyIndex.RemoveAt(0);

                        if(emptyIndex.Count == 0)
                        {
                            break;
                        }
                    }
                }
            }

            CardDelegateListDto listDto = new CardDelegateListDto(delegateDto.ToArray());

            return listDto;

        }



        public CardDelegateListDto GetCardDelegateListDto()
        {
            CardDelegateDto[] dto = new CardDelegateDto[3]
            {
                new CardDelegateDto((LeaderCards[0] == null) ? -1 : LeaderCards[0].cardID, 1),
                new CardDelegateDto((LeaderCards[1] == null) ? -1 : LeaderCards[1].cardID, 2),
                new CardDelegateDto((LeaderCards[2] == null) ? -1 : LeaderCards[2].cardID, 3)
            };

            CardDelegateListDto listDto = new CardDelegateListDto(dto);

            return listDto;
        }

        public CardDelegateListDto GetCurrnetDelegateListDto()
        {
            List<CardDelegateDto> delegateDto = new List<CardDelegateDto>();

            for (int i = 0; i < PreLeaderCards.Count; i++)
            {
                if (PreLeaderCards[i] != null)
                {
                    CardDelegateDto dtd = new CardDelegateDto(PreLeaderCards[i].cardID, i + 1);

                    delegateDto.Add(dtd);
                }
            }

            CardDelegateListDto listDto = new CardDelegateListDto(delegateDto.ToArray());

            return listDto;
        }
        
        public CardDelegateListDto GetRhythmCurrentDelegateListDto()
        {
            List<CardDelegateDto> delegateDto = new List<CardDelegateDto>();

            for (int i = 0; i < PreRhythmLeaderCards.Count; i++)
            {
                if (PreRhythmLeaderCards[i] != null)
                {
                    CardDelegateDto dtd = new CardDelegateDto(PreRhythmLeaderCards[i].cardID, i + 1);

                    delegateDto.Add(dtd);
                }
            }

            CardDelegateListDto listDto = new CardDelegateListDto(delegateDto.ToArray());

            return listDto;
        }

        public CardDelegateListDto AllReleaseDelegateListDto()
        {
            List<CardDelegateDto> delegateDto = new List<CardDelegateDto>();

            for (int i = 0; i < LeaderCards.Count; i++)
            {
                if(LeaderCards[i] !=null)
                {
                    CardDelegateDto dtd = new CardDelegateDto(LeaderCards[i].cardID, -1);

                    delegateDto.Add(dtd);
                }       
            }

            CardDelegateListDto listDto = new CardDelegateListDto(delegateDto.ToArray());

            return listDto;
        }

        public CardDelegateListDto AllReleaseBattleDelegateListDto()
        {
            List<CardDelegateDto> delegateDto = new List<CardDelegateDto>();

            for (int i = 0; i < BattleLeaderCards.Count; i++)
            {
                if (BattleLeaderCards[i] != null)
                {
                    CardDelegateDto dtd = new CardDelegateDto(BattleLeaderCards[i].cardID, -1);

                    delegateDto.Add(dtd);
                }
            }

            CardDelegateListDto listDto = new CardDelegateListDto(delegateDto.ToArray());

            return listDto;
        }

        public CardDelegateListDto AllReleaseRhythmDelegateListDto()
        {
            List<CardDelegateDto> delegateDto = new List<CardDelegateDto>();

            for (int i = 0; i < RhythmLeaderCards.Count; i++)
            {
                if(RhythmLeaderCards[i] !=null)
                {
                    CardDelegateDto dtd = new CardDelegateDto(RhythmLeaderCards[i].cardID, -1);

                    delegateDto.Add(dtd);
                }       
            }

            CardDelegateListDto listDto = new CardDelegateListDto(delegateDto.ToArray());

            return listDto;
        }
        

        public int MaxRankCount
        {
            get
            {
                return SBDataSheet.Instance.GameConfig[14].integerValue;
            }
        }

        public void SetSelectedCard(CardItem card)
        {
            this.selectedCard = card;
        }

        public void SetDecoCard(CardItem card)
        {
            this.selectedDecoCard = card;
        }

        public void SetEnjoyCard(CardItem card)
        {
            this.enjoyCard = card;
        }


        public void CardListSorting(ref List<CardItem> cardList, SortType sortType, OrderType orderType)
        {
            switch(sortType)
            {
                case SortType.Acquired:
                    this.OnSortAcquired(ref cardList, orderType);
                    break;

                case SortType.Update:
                    OnSortUpdate(ref cardList, orderType);
                    break;

                case SortType.Grade:
                    this.OnSortGrade(ref cardList, orderType);
                    break;

                case SortType.Level:
                    this.OnSortLevel(ref cardList, orderType);
                    break;

                case SortType.BattleModeScore:
                    this.OnSortScore(ref cardList, orderType);
                    break;
            }
        }


        // 획득순.
        public void OnSortAcquired(ref List<CardItem> cardList, OrderType orderType)
        {
            if (orderType == OrderType.Asc)
            {
                cardList.Sort((l, r) =>
                {
                    return DateTime.Compare(l.AcquiredAtDateTime, r.AcquiredAtDateTime);
                });
            }
            else
            {
                cardList.Sort((l, r) =>
                {
                    return DateTime.Compare(r.AcquiredAtDateTime, l.AcquiredAtDateTime);
                });
            }
        }

        // 업데이트 순.
        public void OnSortUpdate(ref List<CardItem> cardList, OrderType orderType)
        {
            if (orderType == OrderType.Asc)
            {
                cardList.Sort((l, r) =>
                {
                    return (l.CardData.UpdateIndex - r.CardData.UpdateIndex);
                });
            }
            else
            {
                cardList.Sort((l, r) =>
                {
                    return (r.CardData.UpdateIndex - l.CardData.UpdateIndex);
                });
            }
        }

        // 등급 순.
        public void OnSortGrade(ref List<CardItem> cardList, OrderType orderType)
        {
            if (orderType == OrderType.Asc)
            {
                cardList.Sort((l, r) =>
                {
                    return (l.Raw.rank > r.Raw.rank) ? 1 : (l.Raw.rank < r.Raw.rank) ? -1 : l.CardData.UpdateIndex.CompareTo(r.CardData.UpdateIndex);
                });
            }
            else
            {
                cardList.Sort((l, r) =>
                {
                    return (l.Raw.rank < r.Raw.rank) ? 1 : (l.Raw.rank > r.Raw.rank) ? -1 : l.CardData.UpdateIndex.CompareTo(r.CardData.UpdateIndex);
                });
            }
        }


        // 레벨 순.
        public void OnSortLevel(ref List<CardItem> cardList, OrderType orderType)
        {
            if (orderType == OrderType.Asc)
            {
                cardList.Sort((l, r) =>
                {
                    return (l.Raw.level > r.Raw.level) ? 1 : (l.Raw.level < r.Raw.level) ? -1 :(l.Raw.exp > r.Raw.exp) ? 1 : (l.Raw.exp < r.Raw.exp) ? -1 : l.CardData.UpdateIndex.CompareTo(r.CardData.UpdateIndex);
                });
            }
            else
            {
                cardList.Sort((l, r) =>
                {
                    return (l.Raw.level < r.Raw.level) ? 1 : (l.Raw.level > r.Raw.level) ? -1 : (l.Raw.exp < r.Raw.exp) ? 1 : (l.Raw.exp > r.Raw.exp) ? -1 : l.CardData.UpdateIndex.CompareTo(r.CardData.UpdateIndex);
                });
            }
        }

        // 배틀모드 스코어 순.
        public void OnSortScore(ref List<CardItem> cardList, OrderType orderType)
        {
            // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!수정 필요. 임시로 복사한 코드.
            if (orderType == OrderType.Asc)
            {
                cardList.Sort((l, r) =>
                {
                    return (l.BlockRemoveScore * l.GradeRatio > r.BlockRemoveScore*r.GradeRatio) ? 1 : (l.BlockRemoveScore*l.GradeRatio < r.BlockRemoveScore*r.GradeRatio) ? -1 : l.CardData.UpdateIndex.CompareTo(r.CardData.UpdateIndex);
                });
            }
            else
            {
                cardList.Sort((l, r) =>
                {
                    return (l.BlockRemoveScore*l.GradeRatio < r.BlockRemoveScore*r.GradeRatio) ? 1 : (l.BlockRemoveScore*l.GradeRatio > r.BlockRemoveScore*r.GradeRatio) ? -1 : l.CardData.UpdateIndex.CompareTo(r.CardData.UpdateIndex);
                });
            }
        }


        public void OnOrderUpdateAsc()
        {
            this.cardResource.Sort((l, r) =>
            {
                return (l.CardData.UpdateIndex - r.CardData.UpdateIndex);
            });
        }

        public void OnOrderUpdateDesc()
        {
            this.cardResource.Sort((l, r) =>
            {
                return (r.CardData.UpdateIndex - l.CardData.UpdateIndex);
            });
        }

        public void OnOrderGradeAsc()
        {
            this.cardResource.Sort((l, r) =>
            {
                return (l.Raw.rank > r.Raw.rank) ? 1 : (l.Raw.rank < r.Raw.rank) ? -1 : l.CardData.UpdateIndex.CompareTo(r.CardData.UpdateIndex);
            });
        }

        public void OnOrderGradeDesc()
        {
            this.cardResource.Sort((l, r) =>
            {
                return (l.Raw.rank < r.Raw.rank) ? 1 : (l.Raw.rank > r.Raw.rank) ? -1 : l.CardData.UpdateIndex.CompareTo(r.CardData.UpdateIndex);
            });
        }



        public WWWFile.DownloadPath GetPartsPath(int bundleId, CardPartsType parts, SizeType type)
        {
            if (bundleId == -1)
            {
                return null;
            }

            // 해당 셋트의 카드 프레임 코드들.
            var cardFrames = SBDataSheet.Instance.GetCardFrameBundleSonListByBundle(bundleId);

            //배경 카드 프레임.
            var cardFrame = cardFrames.Find(x => x.PartsType == (int)parts);
            var stringPath = cardFrame.GetCardFramePartsSonByPartsCode().GetCardFrameResourceByResource().ImageAddress;
            string path = string.Empty;
            switch (type)
            {
                case SizeType.Small:
                    path = AssetPathController.PATH_FOLDER_ASSETS + stringPath.Replace(".png", SmallImage); //stringPath + SmallImage;

                    break;

                case SizeType.Large:
                    path = AssetPathController.PATH_FOLDER_ASSETS + stringPath + LargeImage;
                    break;
            }
            return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, path);
        }

        public WWWFile.DownloadPath GetPartsIconPathByBundleId(int bundleId, CardPartsType parts)
        {
            if (bundleId == -1)
            {
                return null;
            }

            // 해당 셋트의 카드 프레임 코드들.
            var cardFrames = SBDataSheet.Instance.GetCardFrameBundleSonListByBundle(bundleId);

            //배경 카드 프레임.
            var cardFrame = cardFrames.Find(x => x.PartsType == (int)parts);

            if (cardFrame == null)
                return null;

            var stringPath = cardFrame.GetCardFramePartsSonByPartsCode().GetCardExtraResourceByIconImage().Address;
            string path = string.Empty;

            path = AssetPathController.PATH_FOLDER_ASSETS + stringPath.Replace(".png", SmallImage); //stringPath + SmallImage;

            return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, path);
        }

        public WWWFile.DownloadPath GetPartsIconPathByCode(int code, CardPartsType parts)
        {
            var stringPath = SBDataSheet.Instance.CardFramePartsSon[code].GetCardExtraResourceByIconImage().Address;//cardFrame.GetCardFramePartsByPartsCode().GetCardExtraResourceByIconImage().Address;
            string path = string.Empty;

            path = AssetPathController.PATH_FOLDER_ASSETS + stringPath.Replace(".png", SmallImage); // stringPath + SmallImage;

            return new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, path);
        }

        public CardFramePartsSon GetCardFramePartsData(int bundleId, CardPartsType parts)
        {
            if (bundleId == -1)
            {
                return null;
            }

            var cardFrames = SBDataSheet.Instance.GetCardFrameBundleSonListByBundle(bundleId);

            var cardFrame = cardFrames.Find(x => x.PartsType == (int)parts);

            if (cardFrame == null)
                return null;

            var data = cardFrame.GetCardFramePartsSonByPartsCode();

            return data;
        }


        /*public bool IsPartOpen(CardGradeType grade, CardPartsType type)
        {
            return (grade >= (CardGradeType)SBDataSheet.Instance.CardPartsInfo[(int)type].GetCardGradeByGrade().Code);
        }*/

        public bool IsPartOpen(int level, CardPartsType type)
        {
            return (level >= SBDataSheet.Instance.CardPartsInfoSon[(int)type].OpenLevel);
        }

        public CardPartsInfoSon GetCardPartsInfoByIndex(int orderIndex)
        {
            foreach (CardPartsInfoSon info in SBDataSheet.Instance.CardPartsInfoSon.Values)
            {
                if (info.OrderIndex == orderIndex)
                {
                    return info;
                }
            }
            return null;
        }

        public CardGradeType HighestGrade
        {
            get
            {
                return (CardGradeType)SBDataSheet.Instance.GameConfig[14].integerValue;// SBDataSheet.Instance.CardGrade.Values.Last().Code;
            }
        }

        public int GradeMaxValue
        {
            get
            {
                return SBDataSheet.Instance.GameConfig[14].integerValue;
            }
        }

        public int AllCardCount
        {
            get
            {
               return this.cardResource.Count;
            }
        }


        public int MyCardCount
        {
            get
            {
                return this.myCardResource.Count;
            }
        }
    }

    public class ProfileStorage : Storage
    {
        public ProfileStorage() { }

        public Profile GetProfileData(Int32 playerDtoProfileCode)
        {
            try
            {
                return SBDataSheet.Instance.Profile[playerDtoProfileCode];
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public ProfileResource GetProfileResourceData(Int32 playerDtoProfileCode)
        {
            try
            {
                int connectionCode = SBDataSheet.Instance.ItemProduction[playerDtoProfileCode].ConnectCode;
                return SBDataSheet.Instance.Profile[connectionCode].GetProfileResourceByImage();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ProfileResource> GetProfilePoolResources()
        {
            var list = SBDataSheet.Instance.ProfileResource.Values.ToList();
            return list;
        }

        public List<Profile> GetProfileList()
        {
            var list = SBDataSheet.Instance.Profile.Values.ToList();

            list.Sort((l, r) =>
            {
                return (l.OderIndex - r.OderIndex);
            });

            return list;
        }

        public string GetProfileImagePath(Int32 playerDtoProfileCode)
        {
            try
            {
                var imageResourceData = SBDataSheet.Instance
                    .Profile[playerDtoProfileCode]
                    .GetProfileResourceByImage();

                string path = AssetPathController.PATH_FOLDER_ASSETS + imageResourceData.Address;// + ".png";
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string GetProfileImagePath(ProfileResource profileResource)
        {
            string path = AssetPathController.PATH_FOLDER_ASSETS + profileResource.Address;// + ".png";
            return path;
        }
    }
    
    public class ProfileSonStorage : Storage
    {
        public ProfileSonStorage() { }

        public ProfileSon GetProfileData(Int32 playerDtoProfileCode)
        {
            try
            {
                return SBDataSheet.Instance.ProfileSon[playerDtoProfileCode];
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public ProfileResource GetProfileResourceData(Int32 playerDtoProfileCode)
        {
            try
            {
                int connectionCode = SBDataSheet.Instance.ItemProduction[playerDtoProfileCode].ConnectCode;
                return SBDataSheet.Instance.ProfileSon[connectionCode].GetProfileResourceByImage();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ProfileResource> GetProfilePoolResources()
        {
            var list = SBDataSheet.Instance.ProfileResource.Values.ToList();
            return list;
        }

        public List<ProfileSon> GetProfileList()
        {
            var list = SBDataSheet.Instance.ProfileSon.Values.ToList();

            list.Sort((l, r) =>
            {
                return (l.OderIndex - r.OderIndex);
            });

            return list;
        }

        public string GetProfileImagePath(Int32 playerDtoProfileCode)
        {
            try
            {
                var imageResourceData = SBDataSheet.Instance
                    .ProfileSon[playerDtoProfileCode]
                    .GetProfileResourceByImage();

                string path = AssetPathController.PATH_FOLDER_ASSETS + imageResourceData.Address;// + ".png";
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string GetProfileImagePath(ProfileResource profileResource)
        {
            string path = AssetPathController.PATH_FOLDER_ASSETS + profileResource.Address;// + ".png";
            return path;
        }
    }
    public class IDCardInfoStorage : Storage
    {
        public IDCardInfoStorage() { }

        public IDCardInfoSon GetIDCardData(Int32 playerDtoCardCode)
        {
            try
            {
                return SBDataSheet.Instance.IDCardInfoSon[playerDtoCardCode];
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public IDCardResourceSon GetIDCardeResourceData(Int32 playerDtoProfileCode)
        {
            try
            {
                int connectionCode = SBDataSheet.Instance.ItemProduction[playerDtoProfileCode].ConnectCode;
                return SBDataSheet.Instance.IDCardInfoSon[connectionCode].GetIDCardResourceSonByImage();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<IDCardResourceSon> GetIDCardPoolResources()
        {
            var list = SBDataSheet.Instance.IDCardResourceSon.Values.ToList();
            return list;
        }

        public List<IDCardInfoSon> GetIDCardist()
        {
            var list = SBDataSheet.Instance.IDCardInfoSon.Values.ToList();

            list.Sort((l, r) =>
            {
                return (l.OderIndex - r.OderIndex);
            });

            return list;
        }

        public string GetIDCardImagePath(Int32 playerDtoIDCardCode)
        {
            try
            {
                var imageResourceData = SBDataSheet.Instance
                    .IDCardInfoSon[playerDtoIDCardCode]
                    .GetIDCardResourceSonByImage();

                string path = AssetPathController.PATH_FOLDER_ASSETS + imageResourceData.Address;// + ".png";
                return path;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string GetIDCardImagePath(IDCardResourceSon idCardResource)
        {
            string path = AssetPathController.PATH_FOLDER_ASSETS + idCardResource.Address;// + ".png";
            return path;
        }
    }

    public class StoreStorage : Storage
    {
        public Dictionary<int, RecommendStoreData> RecommendStoreMap { get; private set; }
        public List<RecommendStoreData> RecommendStoreDisplayList { get; private set; }
        public List<RecommendStoreData> RecommendStoreBuyableDisplayList { get; private set; }
        public List<RecommendStoreData> RecommendStoreHideList { get; private set; }


        public Dictionary<int, GoldStoreData> GoldStoreMap { get; private set; }
        public List<GoldStoreData> GoldStoreDisplayList { get; private set; }


        public Dictionary<int, DiamondStoreData> DiamondStoreMap { get; private set; }
        public List<DiamondStoreData> DiamondStoreDisplayList { get; private set; }



        public Dictionary<int, MileageStoreData> MileageStoreMap { get; private set; }
        public List<MileageStoreData> MileageStoreDisplayList { get; private set; }

        public int CurrentMileageStoreCode = 0;


        public Dictionary<int, CardFrameGachaData> CardFrameGachaMap { get; private set; }
        public List<CardFrameGachaData> CardFrameGachaDisplayList { get; private set; }


        public Dictionary<int, CardGachaData> CardGachaMap { get; private set; }
        public List<CardGachaData> CardGachaDisplayList { get; private set; }

        public StoreStorage()
        {
            //////////////////////// 추천 상점.ca
            var recommendStoreSheetData = SBDataSheet.Instance.RecommendStore;

            RecommendStoreMap = new Dictionary<int, RecommendStoreData>();

            foreach (RecommendStore data in recommendStoreSheetData.Values)
            {
                RecommendStoreData storeData = new RecommendStoreData(data);
                RecommendStoreMap.Add(data.Code, storeData);

                if (data.InAppBool)
                {
                    // 구독 상품이 아니면.
                    if ((RecommendProductType)data.GoodsType != RecommendProductType.Subscription)
                    {
                        if (Application.platform == RuntimePlatform.Android)
                        {
                            PurchaseController.AddProduct(data.GoogleSku, UnityEngine.Purchasing.ProductType.Consumable, data.InAppPriceKo);
                        }
                        else if (Application.platform == RuntimePlatform.IPhonePlayer)
                        {
                            PurchaseController.AddProduct(data.AppleSku, UnityEngine.Purchasing.ProductType.Consumable, data.InAppPriceKo);
                        }
                    }
                    // 구독 상품이면.
                    else
                    {
                        if (Application.platform == RuntimePlatform.Android)
                        {
                            string skuMonth = SBDataSheet.Instance.GetMembershipInfoListByBundle(data.MembershipCode).Find(x => x.BillingCycleMonth.Equals(1)).GoogleSku;
                            string skuYear = SBDataSheet.Instance.GetMembershipInfoListByBundle(data.MembershipCode).Find(x => x.BillingCycleMonth.Equals(12)).GoogleSku;

                            PurchaseController.AddProduct(skuMonth, UnityEngine.Purchasing.ProductType.Subscription, data.InAppPriceKo);
                            PurchaseController.AddProduct(skuYear, UnityEngine.Purchasing.ProductType.Subscription, data.InAppPriceKo);
                        }
                        else if (Application.platform == RuntimePlatform.IPhonePlayer)
                        {
                            string skuMonth = SBDataSheet.Instance.GetMembershipInfoListByBundle(data.MembershipCode).Find(x => x.BillingCycleMonth.Equals(1)).AppleSku;
                            string skuYear = SBDataSheet.Instance.GetMembershipInfoListByBundle(data.MembershipCode).Find(x => x.BillingCycleMonth.Equals(12)).AppleSku;

                            PurchaseController.AddProduct(skuMonth, UnityEngine.Purchasing.ProductType.Subscription, data.InAppPriceKo);
                            PurchaseController.AddProduct(skuYear, UnityEngine.Purchasing.ProductType.Subscription, data.InAppPriceKo);
                        }
                    }
                }

            }

            UpdateRecommendStoreDataList();


            ///////////////////// 골드.
            var goldStoreSheetData = SBDataSheet.Instance.GoldStore;

            GoldStoreMap = new Dictionary<int, GoldStoreData>();

            foreach (GoldStore data in goldStoreSheetData.Values)
            {
                GoldStoreData storeData = new GoldStoreData(data);
                GoldStoreMap.Add(data.Code, storeData);
            }

            UpdateGoldStoreDataList();


            ///////////////////// 다이아몬드.
            var diamondStoreSheetData = SBDataSheet.Instance.DiaStore;

            DiamondStoreMap = new Dictionary<int, DiamondStoreData>();

            foreach (DiaStore data in diamondStoreSheetData.Values)
            {
                DiamondStoreData storeData = new DiamondStoreData(data);
                DiamondStoreMap.Add(data.Code, storeData);

                if (data.InAppBool)
                {
                    if (Application.platform == RuntimePlatform.Android)
                    {
                        PurchaseController.AddProduct(data.GoogleSku, UnityEngine.Purchasing.ProductType.Consumable, data.InAppPriceKo);
                    }
                    else if (Application.platform == RuntimePlatform.IPhonePlayer)
                    {
                        PurchaseController.AddProduct(data.AppleSku, UnityEngine.Purchasing.ProductType.Consumable, data.InAppPriceKo);
                    }
                }
            }

            UpdateDiamondStoreDataList();


            ///////////////////// 마일리지
            var mileageStoreSheetData = SBDataSheet.Instance.MileageStore;

            MileageStoreMap = new Dictionary<int, MileageStoreData>();

            foreach (MileageStore data in mileageStoreSheetData.Values)
            {
                MileageStoreData storeData = new MileageStoreData(data);
                MileageStoreMap.Add(data.Code, storeData);
            }

            UpdateMileageStoreDataList();


            //////////////////// 프레임 가차.
            ///
            var cardFrameGachaSheetData = SBDataSheet.Instance.CardFrameGachaSon;

            CardFrameGachaMap = new Dictionary<int, CardFrameGachaData>();

            foreach (CardFrameGachaSon data in cardFrameGachaSheetData.Values)
            {
                CardFrameGachaData storeData = new CardFrameGachaData(data);
                CardFrameGachaMap.Add(data.Code, storeData);
            }

            UpdateCardFrameGachaDataList();

            ////////////////////카드 가차.

            var cardGachaSheetData = SBDataSheet.Instance.CardGachaSon;

            CardGachaMap = new Dictionary<int, CardGachaData>();

            foreach (CardGachaSon data in cardGachaSheetData.Values)
            {
                CardGachaData storeData = new CardGachaData(data);
                CardGachaMap.Add(data.Code, storeData);
            }

            UpdateCardGachaDataList();
        }



        public class RecommendStoreData
        {
            public RecommendStore StoreData;

            public int Code { get { return this.StoreData.Code; } }

            public int OrderIndex { get { return this.StoreData.OrderIndex; } }

            public int GoodsType { get { return this.StoreData.GoodsType; } }

            public int CurrencyItem { get { return this.StoreData.CurrencyItem; } }

            public int GoodsPrice { get { return this.StoreData.GoodsPrice; } }
            
            public int AppearPopup { get { return this.StoreData.AppearPopUp; } }
            
            // 더 추가하면 된다.....

            public DateTime SellStartAt { get { return this.StoreData.DT_SellStartAt; } }

            public DateTime SellEndAt { get { return IsMaxValueDateTime(this.StoreData.DT_SellEndAt) ? DateTime.MaxValue : this.StoreData.DT_SellEndAt; } }

            // 에셋 데이터 에서 NULL 이면 1970.1.1 오전 9시로 온다. DateTime.UnixEpoch 는 1970.1.1 오전 0시라 비교하기 애매
            bool IsMaxValueDateTime(DateTime date)
            {
                bool isMaxValue = false;

                if (date.Year == 1970 && date.Month == 1 && date.Day == 1)
                {
                    isMaxValue = true;
                }

                return isMaxValue;
            }


            public WWWFile.DownloadPath ProductImagePath
            {
                get
                {
                     return TextureController.GetTexturePath(this.StoreData.GetStoreResourceByBannerImage());
                }
            }


            public bool InAppBool { get { return this.StoreData.InAppBool; } }

            public string Sku
            {
                get
                {
                    if (Application.platform == RuntimePlatform.Android)
                    {
                        return this.StoreData.GoogleSku;
                    }
                    else if (Application.platform == RuntimePlatform.IPhonePlayer)
                    {
                        return this.StoreData.AppleSku;
                    }
                    else
                    {
                        return string.Empty;
                    }
                }
            }

            public RecommendStoreData(RecommendStore data)
            {
                this.StoreData = data;
            }

            public bool IsDisplayed(DateTime now)
            {
                bool isDisplayed = false;

                if(now >= this.SellStartAt && now < this.SellEndAt)
                {
                    isDisplayed = true;
                }

                return isDisplayed;
            }

            public bool IsFuture(DateTime now)
            {
                bool isFuture = false;

                if (now < this.SellStartAt && now < this.SellEndAt)
                {
                    isFuture = true;
                }

                return isFuture;
            }
        }

        public class GoldStoreData
        {
            public GoldStore StoreData;

            public GoldStoreData(GoldStore data)
            {
                this.StoreData = data;
            }

            public int Code { get { return this.StoreData.Code; } }

            public int OrderIndex { get { return this.StoreData.OrderIndex; } }

            public int CurrencyItem { get { return this.StoreData.CurrencyItem; } }

            public int GoodsPrice { get { return this.StoreData.GoodsPrice; } }

            public WWWFile.DownloadPath ProductImagePath
            {
                get
                {
                    return TextureController.GetTexturePath(this.StoreData.GetStoreResourceByGoodsImage()); 
                }
            }
        }

        public class DiamondStoreData
        {
            public DiaStore StoreData;

            public DiamondStoreData(DiaStore data)
            {
                this.StoreData = data;
            }

            public int Code { get { return this.StoreData.Code; } }

            public int OrderIndex { get { return this.StoreData.OrderIndex; } }

            public int InAppPriceKo { get { return this.StoreData.InAppPriceKo; } }

            public int InAppPriceEn { get { return this.StoreData.InAppPriceEn; } }

            public bool InAppBool { get { return this.StoreData.InAppBool; } }
            
            public int GoodsBannerImage { get { return this.StoreData.GoodsBannerImage; } }

            public string Sku
            {
                get
                {
                    if(Application.platform == RuntimePlatform.Android)
                    {
                        return this.StoreData.GoogleSku;
                    }
                    else if (Application.platform == RuntimePlatform.IPhonePlayer)
                    {
                        return this.StoreData.AppleSku;
                    }
                    else
                    {
                        return string.Empty;
                    }
                }
            }

            public WWWFile.DownloadPath ProductImagePath
            {
                get
                {
                    return TextureController.GetTexturePath(this.StoreData.GetStoreResourceByGoodsImage());    
                }
            }

            public WWWFile.DownloadPath GoodsBannerImagePath
            {
                get
                {
                    return TextureController.GetTexturePath(this.StoreData.GetStoreResourceByGoodsBannerImage());
                }
            }
        }


        public class MileageStoreData
        {
            public MileageStore StoreData;

            public MileageStoreData(MileageStore data)
            {
                this.StoreData = data;
            }

            public int Code { get { return this.StoreData.Code; } }

            public int Bundle { get { return this.StoreData.Bundle; } }

            public int OrderIndex { get { return this.StoreData.OrderIndex; } }

            public int CurrencyItem { get { return this.StoreData.CurrencyItem; } }

            public int GoodsPrice { get { return this.StoreData.GoodsPrice; } }

            public string Title { get { return LocaleController.GetLocale(SBDataSheet.Instance.ItemProduction[this.StoreData.ProvideItem].GetItemLocaleByNameLocale()); } }

            public WWWFile.DownloadPath ProductImagePath
            {
                get
                {
                    return TextureController.GetTexturePath(this.StoreData.GetStoreResourceByGoodsImage());
                }
            }

            public WWWFile.DownloadPath ItemIconPath
            {            
                get
                {
                    return TextureController.GetTexturePath(SBDataSheet.Instance.ItemProduction[this.StoreData.ProvideItem].GetItemResourceByIconImage());    
                }
            }


        }

        public class CardFrameGachaData
        {
            public CardFrameGachaSon StoreData;

            public CardFrameGachaData(CardFrameGachaSon data)
            {
                this.StoreData = data;
            }

            public int Code { get { return this.StoreData.Code; } }

            public int OrderIndex { get { return this.StoreData.OrderIndex; } }

            public DateTime SellStartAt { get { return this.StoreData.DT_SellStartAt; } }

            public DateTime SellEndAt { get { return IsMaxValueDateTime(this.StoreData.DT_SellEndAt)  ? DateTime.MaxValue : this.StoreData.DT_SellEndAt; } }


            public bool IsRedDot
            {
                get
                {
                    return !DotController.ContainsPackage(this.Code);
                }
            }

            // 에셋 데이터 에서 NULL 이면 1970.1.1 오전 9시로 온다. DateTime.UnixEpoch 는 1970.1.1 오전 0시라 비교하기 애매
            bool IsMaxValueDateTime(DateTime date)
            {
                bool isMaxValue = false;
                
                if(date.Year == 1970 && date.Month == 1 && date.Day == 1)
                {
                    isMaxValue = true;
                }

                return isMaxValue;
            }

            public WWWFile.DownloadPath ProductBannerImagePath
            {
                get
                {
                    return TextureController.GetTexturePath(this.StoreData.GetGachaResourceByBannerImage());    
                }
            }

            public WWWFile.DownloadPath ProductMainImagePath
            {
                get
                {
                    return TextureController.GetTexturePath(this.StoreData.GetGachaResourceByMainImage());
                }
            }

        }

        public class CardGachaData
        {
            public CardGachaSon StoreData;

            public CardGachaData(CardGachaSon data)
            {
                this.StoreData = data;
            }

            public int Code { get { return this.StoreData.Code; } }

            public int OrderIndex { get { return this.StoreData.OrderIndex; } }

            public DateTime SellStartAt { get { return this.StoreData.DT_SellStartAt; } }

            public DateTime SellEndAt { get { return IsMaxValueDateTime(this.StoreData.DT_SellEndAt) ? DateTime.MaxValue : this.StoreData.DT_SellEndAt; } }

            // 에셋 데이터 에서 NULL 이면 1970.1.1 오전 9시로 온다. DateTime.UnixEpoch 는 1970.1.1 오전 0시라 비교하기 애매
            bool IsMaxValueDateTime(DateTime date)
            {
                bool isMaxValue = false;

                if (date.Year == 1970 && date.Month == 1 && date.Day == 1)
                {
                    isMaxValue = true;
                }

                return isMaxValue;
            }

            public WWWFile.DownloadPath ProductImagePath
            {
                get
                {
                    return TextureController.GetTexturePath(this.StoreData.GetGachaResourceByMainImage()); 
                }
            }

        }

        public void UpdateRecommendStoreDataList()
        {
            List<RecommendStoreData> datas = new List<RecommendStoreData>();

            var enumerator = RecommendStoreMap.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var data = enumerator.Current.Value;
                    datas.Add(data);
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }

            datas.Sort((l, r) =>
            {
                return (l.OrderIndex - r.OrderIndex);
            });

            DateTime now = SBTime.Instance.ServerTime;

            RecommendStoreDisplayList = new List<RecommendStoreData>();
            RecommendStoreHideList = new List<RecommendStoreData>();
            RecommendStoreBuyableDisplayList = new List<RecommendStoreData>();

            for (int i = 0; i < datas.Count; i++)
            {
                try
                {
                    var data = datas[i];

                    if (data.IsDisplayed(now))
                    {
                        bool access = false;

                        switch((RecommendAccessType)data.StoreData.GoodsAccessType)
                        {
                            case RecommendAccessType.All:
                                access = true;
                                break;

                            case RecommendAccessType.Subscription:
                                //access = true;

                                // 구독자면 True, False 처리 해야함.
                                break;

                            case RecommendAccessType.Level:

                                if( GameStorage.PlayerStorage.GetCurrentNormalStageLevel >= data.StoreData.GoodsAccessMin)
                                {
                                    access = true;
                                }
                                break;
                        }

                        if (access)
                        {
                            bool isSoldOut = false;

                            // 하루 구매제한.
                            if (data.StoreData.BuyLimitPerDay > 0)
                            {
                                int buyCount = (int)GameStorage.PlayerStorage.GetRecommendStoreCounting(data.Code).daily;

                                if ((data.StoreData.BuyLimitPerDay - buyCount) <= 0)
                                {
                                    isSoldOut = true;
                                }

                            }

                            // 계정당 횟수 제한.
                            if (data.StoreData.BuyLimitPerAccount > 0)
                            {
                                // 쿨타임이 있음.
                                if (data.StoreData.GoodsCoolTime > 0)
                                {
                                    int buyCount = (int)GameStorage.PlayerStorage.GetRecommendStoreCounting(data.Code).inResetCycle;

                                    if ((data.StoreData.BuyLimitPerAccount - buyCount) <= 0)
                                    {
                                        isSoldOut = true;
                                    }
                                }
                                else
                                {
                                    int buyCount = (int)GameStorage.PlayerStorage.GetRecommendStoreCounting(data.Code).total;

                                    if ((data.StoreData.BuyLimitPerAccount - buyCount) <= 0)
                                    {
                                        isSoldOut = true;
                                    }
                                }                               
                            }

                            if (!isSoldOut)
                            {
                                RecommendStoreDisplayList.Add(data);
                            }
                        }
                    }
                    else if(data.IsFuture(now))
                    {
                        RecommendStoreHideList.Add(data);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }
        }

        public void UpdateGoldStoreDataList()
        {
            List<GoldStoreData> datas = new List<GoldStoreData>();

            var enumerator = GoldStoreMap.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var data = enumerator.Current.Value;
                    datas.Add(data);
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }

            datas.Sort((l, r) =>
            {
                return (l.OrderIndex - r.OrderIndex);
            });

            GoldStoreDisplayList = new List<GoldStoreData>();

            for (int i = 0; i < datas.Count; i++)
            {
                try
                {
                    var data = datas[i];

                    GoldStoreDisplayList.Add(data);

                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }
        }

        public void UpdateDiamondStoreDataList()
        {
            List<DiamondStoreData> datas = new List<DiamondStoreData>();

            var enumerator = DiamondStoreMap.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var data = enumerator.Current.Value;
                    datas.Add(data);
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }

            datas.Sort((l, r) =>
            {
                return (l.OrderIndex - r.OrderIndex);
            });

            DiamondStoreDisplayList = new List<DiamondStoreData>();

            for (int i = 0; i < datas.Count; i++)
            {
                try
                {
                    var data = datas[i];

                    DiamondStoreDisplayList.Add(data);
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }
        }


        public void UpdateMileageStoreDataList()
        {
            List<MileageStoreData> datas = new List<MileageStoreData>();

            var enumerator = MileageStoreMap.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var data = enumerator.Current.Value;
                    datas.Add(data);
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }

            datas.Sort((l, r) =>
            {
                return (l.OrderIndex - r.OrderIndex);
            });

            MileageStoreDisplayList = new List<MileageStoreData>();

            DateTime now = SBTime.Instance.ServerTime;

            CurrentMileageStoreCode = 0;

            var mileageStoreInfoSheetData = SBDataSheet.Instance.MileageStoreInfo;

            foreach(MileageStoreInfo data in mileageStoreInfoSheetData.Values)
            {
                // 무제한.
                if (data.DT_SellEndAt.Year == 1970 && data.DT_SellEndAt.Month == 1 && data.DT_SellEndAt.Day == 1)
                {
                    CurrentMileageStoreCode = data.Code;
                    break;
                }

                if (now >= data.DT_SellStartAt && (data.DT_SellEndAt == null || now < data.DT_SellEndAt))
                {
                    CurrentMileageStoreCode = data.Code;
                    break;
                }
            }

            for (int i = 0; i < datas.Count; i++)
            {
                try
                {
                    var data = datas[i];

                    if (data.Bundle == CurrentMileageStoreCode)
                    {
                        MileageStoreDisplayList.Add(data);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }
        }

        public void UpdateCardFrameGachaDataList()
        {
            List<CardFrameGachaData> datas = new List<CardFrameGachaData>();

            var enumerator = CardFrameGachaMap.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var data = enumerator.Current.Value;
                    datas.Add(data);
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }

            datas.Sort((l, r) =>
            {
                return (l.OrderIndex - r.OrderIndex);
            });

            CardFrameGachaDisplayList = new List<CardFrameGachaData>();

            DateTime now = SBTime.Instance.ServerTime;

            for (int i = 0; i < datas.Count; i++)
            {
                try
                {
                    var data = datas[i];

                    if (now >= data.SellStartAt && now < data.SellEndAt)
                    {
                        CardFrameGachaDisplayList.Add(data);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }
        }

        public void UpdateCardGachaDataList()
        {
            List<CardGachaData> datas = new List<CardGachaData>();

            var enumerator = CardGachaMap.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var data = enumerator.Current.Value;
                    datas.Add(data);
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }

            datas.Sort((l, r) =>
            {
                return (l.OrderIndex - r.OrderIndex);
            });

            CardGachaDisplayList = new List<CardGachaData>();

            DateTime now = SBTime.Instance.ServerTime;

            for (int i = 0; i < datas.Count; i++)
            {
                try
                {
                    var data = datas[i];

                    if (now >= data.SellStartAt && now < data.SellEndAt)
                    {
                        CardGachaDisplayList.Add(data);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }
        }


        public bool IsFrameGachaRedDot()
        {
            bool isRedDot = false;

            for(int i = 0; i < CardFrameGachaDisplayList.Count; i++)
            {
                if(CardFrameGachaDisplayList[i].IsRedDot == true)
                {
                    isRedDot = true;
                    break;
                }
            }

            return isRedDot;
        }

        public List<RecommendStoreData> GetRecommendStorePackagesByPopupCode(int popupCode)
        {
            this.UpdateRecommendStoreDataList();

            List<RecommendStoreData> result = new List<RecommendStoreData>();

            if (SBDataSheet.Instance.PackagePopUp == null) return result;
            
            PackagePopUp targetPackagePopup = SBDataSheet.Instance.PackagePopUp.Values
                .ToList()
                .FirstOrDefault(x => x.PopUpType == popupCode);
            if (targetPackagePopup == null) return result;
            int bundleID = targetPackagePopup.Bundle;

            result = RecommendStoreDisplayList.FindAll(x => x.AppearPopup == bundleID);
            return result;
        }


        public DiamondStoreData GetDiamondProductBySku(string sku)
        {
            DiamondStoreData data = null;
            foreach (DiamondStoreData storeData in DiamondStoreMap.Values)
            {
                if (storeData.InAppBool)     
                {
                    if (storeData.Sku != null && storeData.Sku.Equals(sku)) return storeData;
                }
            }
            return data;
        }

        public RecommendStoreData GetRecommendProductBySku(string sku)
        {
            RecommendStoreData data = null;

            foreach (RecommendStoreData storeData in RecommendStoreMap.Values)
            {
                if (storeData.InAppBool)
                {
                    if (storeData.Sku != null && storeData.Sku.Equals(sku))
                    {
                        return storeData;
                    }
                    else if (storeData.StoreData.GoodsType == 1)
                    {
                        var memberShipList = SBDataSheet.Instance.GetMembershipInfoListByBundle(storeData.StoreData.MembershipCode);

                        foreach (MembershipInfo mebership in memberShipList)
                        {
                            if (Application.platform == RuntimePlatform.Android)
                            {
                                if (mebership.GoogleSku.Equals(sku))
                                {
                                    return storeData;
                                }
                            }
                            else if (Application.platform == RuntimePlatform.IPhonePlayer)
                            {
                                if (mebership.AppleSku.Equals(sku))
                                {
                                    return storeData;
                                }
                            }  
                        }
                    }
                }
            }
            return data;
        }

        // 팝업 타입으로 해당 밑에 보여줄 추천상품을 가져온다.
        public RecommendStoreData GetRecommendProductData(RecommendInPopupType type)
        {
            UpdateRecommendStoreDataList();

            int bundle = SBDataSheet.Instance.PackagePopUp[(int)type].Bundle;


            List<RecommendStoreData> newList = new List<RecommendStoreData>();
            
            for(int i = 0; i < RecommendStoreDisplayList.Count; i++)
            {
                if(RecommendStoreDisplayList[i].StoreData.AppearPopUp == bundle)
                {
                    newList.Add(RecommendStoreDisplayList[i]);
                }
            }

            if (newList.Count == 0)
            {
                return null;
            }
            else
            {
                int randomIndex = Random.Range(0, newList.Count);

                return newList[randomIndex];
            }
        }
    }
    

    public class MagazineStorage : Storage
    {
        // 메거진 메시지 저장하는 딕셔너리.
        // int = 매거진 픽쳐 코드
        // string = 매거진 메시지.
        Dictionary<int, string> MagazineMessageDictionary;


        Dictionary<int, string> SpecialMagazineMessageDictionary;

        public List<int> MagazineRewards = new List<int>();
        public List<int> PictureRewards = new List<int>();

        public List<int> SpecialMagazinePopupCodes = new List<int>();
        public List<int> SpecialMagazineRewards = new List<int>();

        /*public List<int> SpecialPicture = new List<int>()
        {
            //100, 101 ,102,  103, 104
        };*/
         
        public void SetMagazineMessageList(MagazineDto[] magazines)
        {
            if (magazines != null)
            {
                if (magazines.Length > 0)
                {
                    for (int i = 0; i < magazines.Length; i++)
                    {
                        MagazineMessageDictionary.Add(magazines[i].code, magazines[i].message);
                    }
                }
            }
        }

        public MagazineStorage()
        {
            MagazineMessageDictionary = new Dictionary<int, string>();
            SpecialMagazineMessageDictionary = new Dictionary<int, string>();
        }

        public string GetMagazinePictureMessage(int code)
        {
            string message = string.Empty;

            if (MagazineMessageDictionary.TryGetValue(code, out message))
            {

            }

            return message;
        }

        public void SetMagazinePictureMessage(int code, string message)
        {
            if (MagazineMessageDictionary.ContainsKey(code))
            {
                MagazineMessageDictionary[code] = message;
            }
            else
            {
                MagazineMessageDictionary.Add(code, message);
            }
        }

        public void OpenMagaZineRewardPopup()
        {
            if (MagazineRewards.Count == 0)
            {
                OpenPictureRewardPopup();
                return;
            }
            
            MagazineReceivePopup.Params param = new MagazineReceivePopup.Params();
            param.Code = 51;

            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            var magazineData = SBDataSheet.Instance.StageMagazineInfo[GameStorage.MagazineStorage.MagazineRewards[0]];

            //param.dummyHeaderText = String.Format(LocaleController.GetSystemLocale(34), magazineData.DesMinLevel, magazineData.DesMaxLevel);

            param.contextLocaleCode = data[0].DesLocale;
            param.contextArgs = new string[] { magazineData.DesMinLevel.ToString(), magazineData.DesMaxLevel.ToString(), LocaleController.GetLocale(magazineData.GetMagazineLocaleByNameLocale()) };
            param.yesBtnLocaleCode = data[1].DesLocale;

            param.imagePath = TextureController.GetTexturePath(magazineData.GetMagazineResourceByCoverImage());//  new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, string.Empty, AssetPathController.PATH_FOLDER_ASSETS + magazineData.GetMagazineResourceByCoverImage().KoKRAddress);

            CommonProcessController.PlayVoice(AudioController.VoiceBundle.GetMagazine);

            Popup.Load("Album/MagazineReceivePopup", param, (pop, result) =>
            {
                GameStorage.MagazineStorage.MagazineRewards.RemoveAt(0);
                OpenMagaZineRewardPopup();
            });
        }
        
        private void OpenPictureRewardPopup()
        {
            if (GameStorage.MagazineStorage.PictureRewards.Count == 0) { return; }

            // 로비 처음 들어올때 체크해서 있으면 띄우는 형식으로 구현하면 됨.
            PictureReceivePopup.Params param = new PictureReceivePopup.Params();
            param.Code = 52;

            var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
            var pictureData = SBDataSheet.Instance.StageMagazinePicture[GameStorage.MagazineStorage.PictureRewards[0]];

            param.dummyHeaderText = String.Format(LocaleController.GetSystemLocale(411), pictureData.OpenLevel);

            param.contextLocaleCode = data[0].DesLocale;
            param.contextArgs = new string[] { pictureData.OpenLevel.ToString() };
            param.yesBtnLocaleCode = data[1].DesLocale;
            param.noBtnLocaleCode = data[2].DesLocale;

            param.imagePath = TextureController.GetTexturePath(pictureData.GetMagazineResourceBySmallImage());

            param.Enjoy = (pop) =>
            {
                GameStorage.SelectedMagazineCode = pictureData.Group;
                GameStorage.SelectedPictureDataIndex = pictureData.OrderIndex - 1;

                List<WWWFile.DownloadPath> pathList = new List<WWWFile.DownloadPath>();

                var path = TextureController.GetTexturePath(pictureData.GetMagazineResourceByLargeImage());

                pathList.Add(path);

                LoadingIndicator.Show();
                TextureController.PreloadTexture(pathList, (result) =>
                {
                    GameStorage.MagazineStorage.PictureRewards.RemoveAt(0);

                    pop.Close();

                    GameStorage.MagazinePageType = MagazineType.Level;

                    SceneController.OpenScene(SceneController.Scene.ArtBook, () =>
                    {
                        LoadingIndicator.Hide();
                    });
                });
            };

            Popup.Load("Album/PictureReceivePopup", param, (pop, result) =>
            {
                if (result.isOnOk)
                {
                    GameStorage.MagazineStorage.PictureRewards.RemoveAt(0);
                    OpenPictureRewardPopup();
                }
            });
        }

        public bool CheckSpecialMagazinePicture(int code)
        {
            return SpecialMagazineMessageDictionary.ContainsKey(code);
        }


        public string GetSpecialMagazinePictureMessage(int code)
        {
            string message = string.Empty;

            if (SpecialMagazineMessageDictionary.TryGetValue(code, out message))
            {

            }

            return message;
        }

        public void SetSpecialMagazinePictureMessage(int code, string message)
        {
            if (SpecialMagazineMessageDictionary.ContainsKey(code))
            {
                SpecialMagazineMessageDictionary[code] = message;
            }
            else
            {
                SpecialMagazineMessageDictionary.Add(code, message);
            }
        }



        //매거진 획득 이벤트(예정)를 갱신한다.
        public void StackMagazineReceiveInfo(int level)
        {
            SBDebug.Log("StackMagazineReceiveInfo target level : " + level);
            
            var targetData = SBDataSheet.Instance.StageMagazineInfo.Values
                .ToList()
                .Find(x => x.OpenLevel == level);

            if (targetData != null)
            {
                MagazineRewards.Add(targetData.Code);
                DotController.AddMagazine(targetData.Code);
            }
        }

        //매거진 사진 획득 이벤트(예정)를 갱신한다.
        public void StackMagazinePictureReceiveInfo(int level)
        {
            SBDebug.Log("StackMagazinePictureReceiveInfo target level : " + level);
            
            var targetData = SBDataSheet.Instance.StageMagazinePicture.Values
                .ToList()
                .Find(x => x.OpenLevel == level);

            if (targetData != null)
            {
                PictureRewards.Add(targetData.Code);
                DotController.AddPicture(targetData.Code);
            }
        }

        public int CurrentMagazineIndex
        {
            get
            {
                int index = -1;

                foreach (StageMagazineInfo info in SBDataSheet.Instance.StageMagazineInfo.Values)
                {
                    if (GameStorage.PlayerStorage.GetCurrentNormalStageLevel >= info.OpenLevel)
                    {
                        index += 1;
                    }
                    else
                    {
                        break;
                    }
                }

                return (index == -1) ? 0 : index;
            }
        }


        public List<SpecialMagazinePicture> SpecialPictureListByOrderIndex(int specialMagazineCode)
        {
            var pictures = SBDataSheet.Instance.GetSpecialMagazinePictureListByGroup(specialMagazineCode);

            pictures.Sort((l, r) =>
            {
                return (l.OrderIndex - r.OrderIndex);
            });

            return pictures;
        }




        public void CheckSpecialMagazinePopup()
        {
            SpecialMagazinePopupCodes.Clear();

            if (SBDataSheet.Instance.SpecialMagazineInfo != null)
            {
                foreach (SpecialMagazineInfo info in SBDataSheet.Instance.SpecialMagazineInfo.Values)
                {
                    string playerPrefsString = string.Format("SpecialMagazine_{0}", info.Code);

                    if (SBTime.Instance.ServerTime >= info.DT_Open && !PlayerPrefs.HasKey(playerPrefsString))
                    {
                        if (SBTime.Instance.ServerTime >= info.DT_NoticeStart && SBTime.Instance.ServerTime <= info.DT_NoticeEnd)
                        {
                            SpecialMagazinePopupCodes.Add(info.Code);

                            DotController.AddSpecialMagazine(info.Code);
                        }
                    }
                }
            }
        }
    }



    public class EventStorage : Storage
    {
        public Dictionary<int, LobbyBannerData> LobbyBannerMap { get; private set; }
        public List<LobbyBannerData> LobbyBannerDisplayList { get; private set; }

        public List<LobbyBannerData> EventNoticeDisplayList { get; private set; }

        public List<PassEventData> PassEventDisplayList { get; private set; }
        public List<DailyEventData> DailyEventDisplayList { get; private set; }

        public EventStorage()
        {
            #region BannerEvent

            this.LobbyBannerMap = new Dictionary<int, LobbyBannerData>();
            var lobbyBannerSheetData = SBDataSheet.Instance.LobbyBanner;
            foreach (LobbyBanner data in lobbyBannerSheetData.Values)
            {
                LobbyBannerData lobbyBannerData = new LobbyBannerData(data);
                LobbyBannerMap.Add(data.Code, lobbyBannerData);
            }

            this.UpdateLobbyBannerDataList();

            #endregion
            
            #region DailyEvent
            
            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            this.DailyEventDisplayList = new List<DailyEventData>();

            foreach (DailyDto dailyDto in playerStorage.PlayerSubDto.dailyEvents)
            {
                DailyEventData dailyEventData = new DailyEventData();
                dailyEventData.dailyDto = dailyDto;
                dailyEventData.dailyBonusInfo = SBDataSheet.Instance.DailyBonusInfo[dailyDto.code];
                var dailyCumRewards = SBDataSheet.Instance.DailyCumReward.Values.ToList()
                    .FindAll(x => x.Bundle == dailyEventData.dailyBonusInfo.DailyCumReward);
                dailyEventData.dailyCumRewards = dailyCumRewards;
                dailyEventData.dailyRewards = dailyEventData.dailyBonusInfo.GetDailyReward();

                this.DailyEventDisplayList.Add(dailyEventData);
            }
            GameStorage.DailyDtoUpdatedTime = SBTime.Instance.ServerTime;
            
            #endregion

            #region PassEvent

            this.PassEventDisplayList = new List<PassEventData>();

            int passID = playerStorage.PlayerSubDto.pass.code;
            var passDto = playerStorage.PlayerSubDto.pass;
            var now = SBTime.Instance.ServerTime;
            var tableList = SBDataSheet.Instance.PassInfo.Values.ToList().FindAll(x => now < x.DT_EndAt);

            foreach (PassInfo passInfo in tableList)
            {
                PassEventData passEventData = new PassEventData(passInfo);

                //현재 진행중인 패스
                if (passInfo.Code == passID)
                {
                    passEventData.passDto = passDto;   
                    passEventData.playerRewards = passDto.rewards.ToList();
                    
                    SBDebug.Log(string.Format("현재 진행중인 패스 세팅 code : {0}", passInfo.Code));
                    
                    this.PassEventDisplayList.Add(passEventData);
                }
                //앞으로 진행 예정인 패스
                else
                {
                    if (passInfo.DT_StartAt > now)
                    {
                        PassDto dummyPassDto = new PassDto(
                            passInfo.Code,
                            false,
                            0,
                            0,
                            passInfo.ExpPerLev, 
                            0, 
                            false, 
                            false, 
                            new PassRewardDto[]{}
                        );

                        passEventData.passDto = dummyPassDto;
                        passEventData.playerRewards = new List<PassRewardDto>();
                    
                        SBDebug.Log(string.Format("앞으로 진행예정인 패스 세팅 code : {0}", passInfo.Code));
                        
                        this.PassEventDisplayList.Add(passEventData);
                    }
                    
                }
            }
            #endregion
        }

        public PassEventData GetOpenedPassDisplayList()
        {
            if (this.PassEventDisplayList == null || this.PassEventDisplayList.Count == 0) { return null; }
            var now = SBTime.Instance.ServerTime;

            var tmp = this.PassEventDisplayList.FindAll(x => x.passInfo.DT_StartAt <= now && x.passInfo.DT_EndAt >= now);
            
            var result = tmp.ToList();
            return result.FirstOrDefault();
        }

        public DailyEventData GetDailyEventData(int code)
        {
            if (this.DailyEventDisplayList == null || this.DailyEventDisplayList.Count == 0)
            {
                SBDebug.Log(
                    string.Format("<color=red>GetDailyEventData not exist!!! code : {0}</color>", code)
                );
                return null;
            }
            return this.DailyEventDisplayList.Find(x => x.dailyDto.code == code);
        }

        /// <summary>
        /// 하루가 지나 오늘 받은 보상 내역을 Storage단에서 초기화 한다.
        /// </summary>
        public void ResetDailyEventStorageAfterDayChanged()
        {
            foreach (DailyEventData dailyEventData in this.DailyEventDisplayList)
            {
                dailyEventData.dailyDto.todayReceivedPos = 0;
                dailyEventData.dailyDto.todayReceivedReward = 0;
            }
            
            BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.OnNewMarkAll", 0);
        }

        /// <summary>
        /// 로그인 이후로 이벤트 오픈 시간에 도달하여 새롭게 오픈된 이벤트 목록 가져오기
        /// </summary>
        /// <returns></returns>
        public List<DailyBonusInfo> GetNewDailyEvents()
        {
            var tableList = SBDataSheet.Instance.DailyBonusInfo.Values.ToList();
            var now = SBTime.Instance.ServerTime;
            
            //1. Asset Table에서 시작된 일일 이벤트들 목록을 가져온다
            var query1 =
                from tableItem in tableList
                where now >= tableItem.DT_StartAt
                select tableItem;

            //2. 종료되지 않은 이벤트를 재선별한다.
            var exceptList = query1.ToList().FindAll(x => (x.DT_EndAt < now) && (x.EndAt > 0));
            query1 = query1.Except(exceptList);
            
            //3. 시작된 이벤트 목록 중에서 DailyEventDisplayList에 존재하지 않는 이벤트 목록
            var query3 =
                from item in query1
                where !this.DailyEventDisplayList.Exists((x => x.dailyDto.code == item.Code))
                select item;
            
            return query3.ToList();
        }

        public List<PassInfo> GetUpcomingPassEvents()
        {
            var tableList = SBDataSheet.Instance.PassInfo.Values.ToList();
            var now = SBTime.Instance.ServerTime;
            var currentPassID = GameStorage.PlayerStorage.PlayerSubDto.pass.code;

            //1. 현재 PassID가 아니면서..활성화 조건이 된 패스
            var result = this.PassEventDisplayList
                    .FindAll(x => 
                        (x.Code != currentPassID) && 
                        (x.passInfo.DT_StartAt <= now) && 
                        (x.passInfo.DT_EndAt > now)
                    )
                    .Select(x => x.passInfo)
                    .ToList();

            return result;
        }

        /// <summary>
        /// 접속 이후 날짜가 변동되어 DailyDto 갱신이 필요한 경우에만 호출!
        /// Note. 이벤트 기간 내에 접속하면 PlayerDto.dailyEvents에 DailyDto 정보가 담겨있다.
        /// </summary>
        public void RequestDailyDtoFromProtocol(int eventCode, Action<DailyDto> cb)
        {
            bool isExist = this.DailyEventDisplayList.Exists(x => x.dailyDto.code == eventCode);
            if (isExist)
            {
                SBDebug.Log(
                    string.Format("<color=red>That dailyDto already exist!! code : {0}</color>", eventCode)
                );
                cb?.Invoke(null);
                return;
            }
                
            CodeDto codeDto = new CodeDto(eventCode);
            RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(
                0, 
                codeDto, 
                Guid.NewGuid().ToString(),
                SBTime.Instance.ISOServerTime
            );
            
            // GameDaily.GetDaily(requestDto, response =>
            // {
            //     DailyEventData dailyEventData = new DailyEventData();
            //     dailyEventData.dailyDto = response.data;
            //     dailyEventData.dailyBonusInfo = SBDataSheet.Instance.DailyBonusInfo[eventCode];
            //     dailyEventData.dailyRewards = dailyEventData.dailyBonusInfo.GetDailyReward();
            //     
            //     cb?.Invoke(response.data);
            // });
        }

        /// <summary>
        /// 프로토콜을 통한 플레이어 Pass 정보 호출
        /// 앱 실행시 최초 한번 호출
        /// </summary>
        public void InitPlayerPassInfoFromProtocol(int passID, Action<PassDto> cb)
        {
            var passSheetData = SBDataSheet.Instance.PassInfo;

            if (passSheetData.ContainsCode(passID))
            {
                PassEventData passEventData = new PassEventData(passSheetData[passID]);

                CodeDto codeDto = new CodeDto(passID);

                RequestDto<CodeDto> requestDto = new RequestDto<CodeDto>(
                    0,
                    codeDto,
                    Guid.NewGuid().ToString(),
                    SBTime.Instance.ISOServerTime
                );

                GamePass.GetPass(requestDto, (responseDto) =>
                {
                    if (responseDto.code == (int)ResponseCode.OK)
                    {
                        PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

                        PassDto passDto = responseDto.data;
                        playerStorage.PlayerSubDto.pass = passDto;

                        EventStorage eventStorage = GameStorage.Instance.GetStorage<EventStorage>();

                        passEventData.passDto = passDto;
                        passEventData.playerRewards = passDto.rewards.ToList();
                        eventStorage.PassEventDisplayList.Add(passEventData);
                        
                        cb?.Invoke(responseDto.data);
                    }
                    else
                    {
                        cb?.Invoke(null);
                    }
                });
            }
        }

        public PassEventData GetPassEventData(int code)
        {
            if (this.PassEventDisplayList == null || this.PassEventDisplayList.Count == 0) return null;
            return this.PassEventDisplayList.Find(x => x.Code == code);
        }

        /// <summary>
        /// 받을 수 있는 보상 중 아직 획득하지 않은 보상 갯수
        /// </summary>
        /// <param name="code">PassID</param>
        /// <returns></returns>
        public int GetPassUnReceivedRewardCount(int code)
        {
            if (this.PassEventDisplayList == null || this.PassEventDisplayList.Count == 0) return 0;

            var passEventData = GetPassEventData(code);
            if (passEventData == null) return 0;

            var currentUserPassLevel = passEventData.passDto.level;
            var passInfo = passEventData.passInfo;

            //이미 받은 보상목록
            List<PassRewardDto> alreadyReceivedNormalRewards = passEventData.passDto.rewards.ToList().FindAll(x => x.normal == true);
            List<PassRewardDto> alreadyReceivedPremiumRewards = passEventData.passDto.rewards.ToList().FindAll(x => x.premium == true);
            
            //현재 레벨에서 받을 수 있는 전체 보상 목록 [이미 받은거 포함]
            List<PassReward> canReceiveTotalRewards = new List<PassReward>();
            canReceiveTotalRewards = passInfo.GetLevReward().FindAll(x => x.PassLevel <= currentUserPassLevel);

            PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            bool isPremiumUser = playerStorage.PlayerSubDto.pass.isPremium;

            int count = isPremiumUser ? 
                canReceiveTotalRewards.Count * 2 - alreadyReceivedNormalRewards.Count - alreadyReceivedPremiumRewards.Count : 
                canReceiveTotalRewards.Count - alreadyReceivedNormalRewards.Count;

            if (count < 0) count = 0;
            return count;
        }

        public PassEventData GetPassEventData()
        {
            if (this.PassEventDisplayList == null || this.PassEventDisplayList.Count == 0) return null;

            return this.PassEventDisplayList.First();
        }

        public void UpdatePassEventData(PassDto newPassDto)
        {
            if (this.PassEventDisplayList == null || this.PassEventDisplayList.Count == 0) return;
            if(newPassDto == null) return;
            
            var targetIndex = this.PassEventDisplayList.FindIndex(x => x.Code == newPassDto.code);
            
            if(targetIndex != -1)
            {
                this.PassEventDisplayList[targetIndex].passDto.level = newPassDto.level;
                this.PassEventDisplayList[targetIndex].passDto.totalExp = newPassDto.totalExp;
                this.PassEventDisplayList[targetIndex].passDto.exp = newPassDto.exp;
                this.PassEventDisplayList[targetIndex].passDto.bonus = newPassDto.bonus;
                this.PassEventDisplayList[targetIndex].passDto.canReceiveBonus = newPassDto.canReceiveBonus;
            }
        }

        public class LobbyBannerData
        {
            public LobbyBanner LobbyBanner;

            public LobbyBannerData(LobbyBanner data)
            {
                this.LobbyBanner = data;      
            }

            public int Code { get { return this.LobbyBanner.Code; } }

            public int OrderIndex { get { return this.LobbyBanner.OrderIndex; } }

            public DateTime SellStartAt { get { return this.LobbyBanner.DT_StartAt; } }

            public DateTime SellEndAt { get { return IsMaxValueDateTime(this.LobbyBanner.DT_EndAt) ? DateTime.MaxValue : this.LobbyBanner.DT_EndAt; } }

            // 에셋 데이터 에서 NULL 이면 1970.1.1 오전 9시로 온다. DateTime.UnixEpoch 는 1970.1.1 오전 0시라 비교하기 애매
            bool IsMaxValueDateTime(DateTime date)
            {
                bool isMaxValue = date.Year == 1970 && date.Month == 1 && date.Day == 1;
                return isMaxValue;
            }

            public bool IsDisplayed(DateTime now)
            {
                bool isDisplayed = now >= this.SellStartAt && now < this.SellEndAt;
                return isDisplayed;
            }

            public WWWFile.DownloadPath BannerImagePath
            {
                get
                {
                    return TextureController.GetTexturePath(this.LobbyBanner.GetBannerResourceByImage());
                }
            }

        }

        public void UpdateLobbyBannerDataList()
        {
            List<LobbyBannerData> datas = new List<LobbyBannerData>();

            var enumerator = LobbyBannerMap.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var data = enumerator.Current.Value;
                    datas.Add(data);
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }

            datas.Sort((l, r) =>
            {
                return (l.OrderIndex - r.OrderIndex);
            });

            DateTime now = SBTime.Instance.ServerTime;

            LobbyBannerDisplayList = new List<LobbyBannerData>();
            EventNoticeDisplayList = new List<LobbyBannerData>();

            for (int i = 0; i < datas.Count; i++)
            {
                try
                {
                    var data = datas[i];
                    if (data.IsDisplayed(now))
                    {
                        if (data.LobbyBanner.LobbyBool)
                        {
                            LobbyBannerDisplayList.Add(data);
                        }

                        if(data.LobbyBanner.EventPopBool)
                        {
                            EventNoticeDisplayList.Add(data);
                        }
                    }

                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }
        }
        
        public class DailyEventData
        {
            public DailyBonusInfo dailyBonusInfo;
            public List<DailyReward> dailyRewards;
            public List<DailyCumReward> dailyCumRewards;
            public DailyDto dailyDto;

            public void UpdateDailyDto(DailyDto dailyDto)
            {
                this.dailyDto = dailyDto;
            }
            
            public bool IsDisplayed(DailyEventData eventData, DateTime now)
            {
                PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

                return true;
            }
        }

        public class PassEventData
        {
            public PassInfo passInfo;
            public PassDto passDto;
            public List<PassRewardDto> playerRewards;
            
            public PassEventData(PassInfo data)
            {
                this.passInfo = data;
            }

            /// <summary>
            /// storage단에서 모두 받음 처리
            /// </summary>
            public void UpdateAllReceived()
            {
                //현재 패스레벨까지 모든 보상 수령완료로 변환
                //프리미엄 구독인 경우 프리미엄쪽도 모두 수령완료로 변환
                var allReceivableRewards = this.passInfo.GetLevReward().FindAll(x => x.PassLevel <= this.passDto.level);

                List<PassRewardDto> passRewardList = new List<PassRewardDto>();
                bool isPremium = this.passDto.isPremium;
                foreach (PassReward passReward in allReceivableRewards)
                {
                    PassRewardDto passRewardDto = isPremium ? 
                        new PassRewardDto(passReward.Code, true, true) : 
                        new PassRewardDto(passReward.Code, true, false);
                    
                    passRewardList.Add(passRewardDto);
                }

                this.playerRewards = passRewardList;
            }

            public void UpdateReceiveInfo(int passRewardCode, bool isPremium)
            {
                //isPremium이 true면 프리미엄 보상을 누른거
                //isPremium이 false면 일반 보상을 누른거
                var targetRewardInfo = this.playerRewards.Find(x => x.code == passRewardCode);
                if (targetRewardInfo != null)
                {
                    if (isPremium)
                        targetRewardInfo.premium = true;
                    else
                        targetRewardInfo.normal = true;
                }
                else
                {
                    PassRewardDto passReward = new PassRewardDto(
                        passRewardCode, 
                        !isPremium, 
                        isPremium
                    );
                    this.playerRewards.Add(passReward);
                }
                
                this.passDto.rewards = this.playerRewards.ToArray();
            }

            public bool IsExpired()
            {
                return SBTime.Instance.ServerTime > this.passInfo.DT_EndAt;
            }
            
            public int Code { get { return this.passInfo.Code; } }

            public DateTime SellStartAt { get { return this.passInfo.DT_StartAt; } }

            public DateTime SellEndAt { get { return IsMaxValueDateTime(this.passInfo.DT_EndAt) ? DateTime.MaxValue : this.passInfo.DT_EndAt; } }

            // 에셋 데이터 에서 NULL 이면 1970.1.1 오전 9시로 온다. DateTime.UnixEpoch 는 1970.1.1 오전 0시라 비교하기 애매
            bool IsMaxValueDateTime(DateTime date)
            {
                bool isMaxValue = date.Year == 1970 && date.Month == 1 && date.Day == 1;

                return isMaxValue;
            }

            public bool IsDisplayed(PassEventData eventData, DateTime now)
            {
                PlayerStorage playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
                var playerPassInfo = playerStorage.PlayerSubDto.pass;
                if (playerPassInfo == null) return false;

                if (playerPassInfo.code != eventData.Code) return false;

                DateTime maintainTime = this.SellEndAt.AddDays(1);
                bool isDisplayed = false || now >= this.SellStartAt && now < maintainTime;
                return isDisplayed;
            }
        }
    }
    
    public class ItemStorage : Storage
    {
        public void GetReward(AcquiredItemDto acquiredDto)
        {
            bool isConsumeItem = false;
            bool isAddActiveItem = false;

            if (acquiredDto.acquiredItems != null)
            {
                for (int i = 0; i < acquiredDto.acquiredItems.Length; i++)
                {
                    var data = SBDataSheet.Instance.ItemProduction[acquiredDto.acquiredItems[i].code];

                    switch ((ItemDataItemType)data.ItemType)
                    {
                        case ItemDataItemType.UsableItem:
                            //AddUsableItem(acquiredDto.items);
                            isConsumeItem = true;
                            if (acquiredDto.acquiredItems[i].code == (int)PaymentItem.Heart)
                            {
                                BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.AddUsableItem", (int)PaymentItem.Heart);
                            }
                            
                            else if (acquiredDto.acquiredItems[i].code == 44)
                            {
                                BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.AddUsableItem", (int)PaymentItem.Clover);
                            }
                            else if (acquiredDto.acquiredItems[i].code == 46)
                            {
                                BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.AddUsableItem", (int)PaymentItem.RhythmTicket);
                            }

                            break;

                        case ItemDataItemType.ActiveItem:
                            //AddActiveItem(acquiredDto.items);
                            isAddActiveItem = true;
                            break;

                        case ItemDataItemType.Card:
                        case ItemDataItemType.CardSon:
                            AddCardItem(acquiredDto.sonCards);
                          /*  if (acquiredDto.items != null)
                            {
                                isConsumeItem = true;
                                isAddActiveItem = true;
                            }*/
                            break;

                        case ItemDataItemType.Profile:
                        case ItemDataItemType.ProfileSon:
                            AddProfileItem(acquiredDto.acquiredItems[i].code);
                            break;
                        case ItemDataItemType.IdCard:
                            AddIdCardItem(acquiredDto.acquiredItems[i].code);
                            break;
                        case ItemDataItemType.SpecialMagazinePicture:
                            AddSpecialMagazinePicture(acquiredDto.acquiredItems[i].code);
                            break;

                        case ItemDataItemType.LevelUpItem:
                        case ItemDataItemType.EnhanceItem:
                           // AddActiveItem(acquiredDto.items);
                            isAddActiveItem = true;
                            break;
                        case ItemDataItemType.Frame:
                            GameStorage.PlayerStorage.AddMyFrame();
                            DotController.AddFrame(acquiredDto.acquiredItems[i].code);
                            break;
                    }
                }
            }
            if (acquiredDto.items != null)
            {
                AddUsableItem(acquiredDto.items);
                AddActiveItem(acquiredDto.items);
            }
            // 안전장치.
            /*if (acquiredDto.usableItems != null)
            {
                AddUsableItem(acquiredDto.items);
                isConsumeItem = true;
            }*/

            if (isConsumeItem)
            {
                BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.ConsumeItem", 0);
            }

            if (isAddActiveItem)
            {
                BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.AddActiveItem", 0);
            }
        }

        private void AddUsableItem(ItemDto[] items)
        {
            if(items == null) return;
            GameStorage.PlayerStorage.UpdateUsableItems(items);

            // 아이템 수량이 많았을때 몇십~몇백 회의 호출이 일어나서 맨 마지막으로 호출 순서 옮김,
            /*for (int i = 0; i < items.Length; i++)
            {
                BroadcastTunnel<string, int>
                    .Notify("com.snowballs.SWHJ.ConsumeItem", items[i].code);
            }*/
            //BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.ConsumeItem", 0);
        }

        private void AddActiveItem(ItemDto[] items)
        {
            if(items == null) return;
            
            SBDebug.Log("<color=red>AddActiveItem 이벤트 발생</color>");
            GameStorage.PlayerStorage.UpdateActiveItems(items);

            // 아이템 수량이 많았을때 몇십~몇백 회의 호출이 일어나서 맨 마지막으로 호출 순서 옮김,
            /*for (int i = 0; i < items.Length; i++)
            {
                BroadcastTunnel<string, int>
                    .Notify("com.snowballs.SWHJ.AddActiveItem", items[i].code);
            }*/
            BroadcastTunnel<string, int>.Notify("com.snowballs.SWHJ.AddActiveItem", 0);
        }

        private void AddCardItem(SonCardDto[] items)
    {
        GameStorage.MyCardStorage.AddCard(items,true);
    }

    private void AddProfileItem(int itemCode)
    {
        int profileCode = SBDataSheet.Instance.ItemProduction[itemCode].ConnectCode;

        GameStorage.PlayerStorage.AddProfile(profileCode);
    }

    private void AddIdCardItem(int itemCode)
    {
        int idCardCode = SBDataSheet.Instance.ItemProduction[itemCode].ConnectCode;

        GameStorage.PlayerStorage.AddMyIdCard(idCardCode);
    }
    private void AddSpecialMagazinePicture(int itemCode)
    {
        int specialPictureCode = SBDataSheet.Instance.ItemProduction[itemCode].ConnectCode;


        if (!GameStorage.MagazineStorage.CheckSpecialMagazinePicture(specialPictureCode))
        {
            GameStorage.MagazineStorage.SetSpecialMagazinePictureMessage(specialPictureCode, string.Empty);
        }
        //!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! 아직 유저데이터에 없어서 추가 불가능. 추가 필요. !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    }

    public bool IsMaxCount(PaymentItem item, int count)
    {
        bool isMax = false;

        switch(item)
        {
            case PaymentItem.Heart:

                if (GameStorage.PlayerStorage.Heart + count > SBDataSheet.Instance.UsableItemInfo[(int)PaymentItem.Heart].MaxValue)
                {
                    return true;
                }
                break;

            case PaymentItem.SlotItem1:

                if (GameStorage.PlayerStorage.Heart + count > SBDataSheet.Instance.UsableItemInfo[(int)PaymentItem.SlotItem1].MaxValue)
                {
                    return true;
                }
                break;

            case PaymentItem.SlotItem2:

                if (GameStorage.PlayerStorage.Heart + count > SBDataSheet.Instance.UsableItemInfo[(int)PaymentItem.SlotItem2].MaxValue)
                {
                    return true;
                }
                break;

            case PaymentItem.SlotItem3:

                if (GameStorage.PlayerStorage.Heart + count > SBDataSheet.Instance.UsableItemInfo[(int)PaymentItem.SlotItem3].MaxValue)
                {
                    return true;
                }
                break;
        }

        return isMax;
    }
}

    /// <summary>
    /// 플레이어가 갖고있는 Sheet 목록 관리
    /// </summary>
    public class PlayerSheetStorage : Storage
    {
    private List<Data> playerSheetDatas;
    public PlayerSheetStorage()
    {
        this.playerSheetDatas = this.Init();
    }

    private List<Data> Init()
    {
        string fileName = AssetPathController.PATH_ASSETDATA_FOLDER + "playerAssetSheet.json";
        
        List<Data> files = new List<Data>();
        if (File.Exists(fileName))
        {
            string json = File.ReadAllText(
                    AssetPathController.PATH_ASSETDATA_FOLDER + "playerAssetSheet.json"
            );

            JObject jobj = JObject.Parse(json);
            foreach(JObject innerObj in jobj["files"])
            {
                //Note. 통째로 Deserialize 하면 filename이 담기지 않는 이슈가 있어
                //각 요소별로 직접 담음
                string filename = innerObj["filename"].ToObject<string>();
                string name = innerObj["name"].ToObject<string>();
                long size = innerObj["size"].ToObject<long>();
                string filePath = innerObj["filePath"].ToObject<string>();
                string createdAt = innerObj["createdAt"].ToObject<string>();

                Data data = new Data(
                    filename: name, 
                    hashName: filename, 
                    size: size, 
                    filePath: filePath, 
                    createdAt: createdAt
                );
                files.Add(data);
            }
        }
        
        return files;
    }

    public List<Data> PlayerSheetDatas()
    {
        return this.playerSheetDatas;
    }

    public byte[] GetFileData(string fileName)
    {
        if (this.playerSheetDatas == null) return null;

        Data targetFile = this.playerSheetDatas.Find(x => x.name == fileName);
        if (targetFile == null) return null;

        string targetFilePath = targetFile.filePath;
        
        if (File.Exists(targetFilePath))
        {
            byte[] data = File.ReadAllBytes(targetFilePath);
            return data;
        }
        return null;
    }

    public bool FileEquals(string fileName1, string fileName2)
    {
        // Check the file size and CRC equality here.. if they are equal...    
        using (var file1 = new FileStream(fileName1, FileMode.Open))
        using (var file2 = new FileStream(fileName2, FileMode.Open))
            return FileStreamEquals(file1, file2);
    }

    public bool FileStreamEquals(Stream stream1, Stream stream2)
    {
        const int bufferSize = 2048;
        byte[] buffer1 = new byte[bufferSize]; //buffer size
        byte[] buffer2 = new byte[bufferSize];
        while (true)
        {
            int count1 = stream1.Read(buffer1, 0, bufferSize);
            int count2 = stream2.Read(buffer2, 0, bufferSize);

            if (count1 != count2)
                return false;

            if (count1 == 0)
                return true;

            // You might replace the following with an efficient "memcmp"
            if (!buffer1.Take(count1).SequenceEqual(buffer2.Take(count2)))
                return false;
        }
    }

    public void WriteFile(string fileName, string hashName, string createdAt, byte[] data, long size)
    {
        string newFilePath = AssetPathController.PATH_ASSETDATA_FOLDER + hashName;

        if (this.playerSheetDatas == null) 
            this.playerSheetDatas = new List<Data>();

        // SBDebug.Log("writeFile : " + fileName);
        Data prevData = this.playerSheetDatas.Find(x => x.name == fileName);
        if(prevData != null)
        { 
            //이전 파일 지우고
            //새로운 파일 경로로 수정
            if (File.Exists(prevData.filePath))
            {
                SBDebug.Log("<color=red>remove old binary file : </color>" + prevData.filePath);
                
                File.Delete(prevData.filePath);
                prevData.filePath = newFilePath;
            }
        }
        else
        {
            SBDebug.Log("<color=red>old binary file not exist : </color>" + hashName);
            
            this.playerSheetDatas.Add(
                new Data(fileName, hashName, createdAt, newFilePath, size)
            );
        }
        File.WriteAllBytes(newFilePath, data);
    }

    public bool IsFileExist(string fileName, string createdAt)
    {
        if (this.playerSheetDatas == null) return false;
        
        var selectData = this.playerSheetDatas.Find(x => x.filename == fileName);
        return selectData != null && File.Exists(selectData.filePath);
    }

    public void WritePlayerSheetInfo(FileDto[] files)
    {
        if (this.playerSheetDatas != null)
        {
            this.playerSheetDatas.Clear();
        }
        
        foreach (FileDto file in files)
        {
            string filePath = AssetPathController.PATH_ASSETDATA_FOLDER + file.filename;
            Data data = new Data(
                file.name, 
                file.filename, 
                file.createdAt, 
                filePath, 
                file.size
            );
            
            if (this.playerSheetDatas == null) 
                this.playerSheetDatas = new List<Data>();
            
            this.playerSheetDatas.Add(data);
        }

        string jsonStr = "{files:" + JsonConvert.SerializeObject(this.playerSheetDatas) + "}";

        File.WriteAllText(
            AssetPathController.PATH_ASSETDATA_FOLDER + "playerAssetSheet.json", 
            jsonStr
        );
    }

    [Serializable]
    public class Data
    {
        public string name;
        public string filename;
        public long size;
        public string filePath;
        public string createdAt;

        public Data(string filename, string hashName, string createdAt, string filePath, long size)
        {
            this.name = filename;
            this.filename = hashName;

            this.size = size;
            
            this.filePath = filePath;
            this.createdAt = createdAt;
        }
    }
}

    public class ThumbnailStorage : Storage
    {
        private Dictionary<string, string> thumbnailImageDict;
        public ThumbnailStorage()
        {
            this.thumbnailImageDict = new Dictionary<string, string>();
        }

        /// <summary>
        /// 직전 만료된 스코어 모드 + 만료되지 않은 ScoreModeInfo의 Code 값 목록을 반환
        /// </summary>
        public List<int> GetDisplayedScoreModeCodes()
        {
            List<int> requiredScoreModeCodes = new List<int>();
            
            var totalScoreModeInfoList = SBDataSheet.Instance.ScoreModeInfoSon.Values.ToList();
        
            //만료된 신규모드 정보 목록
            var expiredScoreModeInfoList = totalScoreModeInfoList
                .ToList()
                .FindAll(x => x.DT_AdjustEndAt < SBTime.Instance.ServerTime);

            //가장 마지막에 만료된 정보 목록
            var lastExpiredScoreModeInfoSon = expiredScoreModeInfoList
                .OrderBy(x => x.AdjustEndAt)
                .FirstOrDefault();

            //전체 목록에서 가장 마지막에 만료된 ScoreMode를 제외하고 만료된 것은 모두 대상에서 제외해 준다. 
            if (lastExpiredScoreModeInfoSon != null)
            {
                expiredScoreModeInfoList.Remove(lastExpiredScoreModeInfoSon);
                totalScoreModeInfoList = totalScoreModeInfoList.Except(expiredScoreModeInfoList).ToList();
            }

            foreach (ScoreModeInfoSon scoreModeInfo in totalScoreModeInfoList)
                requiredScoreModeCodes.Add(scoreModeInfo.Code);
        
            return requiredScoreModeCodes;
        }

        //note. Image 파일 생성 시점보다 이후에 호출되어야 함
        public void UpdateThumbnailDictionary()
        {
            this.thumbnailImageDict.Clear();

            string thumbnailDir = AssetPathController.PATH_FOLDER_ASSET_THUMBNAILE_IMAGES.ToString();
            var thumbnailFiles = Directory.GetFiles(thumbnailDir);

            foreach (string filePath in thumbnailFiles)
            {
                if (File.Exists(filePath))
                {
                    string fileName = Path.GetFileNameWithoutExtension(filePath);
                    this.thumbnailImageDict.Add(fileName, filePath);
                }
            }
        }

        public void GetThumbnailTexture(string collectionAddress, Action<Texture2D> cb)
        {
            CoroutineTaskManager.AddTask(_GetTexture(collectionAddress, cb));
            
            IEnumerator _GetTexture(string collectionAddress, Action<Texture2D> cb)
            {
                string stageFileFullPath = AssetPathController.PATH_FOLDER_ASSETS + collectionAddress;
                string stageFileName = Path.GetFileNameWithoutExtension(stageFileFullPath);
                string thumbNailImageFullPath = AssetPathController.PATH_FOLDER_ASSET_THUMBNAILE_IMAGES + stageFileName + ".jpg";
                
                WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(WWWFile.TYPE.Bytes, String.Empty, thumbNailImageFullPath);

                bool isFinished = false;
                Texture2D texture = null;
                TextureController.GetTexture(downloadPath, false, (isSuccess, _texture) =>
                {
                    texture = _texture;
                    isFinished = true;
                });

                yield return new WaitUntil(() => isFinished);
                cb?.Invoke(texture);
            }
        }
    }

    public class ScoreModeStorage : Storage
    {
        private List<ScoreModeInfoSon> displayList;
        private List<ScoreModeInfoSon> notExpiredSeasons;
        private ScoreModeInfoSon lastExpiredSeason;

        // 스코어 모드 시즌 정보
        private Dictionary<int, SeasonScoreRankDto> seasonScoreRankMap;

        public ScoreRankDto SeasonRank100;

        public List<ScoreModeInfoSon> NotExpiredSeasons
        {
            get
            {
                return this.notExpiredSeasons;
            }
            set
            {
                this.notExpiredSeasons = value;
            }
        }

        public ScoreModeInfoSon LastExpiredSeason
        {
            get
            {
                return this.lastExpiredSeason;
            }
            set
            {
                this.lastExpiredSeason = value;
            }
        }
        
        public ScoreModeStorage()
        {
            this.seasonScoreRankMap = new Dictionary<int, SeasonScoreRankDto>();
            this.UpdateDisplayList();
        }
        
        public void UpdateDisplayList()
        {
            if(SBDataSheet.Instance.ScoreModeInfoSon == null) return;
            
            //note. 일일출석이나 패스처럼 프로토콜로 현재 이벤트 정보를 받을지 확인 필요함
            this.displayList = SBDataSheet.Instance.ScoreModeInfoSon.Values.ToList();
            
            //현재 진행중인 시즌[여러개일 수 있음]
            this.NotExpiredSeasons = this.displayList
                .FindAll(x =>
                    (x.DT_StartAt < SBTime.Instance.ServerTime) &&
                    (x.DT_AdjustEndAt > SBTime.Instance.ServerTime)
                );

            if(this.NotExpiredSeasons != null && this.NotExpiredSeasons.Count > 0)
            {
                int seasonCode = this.NotExpiredSeasons[0].Code;

                if(seasonCode > 1)
                {
                    //바로 직전 시즌은 현재 SeasonCode와 가장 차이가 작은 시즌을 찾는다.
                    this.LastExpiredSeason = SBDataSheet.Instance.ScoreModeInfoSon.Values
                        .Where(x => x.Code < seasonCode)
                        .OrderByDescending(x => x.Code)
                        .FirstOrDefault();
                }
            }
        }

        public bool IsAdjustTime(int stageModeInfoCode)
        {
            var targetSeason = this.NotExpiredSeasons.Find(x => x.Code == stageModeInfoCode);
            if (targetSeason == null) return false;

            if ((targetSeason.DT_EndAt < SBTime.Instance.ServerTime) &&
                (targetSeason.DT_AdjustEndAt > SBTime.Instance.ServerTime))
                return true;
            else return false;
        }
        
        public void SetSeasonScoreRankData(int seasonCode, SeasonScoreRankDto dto)
        {
            if(this.seasonScoreRankMap.ContainsKey(seasonCode))
            {
                this.seasonScoreRankMap[seasonCode] = dto;
            }
            else
            {
                this.seasonScoreRankMap.Add(seasonCode, dto);
            }
        }

        public SeasonScoreRankDto GetSeasonScoreRankData(int seasonCode)
        {
            if (this.seasonScoreRankMap.ContainsKey(seasonCode))
            {
               return this.seasonScoreRankMap[seasonCode];
            }
            else
            {
                return null;
            }
        }


        public void AddAllClearReward(int seasonCode)
        {
            if(!GameStorage.PlayerStorage.PlayerSubDto.stageScoreAllClearRewards.Contains(seasonCode))
            {
                var list = GameStorage.PlayerStorage.PlayerSubDto.stageScoreAllClearRewards.ToList();
                list.Add(seasonCode);

                GameStorage.PlayerStorage.PlayerSubDto.stageScoreAllClearRewards = list.ToArray();
            }
        }
        public bool CheckAllClearReward(int seasonCode)
        {
            return GameStorage.PlayerStorage.PlayerSubDto.stageScoreAllClearRewards.Contains(seasonCode);
        }


        public void AddSeasonReward(int seasonCode)
        {
            if (!GameStorage.PlayerStorage.PlayerSubDto.stageScoreSeasonRewards.Contains(seasonCode))
            {
                var list = GameStorage.PlayerStorage.PlayerSubDto.stageScoreSeasonRewards.ToList();
                list.Add(seasonCode);

                GameStorage.PlayerStorage.PlayerSubDto.stageScoreSeasonRewards = list.ToArray();
            }
        }

        public bool CheckSeasonReward(int seasonCode)
        {
            return GameStorage.PlayerStorage.PlayerSubDto.stageScoreSeasonRewards.Contains(seasonCode);
        }


        public bool CanActivateScoreModeButton()
        {
            return this.NotExpiredSeasons.Count > 0;
        }

        public ScoreModeInfoSon GetScoreModeInfo(int scoreModeInfoCode)
        {
            return this.displayList.Find(x => x.Code == scoreModeInfoCode);
        }

        public bool IsCurrentSeason(int scoreModeInfoCode)
        {
            if (this.NotExpiredSeasons == null) return false;
            return this.NotExpiredSeasons[0].Code == scoreModeInfoCode;
        }

        public string GetBannerTexturePath(int scoreModeInfoCode)
        {
            var scoreModeInfo = this.displayList.Find(x => x.Code == scoreModeInfoCode);
            if(scoreModeInfo == null) return String.Empty;

            int bannerImageCode = scoreModeInfo.RewardBannerImage;
            string subPath = LocaleController.GetEventResource(bannerImageCode);
            if (string.IsNullOrEmpty(subPath)) { return String.Empty; }
            return AssetPathController.PATH_FOLDER_ASSETS + subPath;
        }

        //전체 Asset 보상 정보
        public List<ScoreRewardSon> GetTotalRewardInfo(int scoreModeInfoCode)
        {
            if (SBDataSheet.Instance.ScoreModeInfoSon == null) return null;
            if (SBDataSheet.Instance.ScoreRewardSon == null) return null;
            
            var targetScoreModeInfo = SBDataSheet.Instance.ScoreModeInfoSon.Values.ToList().Find(x => x.Code == scoreModeInfoCode);
            if (targetScoreModeInfo == null) return null;

            int scoreModeRewardCode = targetScoreModeInfo.SeasonReward;
            var scoreRewardSons = SBDataSheet.Instance.ScoreRewardSon.Values
                .OrderBy(x => x.Code)
                .ToList()
                .FindAll(x => x.Bundle == scoreModeRewardCode);

            return scoreRewardSons;
        }

        public Dictionary<int, TextureData> scoreModeImageSetDataDict;

        public class TextureData
        {
            public int scoreModeInfoCode;
            
            public string resultBackgroundImageFullPath;
            public string resultFailImageFullPath;
            public string titleImageFullPath;
            public Dictionary<int, string> resultSmallImageFullPath;

            public TextureData(int scoreModeInfoCode)
            {
                this.scoreModeInfoCode = scoreModeInfoCode;
                this.resultSmallImageFullPath = new Dictionary<int, string>();
            }

            public void SetTitleImagePath(int eventResourceCode, Action cb = null)
            {
                this.GetEventResourceFullPath(eventResourceCode, (textureFullPath) =>
                {
                    this.titleImageFullPath = textureFullPath;
                });
            }

            public void SetResultBackgroundImage(int eventResourceCode, Action cb = null)
            {
                this.GetEventResourceFullPath(eventResourceCode, (textureFullPath) =>
                {
                    this.resultBackgroundImageFullPath = textureFullPath;
                });
            }

            public void SetResultFailBackgroundImage(int eventResourceCode, Action cb = null)
            {
                this.GetEventResourceFullPath(eventResourceCode, (textureFullPath) =>
                {
                    this.resultFailImageFullPath = textureFullPath;
                });
            }

            private void GetEventResourceFullPath(int eventResourceCode, Action<string> cb = null)
            {
                if(SBDataSheet.Instance.EventResource == null) return;
                
                string subResourcePath = LocaleController.GetEventResource(eventResourceCode);
                string imageFullPath = AssetPathController.PATH_FOLDER_ASSETS + subResourcePath;

                cb?.Invoke(imageFullPath);
            }

            private Coroutine smallImageDownloadCoroutine;
            public void SetResultSmallImagesPath(int scoreModeInfoCode)
            {
                if(SBDataSheet.Instance.ScoreModeInfoSon == null) return;
                
                ScoreModeInfoSon scoreModeInfoSon = SBDataSheet.Instance.ScoreModeInfoSon[scoreModeInfoCode];
                var scoreModeFinalImageSons = scoreModeInfoSon.GetFaleImage();
                
                CoroutineTaskManager.AddTask(task(scoreModeFinalImageSons));

                IEnumerator task(List<ScoreModeFaleImageSon> list)
                {
                    Coroutine[] coroutines = new Coroutine[list.Count];
                    for (int i = 0; i < list.Count; i++)
                    {
                        coroutines[i] = CoroutineTaskManager.AddTask(downloadTask(list[i]));
                    }
                    
                    foreach (Coroutine routine in coroutines) { yield return routine; }
                }

                IEnumerator downloadTask(ScoreModeFaleImageSon imageSon)
                {
                    bool isFinished = false;
                    int eventResourceCode = imageSon.Image;
                    this.GetEventResourceFullPath(eventResourceCode, (texture) =>
                    {
                        this.resultSmallImageFullPath.Add(eventResourceCode, texture);
                        isFinished = true;
                    });

                    yield return new WaitUntil(() => isFinished);
                }
            }
        }

        public void InitImageSetDataDict()
        {
            if(SBDataSheet.Instance.ScoreModeInfoSon == null) return;
            if(SBDataSheet.Instance.ScoreModeFaleImageSon == null) return;

            this.scoreModeImageSetDataDict = new Dictionary<int, TextureData>();

            foreach (ScoreModeInfoSon scoreModeInfoSon in this.displayList)
            {
                int scoreModeInfoCode = scoreModeInfoSon.Code;
                
                int tileImageEventResourceCode = scoreModeInfoSon.TitleImage;
                int resultImageEventResourceCode = scoreModeInfoSon.ResultImage;
                int resultFailImageEventResourceCode = SBDataSheet.Instance
                    .ScoreModeFaleImageSon[scoreModeInfoSon.FaleImage]
                    .Image;
                
                TextureData textureData = new TextureData(scoreModeInfoCode);
                textureData.SetTitleImagePath(tileImageEventResourceCode);
                textureData.SetResultBackgroundImage(resultImageEventResourceCode);
                textureData.SetResultFailBackgroundImage(resultFailImageEventResourceCode);
                textureData.SetResultSmallImagesPath(scoreModeInfoCode);
                
                this.scoreModeImageSetDataDict.Add(scoreModeInfoCode, textureData);
            }
        }

        public string GetResultSmallTexturePath(int scoreModeInfoCode, int imageCode)
        {
            if (this.scoreModeImageSetDataDict == null) return null;
            if (!this.scoreModeImageSetDataDict.ContainsKey(scoreModeInfoCode)) return null;
            if (!this.scoreModeImageSetDataDict[scoreModeInfoCode].resultSmallImageFullPath.ContainsKey(imageCode)) return null;
            
            return this.scoreModeImageSetDataDict[scoreModeInfoCode].resultSmallImageFullPath[imageCode];
        }

        public int GetResultSmallTextureCount(int scoreModeInfoCode)
        {
            if (this.scoreModeImageSetDataDict == null) return 0;
            if (!this.scoreModeImageSetDataDict.ContainsKey(scoreModeInfoCode)) return 0;

            return this.scoreModeImageSetDataDict[scoreModeInfoCode].resultSmallImageFullPath.Count;
        }

        public string GetTitleTexturePath(int scoreModeInfoCode)
        {
            if (this.scoreModeImageSetDataDict == null) return null;
            if (!this.scoreModeImageSetDataDict.ContainsKey(scoreModeInfoCode)) return null;

            return this.scoreModeImageSetDataDict[scoreModeInfoCode].titleImageFullPath;
        }

        public string GetResultBackgroundTexturePath(int scoreModeInfoCode)
        {
            if (this.scoreModeImageSetDataDict == null) return null;
            if (!this.scoreModeImageSetDataDict.ContainsKey(scoreModeInfoCode)) return null;

            return this.scoreModeImageSetDataDict[scoreModeInfoCode].resultBackgroundImageFullPath;
        }

        public string GetResultFailBackgroundTexturePath(int scoreModeInfoCode)
        {
            if (this.scoreModeImageSetDataDict == null) return null;
            if (!this.scoreModeImageSetDataDict.ContainsKey(scoreModeInfoCode)) return null;

            return this.scoreModeImageSetDataDict[scoreModeInfoCode].resultFailImageFullPath;
        }
    }

    public class ArtistStorage : Storage
    {
        public Dictionary<int, ArtistInfoData> ArtistInfoMap { get; private set; }

        public List<ArtistInfoData> ArtistInfoDisplayList;

        public ArtistStorage()
        {
            var artistInfoSheetData = SBDataSheet.Instance.ArtistInfoSon;

            ArtistInfoMap = new Dictionary<int, ArtistInfoData>();

            foreach (ArtistInfoSon data in artistInfoSheetData.Values)
            {
                ArtistInfoData artistData = new ArtistInfoData(data);
                ArtistInfoMap.Add(data.Code, artistData);
            }

            ArtistInfoDisplayList = new List<ArtistInfoData>();
            UpdateArtistInfoDataList();
        }

        public class ArtistInfoData
        {
            public ArtistInfoSon ArtisData;

            public ArtistInfoData(ArtistInfoSon data)
            {
                this.ArtisData = data;
            }
        }

        public void UpdateArtistInfoDataList()
        {
            List<ArtistInfoData> datas = new List<ArtistInfoData>();

            var enumerator = ArtistInfoMap.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var data = enumerator.Current.Value;
                    datas.Add(data);
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }

            /*datas.Sort((l, r) =>
            {
                return (l.OrderIndex - r.OrderIndex);
            });*/

            ArtistInfoDisplayList = new List<ArtistInfoData>();

            for (int i = 0; i < datas.Count; i++)
            {
                try
                {
                    var data = datas[i];

                    if (data.ArtisData.UseBool)
                    {
                        ArtistInfoDisplayList.Add(data);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }
        }

        public int DisplayArtistCount
        {
            get
            {
                return this.ArtistInfoDisplayList.Count;
            }
        }
    }


    public class ThemeStorage : Storage
    {
        public Dictionary<int, ThemeInfoData> ThemeInfoMap { get; private set; }

        // 테마정보에 따른 카드정보들.
       // public Dictionary<int, List<MyCardStorage.CardItem>> ThemeCardMap { get; private set; }

        // 내 카드에서 보여줘야하는 필터, 소팅되는 테마 리스트들
        public List<ThemeInfoData> ThemeSortList { get; private set; }
        

        public List<ThemeInfoData> ThemeInfoDisplayList;

        // 보상 받은 테마 보상 리스트.
        //public List<int> ThemeRewards;

        public ThemeStorage()
        {
            var themeInfoSheetData = SBDataSheet.Instance.ThemeInfoSon;

            ThemeInfoMap = new Dictionary<int, ThemeInfoData>();
            //ThemeCardMap = new Dictionary<int, List<MyCardStorage.CardItem>>();

            foreach (ThemeInfoSon data in themeInfoSheetData.Values)
            {
                ThemeInfoData artistData = new ThemeInfoData(data);
                ThemeInfoMap.Add(data.Code, artistData);
                //ThemeCardMap.Add(data.Code, new List<MyCardStorage.CardItem>());
            }

            ThemeInfoDisplayList = new List<ThemeInfoData>();
            UpdateThemeInfoDataList();
        }

        public class ThemeInfoData
        {
            public ThemeInfoSon ThemeData;

            public List<MyCardStorage.CardItem> CardItems;

            public bool isRewardReceived;

            public ThemeInfoData(ThemeInfoSon data)
            {
                this.ThemeData = data;
                this.CardItems = new List<MyCardStorage.CardItem>();
            }

            public void AddCardItem(MyCardStorage.CardItem card)
            {
                this.CardItems.Add(card);
            }

            public int AchieveCardCount
            {
                get
                {
                    int count = 0;
                    for(int i =0; i < CardItems.Count; i++)
                    {
                        if(CardItems[i].grade > CardGradeType.None)
                        {
                            count += 1;
                        }
                    }

                    return count;
                }
            }

            public bool IsAchieve
            {
                get
                {
                    bool isAchieve = true;
                    for (int i = 0; i < CardItems.Count; i++)
                    {
                        if (CardItems[i].grade <= CardGradeType.None)
                        {
                            isAchieve = false;
                            break;
                        }
                    }

                    return isAchieve;
                }
            }
        }

        public void SetSortThemeList(List<ThemeInfoData> themeList)
        {
            this.ThemeSortList = themeList;
        }

        public void UpdateThemeInfoDataList()
        {
            List<ThemeInfoData> datas = new List<ThemeInfoData>();

            var enumerator = ThemeInfoMap.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var data = enumerator.Current.Value;
                    if (data.CardItems.Count > 0)
                    {
                        datas.Add(data);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }

            /*datas.Sort((l, r) =>
            {
                return (l.OrderIndex - r.OrderIndex);
            });*/

            ThemeInfoDisplayList = new List<ThemeInfoData>();

            for (int i = 0; i < datas.Count; i++)
            {
                try
                {
                    var data = datas[i];

                    ThemeInfoDisplayList.Add(data);

                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }
        }


        public void ThemeListFilterling(ref List<ThemeStorage.ThemeInfoData> themeList, FilterType type, List<int> filterList)
        {
            if (filterList.Count == 0)
                return;
            
            switch (type)
            {
                case FilterType.Theme:

                    themeList = themeList.FindAll(x => filterList.Contains(this.ConvertThemeCodeToIndex((int)x.ThemeData.Code)));

                    break;
            }
        }

        public int ConvertThemeCodeToIndex(int code)
        {
            int index = -1;

            for (int i = 0; i < GameStorage.ThemeStorage.ThemeInfoDisplayList.Count; i++)
            {
                if (GameStorage.ThemeStorage.ThemeInfoDisplayList[i].ThemeData.Code == code)
                {
                    return i;
                }
            }
            return index;
        }

        public void ThemeListSorting(ref List<ThemeStorage.ThemeInfoData> themeList, SortType sortType, OrderType orderType)
        {
            switch (sortType)
            {
                case SortType.Complete:
                    this.OnSortComplete(ref themeList, orderType);
                    break;

                case SortType.Update:
                    OnSortUpdate(ref themeList, orderType);
                    break;
            }
        }

        // 완성도 순.
        public void OnSortComplete(ref List<ThemeStorage.ThemeInfoData> themeList, OrderType orderType)
        {
            if (orderType == OrderType.Asc)
            {
                themeList.Sort((l, r) =>
                {
                    return (l.AchieveCardCount > r.AchieveCardCount) ? 1 : (l.AchieveCardCount < r.AchieveCardCount) ? -1 : l.ThemeData.Code.CompareTo(r.ThemeData.Code);
                });
            }
            else
            {
                themeList.Sort((l, r) =>
                {
                    return (l.AchieveCardCount < r.AchieveCardCount) ? 1 : (l.AchieveCardCount > r.AchieveCardCount) ? -1 : l.ThemeData.Code.CompareTo(r.ThemeData.Code);
                });
            }
        }

        // 업데이트 순.
        public void OnSortUpdate(ref List<ThemeStorage.ThemeInfoData> themeList, OrderType orderType)
        {
            if (orderType == OrderType.Asc)
            {
                themeList.Sort((l, r) =>
                {
                    return (l.ThemeData.Code - r.ThemeData.Code);
                });
            }
            else
            {
                themeList.Sort((l, r) =>
                {
                    return (r.ThemeData.Code - l.ThemeData.Code);
                });
            }
        }


        public int ThemeCount
        {
            get
            {
                return this.ThemeInfoDisplayList.Count;
            }
        }


        public int ThemeAchieveCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < this.ThemeInfoDisplayList.Count; i++)
                {
                    if (this.ThemeInfoDisplayList[i].IsAchieve)
                    {
                        count += 1;
                    }
                }
                return count;
            }
        }

        public void SetThemeRewardList(int[] rewards)
        {
           if(rewards != null && rewards.Length > 0)
           {
                for(int i = 0; i < rewards.Length; i++)
                {
                    ThemeInfoMap[rewards[i]].isRewardReceived = true;
                }        
           }
        }

        public void AddThemeRewardList(int code)
        {
            ThemeInfoMap[code].isRewardReceived = true;
        }
    }

    public class SeasonBuffStorage : Storage
    {
        public List<CardInfoSon> displayList;
        
        public SeasonBuffStorage()
        {
            this.displayList = new List<CardInfoSon>();
            
            if(SBDataSheet.Instance.CardInfoSon == null) return;
            if(SBDataSheet.Instance.ArtistInfoSon == null) return;
            
            List<CardInfoSon> assetCardInfoList = SBDataSheet.Instance.CardInfoSon.Values.ToList();
            List<ArtistInfoSon> availableArtistInfoSons = SBDataSheet.Instance.ArtistInfoSon.Values
                .ToList()
                .FindAll(x => x.UseBool == true);

            var query =
                from assetCard in assetCardInfoList
                where availableArtistInfoSons.Exists(x => x.Code == assetCard.Code)
                select assetCard;
            
            this.displayList = query.ToList();
        }

        public List<CardInfoSon> GetCurrentSeasonBuffList(int scoreModeInfoCode)
        {
            if (this.displayList == null) return null;
            if (SBDataSheet.Instance.ScoreModeInfoSon == null) return null;
            if (SBDataSheet.Instance.ScoreBuffCardSon == null) return null;
            
            var scoreModeInfo = GameStorage.ScoreModeStorage.GetScoreModeInfo(scoreModeInfoCode);
            if (scoreModeInfo == null) return null;

            int scoreBuffCardSonCode = scoreModeInfo.BuffCard;
            var scoreBuffCardSon = SBDataSheet.Instance.ScoreBuffCardSon.Values
                .ToList()
                .Find(x => x.Bundle == scoreBuffCardSonCode);
            if (scoreBuffCardSon == null) return null;
            
            int themeInfoSonCode = scoreBuffCardSon.BuffTheme;
            
            var result = this.displayList.FindAll(x => x.ThemeCode == themeInfoSonCode);
            return result;
        }
    }


    public class MissionStorage : Storage
    {
        // 미션 정보 Map. (일일, 주간, 이벤트)
        public Dictionary<int, MissionInfo> MissionInfoMap { get; private set; }

        // 일일 미션 정보.
        public MissionInfoData DailyMissionData { get; private set; }

        // 주간 미션 정보.
        public MissionInfoData WeeklyMissionData { get; private set; }

        // 일일 미션, 주간 미션 유저정보 셋팅한 최근 시간.
        public DateTime DailyWeeklyMissionUserDataSetTime;

        // 이벤트 미션 정보
        public List<EventMissionInfoData> EventMissionDisplayList;

        // 이벤트 미션 유저정보 셋팅한 최근 시간.
        public DateTime EventMissionUserDataSetTime;

        public MissionStorage(MissionDto[] missions)
        {
            var missionInfoSheetData = SBDataSheet.Instance.MissionInfo;

            MissionInfoMap = new Dictionary<int, MissionInfo>();

            foreach (MissionInfo data in missionInfoSheetData.Values)
            {
                MissionInfoMap.Add(data.Code, data);
            }

            UpdateDailyMissionData();
            UpdateWeeklyMissionData();
            UpdateEventMissionDataList();

            List<MissionDto> eventMissions = new List<MissionDto>();

            foreach (MissionDto mission in missions)
            {
                Snowballs.Client.Type.MissionType missionType = (Snowballs.Client.Type.MissionType)MissionInfoMap[mission.code].MissionType;

                if (missionType == Snowballs.Client.Type.MissionType.Daily)
                {
                    UpdateUserDailyMissionData(mission);
                }
                else if(missionType == Snowballs.Client.Type.MissionType.Weekly)
                {
                    UpdateUserWeeklyMissionData(mission);
                }
                else if(missionType == Snowballs.Client.Type.MissionType.Event)
                {
                    eventMissions.Add(mission);
                }
            }

            UpdateUserEventMissionData(eventMissions);

            EventMissionUserDataSetTime = DailyWeeklyMissionUserDataSetTime = SBTime.Instance.ServerTime;
        }

        public void UpdateUserDailyWeeklyMissionData(MissionDto[] missions)
        {
            for(int i = 0; i < missions.Length; i++)
            {
                var data = MissionInfoMap[missions[i].code];
                switch ((Snowballs.Client.Type.MissionType)data.MissionType)
                {
                    case Snowballs.Client.Type.MissionType.Daily:
                        UpdateUserDailyMissionData(missions[i]);
                        break;

                    case Snowballs.Client.Type.MissionType.Weekly:
                        UpdateUserWeeklyMissionData(missions[i]);
                        break;
                }
            }

            BroadcastTunnel<string, int>.Notify("Snowballs.Client.RefreshRedDot", RewardableNormalMissionCount);
        }

        // 셋팅된 일일미션 데이터에 유저 데이터를 업데이트 한다.
        public void UpdateUserDailyMissionData(MissionDto mission)
        {
            if (DailyMissionData == null || DailyMissionData.MissionInfoSheetData.Code != mission.code)
            {
                UpdateDailyMissionData();
            }

            foreach (MissionElementDto element in mission.elements)
            {
                if(element.code == 0)
                {
                    DailyMissionData.SetIsReceivedAllClear(element.isReceived);
                }
                else if (DailyMissionData.Missions.Exists(x => x.MissionBundle.Code == element.code))
                {
                    var data = DailyMissionData.Missions.Find(x => x.MissionBundle.Code == element.code);
                    data.ProgressValue = element.count;

                    if (element.isReceived)
                    {
                        data.status = MissionStatusType.Complete;
                    }
                    else
                    {
                        if (element.count >= data.MissionCount)
                        {
                            data.status = MissionStatusType.Receivable;
                        }
                        else
                        {
                            data.status = MissionStatusType.NotAchieve;
                        }
                    }
                }
            }
        }

        // 셋팅된 주간미션 데이터에 유저 데이터를 업데이트 한다.
        public void UpdateUserWeeklyMissionData(MissionDto mission)
        {
            if (WeeklyMissionData == null || WeeklyMissionData.MissionInfoSheetData.Code != mission.code)
            {
                UpdateWeeklyMissionData();
            }

            foreach (MissionElementDto element in mission.elements)
            {
                if (element.code == 0)
                {
                    WeeklyMissionData.SetIsReceivedAllClear(element.isReceived);
                }
                else if (WeeklyMissionData.Missions.Exists(x => x.MissionBundle.Code == element.code))
                {
                    var data = WeeklyMissionData.Missions.Find(x => x.MissionBundle.Code == element.code);
                    data.ProgressValue = element.count;

                    if (element.isReceived)
                    {
                        data.status = MissionStatusType.Complete;
                    }
                    else
                    {
                        if (element.count >= data.MissionCount)
                        {
                            data.status = MissionStatusType.Receivable;
                        }
                        else
                        {
                            data.status = MissionStatusType.NotAchieve;
                        }
                    }
                }
            }
        }

        // 셋팅된 주간미션 데이터에 유저 데이터를 업데이트 한다.
        public void UpdateUserEventMissionData(List<MissionDto> missions)
        {
            if (EventMissionDisplayList == null)
            {
                UpdateWeeklyMissionData();
            }

            for(int i = 0; i < EventMissionDisplayList.Count; i++)
            {
                if (missions.Exists(x => x.code == EventMissionDisplayList[i].MissionInfoSheetData.Code))
                {
                    var missionData = missions.Find(x => x.code == EventMissionDisplayList[i].MissionInfoSheetData.Code);

                    foreach (MissionElementDto element in missionData.elements)
                    {
                        if (element.code == 0)
                        {
                            EventMissionDisplayList[i].SetIsReceivedAllClear(element.isReceived);
                        }
                        else if (EventMissionDisplayList[i].Missions.Exists(x => x.MissionBundle.Code == element.code))
                        {
                            var data = EventMissionDisplayList[i].Missions.Find(x => x.MissionBundle.Code == element.code);

                            data.ProgressValue = element.count;

                            if (element.isReceived)
                            {
                                data.status = MissionStatusType.Complete;
                            }
                            else
                            {
                                if (element.count >= data.MissionCount)
                                {
                                    data.status = MissionStatusType.Receivable;
                                }
                                else
                                {
                                    data.status = MissionStatusType.NotAchieve;
                                }
                            }
                        }
                    }
                }
            }

            BroadcastTunnel<string, int>.Notify("Snowballs.Client.RefreshRedDot", RewardableEventMissionCount);

        }

        /*public void UpdateUserEventMissionData(MissionDto mission)
        {
            if (EventMissionDisplayList == null)
            {
                UpdateWeeklyMissionData();
            }

            var eventMisson = EventMissionDisplayList.Find(x => x.MissionInfoSheetData.Code == mission.code);

            foreach (MissionElementDto element in mission.elements)
            {
            
                var data = eventMisson.Missions.Find(x => x.MissionBundle.Code == element.code);

                data.ProgressValue = element.count;

                if (element.isReceived)
                {
                    data.status = MissionStatusType.Complete;
                }
                else
                {
                    if (element.count >= data.MissionCount)
                    {
                        data.status = MissionStatusType.Receivable;
                    }
                    else
                    {
                        data.status = MissionStatusType.NotAchieve;
                    }
                }
            }
        }*/


        public void UpdateEventMissionDataList()
        {
            if (EventMissionDisplayList == null)
            {
                EventMissionDisplayList = new List<EventMissionInfoData>();
            }
            else
            {
                EventMissionDisplayList.Clear();
            }

            DateTime now = SBTime.Instance.ServerTime;

            var enumerator = MissionInfoMap.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var data = enumerator.Current.Value;

                    if (now >= data.DT_StartAt && now < data.DT_EndAt && (Snowballs.Client.Type.MissionType)data.MissionType == Snowballs.Client.Type.MissionType.Event)
                    {
                        var eventMissionData = new EventMissionInfoData();
                        eventMissionData.Missions = new List<MissionBundleData>();

                        eventMissionData.MissionInfoSheetData = MissionInfoMap[data.Code];

                        foreach (MissionBundle bundle in eventMissionData.MissionInfoSheetData.GetBundle())
                        {
                            MissionBundleData missionBundleData = new MissionBundleData();

                            missionBundleData.MissionBundle = bundle;

                            eventMissionData.Missions.Add(missionBundleData);
                        }

                        eventMissionData.Missions.Sort((l, r) =>
                        {
                            return (l.MissionBundle.OrderIndex - r.MissionBundle.OrderIndex);
                        });

                        eventMissionData.SetDataDateTime = now;

                        eventMissionData.MissionEndTime = data.DT_EndAt;

                        EventMissionDisplayList.Add(eventMissionData);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }
            }

            EventMissionDisplayList.Sort((l, r) =>
            {
                return (l.MissionInfoSheetData.OrderIndex - r.MissionInfoSheetData.OrderIndex);
            });
        }

        public bool IsCheckEventMissionEnd()
        {
            if (EventMissionDisplayList != null)
            {
                DateTime now = SBTime.Instance.ServerTime;

                for (int i = 0; i < EventMissionDisplayList.Count; i++)
                {
                    if (now > EventMissionDisplayList[i].MissionEndTime)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public class MissionInfoData
        {
            public MissionInfo MissionInfoSheetData; // MissionInfo 시트 데이터.

            public string TitleLocale { get { return LocaleController.GetLocale(MissionInfoSheetData.GetMissionLocaleByTitleLocale()); } }

            public WWWFile.DownloadPath TitleImage { get { return TextureController.GetTexturePath(MissionInfoSheetData.GetMissionResourceByTitleImage()); } }

            // 올 클리어 보상 상태.
            public MissionStatusType ClearStatus
            {
                get
                {
                    if (isReceivedAllClear)
                    {
                        return MissionStatusType.Complete;
                    }
                    else
                    {
                        bool isAllClear = true;
                        foreach (MissionBundleData missionBundleData in Missions)
                        {
                            if (missionBundleData.status != MissionStatusType.Complete)
                            {
                                isAllClear = false;
                                break;
                            }
                        }

                        if(isAllClear)
                        {
                            return MissionStatusType.Receivable;
                        }
                        else
                        {
                            return MissionStatusType.NotAchieve;
                        }
                    }
                }
            }

            // 올 클리어 보상이 있는지.
            public bool IsClearReward
            {
                get { return (this.MissionInfoSheetData.ClearReward != 0 && this.MissionInfoSheetData.Quantity != 0); }
            }

            // 서버에서 받은 올 클리어 보상 상태. 외부에서 쓸일이 없다.
            private bool isReceivedAllClear;

            public void SetIsReceivedAllClear(bool isReceived)
            {
                this.isReceivedAllClear = isReceived;
            }

            // 올 클리어 보상 아이템 이미지.
            public WWWFile.DownloadPath ClearRewardImage { get { return TextureController.GetTexturePath(MissionInfoSheetData.GetItemProductionByClearReward().GetItemResourceByIconImage());  } }

            // 올 클리어 보상 아이템 수량.
            public int ClearRewardQuantity {  get { return MissionInfoSheetData.Quantity; } }

            // 올 클리어 보상 아이템 타이틀.
            public string ClearRewardTitle { get { return LocaleController.GetLocale(MissionInfoSheetData.GetItemProductionByClearReward().GetItemLocaleByNameLocale()); } }

            // 올 클리어 보상 아이템이 박스 아이템인지.
            public bool IsClearRewardBoxItem { get { return (ItemDataItemType)MissionInfoSheetData.GetItemProductionByClearReward().ItemType == ItemDataItemType.ItemBox; } }

            // 올 클리어 보상 아이템이 박스 아이템이면 아이템 리스트.
            public List<ItemBox> ClearRewardBoxItems { get { return MissionInfoSheetData.GetItemProductionByClearReward().GetBoxBundle(); } }


            // 올 클리어 클리어 총 개수.
            public int ClearAllCount { get { return Missions.Count; } }

            // 클리어 한 미션 개수.
            public int ClearCount 
            { 
                get 
                {
                    int count = 0;

                    foreach(MissionBundleData missionBundleData in Missions)
                    {
                        if(missionBundleData.status == MissionStatusType.Complete)
                        {
                            count++;
                        }
                    }
                    return count;
                } 
            }

            // 보상 받을 수 있는 미션 개수.
            public int ReceivableCount
            {
                get
                {
                    int count = 0;

                    foreach (MissionBundleData missionBundleData in Missions)
                    {
                        if (missionBundleData.status == MissionStatusType.Receivable)
                        {
                            count++;
                        }
                    }

                    if (IsClearReward)
                    {
                        if (ClearStatus == MissionStatusType.Receivable)
                        {
                            count++;
                        }
                    }

                    // 올클리어 보상도 추가해야함. 아직 서버쪽에서 내려주지 않아서. 서버 작업 완료되면 추가해야함.!!!!!!!!!!!!!!!!!!!!!

                    return count;
                }
            }

            // 하위 미션 정보들.
            public List<MissionBundleData> Missions; 

            // 정보 받아온(Set 한) 시간.
            public DateTime SetDataDateTime; 

            // 미션 종료 되는 시간.
            public DateTime MissionEndTime;
        }

        public class EventMissionInfoData : MissionInfoData
        {
            // 배너 이미지.
            public WWWFile.DownloadPath BannerImage { get { return TextureController.GetTexturePath(MissionInfoSheetData.GetMissionResourceByBannerResource()); } }

            // 해더 이미지.
            public WWWFile.DownloadPath HeaderImage { get { return TextureController.GetTexturePath(MissionInfoSheetData.GetMissionResourceByHeaderResource()); } }

            // 하단 로케일.
            public string BottomLocale { get { return LocaleController.GetLocale(MissionInfoSheetData.GetMissionLocaleByBottomLocale()); } }

            // 헬프 로케일.
            public string HelpLocale
            {
                get { return LocaleController.GetLocale(MissionInfoSheetData.GetMissionLocaleByHelpLocale()); }
            }



            // 이벤트 리스트의 빨간점 표시 여부.
            public bool IsRedDot
            {
                get 
                {
                    foreach (MissionBundleData missionBundleData in Missions)
                    {
                        if (missionBundleData.status == MissionStatusType.Receivable)
                        {
                           return true;
                        }
                    }

                    if (IsClearReward)
                    {
                        if (ClearStatus == MissionStatusType.Receivable)
                        {
                            return true;
                        }
                    }

                    return false;
                }
            }

            // 이벤트중인지.
            public bool IsEventTime
            {
                get
                {
                    var now = SBTime.Instance.ServerTime;

                    if(now >= MissionInfoSheetData.DT_StartAt && now < MissionInfoSheetData.DT_EndAt)
                    {
                        return true;
                    }
                    return false;
                }
            }
        }


        public class MissionBundleData
        {
            public MissionBundle MissionBundle;   

            // 미션 타이틀 텍스트.
            public string Title 
            {
                get
                {
                    string missionLocale = LocaleController.GetLocale(MissionBundle.GetMissionConditionByMissionCondition().GetMissionLocaleByMissionLocale());
                    if (missionLocale.Contains("{0}"))
                    {
                        return string.Format(LocaleController.GetLocale(MissionBundle.GetMissionConditionByMissionCondition().GetMissionLocaleByMissionLocale()), MissionBundle.MissionCount);
                    }
                    else
                    {
                        return missionLocale;
                    }
                } 
            }

            // 미션 타이틀 이미지.
            public WWWFile.DownloadPath TitleImage { get { return TextureController.GetTexturePath(MissionBundle.GetMissionConditionByMissionCondition().GetMissionResourceByMissionIcon()); } }

            // 보상 아이템 이미지.
            public WWWFile.DownloadPath RewardImage { get { return TextureController.GetTexturePath(MissionBundle.GetItemProductionByReward().GetItemResourceByIconImage()); } }

            // 보상 아이템 수량.
            public int Quantity { get { return MissionBundle.Quantity; } }

            // 보상 아이템 타이틀.
            public string RewardTitle { get { return LocaleController.GetLocale(MissionBundle.GetItemProductionByReward().GetItemLocaleByNameLocale()); } }

            // 보상 아이템이 박스 아이템인지.
            public bool IsRewardBoxItem
            {
                get
                {
                    return (ItemDataItemType)MissionBundle.GetItemProductionByReward().ItemType == ItemDataItemType.ItemBox;
                }
            }

            // 올 클리어 보상 아이템이 박스 아이템이면 아이템 리스트.
            public List<ItemBox> RewardBoxItems { get { return MissionBundle.GetItemProductionByReward().GetBoxBundle(); } }


            // 미션 달성 카운트.
            public long MissionCount { get { return MissionBundle.MissionCount; } }

            // 현재 달성 한 카운트(값).
            public int ProgressValue;

            // 현재 상태.
            public MissionStatusType status;

        }

        // 일일 미션 데이터 셋팅.
        public void UpdateDailyMissionData()
        {
            DateTime now = SBTime.Instance.ServerTime;

            if(DailyMissionData != null)
            {
                if(now > DailyMissionData.MissionEndTime)
                {
                    DailyMissionData = new MissionInfoData();
                    DailyMissionData.Missions = new List<MissionBundleData>();
                }
                else
                {
                    return;
                }
            }
            else
            {
                DailyMissionData = new MissionInfoData();
                DailyMissionData.Missions = new List<MissionBundleData>();
            }

            var enumerator = MissionInfoMap.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var data = enumerator.Current.Value;

                    if (now >= data.DT_StartAt && now < data.DT_EndAt && (Snowballs.Client.Type.MissionType)data.MissionType == Snowballs.Client.Type.MissionType.Daily)
                    {
                        DailyMissionData.MissionInfoSheetData = MissionInfoMap[data.Code];

                        foreach (MissionBundle bundle in DailyMissionData.MissionInfoSheetData.GetBundle())
                        {
                            MissionBundleData missionBundleData = new MissionBundleData();

                            missionBundleData.MissionBundle = bundle;

                            DailyMissionData.Missions.Add(missionBundleData);
                        }

                        DailyMissionData.Missions.Sort((l, r) =>
                        {
                            return (l.MissionBundle.OrderIndex - r.MissionBundle.OrderIndex);
                        });

                        DailyMissionData.SetDataDateTime = now;

                        DailyMissionData.MissionEndTime = new DateTime(now.Year, now.Month, now.Day).AddDays(1);

                        break;
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }

            }                

            /*foreach (MissionElementDto element in mission.elements)
            {
                MissionBundleData missionBundleData = new MissionBundleData();

                var data = DailyMissionData.MissionInfoSheetData.GetBundle();

                var missionBundle = data.Find(x => x.Code == element.code);

                missionBundleData.MissionBundle = missionBundle;
                missionBundleData.ProgressValue = element.count;
                
                if(element.isReceived)
                {
                    missionBundleData.status = MissionStatusType.Complete;
                }
                else
                {
                    if(element.count >= missionBundle.MissionCount)
                    {
                        missionBundleData.status = MissionStatusType.Receivable;
                    }
                    else
                    {
                        missionBundleData.status = MissionStatusType.NotAchieve;
                    }
                }

                DailyMissionData.Missions.Add(missionBundleData);
            }*/

   
        }


        // 주간 미션 데이터 셋팅.
        public void UpdateWeeklyMissionData()
        {
            DateTime now = SBTime.Instance.ServerTime;

            if (WeeklyMissionData != null)
            {
                if (now > WeeklyMissionData.MissionEndTime)
                {
                    WeeklyMissionData = new MissionInfoData();
                    WeeklyMissionData.Missions = new List<MissionBundleData>();
                }
                else
                {
                    return;
                }
            }
            else
            {
                WeeklyMissionData = new MissionInfoData();
                WeeklyMissionData.Missions = new List<MissionBundleData>();
            }

            var enumerator = MissionInfoMap.GetEnumerator();
            while (enumerator.MoveNext())
            {
                try
                {
                    var data = enumerator.Current.Value;

                    if (now >= data.DT_StartAt && now < data.DT_EndAt && (Snowballs.Client.Type.MissionType)data.MissionType == Snowballs.Client.Type.MissionType.Weekly)
                    {
                        WeeklyMissionData.MissionInfoSheetData = MissionInfoMap[data.Code];

                        foreach (MissionBundle bundle in WeeklyMissionData.MissionInfoSheetData.GetBundle())
                        {
                            MissionBundleData missionBundleData = new MissionBundleData();

                            missionBundleData.MissionBundle = bundle;

                            WeeklyMissionData.Missions.Add(missionBundleData);
                        }

                        WeeklyMissionData.Missions.Sort((l, r) =>
                        {
                            return (l.MissionBundle.OrderIndex - r.MissionBundle.OrderIndex);
                        });

                        DateTime today = new DateTime(now.Year, now.Month, now.Day);

                        WeeklyMissionData.MissionEndTime = GetNextWeekday(today, DayOfWeek.Monday);

                        break;
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning(e);
                }

            }


            /*foreach (MissionBundle bundle in WeeklyMissionData.MissionInfoSheetData.GetBundle())
            {
                MissionBundleData missionBundleData = new MissionBundleData();

                missionBundleData.MissionBundle = bundle;

                WeeklyMissionData.Missions.Add(missionBundleData);
            }*/

        }

        public static DateTime GetNextWeekday(DateTime today, DayOfWeek day)
        {
            int daysUntilMonday = ((int)DayOfWeek.Monday - (int)today.DayOfWeek + 7) % 7;

            DateTime nextMonday = today.AddDays(daysUntilMonday);

            if (nextMonday == today)
            {
                nextMonday = nextMonday.AddDays(7);
            }
            return nextMonday;
        }

        // 현재 Storage에 셋팅 된 데이터가 현재 날짜의 일일 미션 데이터가 맞는지 체크 하는 함수.
        // true : 현재 데이터 맞음. false : 이전 날짜의 데이터라 데이터 새롭게 갱신 필요.
        public bool IsCheckDailyMission()
        {
            return true;
        }

        // 현재 Storage에 셋팅 된 데이터가 현재 날짜의 주간 미션 데이터가 맞는지 체크 하는 함수.
        // true : 현재 데이터 맞음. false : 이전 날짜의 데이터라 데이터 새롭게 갱신 필요.
        public bool IsCheckWeeklyMission()
        {
            return true;
        }

        public void SetMissionRewardComplete(Snowballs.Client.Type.MissionType type, int missioninfo, int missionBundle)
        {
            switch(type)
            {
                case Snowballs.Client.Type.MissionType.Daily:

                    if(DailyMissionData.MissionInfoSheetData.Code == missioninfo)
                    {
                        if (DailyMissionData.Missions.Exists(x => x.MissionBundle.Code == missionBundle))
                        {
                            var data = DailyMissionData.Missions.Find(x => x.MissionBundle.Code == missionBundle);

                            data.status = MissionStatusType.Complete;
                        }
                        else if(missionBundle == 0)
                        {
                            DailyMissionData.SetIsReceivedAllClear(true);
                        }
                    }
                    break;


                case Snowballs.Client.Type.MissionType.Weekly:

                    if (WeeklyMissionData.MissionInfoSheetData.Code == missioninfo)
                    {
                        if (WeeklyMissionData.Missions.Exists(x => x.MissionBundle.Code == missionBundle))
                        {
                            var data = WeeklyMissionData.Missions.Find(x => x.MissionBundle.Code == missionBundle);

                            data.status = MissionStatusType.Complete;
                        }
                        else if (missionBundle == 0)
                        {
                            WeeklyMissionData.SetIsReceivedAllClear(true);
                        }
                    }
                    break;


                case Snowballs.Client.Type.MissionType.Event:

                    if (EventMissionDisplayList.Exists(x => x.MissionInfoSheetData.Code == missioninfo))
                    {
                        var missionInfo = EventMissionDisplayList.Find(x => x.MissionInfoSheetData.Code == missioninfo);

                        if (missionInfo.Missions.Exists(x => x.MissionBundle.Code == missionBundle))
                        {
                            var data = missionInfo.Missions.Find(x => x.MissionBundle.Code == missionBundle);

                            data.status = MissionStatusType.Complete;
                        }
                        else if (missionBundle == 0)
                        {
                            missionInfo.SetIsReceivedAllClear(true);
                        }
                    }
                    break;
            }
            
            BroadcastTunnel<string, int>.Notify("Snowballs.Client.RefreshRedDot", 0);
        }

        public void UpdateMissionCount(int missionBundle, int value)
        {

            // 일일미션 체크.
            if (DailyMissionData != null && DailyMissionData.Missions.Exists(x => x.MissionBundle.Code == missionBundle))
            {
                var data = DailyMissionData.Missions.Find(x => x.MissionBundle.Code == missionBundle);

                data.ProgressValue = value;

                if (data.status != MissionStatusType.Complete)
                {
                    if (value >= data.MissionCount)
                    {
                        data.status = MissionStatusType.Receivable;
                    }
                    else
                    {
                        data.status = MissionStatusType.NotAchieve;
                    }
                }
            }

            // 주간 미션 체크.
            if (WeeklyMissionData != null && WeeklyMissionData.Missions.Exists(x => x.MissionBundle.Code == missionBundle))
            {
                var data = WeeklyMissionData.Missions.Find(x => x.MissionBundle.Code == missionBundle);

                data.ProgressValue = value;

                if (data.status != MissionStatusType.Complete)
                {
                    if (value >= data.MissionCount)
                    {
                        data.status = MissionStatusType.Receivable;
                    }
                    else
                    {
                        data.status = MissionStatusType.NotAchieve;
                    }
                }
            }

            // 이벤트 미션 체크.
            if (EventMissionDisplayList != null)
            {
                for (int i = 0; i < EventMissionDisplayList.Count; i++)
                {
                    if (EventMissionDisplayList[i].Missions.Exists(x => x.MissionBundle.Code == missionBundle))
                    {
                        var data = EventMissionDisplayList[i].Missions.Find(x => x.MissionBundle.Code == missionBundle);

                        data.ProgressValue = value;

                        if (data.status != MissionStatusType.Complete)
                        {
                            if (value >= data.MissionCount)
                            {
                                data.status = MissionStatusType.Receivable;
                            }
                            else
                            {
                                data.status = MissionStatusType.NotAchieve;
                            }
                        }
                    }
                }
            }
            
            BroadcastTunnel<string, int>.Notify("Snowballs.Client.RefreshRedDot", 0);
        }

        // 일반 미션을 완료하여 보상 받을 수 있는 미션 수. (일일 + 주간)
        public int RewardableNormalMissionCount
        {
            get
            {
                return this.RewardableDailyMissionCount + this.RewardableWeeklyMissionCount;
            }
        }

        // 일일 미션을 완료하여 보상 받을 수 있는 미션 수. 
        public int RewardableDailyMissionCount
        {
            get
            {
                return this.DailyMissionData.ReceivableCount;
            }
        }

        // 주간 미션을 완료하여 보상 받을 수 있는 미션 수. 
        public int RewardableWeeklyMissionCount
        {
            get
            {
                return this.WeeklyMissionData.ReceivableCount;
            }
        }

        // 이벤트 미션을 완료하여 보상 받을 수 있는 미션 수.
        public int RewardableEventMissionCount
        {
            get
            {
                int count = 0;

                if (this.EventMissionDisplayList != null)
                {
                    for (int i = 0; i < this.EventMissionDisplayList.Count; i++)
                    {
                        count += this.EventMissionDisplayList[i].ReceivableCount;
                    }
                }
                return count;
            }
        }

    }
    
    public class TutorialProfileStorage : Storage
    {
        private Dictionary<int, TutorialProfile> displayList;
        public Dictionary<int, TutorialProfile> DisplayList => this.displayList;

        private Dictionary<int, TutorialProfileResource> tutorialResources;

        public TutorialProfileStorage()
        {
            {
                this.tutorialResources = new Dictionary<int, TutorialProfileResource>();
                TutorialProfileResource resource1 = new TutorialProfileResource();
                resource1.Code = 1;
                resource1.artistCode = 1;
                resource1.tutorialProfileResourceCode = 2001000;
                
                TutorialProfileResource resource2 = new TutorialProfileResource();
                resource2.Code = 2;
                resource2.artistCode = 2;
                resource2.tutorialProfileResourceCode = 2002000;
                
                TutorialProfileResource resource3 = new TutorialProfileResource();
                resource3.Code = 3;
                resource3.artistCode = 3;
                resource3.tutorialProfileResourceCode = 2003000;
                
                TutorialProfileResource resource4 = new TutorialProfileResource();
                resource4.Code = 4;
                resource4.artistCode = 4;
                resource4.tutorialProfileResourceCode = 2004000;
                
                TutorialProfileResource resource5 = new TutorialProfileResource();
                resource5.Code = 5;
                resource5.artistCode = 5;
                resource5.tutorialProfileResourceCode = 2005000;
                
                TutorialProfileResource resource6 = new TutorialProfileResource();
                resource6.Code = 6;
                resource6.artistCode = 6;
                resource6.tutorialProfileResourceCode = 2006000;
                
                this.tutorialResources.Add(resource1.tutorialProfileResourceCode, resource1);
                this.tutorialResources.Add(resource2.tutorialProfileResourceCode, resource2);
                this.tutorialResources.Add(resource3.tutorialProfileResourceCode, resource3);
                this.tutorialResources.Add(resource4.tutorialProfileResourceCode, resource4);
                this.tutorialResources.Add(resource5.tutorialProfileResourceCode, resource5);
                this.tutorialResources.Add(resource6.tutorialProfileResourceCode, resource6);
            }

            this.InitMemberProfiles();
        }

        public bool IsTargetCodeExist(int targetCode)
        {
            if (this.DisplayList == null || this.DisplayList.Count == 0) return false;
            var targetItem = this.DisplayList.Values
                .Where(x => x.itemResourceCode == targetCode)
                .ToList()
                .FirstOrDefault();
            
            return targetItem != null;
        }

        public int GetSelectedArtistCode()
        {
            var selectedTutorialVoiceCode = GameStorage.SelectedTutorialVoiceResourceCode;

            if (selectedTutorialVoiceCode == -1)
            {
                return -1;
            }

            var selectedTutorialResource =
                this.tutorialResources.Where(x => x.Value.tutorialProfileResourceCode == selectedTutorialVoiceCode)
                    .Select(x => x.Value).First();

            return selectedTutorialResource.artistCode;
        }

        public WWWFile.DownloadPath GetTutorialDowloadPath(int targetCode)
        {
            var targetItem = this.DisplayList.Values
                .Where(x => x.itemResourceCode == targetCode)
                .ToList()
                .FirstOrDefault();

            if (targetItem == null) return null;
            return targetItem.tutorialProfileDownloadPath;
        }

        private void InitMemberProfiles()
        {
            if(this.displayList != null) this.displayList.Clear();
            else this.displayList = new Dictionary<int, TutorialProfile>();

            foreach (KeyValuePair<int, TutorialProfileResource> keyValuePair in this.tutorialResources)
            {
                var tutorialResource = keyValuePair.Value;
                TutorialProfile tutorialProfile = new TutorialProfile();
                tutorialProfile.artistCode = tutorialResource.artistCode;
                tutorialProfile.itemResourceCode = tutorialResource.tutorialProfileResourceCode;
            
                ItemResource targetItemResource = SBDataSheet.Instance
                    .ItemResource[tutorialProfile.itemResourceCode];
                tutorialProfile.tutorialProfileDownloadPath = TextureController
                    .GetTexturePath(targetItemResource);
                
                this.displayList.Add(tutorialResource.Code, tutorialProfile);
            }
        }

        public class TutorialProfile
        {
            public int artistCode;
            public int itemResourceCode;
            public WWWFile.DownloadPath tutorialProfileDownloadPath;
        }

        public class TutorialProfileResource
        {
            public Int32 Code;
            public Int32 tutorialProfileResourceCode;           //itemResource Code와 매핑
            public Int32 artistCode;
        }
    }

    public class PopupStoreStorage : Storage
    {
        public delegate void delegateOnPopupStoreChanged();
        public delegateOnPopupStoreChanged OnPopupStoreChanged;

        private List<PopupStoreData> visiblePopupStoreCodeListInPuzzleLobby;
        private List<PopupStoreData> visiblePopupStoreCodeListInRhythmLobby;

        public bool IsActiveNewMark;
        
        public PopupStoreStorage()
        {
            this.AddProductSku();
            this.UpdateAvailablePopupStoreList();
        }
        
        private List<PopupStoreData> availablePopupStoreList;
        
        public List<PopupStoreData> GetAvailablePopupStore()
        {
            return this.availablePopupStoreList;
        }

        public bool IsAvailablePopupStoreExist()
        {
            if (this.availablePopupStoreList == null) return false;
            return this.availablePopupStoreList.Count > 0;
        }

        public void AddProductSku()
        {
            var popupStoreSheetData = SBDataSheet.Instance.PopUpStore;

            foreach (PopUpStore data in popupStoreSheetData.Values)
            {
                if (Application.platform == RuntimePlatform.Android)
                {
                    if (!string.IsNullOrEmpty(data.PopUpGoogleSku))
                    {
                        PurchaseController.AddProduct(data.PopUpGoogleSku, UnityEngine.Purchasing.ProductType.Consumable, data.PopUpInAppPriceKo);
                    }
                }
                else if (Application.platform == RuntimePlatform.IPhonePlayer)
                {
                    if (!string.IsNullOrEmpty(data.PopUpAppleSku))
                    {
                        PurchaseController.AddProduct(data.PopUpAppleSku, UnityEngine.Purchasing.ProductType.Consumable, data.PopUpInAppPriceKo);
                    }
                }
            }
        }


        public PopupStoreData GetMinimumRemainTimeStoreData()
        {
            //남은 시간순으로 정렬되어 있다는 가정하에...
            if (this.availablePopupStoreList == null || this.availablePopupStoreList.Count == 0) return null;
            return availablePopupStoreList.First();
        }

        /// <summary>
        /// 플레이어 정보의 값을 이용해서 구매 가능 팝업 리스트 작성한다.
        /// </summary>
        public void UpdateAvailablePopupStoreList()
        {
            if(this.availablePopupStoreList == null) this.availablePopupStoreList = new List<PopupStoreData>();
            
            var storePopUps = GameStorage.PlayerStorage.PlayerSubDto.storePopUps;
            foreach (StorePopUpDto storePopUpDto in storePopUps)
            {
                var targetStoreSheetData = SBDataSheet.Instance.PopUpStore[storePopUpDto.code];
                var endAt = storePopUpDto.expiredAt;
                var endAtDt = DateTime.Parse(endAt);
             
                //만료된건 제외
                if(endAtDt < SBTime.Instance.ServerTime) continue;
                
                SBDebug.Log("PopupStore " + targetStoreSheetData.Code + "List에 존재함");
                
                PopupStoreData storeData = new PopupStoreData(targetStoreSheetData, endAtDt);
                storeData.BuyCount = storePopUpDto.count;
                
                this.availablePopupStoreList.Add(storeData);
            }
            
            this.availablePopupStoreList.Sort(SortPopupStoreDisplayList);

            //this.AddDummyPopupStoreData();
        }
        
        //Invoke에 의해 팝업 상점 추가시 호출되는 함수
        public void AddAvailablePopupStore(InvokeDto invokeDto)
        {
            string resourceStr = invokeDto.resource;
            Int32.TryParse(resourceStr, out var popupStoreCode);
            
            //서버에서 1000나눠서 Value값을 보내주기 때문에 다시 1000을 곱함
            ulong invokeValue = (ulong)invokeDto.value * 1000;     //ecma262 format
            DateTime serverTime = SBTime.Instance.ecma262ToServerTime(invokeValue);
            
            this.AddAvailablePopupStore(popupStoreCode, serverTime);
        }

        public void AddAvailablePopupStore(int popupStoreCode, DateTime endTime)
        {
            if(this.availablePopupStoreList.Exists(x => x.Code == popupStoreCode)) return;
            
            SBDebug.Log("PopupStore 새롭게 추가됨 code : " + popupStoreCode);
            
            PopUpStore popUpStore = SBDataSheet.Instance.PopUpStore[popupStoreCode];
            PopupStoreData popupStoreData = new PopupStoreData(popUpStore, endTime);
            
            this.availablePopupStoreList.Add(popupStoreData);
            
            //가장 남은시간이 적은 패키지부터 보여주도록 순서 정렬
            this.availablePopupStoreList.Sort(SortPopupStoreDisplayList);

            this.OnPopupStoreChanged?.Invoke();
        }

        public void AddVisiblePopupStoreInPuzzleLobby(PopupStoreData popupStoreCode)
        {
            if (this.visiblePopupStoreCodeListInPuzzleLobby == null)
                this.visiblePopupStoreCodeListInPuzzleLobby = new List<PopupStoreData>();
            
            this.visiblePopupStoreCodeListInPuzzleLobby.Add(popupStoreCode);
        }

        public List<PopupStoreData> GetVisiblePuzzleLobbyPopupStoreList()
        {
            return this.visiblePopupStoreCodeListInPuzzleLobby;
        }

        public List<PopupStoreData> GetVisibleRhythmLobbyPopupStoreList()
        {
            return this.visiblePopupStoreCodeListInRhythmLobby;
        }

        public void AddVisiblePopupStoreInRhythmLobby(PopupStoreData popupStoreCode)
        {
            if (this.visiblePopupStoreCodeListInRhythmLobby == null)
                this.visiblePopupStoreCodeListInRhythmLobby = new List<PopupStoreData>();
            
            this.visiblePopupStoreCodeListInRhythmLobby.Add(popupStoreCode);
        }

        public void ResetVisiblePopupStoreInPuzzleLobby()
        {
            if(this.visiblePopupStoreCodeListInPuzzleLobby == null) return;
            
            this.visiblePopupStoreCodeListInPuzzleLobby.Clear();
        }

        public void ResetVisiblePopupStoreInRhythmLobby()
        {
            if(this.visiblePopupStoreCodeListInRhythmLobby == null) return;
            
            this.visiblePopupStoreCodeListInRhythmLobby.Clear();
        }

        private int SortPopupStoreDisplayList(PopupStoreData popupStoreData1, PopupStoreData popupStoreData2)
        {
            int dateCompare = popupStoreData1.EndTime.CompareTo(popupStoreData1.EndTime);

            if (dateCompare != 0)
            {
                return dateCompare;
            }

            return popupStoreData1.PopUpStoreTypeCnt.CompareTo(popupStoreData2.PopUpStoreTypeCnt);
        }

        public void RemoveAvailablePopupStore(int popupStoreCode)
        {
            if(this.availablePopupStoreList == null) return;

            var targetItem = this.availablePopupStoreList.Find(x => x.Code == popupStoreCode);
            if(targetItem == null) return;

            this.availablePopupStoreList.Remove(targetItem);
            this.OnPopupStoreChanged?.Invoke();
        }

        private void AddDummyPopupStoreData()
        {
            DateTime remainTime = SBTime.Instance.ServerTime;
            
            foreach (PopUpStore popUpStore in SBDataSheet.Instance.PopUpStore.Values)
            {
                //종료시간은 임의로 1분씩 늘어나게 설정한다.
                remainTime = remainTime.AddSeconds(120);
                PopupStoreData storeData = new PopupStoreData(popUpStore, remainTime);
                this.availablePopupStoreList.Add(storeData);
            }
            
            //가장 남은시간이 적은 패키지부터 보여주도록 순서 정렬
            this.availablePopupStoreList.Sort(SortPopupStoreDisplayList);
        }

        public class PopupStoreData
        {
            public int Code { get { return this.StoreData.Code; } }
            public bool IsInApp { get { return this.StoreData.BuyItemCnt == 0; } }
            
            public int PopUpStoreTypeCnt
            {
                get { return this.StoreData.PopUpStoreTypeCnt; }
            }

            private DateTime endTime;
            public DateTime EndTime
            {
                get
                {
                    return this.endTime;
                }
                set
                {
                    this.endTime = value;
                }
            }

            public TimeSpan RemainTime
            {
                get
                {
                    var diffTime = this.EndTime - SBTime.Instance.ServerTime;
                    return diffTime;
                }
            }
            
            public string Sku
            {
                get
                {
                    if (Application.platform == RuntimePlatform.Android)
                    {
                        return this.StoreData.PopUpGoogleSku;
                    }
                    else if (Application.platform == RuntimePlatform.IPhonePlayer)
                    {
                        return this.StoreData.PopUpAppleSku;
                    }
                    else
                    {
                        return string.Empty;
                    }
                }
            }

            /// <summary>
            /// 구매한 횟수
            /// </summary>
            private int buyCount;
            public int BuyCount
            {
                get
                {
                    return this.buyCount;
                }
                set
                {
                    this.buyCount = value;
                }
            }
            
            public PopUpStore StoreData;

            public PopupStoreData(PopUpStore storeData, DateTime endTime)
            {
                this.StoreData = storeData;
                this.EndTime = endTime;
            }
        }
    }

    public class RhythmGameStorage : Storage
    {
        private const string stageDummyFilePath = "STAGEs/0003";
        private const string stageTutorialFilePath = "STAGEs/tutorial_pattern";
        private const string stageTutorialOGGFilePath = "STAGEs/tutorial_pattern.ogg";


        public class ClearData
        {
            public int musicCode;
            public int grade;
            public int highRecord;
            public int tryCount;
            public int totalCount;
        }

        public class StartStage
        {
            public int rhythmStartNo;
            public int musicCode;
            public InGameLoadingData.DifficultyType difficulty;
            public InGameLoadingData.BackgroundType type;

            public bool isTutorial = false;

            public bool IsTutorial()
            {
                return isTutorial;
            }

            public string GetPlaySongNotePath
            {
                get
                {
                    string path = string.Empty;

                    var data = SBDataSheet.Instance.RhythmSongList[musicCode];

                    switch (difficulty)
                    {
                        case InGameLoadingData.DifficultyType.Normal:
                            path = AssetPathController.PATH_FOLDER_ASSETS + data.APattenAddress;
                            break;

                        case InGameLoadingData.DifficultyType.Hard:
                            path = AssetPathController.PATH_FOLDER_ASSETS + data.BPattenAddress;
                            break;

                        case InGameLoadingData.DifficultyType.VeryHard:
                            path = AssetPathController.PATH_FOLDER_ASSETS + data.CPattenAddress;
                            break;

                        case InGameLoadingData.DifficultyType.Extreme:
                            path = AssetPathController.PATH_FOLDER_ASSETS + data.DPattenAddress;
                            break;
                    }
                    return path;
                }
            }


            public string GetPlaySongMusicPath
            {
                get
                {
                    string path = string.Empty;

                    var data = SBDataSheet.Instance.RhythmSongList[musicCode];

                    path = Path.Combine(Application.persistentDataPath + "/music", musicCode + ".ogg");

#if (UNITY_ANDROID || UNITY_IOS)
                    path = string.Format("file://{0}", path);
#endif
                    return path;
                }
            }

            public int GetPlaySongMusicVersion
            {
                get
                {
                    int urlVersion = 0;
                    string path = SBDataSheet.Instance.RhythmSongList[musicCode].RhythmSongLink;

                    string[] a = path.Split("?v=");

                    urlVersion = Convert.ToInt32(a[1]);

                    return urlVersion;
                }
            }

            public int GetPlaySongMusicInstalledVersion
            {
                get
                {
                    int installedVersion = 0;

                    string path = Application.persistentDataPath + "/music";

                    DirectoryInfo di = new DirectoryInfo(path);
                    if (di.Exists == false)
                    {
                        di.Create();
                    }

                    string dataPath = Path.Combine(path, musicCode + ".txt");

                    if (File.Exists(dataPath))
                    {
                        StreamReader sr = new StreamReader(dataPath);
                        installedVersion = Convert.ToInt32(sr.ReadToEnd());
                        sr.Close();
                    }

                    return installedVersion;
                }
            }

            public bool IsCheckMusicVersion
            {
                get
                {
                    return GetPlaySongMusicInstalledVersion >= GetPlaySongMusicVersion;
                }
            }

            public int BoosterNoteCount
            {
                get 
                {
                    var data = SBDataSheet.Instance.RhythmSongList[musicCode];
                    int count = 0;
                    switch (difficulty)
                    {
                        case InGameLoadingData.DifficultyType.Normal:
                            count = data.APattenBoosterNoteCnt;
                            break;

                        case InGameLoadingData.DifficultyType.Hard:
                            count = data.BPattenBoosterNoteCnt;
                            break;

                        case InGameLoadingData.DifficultyType.VeryHard:
                            count = data.CPattenBoosterNoteCnt;
                            break;

                        case InGameLoadingData.DifficultyType.Extreme:
                            count = data.DPattenBoosterNoteCnt;
                            break;
                    }

                    return count;
                }
            }

            public WWWFile.DownloadPath GetFullPictureImagePath
            {
                get
                {
                    var backgroundList = SBDataSheet.Instance.RhythmSongList[musicCode].GetRhythmBackground();
                    var resourceData = backgroundList.Find(x => x.PlayBackgroundType == (int)InGameLoadingData.BackgroundType.FullPicture).GetRhythmPlayBackgoundResourceByRhythmPlayBackgound();

                    return TextureController.GetTexturePath(resourceData);
                }
            }

            public string GetTutorialFullVideoPath
            {
                get
                {
                    var backgroundList = SBDataSheet.Instance.TutorialStageInfo[1].GetRhythmBackground();
                    var resourceData = backgroundList.Find(x => x.PlayBackgroundType == (int)InGameLoadingData.BackgroundType.FullVideo).GetRhythmPlayBackgoundResourceByRhythmPlayBackgound();
                    
                    string resourcePath = LocaleController.GetRhythmPlayBackgoundResourceLocalePath(resourceData);

                    string videoFilePath = AssetPathController.PATH_FOLDER_ASSETS + resourcePath;

                    return videoFilePath;
                }
            }

            public string GetFullVideoPath
            {
                get
                {
                    var backgroundList = SBDataSheet.Instance.RhythmSongList[musicCode].GetRhythmBackground();
                    var resourceData = backgroundList.Find(x => x.PlayBackgroundType == (int)InGameLoadingData.BackgroundType.FullVideo).GetRhythmPlayBackgoundResourceByRhythmPlayBackgound();

                    string resourcePath = LocaleController.GetRhythmPlayBackgoundResourceLocalePath(resourceData);

                    string videoFilePath = AssetPathController.PATH_FOLDER_ASSETS + resourcePath;

                    return videoFilePath;
                }
            }

            public string GetTutorialBackgroundBoardVideoResourcePath
            {
                get
                {
                    var backgroundList = SBDataSheet.Instance.TutorialStageInfo[1].GetRhythmBackground();
                    var resourceData = backgroundList.Find(
                        x => 
                            x.PlayBackgroundType == (int)InGameLoadingData.BackgroundType.BackgroundStage).GetRhythmPlayBackgoundResourceByRhythmPlayBackgound();

                    string resourcePath = LocaleController.GetRhythmPlayBackgoundResourceLocalePath(resourceData);

                    return resourcePath;
                }
            }

            public string GetBackgroundBoardVideoResourcePath
            {
                get
                {
                    var backgroundList = SBDataSheet.Instance.RhythmSongList[musicCode].GetRhythmBackground();
                    var resourceData = backgroundList.Find(x => x.PlayBackgroundType == (int)InGameLoadingData.BackgroundType.BackgroundStage).GetRhythmPlayBackgoundResourceByRhythmPlayBackgound();

                    string resourcePath = LocaleController.GetRhythmPlayBackgoundResourceLocalePath(resourceData);

                    return resourcePath;
                }
            }

            public string GetTutorialBackgroundBoardVideoPath
            {
                get
                {
                    var backgroundList = SBDataSheet.Instance.TutorialStageInfo[1].GetRhythmBackground();
                    var resourceData = backgroundList
                        .Find(x => 
                            x.PlayBackgroundType == (int)InGameLoadingData.BackgroundType.BackgroundStage).GetRhythmPlayBackgoundResourceByRhythmPlayBackgound();

                    string resourcePath = LocaleController.GetRhythmPlayBackgoundResourceLocalePath(resourceData);

                    string videoFilePath = AssetPathController.PATH_FOLDER_ASSETS + resourcePath;

                    return videoFilePath;
                }
            }
            
            public string GetBackgroundBoardVideoPath
            {
                get
                {
                    var backgroundList = SBDataSheet.Instance.RhythmSongList[musicCode].GetRhythmBackground();
                    var resourceData = backgroundList.Find(x => x.PlayBackgroundType == (int)InGameLoadingData.BackgroundType.BackgroundStage).GetRhythmPlayBackgoundResourceByRhythmPlayBackgound();

                    string resourcePath = LocaleController.GetRhythmPlayBackgoundResourceLocalePath(resourceData);

                    string videoFilePath = AssetPathController.PATH_FOLDER_ASSETS + resourcePath;

                    return videoFilePath;
                }
            }

        }

        public class SongData
        {
            public RhythmSongList songData;

            public RhythmDto rhythmData;

            public SongData(RhythmSongList code, RhythmDto data)
            {
                songData = code;
                rhythmData = data;
            }
        }
        
        public bool IsTutorialSongMusicFileExist()
        {
            if (SBDataSheet.Instance.TutorialStageInfo == null) return false;
            if (!SBDataSheet.Instance.TutorialStageInfo.ContainsCode(1)) return false;
                
            var data = SBDataSheet.Instance.TutorialStageInfo[1];
            string path = Path.Combine(AssetPathController.PATH_FOLDER_ASSETS + data.TutorialSongLink);
            return File.Exists(path);
        }
        
        public string GetTutorialSongMusicPath
        {
            get
            {
                string path = string.Empty;

                var data = SBDataSheet.Instance.TutorialStageInfo[1];
                path = Path.Combine(AssetPathController.PATH_FOLDER_ASSETS + data.TutorialSongLink);
                    
#if (UNITY_ANDROID || UNITY_IOS)
                path = string.Format("file://{0}", path);
#endif
                return path;
            }
        }
        
        public WWWFile.DownloadPath GetTutorialFullPictureImagePath
        {
            get
            {
                var backgroundList = SBDataSheet.Instance.TutorialStageInfo[1].GetRhythmBackground();
                    
                var resourceData = backgroundList.Find(x => x.PlayBackgroundType == (int)InGameLoadingData.BackgroundType.FullPicture).GetRhythmPlayBackgoundResourceByRhythmPlayBackgound();

                return TextureController.GetTexturePath(resourceData);
            }
        }
        
        public string GetDummyStageFilePath()
        {
            return stageDummyFilePath;
        }

        public string GetTutorialJsonString()
        {
            TextAsset targetFile = Resources.Load<TextAsset>(stageTutorialFilePath);
            return targetFile.text;
        }

        public AudioClip GetTutorialAudioClip()
        {
            var audioClip = Resources.Load<AudioClip>(stageTutorialOGGFilePath.Replace(".ogg", ""));
            return audioClip;
        }

        // 리듬게임 결과 정보.
        public RhythmGameResultData RhythmGameResultData = new RhythmGameResultData(new RhythmGameResultData.Result());

        public RhythmGameClearData RhythmGameClearData = new RhythmGameClearData(new RhythmGameClearData.Clear());

        public StartStage StartStageInfo = new StartStage();

        //노래 리스트
        public List<RhythmSongList> songLists = new List<RhythmSongList>();

        //앨범 리스트
        public List<RhythmAlbumTheme> RhythmAlbum = new List<RhythmAlbumTheme>();

        public RhythmSong rhythmSong = new RhythmSong();

        public RhythmRankDto RhythmRank;

        public List<RhythmRankingInfo> rankingInfos = new List<RhythmRankingInfo>();

        public Dictionary<RhythmDto, DateTime> songRankEndTime = new Dictionary<RhythmDto, DateTime>();

        public RhythmGameStorage(RhythmDto[] dtos, long[] rhythmfavorite = null)
        {
            foreach(RhythmSongList rhythmSongList in SBDataSheet.Instance.RhythmSongList.Values)
            {
                songLists.Add(rhythmSongList);
            }

            foreach (RhythmAlbumTheme rhythmAlbum in SBDataSheet.Instance.RhythmAlbumTheme.Values)
            {
                RhythmAlbum.Add(rhythmAlbum);
            }

            foreach(RhythmBackgroundBundle rhythmBackgroundBundle in SBDataSheet.Instance.RhythmBackgroundBundle.Values)
            {
                rhythmSong.backgroundBundle.Add(rhythmBackgroundBundle);
            }

            foreach(RhythmDto rhythmdto in dtos)
            {
                rhythmSong.rhythmDtos.Add(rhythmdto);
                songRankEndTime.Add(rhythmdto, EndTime(rhythmdto.code));
            }

            foreach(RhythmPlayPreviewMusic privew in SBDataSheet.Instance.RhythmPlayPreviewMusic.Values)
            {
                rhythmSong.previewMusics.Add(privew);
            }

            foreach (var val in rhythmfavorite)
            {
                rhythmSong.favorite.Add((int)val);
            }

            foreach(RhythmRankingInfo info in SBDataSheet.Instance.RhythmRankingInfo.Values)
            {
                rankingInfos.Add(info);
            }            
        }

        public List<SongData> songData = new ();        

        public void AddSongData(int code)
        {
            songData.Clear();

            var musicList = GameStorage.RhythmGameStorage.songLists.ToList().FindAll(x => x.RhythmAlbumSong == code);
            
            for (var index = 0; index < musicList.Count; index++)
            {
                var songlist = musicList[index];
                SongData newSongData = new SongData(songlist, GameStorage.RhythmGameStorage.rhythmSong.GetRhythmData(songlist.Code, GameStorage.RhythmDifficulty));
                this.songData.Add(newSongData);
            }
        }
 
        public void AddFavorate(int code)
        {                      
            rhythmSong.FavorateList.Clear();

            var musicList = GameStorage.RhythmGameStorage.songLists.ToList().FindAll(x => x.RhythmAlbumSong == code);

            for(int i = 0; i < musicList.Count; i++)
            {
                rhythmSong.musicCode = musicList[i].Code;
                if(rhythmSong.Favorate)
                {
                    var songlist = musicList[i];                    
                    rhythmSong.FavorateList.Add(songlist);
                }
            }
        }


        public void RankingReset()
        {
            DateTime now = SBTime.Instance.ServerTime;
            if(rhythmSong.rhythmDtos.Count > 0)
            {
                for (int i = songRankEndTime.Count - 1; i >= 0; i--)
                {
                    if (songRankEndTime[rhythmSong.rhythmDtos[i]] < now)
                    {
                        rhythmSong.rhythmDtos.RemoveAt(i);
                    }
                }
            }            
        }

        public DateTime EndTime(int code)
        {
            var bundle = SBDataSheet.Instance.RhythmSongList.Values.ToList().Find(x => x.Code == code).RhythmSongRankingBundle;

            var ResetType = SBDataSheet.Instance.RhythmRankingInfo.Values.ToList().Find(x => x.Bundle == bundle);

            DateTime resetTime = DateTime.Parse(ResetType.RhythmRankingResetTime);
            DateTime now = SBTime.Instance.ServerTime;
            DateTime endTime = new DateTime(now.Year, now.Month, now.Day, resetTime.Hour, resetTime.Minute, resetTime.Second);
            DateTime today = new DateTime(now.Year, now.Month, now.Day, resetTime.Hour, resetTime.Minute, resetTime.Second);

            if (now >= ResetType.DT_RhythmRankingStartAt && now <= ResetType.DT_RhythmRankingEndAt)
            {
                if (ResetType.RhythmRankingResetType == 1)
                {
                    endTime = new DateTime(now.Year, now.Month, now.Day, resetTime.Hour, resetTime.Minute, resetTime.Second).AddMonths(1);
                }
                else if (ResetType.RhythmRankingResetType == 2)
                {
                    endTime = rhythmSong.GetNextWeekday(today, DayOfWeek.Friday);
                }
                else if (ResetType.RhythmRankingResetType == 3)
                {
                    endTime = new DateTime(now.Year, now.Month, now.Day, resetTime.Hour, resetTime.Minute, resetTime.Second).AddDays(1);
                }
            }


            return endTime;
        }


        public class RhythmSong
        {
            public RhythmSongList SongList;

            public RhythmAlbumTheme AlbumList;

            public List<RhythmBackgroundBundle> backgroundBundle = new List<RhythmBackgroundBundle>();

            public List<RhythmDto> rhythmDtos = new List<RhythmDto>();

            public List<RhythmPlayPreviewMusic> previewMusics = new List<RhythmPlayPreviewMusic>();

            public Dictionary<int, AudioClip> musicPreview = new Dictionary<int, AudioClip>();

            public List<int> favorite = new List<int>();

            public List<RhythmSongList> FavorateList = new List<RhythmSongList>();

            public int musicCode;

            public DateTime rankingEndTime;

            public DateTime resetTime;

            public int RhythmRankingResetType = 2;

            public string TitleSongLocale { get { return LocaleController.GetLocale(SongList.GetRhythmSongLocaleByRhythmSongLocale()); } }

            public string RhythmAlbumSongLocale 
            { get 
                {
                    string AlbumSongLocale = "";
                    if (AlbumList.Code == SongList.RhythmAlbumSong)
                    {
                         AlbumSongLocale  =  LocaleController.GetLocale(AlbumList.GetRhythmAlbumLocaleByRhythmAlbumLocale());
                    }
                    return AlbumSongLocale;
                } 
            }

            public int SongLevel
            {
                get
                {
                    return SongList.GetRhythmLevelTypeByRhythmSongLevel().Code;
                }
            }

            public RhythmAlbumCoverResource AlbumCover
            {

                get
                {
                    return AlbumList.GetRhythmAlbumCoverResourceByRhythmAlbumCoverResource();
                }
            }

            public RhythmAlbumCoverResource TotalClearAlbumCover
            {
                get
                {
                    RhythmAlbumCoverResource rhythmAlbumCoverResource = null;
                    RhythmSongList rhythmSong = null;
                    foreach(var song in GameStorage.RhythmGameStorage.songLists)
                    {
                        if (GameStorage.RhythmGameStorage.TotalCount != null && GameStorage.RhythmGameStorage.TotalCount.code == song.Code)
                        {
                            rhythmSong = song;                            
                        }                        
                    }

                    foreach(var album in GameStorage.RhythmGameStorage.RhythmAlbum)
                    {
                        if (rhythmSong != null && rhythmSong.RhythmAlbumSong == album.Code)
                        {
                            rhythmAlbumCoverResource = album.GetRhythmAlbumCoverResourceByRhythmAlbumCoverResource();
                        }                        
                    }
                    

                    return rhythmAlbumCoverResource;
                }
            }

            public RhythmAlbumCoverResource PlayerAlbumCover(int code)
            {
                RhythmAlbumCoverResource rhythmAlbumCoverResource = null;                              
                foreach (var album in GameStorage.RhythmGameStorage.RhythmAlbum)
                {
                    if (code != 0 && code == album.Code)
                    {
                        rhythmAlbumCoverResource = album.GetRhythmAlbumCoverResourceByRhythmAlbumCoverResource();
                        break;
                    }
                    else rhythmAlbumCoverResource = null;
                }


                return rhythmAlbumCoverResource;
            }

            public RhythmDto GetRhythmData(int code)
            {
                RhythmDto dto = null;
                for (int i = 0; i < rhythmDtos.Count; i++)
                {
                    if(code == rhythmDtos[i].code)
                    {
                        dto = rhythmDtos[i];
                        break;
                    }
                }                
                return dto;
            }
            
            public RhythmDto GetRhythmData(int code, int mode)
            {
                RhythmDto dto = null;
                for (int i = 0; i < rhythmDtos.Count; i++)
                {
                    if(code == rhythmDtos[i].code && mode == rhythmDtos[i].mode)
                    {
                        dto = rhythmDtos[i];
                        break;
                    }
                }
                return dto;
            }

            public void SetRhythmData(int code, int mode,  RhythmDto dto)
            {
                var valueDto = rhythmDtos.Find(x => x.code == code && x.mode == mode);                        

                if(valueDto == null)
                {
                    rhythmDtos.Add(dto);
                    GameStorage.RhythmGameStorage.songRankEndTime.Add(dto, GameStorage.RhythmGameStorage.EndTime(dto.code));
                }
                else
                {
                    for (int i = 0; i < rhythmDtos.Count; i++)
                    {
                        if (rhythmDtos[i].mode == mode && rhythmDtos[i].code == code)
                        {
                            rhythmDtos[i] = dto;
                            GameStorage.RhythmGameStorage.songRankEndTime[dto] = GameStorage.RhythmGameStorage.EndTime(dto.code);
                            break;
                        }
                    }
                }                                
            }

            public RhythmLeaderCardsGrade rhythmClaerGrade
            {
                get
                {
                    RhythmLeaderCardsGrade grade = RhythmLeaderCardsGrade.None;

                    for(int i = 0; i < rhythmDtos.Count; i++)
                    {
                        if(rhythmDtos[i].code == musicCode && rhythmDtos[i].mode == GameStorage.RhythmDifficulty)
                        {
                            grade = (RhythmLeaderCardsGrade)rhythmDtos[i].grade;
                        }
                    }

                    return grade;
                }
            }

            public RhythmLeaderCardsGrade ClaerNormal
            {
                get
                {
                    RhythmLeaderCardsGrade grade = RhythmLeaderCardsGrade.None;

                    for (int i = 0; i < rhythmDtos.Count; i++)
                    {
                        if (rhythmDtos[i].code == musicCode && rhythmDtos[i].mode == 1)
                        {
                            grade = (RhythmLeaderCardsGrade)rhythmDtos[i].grade;
                        }
                    }

                    return grade;
                }
            }

            public RhythmLeaderCardsGrade ClaerHard
            {
                get
                {
                    RhythmLeaderCardsGrade grade = RhythmLeaderCardsGrade.None;

                    for (int i = 0; i < rhythmDtos.Count; i++)
                    {
                        if (rhythmDtos[i].code == musicCode && rhythmDtos[i].mode == 2)
                        {
                            grade = (RhythmLeaderCardsGrade)rhythmDtos[i].grade;
                        }
                    }

                    return grade;
                }
            }

            public RhythmLeaderCardsGrade ClaerVerHard
            {
                get
                {
                    RhythmLeaderCardsGrade grade = RhythmLeaderCardsGrade.None;

                    for (int i = 0; i < rhythmDtos.Count; i++)
                    {
                        if (rhythmDtos[i].code == musicCode && rhythmDtos[i].mode == 3)
                        {
                            grade = (RhythmLeaderCardsGrade)rhythmDtos[i].grade;
                        }
                    }

                    return grade;
                }
            }

            public RhythmLeaderCardsGrade ClaerExtreme
            {
                get
                {
                    RhythmLeaderCardsGrade grade = RhythmLeaderCardsGrade.None;

                    for (int i = 0; i < rhythmDtos.Count; i++)
                    {
                        if (rhythmDtos[i].code == musicCode && rhythmDtos[i].mode == 4)
                        {
                            grade = (RhythmLeaderCardsGrade)rhythmDtos[i].grade;
                        }
                    }

                    return grade;
                }
            }

            public bool isClaer
            {
                get
                {
                    bool isclear = false;
                    bool isCode = false;
                    for (int i = 0; i < rhythmDtos.Count; i++)
                    {
                        if (musicCode == rhythmDtos[i].code)
                        {
                            isCode = true;
                            break;
                        }
                        else
                        {
                            isCode = false;
                            break;
                        }

                    }

                    if(isCode)
                    {
                        isclear = true;
                    }
                    else
                    {
                        isclear = false;
                    }


                    return isclear;
                }
            }

            public bool Favorate
            {
                get
                {
                    bool fav = false;                    
                    bool isfavorite = false;                                        
                    if(favorite.Count > 0)
                    {
                        for (int i = 0; i < favorite.Count; i++)
                        {
                            if (musicCode == favorite[i])
                            {
                                isfavorite = true;
                                break;
                            }                          
                        }
                    }
                    

                    if(isfavorite)
                    {
                        fav = true;
                    }
                    else
                    {
                        fav = false;
                    }


                    return fav;
                }
            }                                   

            public int highScoreNormal
            {
                get
                {
                    int vale = 0;

                    for(int i = 0; i < rhythmDtos.Count; i++)
                    {
                        if(musicCode == rhythmDtos[i].code && rhythmDtos[i].mode == 1)
                        {
                            vale = rhythmDtos[i].highRecord;
                            break;
                        }
                    }

                    return vale;
                }
            }

            public int highScoreHard
            {
                get
                {
                    int vale = 0;

                    for (int i = 0; i < rhythmDtos.Count; i++)
                    {
                        if (musicCode == rhythmDtos[i].code && rhythmDtos[i].mode == 2)
                        {
                            vale = rhythmDtos[i].highRecord;
                            break;
                        }
                    }

                    return vale;
                }
            }

            public int highScoreVerHard
            {
                get
                {
                    int vale = 0;

                    for (int i = 0; i < rhythmDtos.Count; i++)
                    {
                        if (musicCode == rhythmDtos[i].code && rhythmDtos[i].mode == 3)
                        {
                            vale = rhythmDtos[i].highRecord;
                            break;
                        }                        
                    }

                    return vale;
                }
            }

            public int highScoreExtreme
            {
                get
                {
                    int vale = 0;

                    for (int i = 0; i < rhythmDtos.Count; i++)
                    {
                        if (musicCode == rhythmDtos[i].code && rhythmDtos[i].mode == 4)
                        {
                            vale = rhythmDtos[i].highRecord;
                            break;
                        }                        
                    }

                    return vale;
                }
            }

            public List<int> CleraCount
            {
                get
                {
                    List<int> conut = new List<int>();
                    for(int i = 0; i < rhythmDtos.Count; i++)
                    {
                        if(musicCode == rhythmDtos[i].code && rhythmDtos[i].grade > 0)
                        {
                            conut.Add(rhythmDtos[i].mode);
                        }
                    }

                    return conut;
                }
            }
            
            public List<RhythmRankingReward> GetTotalRewardInfo(int scoreModeInfoCode)
            {
                if (SBDataSheet.Instance.RhythmRankingInfo == null) return null;
                if (SBDataSheet.Instance.RhythmRankingReward == null) return null;

                var targetScoreModeInfo = SBDataSheet.Instance.RhythmRankingInfo.Values.ToList().Find(x => x.Bundle == scoreModeInfoCode);
                if (targetScoreModeInfo == null) return null;

                var scoreModeRewardCode = targetScoreModeInfo.GetRhythmRankingReward();

                return scoreModeRewardCode;                
            }

            public void UpdateWeeklyRhythmSongData(int code)
            {
                DateTime now = SBTime.Instance.ServerTime;                

                var ResetType = GameStorage.RhythmGameStorage.rankingInfos.ToList().Find(x => x.Bundle == code);

                resetTime = DateTime.Parse(ResetType.RhythmRankingResetTime);

                DateTime today = new DateTime(now.Year, now.Month, now.Day, resetTime.Hour, resetTime.Minute, resetTime.Second);
                
                Debug.Log("시간 : " + now.Hour);
                Debug.Log("초기화 : " + ResetType.RhythmRankingResetTime);                
                Debug.Log("초기화 : " + resetTime);
                RhythmRankingResetType = ResetType.RhythmRankingResetType;


                Debug.Log("GetNextMonthday : " + GetNextMonthday(today, DayOfWeek.Friday));
                Debug.Log("GetNextMonthdayNow : " + now);

                if (now >= ResetType.DT_RhythmRankingStartAt && now <= ResetType.DT_RhythmRankingEndAt)
                {
                    
                    if (ResetType.RhythmRankingResetType == 1)
                    {                        
                        rankingEndTime = GetNextMonthday(today, DayOfWeek.Friday);
                    }
                    else if (ResetType.RhythmRankingResetType == 2)
                    {
                        rankingEndTime = GetNextWeekday(today, DayOfWeek.Friday);
                    }
                    else if (ResetType.RhythmRankingResetType == 3)
                    {
                        rankingEndTime =  new DateTime(now.Year, now.Month, now.Day, resetTime.Hour, resetTime.Minute, resetTime.Second).AddDays(1);
                    }
                }                
            }

            public DateTime GetNextWeekday(DateTime today, DayOfWeek day)
            {
                int daysUntilMonday = ((int)DayOfWeek.Friday - (int)today.DayOfWeek + 7) % 7;
                DateTime now = SBTime.Instance.ServerTime;
                DateTime nextMonday = today.AddDays(daysUntilMonday);
                //nextMonday = nextMonday.AddHours(resetTime.Hour).AddMinutes(resetTime.Minute).AddSeconds(resetTime.Second);                
                if (nextMonday == today)
                {
                    if(now > nextMonday)
                    {
                        nextMonday = nextMonday.AddDays(7);
                    }                    
                }
                return nextMonday;
            }

            public DateTime GetNextMonthday(DateTime today, DayOfWeek day)
            {
                int daysUntilMonday = ((int)DayOfWeek.Friday - (int)today.DayOfWeek + 30);

                DateTime nextMonday = today.AddDays(daysUntilMonday);

                if (nextMonday == today)
                {
                    nextMonday = nextMonday.AddDays(30);
                }
                return nextMonday;
            }
        }

        public void SetRhythmGameResultData(RhythmGameResultData.Result data)
        {
            RhythmGameResultData = new RhythmGameResultData(data);
        }

        public void SetRhythmGameClearData(RhythmGameClearData.Clear data)
        {
            RhythmGameClearData = new RhythmGameClearData(data);
        }
        
        public void SongListSorting(ref List<SongData> songList, SongSortType sortType, OrderType orderType)
        {
            switch(sortType)
            {
                case SongSortType.Word:
                    this.OnSortWord(ref songList, orderType);
                    break;
                case SongSortType.Score:
                    this.OnSortScore(ref songList, orderType);
                    break;
                case SongSortType.Grade:
                    this.OnSortGrade(ref songList, orderType);
                    break;
            }
        }
        
        public void OnSortScore(ref List<SongData> cardList, OrderType orderType)
        {
            if (orderType == OrderType.Asc)
            {
                cardList.Sort((l, r) =>
                {
                    if (l.rhythmData == null)
                    {
                        return r.rhythmData == null ? String.CompareOrdinal(LocaleController.GetLocale(l.songData.GetRhythmSongLocaleByRhythmSongLocale()), LocaleController.GetLocale(r.songData.GetRhythmSongLocaleByRhythmSongLocale())) : 1;
                    }
                    else
                    {
                        return r.rhythmData == null ? -1 : l.rhythmData.highRecord < r.rhythmData.highRecord ? 1 : -1;
                    }
                });
            }
            else
            {
                cardList.Sort((l, r) =>
                {
                    if (l.rhythmData == null)
                    {
                        return r.rhythmData == null
                            ? String.CompareOrdinal(
                                LocaleController.GetLocale(r.songData.GetRhythmSongLocaleByRhythmSongLocale()),
                                LocaleController.GetLocale(l.songData.GetRhythmSongLocaleByRhythmSongLocale()))
                            : -1;
                    }
                    else
                    {
                        return r.rhythmData == null ? 1 : l.rhythmData.highRecord < r.rhythmData.highRecord ? 1 : -1;
                    }
                });
            }
        }
        public void OnSortWord(ref List<SongData> cardList, OrderType orderType)
        {
            if (orderType == OrderType.Asc)
            {
                cardList.Sort((l, r) =>
                {
                    return String.CompareOrdinal(LocaleController.GetLocale(l.songData.GetRhythmSongLocaleByRhythmSongLocale()), LocaleController.GetLocale(r.songData.GetRhythmSongLocaleByRhythmSongLocale()));
                });
            }
            else
            {
                cardList.Sort((l, r) =>
                {
                    return String.CompareOrdinal(LocaleController.GetLocale(r.songData.GetRhythmSongLocaleByRhythmSongLocale()), LocaleController.GetLocale(l.songData.GetRhythmSongLocaleByRhythmSongLocale()));
                });
            }
        }
        
        public void OnSortGrade(ref List<SongData> cardList, OrderType orderType)
        {
            if (orderType == OrderType.Asc)
            {

                cardList.Sort((l, r) =>
                {
                    if (l.rhythmData == null)
                    {
                        return r.rhythmData == null 
                        ? String.CompareOrdinal(
                            LocaleController.GetLocale(l.songData.GetRhythmSongLocaleByRhythmSongLocale()), 
                            LocaleController.GetLocale(r.songData.GetRhythmSongLocaleByRhythmSongLocale())) : 1;
                    }
                    else
                    {
                        return r.rhythmData == null ? -1 :
                            l.rhythmData.grade < r.rhythmData.grade ? 1 :
                            l.rhythmData.highRecord < r.rhythmData.highRecord ? 1 : -1;
                    }
                });                              
            }
            else
            {
                cardList.Sort((l, r) =>
                {
                    if (l.rhythmData == null)
                    {
                        return r.rhythmData == null
                            ? String.CompareOrdinal(
                                LocaleController.GetLocale(r.songData.GetRhythmSongLocaleByRhythmSongLocale()),
                                LocaleController.GetLocale(l.songData.GetRhythmSongLocaleByRhythmSongLocale()))
                            : -1;
                    }
                    else
                    {
                        return r.rhythmData == null ? 1 :
                            l.rhythmData.grade < r.rhythmData.grade ? 1 :
                            l.rhythmData.highRecord < r.rhythmData.highRecord ? 1 : -1;
                    }
                });
            }
        }

        public RhythmDto TotalCount
        {
            get
            {
                RhythmDto clearCount = null;

                if (rhythmSong.rhythmDtos.Count != 0)
                {                    
                    rhythmSong.rhythmDtos.Sort((l, r) =>
                    {
                        //if (l.totalCount == 0) return -1;
                        ////else 
                        //return l.totalCount < r.totalCount ? 1 : -1;                        
                        DateTime lTime = (string.IsNullOrEmpty(l.highRecordedAt)) ? DateTime.MaxValue : SBTime.Instance.dtoTimeToServerTime(l.highRecordedAt);
                        DateTime rTime = (string.IsNullOrEmpty(r.highRecordedAt)) ? DateTime.MaxValue : SBTime.Instance.dtoTimeToServerTime(r.highRecordedAt);
                        //int lHightRecordedAt = int.Parse(l.highRecordedAt);
                        //int rHightRecordedAt = int.Parse(r.highRecordedAt);
                        return l.totalCount < r.totalCount ? 1 : DateTime.Compare(lTime, rTime);
                        //return l.totalCount < r.totalCount ? 1 : r.totalCount;
                    });
                    clearCount = rhythmSong.rhythmDtos[0];
                }                
                return clearCount;
            }
        }

        public void TotalReset()
        {            
            if (rhythmSong.rhythmDtos.Count > 0)
            {
                for (int i = 0; i < rhythmSong.rhythmDtos.Count; i++)
                {
                    rhythmSong.rhythmDtos.RemoveAt(i);
                }                
            }
            Debug.Log("점수 초기화");
        }

        public void SelectReset(int code)
        {
            if (rhythmSong.rhythmDtos.Count > 0)
            {
                for (int i = 0; i < rhythmSong.rhythmDtos.Count; i++)
                {
                    rhythmSong.rhythmDtos.RemoveAt(code);
                }
            }
            
        }

        public double GetComboBonusRatio(int combo, out int min, out int max)
        {
            double ratio = 0;
            var data = SBDataSheet.Instance.RhythmComboScore.Values.FirstOrDefault(x => combo >= x.FirstCombo && combo <= x.EndCombo);

            if (data != null)
            {
                min = data.FirstCombo;
                max = data.EndCombo;
                ratio = (100d + data.NoteComboPercent) * 0.01d;
            }
            else
            {
                min = max = 0;
            }

            return ratio;
        }

        public void GetGradeMinMaxValue(RhythmScoreGradeType current, out int min, out int max)
        {
            //RhythmScoreGradeType newGrade = RhythmScoreGradeType.D;

            if (current == RhythmScoreGradeType.S)
            {
                min = 0;
                max = Int32.MaxValue;

                return;
            }

            var data = SBDataSheet.Instance.RhythmScoreRank[(int)current + 1];

            min = 0;
            max = data.ScoreMaxGauge;

        }

        public double GetDefaultWeight(InGameLoadingData.DifficultyType difficulty)
        {
            double value = 0;

            value = SBDataSheet.Instance.RhythmLevelType[(int)difficulty].DefaultWeight;

            return value;
        }

        public double GetFeverWeight(InGameLoadingData.DifficultyType difficulty)
        {
            double value = 0;

            value = SBDataSheet.Instance.RhythmLevelType[(int)difficulty].FeverWeight;

            return value;
        }

        public int GetFeverMaxCount(InGameLoadingData.DifficultyType difficulty)
        {
            int value = 0;

            value = SBDataSheet.Instance.RhythmLevelType[(int)difficulty].MaxCount;

            return value;
        }

        public float GetFeverRetentionTime(InGameLoadingData.DifficultyType difficulty)
        {
            float value = 0;

            value = (float)SBDataSheet.Instance.RhythmLevelType[(int)difficulty].RetentionTime;

            return value;
        }

        public NoteType GetFeverCountNoteType(InGameLoadingData.DifficultyType difficulty)
        {
            NoteType type = NoteType.D;

            //type = (NoteType)SBDataSheet.Instance.RhythmLevelType[(int)difficulty].NoteType;

            return type;
        }

        public int GetFeverActiveCount(InGameLoadingData.DifficultyType difficulty)
        {
            int value = 0;

            value = SBDataSheet.Instance.RhythmLevelType[(int)difficulty].NoteCount;

            return value;
        }
    }

}
