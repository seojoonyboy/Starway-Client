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

        private SortType state = SortType.IdCardNone;

        private int beforeEquipNum = -1;
        
        // 전체 데이터 리스트
        private List<IDCardInfoSon> idCardPools = new ();
        
        // 필터에 넘겨줄 저장 리스트
        private Dictionary<FilterType, List<int>> idCardList = new ();
        
        // 표시된 실질적 리스트
        public List<Params> data { get; private set; }
        
        private IdCardPopup idCardPopup;
        private IdCardManagePopup idCardManagePopup;
        
        private CompleteCallback completeCallback;
        public delegate void CompleteCallback(bool isOk);
        
        public enum SortType
        {
            IdCardGet=0,
            IdCardNotGet,
            IdCardNone,
        }
        public class Params : Popup.Params
        {
            public Int32 idCode;
            public Int32 desLocale;
            public int idIndex;
            public bool isLocked;
            public bool isEquipped;
            public WWWFile.DownloadPath path;
        }
        public static void Open(CompleteCallback callback = null)
        {
            Assist.instance ??= new Assist();
            
            Assist.instance.data = new ();
            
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

            this.Refresh();
            
            const string myBusinessPopupPath = "Profile/IdCardSetting/IdCardPopup";
            
            this.idCardPopup = (IdCardPopup)Popup.Load(myBusinessPopupPath, this.GetMyIdCardViewParam(), (_, result) =>
            {
                state = result.isOnOk || result.isOnX ? SortType.IdCardNone : SortType.IdCardGet;
                if (result.isOnOk)
                {
                    // 서버 통신
                    this.ProcessTapjoy();
                }
                else
                {
                    if (beforeEquipNum != -1)
                    {
                        // Esc 예외처리
                        GameStorage.PlayerStorage.PlayerDto.idCard = beforeEquipNum;
                    }
                }
                this.Complete(result.isOnOk);
            }, (_) =>
            {
                // 필터 클릭
                this.idCardPopup.BindEvent(IdCardPopup.EVENT.ClickFilter, (_, _) => { this.OpenIdCardFilter(); });
            });
        }
        
        private void Refresh()
        {
            var idCardStorage = GameStorage.Instance.GetStorage<IDCardInfoStorage>();
            var playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();

            this.idCardPools = idCardStorage.GetIDCardist();
            this.data.Clear();
            
            SetData(idCardStorage, playerStorage);
        
            if (IdCardPopup.instance != null)
            {
                IdCardPopup.instance.Scroller.ReloadData();
            }
        }
        
        private void SetData(IDCardInfoStorage idCardInfoStorage,PlayerStorage playerStorage)
        {
            foreach (var idCardList in idCardPools)
            {
                Params otherPlayerItem = new ()
                {
                    idCode = idCardList.Code,
                    idIndex = idCardList.OderIndex,
                    desLocale = idCardList.DesLocale,
                    path = new WWWFile.DownloadPath(
                        WWWFile.TYPE.Bytes, String.Empty, idCardInfoStorage.GetIDCardImagePath(idCardList.Code)) 
                };
                
                otherPlayerItem.isLocked= !playerStorage.CheckMyIdCard(otherPlayerItem.idCode);
                
                // 데이터 찾아서 추가
                switch (state)                                                                  
                {                                                                                   
                    case SortType.IdCardGet when !otherPlayerItem.isLocked:
                        otherPlayerItem.isEquipped = otherPlayerItem.idCode.Equals(GameStorage.PlayerStorage.PlayerDto.idCard);
                        this.data.Add(otherPlayerItem);
                        break;                                                                      
                    case SortType.IdCardNotGet when otherPlayerItem.isLocked:
                        otherPlayerItem.isEquipped = otherPlayerItem.idCode.Equals(GameStorage.PlayerStorage.PlayerDto.idCard);
                        this.data.Add(otherPlayerItem);
                        break;                                                                      
                    case SortType.IdCardNone:
                        this.data.Add(otherPlayerItem);
                        otherPlayerItem.isEquipped = otherPlayerItem.idCode.Equals(GameStorage.PlayerStorage.PlayerDto.idCard);
                        break;                                                                      
                }
            }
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
        
        public void SetSelectView(IdCardManagePopup selectView)
        {
            this.idCardManagePopup = selectView;
        }
        
        #region Manage
        public void OpenIdCardSelectPopup(IdCardPopup.Params icon)
        {
            var manageParams = new IdCardManagePopup.Params();
            manageParams = (IdCardManagePopup.Params)ViewController.LoadParam(myinfoType.BusinessCard, manageParams, icon);
            
            const string myIdCardSelectPopupPath = "Profile/IdCardSetting/IdCardManagePopup";
            
            Popup.Load(myIdCardSelectPopupPath,manageParams,null, (_) =>
            {
                this.idCardManagePopup.BindEvent(IdCardManagePopup.EVENT.Equip, (_, _) => { this.EquipIdCard(manageParams); });
            });
        }
        private void EquipIdCard(IdCardManagePopup.Params param)
        {
            foreach (var dataInfo in this.data)
            {
                dataInfo.isEquipped = false;
            }
            beforeEquipNum = GameStorage.PlayerStorage.PlayerDto.idCard;
            // 장착된 카드 데이터 변경
            var targetIndex = this.idCardPools.FindIndex(target => target.Code.Equals(param.idCode));
            GameStorage.PlayerStorage.PlayerDto.idCard = this.idCardPools[targetIndex].Code;
            param.isEquipped = true;

            var dataIndex = this.data.FindIndex(target => target.idCode.Equals(param.idCode));
            this.data[dataIndex].isEquipped = true;

            IdCardPopup.instance.Scroller.ReloadData();
        }
        #endregion
        
        #region Filter
        private void OpenIdCardFilter()
        {
            var param = ViewController.GetBusinessFilterParam(this.idCardList);

            const string myCardFilterPopupPath = "MyCardFilterPopup";
            
            Popup.Load(myCardFilterPopupPath, param, (popup, result) =>
            {
                if (result.isOnOk)
                {
                    var filterPopup = (MyCardFilterPopup)popup;

                    var info = filterPopup.GetParam();

                    CheckSelectedList(info);
                }
            });
        }
        
        private void CheckSelectedList(MyCardFilterPopup.Params filterParams)
        {
            // 필터를 다시킬때 저장된 값을 바탕으로 킬 수 있게 
            this.idCardList = filterParams.selectedList;
        
            foreach (var list in idCardList)
            {
                switch (list.Key)
                {
                    case FilterType.Grade:
                        state = SortType.IdCardNone;
            
                        if (list.Value.Count != 0)
                        {
                            switch (list.Value[0])
                            {
                                case (int)SortType.IdCardGet:
                                    state = SortType.IdCardGet;
                                    break;
                                case (int)SortType.IdCardNotGet:
                                    state = SortType.IdCardNotGet;
                                    break;
                            }
                        }
                        break;
                }
            }
        
            // 필터 적용 아이콘은 필터 적용할때 바꿔준다.
            IdCardPopup.instance.SetFilter(state);
            this.Refresh();
        }
        #endregion
        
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
    }
}