using System;
using System.Collections.Generic;

using Snowballs.Client.Model;
using Snowballs.Client.Type;
using Snowballs.Sheets.Data;
using Snowballs.Client.Ext.Event;
using Snowballs.Client.Scene;
using Snowballs.Client.View.IdCard;
using Snowballs.Network.Dto;
using Snowballs.Util;

namespace Snowballs.Client.Controller.IdCard
{
    public class IdCardController
    {
        private static IdCardController instance;

        public static IdCardController Instance()
        {
            return instance ??= new IdCardController();
        }
        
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
            IdCardController.instance ??= new IdCardController();
            
            IdCardController.instance.data = new ();
            
            IdCardController.instance.Start(callback);
        }
        private static void Close() => IdCardController.instance = null;
        private void Complete(bool isOk)
        {
            var callback = this.completeCallback;
            callback?.Invoke(isOk);

            this.completeCallback = null;

            IdCardController.Close();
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
        
            if (idCardPopup != null)
            {
                idCardPopup.Scroller.ReloadData();
            }
        }
        
        private void SetData(IDCardInfoStorage idCardInfoStorage,PlayerStorage playerStorage)
        {
            foreach (var cardList in idCardPools)
            {
                Params otherPlayerItem = new ()
                {
                    idCode = cardList.Code,
                    idIndex = cardList.OderIndex,
                    desLocale = cardList.DesLocale,
                    path = new WWWFile.DownloadPath(
                        WWWFile.TYPE.Bytes, String.Empty, idCardInfoStorage.GetIDCardImagePath(cardList.Code)) 
                };
                
                otherPlayerItem.isLocked= !playerStorage.CheckMyIdCard(otherPlayerItem.idCode);
                
                // 데이터 찾아서 추가
                switch (state)                                                                  
                {                                                                                   
                    case SortType.IdCardGet when !otherPlayerItem.isLocked:
                        AddData(this.data, otherPlayerItem);
                        break;                                                                      
                    case SortType.IdCardNotGet when otherPlayerItem.isLocked:
                        AddData(this.data, otherPlayerItem);
                        break;                                                                      
                    case SortType.IdCardNone:
                        AddData(this.data, otherPlayerItem);
                        break;                                                                      
                }
            }
        }

        private void AddData(List<Params> info, Params p)
        {
            p.isEquipped = p.idCode.Equals(GameStorage.PlayerStorage.PlayerDto.idCard);
            info.Add(p);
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

            idCardPopup.Scroller.ReloadData();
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
            idCardPopup.SetFilter(state);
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