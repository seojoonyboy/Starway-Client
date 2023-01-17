using com.snowballs.SWHJ.client.model;
using com.snowballs.SWHJ.type;
using Snowballs.Sheets.Data;
using System;
using System.Collections.Generic;
using com.snowballs.SWHJ.Ext.Event;
using com.snowballs.SWHJ.presenter;
using Snowballs.Network.Dto;
using Snowballs.Util;
using Assist = com.snowballs.SWHJ.client.view.IdCardAssist;

namespace com.snowballs.SWHJ.client.view
{
    public class IdCardAssist
    {
        public static Assist instance;
        public static int sortCount=2;
        
        private const string myIdCardSelectPopupPath = "Profile/IdCardSetting/IdCardManagePopup";
        private const string myBusinessPopupPath = "Profile/IdCardSetting/IdCardPopup";
        private const string myCardFilterPopupPath = "MyCardFilterPopup";
        
        public const int standardData = 2;
        public const int maxCount = 24;
        
        private readonly Dictionary<FilterType, List<int>> selectedIdCardList = new ();
        
        private List<IDCardInfoSon> idCardPools = new ();
        private List<IdCardPopup.Params> dataList;
        public List<IdCardPopup.Params> shareDataList => this.dataList;
        
        public delegate List<IdCardPopup.Params> DataSettingCallback();
        public DataSettingCallback dataSetCallback { private set; get; }
        
        private CompleteCallback completeCallback;
        public delegate void CompleteCallback(bool isOk);
        
        private IdCardPopup idCardPopup;
        private IdCardManagePopup idCardManagePopup;
        
        private enum SortType
        {
            IdCardGet=0,
            IdCardNotGet,
            IdCardNone,
        }
        
        public static void Open(CompleteCallback callback = null)
        {
            Assist.instance ??= new Assist();
            
            Assist.instance.dataList = new ();
            
            Assist.instance.Start(callback);
        }
        private static void Close() => Assist.instance = null;
        private void Complete(bool isOk)
        {
            var callback = this.completeCallback;
            callback?.Invoke(isOk);

            this.completeCallback = null;

            Assist.Close();
        }
        private void Start(CompleteCallback callback)
        {
            this.completeCallback = callback;

            this.dataSetCallback = this.SetData;
            
            this.SetData();
            
            this.idCardPopup = (IdCardPopup)Popup.Load(Assist.myBusinessPopupPath, this.GetMyIdCardViewParam(), (_, result) =>
            {
                Assist.sortCount = result.isOnOk || result.isOnX ? Assist.standardData : 0;
                if (result.isOnOk)
                {
                    // 서버 통신
                    this.ProcessTapjoy();
                }
                this.Complete(result.isOnOk);
            }, (_) =>
            {
                // 필터 클릭
                this.idCardPopup.BindEvent(IdCardPopup.EVENT.ClickFilter, (_, _) => { this.OpenIdCardFilter(); });
            });
        }
        private void ProcessTapjoy()
        {
            var networkManager = GameScene.Instance.NetworkManager;
        
            var codeValueDto = new []
            {
                new CodeIndexDto( GameStorage.PlayerStorage.PlayerDto.idCard, 0)
            };
            var codeDto = new SonPlayerEquipDto(false, EquipType.ID_CARD, EquipKind.NORMAL, codeValueDto);
            var req = new RequestDto<SonPlayerEquipDto>(0, codeDto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
        
            networkManager.Equip(req, _ =>
            {
                TapjoyUnity.Tapjoy.TrackEvent("UserAction", "change_idCard", 1);
                
                BroadcastTunnel<string, int>.Notify("com.snowballs.SWAT.IdCardChanged", GameStorage.PlayerStorage.PlayerDto.idCard);
            });
        }
        private IdCardPopup.Params GetMyIdCardViewParam()
        {
            var p = new IdCardPopup.Params
            {
                Code = 122,
                yesBtnLocaleCode = 622,
                sideContextLocaleCode = 621
            };
            return p;
        }
        private List<IdCardPopup.Params> SetData()
        {
            var playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
            var idCardStorage = GameStorage.Instance.GetStorage<IDCardInfoStorage>();

            this.idCardPools = idCardStorage.GetIDCardist();

            this.dataList = new List<IdCardPopup.Params>();
            this.dataList.Clear();
            
            // 데이터 셋팅
            foreach (var idCardList in idCardPools)
            {
                var otherPlayerItem = new IdCardPopup.Params
                {
                    idCode = idCardList.Code,
                    idIndex = idCardList.OderIndex,
                    desLocale = idCardList.DesLocale,
                    path = new WWWFile.DownloadPath(
                        WWWFile.TYPE.Bytes, String.Empty, idCardStorage.GetIDCardImagePath(idCardList.Code)) 
                };
                
                otherPlayerItem.isLocked= !playerStorage.CheckMyIdCard(otherPlayerItem.idCode);
                
                // 데이터 찾아서 추가
                switch (sortCount)                                                                  
                {                                                                                   
                    case (int)SortType.IdCardGet when !otherPlayerItem.isLocked:
                        this.dataList.Add(otherPlayerItem);
                        otherPlayerItem.isEquipped = otherPlayerItem.idCode.Equals(GameStorage.PlayerStorage.PlayerDto.idCard);
                        break;                                                                      
                    case (int)SortType.IdCardNotGet when otherPlayerItem.isLocked:                                      
                        this.dataList.Add(otherPlayerItem);
                        break;                                                                      
                    case (int)SortType.IdCardNone:
                        this.dataList.Add(otherPlayerItem);
                        otherPlayerItem.isEquipped = otherPlayerItem.idCode.Equals(GameStorage.PlayerStorage.PlayerDto.idCard);  
                        break;                                                                      
                }                                                                                   
            }
            return dataList;
        }
        private void EquipIdCard(IdCardManagePopup.Params param)
        {
            foreach (var dataInfo in this.dataList)
            {
                dataInfo.isEquipped = false;
            }
            // 장착된 카드 데이터 변경
            var targetIndex = this.idCardPools.FindIndex(target => target.Code.Equals(param.idCode));
            GameStorage.PlayerStorage.PlayerDto.idCard = this.idCardPools[targetIndex].Code;
            param.isEquipped = true;

            var dataIndex = this.dataList.FindIndex(target => target.idCode.Equals(param.idCode));
            this.dataList[dataIndex].isEquipped = true;

            IdCardPopup.instance.shareScroller.ReloadData();
        }
        private void OpenIdCardFilter()
        {
            var param = ViewController.GetBusinessFilterParam(this.selectedIdCardList);

            Popup.Load(myCardFilterPopupPath, param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    var filterPopup = (MyCardFilterPopup)popup;

                    var info = filterPopup.GetParam();

                    // 필터창에서 클릭한 Index로 구분
                    if (info.selectedList.TryGetValue(FilterType.Grade, out List<int> des))
                    {
                        Assist.sortCount = des.Count.Equals(0) ? 2 : des[0];
                        IdCardPopup.instance.RefreshData();
                    }
                }
            });
        }
        public void OpenIdCardSelectPopup(IdCardPopup.Params icon)
        {
            var manageParams = new IdCardManagePopup.Params();
            manageParams = (IdCardManagePopup.Params)ViewController.LoadParam(myinfoType.BusinessCard, manageParams, icon);
            
            Popup.Load(Assist.myIdCardSelectPopupPath,manageParams,null, (_) =>
            {
                this.idCardManagePopup.BindEvent(IdCardManagePopup.EVENT.Equip, (_, _) => { this.EquipIdCard(manageParams); });
            });
        }
        public void SetSelectView(IdCardManagePopup selectView)
        {
            this.idCardManagePopup = selectView;
        }
    }
}