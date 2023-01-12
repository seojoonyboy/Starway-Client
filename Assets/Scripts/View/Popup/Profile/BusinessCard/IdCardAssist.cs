// using com.snowballs.SWHJ.client.model;
// using com.snowballs.SWHJ.client.view;
// using com.snowballs.SWHJ.type;
// using EnhancedUI.EnhancedScroller;
// using Snowballs.Sheets.Data;
// using System;
// using System.Collections.Generic;
// using com.snowballs.SWHJ.presenter;
// using Snowballs.Network.Dto;
// using Snowballs.Sheets;
// using Snowballs.Util;
// using UnityEngine;
// using UnityEngine.UI;
// using Assist = com.snowballs.SWHJ.client.view.IdCardAssist;
//
// namespace com.snowballs.SWHJ.client.view
// {
//     public class IdCardAssist
//     {
//         public static Assist instance;
//         
//         private const string myProfileSelectPopupPath = "Profile/ProfileSetting/MyProfileSelectPopup";
//         private const string myBusinessPopupPath = "Profile/ProfileSetting/MyProfilePopup";
//         private const string myCardFilterPopupPath = "MyCardFilterPopup";
//         
//         private List<IDCardInfoSon> idCardPools = new ();
//         private List<Params> data;
//         
//         private BusinessPopup businessPopup;
//         
//         public delegate void DataSettingCallback();
//         private DataSettingCallback dataSetCallback;
//
//         private CompleteCallback completeCallback;
//         public delegate void CompleteCallback(bool isOk);
//         
//         public new class Params : Popup.Params
//         {
//             public Int32 idCode;
//             public Int32 desLocale;
//             public int idIndex;
//             public Texture2D tex;
//             public string imagePath;
//             public bool isLocked;
//             public bool isEquipped;
//             public WWWFile.DownloadPath path;
//         }
//         public static void Open(IdCardAssist.CompleteCallback callback = null)
//         {
//             Assist.instance ??= new Assist();
//             
//             Assist.instance.Start(callback);
//         }
//         private void Complete(bool isOk)
//         {
//             var callback = this.completeCallback;
//             callback?.Invoke(isOk);
//
//             this.completeCallback = null;
//
//             Assist.Close();
//         }
//         private static void Close() => Assist.instance = null;
//         private void Start(IdCardAssist.CompleteCallback callback)
//         {
//             this.completeCallback = callback;
//
//             this.dataSetCallback = this.SetData;
//
//             this.businessPopup = (BusinessPopup)Popup.Load(Assist.myBusinessPopupPath, this.GetMyIdCardViewParam(), (_, result) =>
//             {
//                 sortCount = result.isOnOk || result.isOnX ? Assist.standardData : 0;
//                 if (result.isOnOk)
//                 {
//                     ProcessTapjoy();
//                 }
//                 this.Complete(result.isOnOk);
//             }, (_) =>
//             {
//                 //this.myProfileView.BindEvent(MyProfileView.EVENT.ClickFilter, (_, _) => { this.OpenProfileFilterPopup(); });
//             });
//             GoodsView.Instance.Hide();
//         }
//         
//         private void ProcessTapjoy()
//         {
//             var networkManager = GameScene.Instance.NetworkManager;
//         
//             var codeValueDtos = new CodeIndexDto[1]
//             {
//                 new CodeIndexDto( GameStorage.PlayerStorage.PlayerDto.idCard, 0)
//             };
//             var codeDto = new SonPlayerEquipDto(false, EquipType.ID_CARD, EquipKind.NORMAL, codeValueDtos);
//             var req = new RequestDto<SonPlayerEquipDto>(0, codeDto, Guid.NewGuid().ToString(), SBTime.Instance.ISOServerTime);
//         
//             networkManager.Equip(req, dto =>
//             {
//                 if (GameStorage.PlayerStorage.PlayerDto.idCard != 0)
//                 {
//                     RenewMyinfoPopup.instance.idCardImage.gameObject.SetActive(true);
//                     RenewMyinfoPopup.instance.idCardDefalut.gameObject.SetActive(false);
//                     RenewMyinfoPopup.instance.idCardImage.GetComponent<RawImage>().SetTexture(
//                         TextureController.GetTexturePath(SBDataSheet.Instance.IDCardInfoSon[GameStorage.PlayerStorage.PlayerDto.idCard].GetIDCardResourceSonByImage()));                        
//                 }
//             });
//         }
//         
//         private BusinessPopup.Params GetMyIdCardViewParam()
//         {
//             var p = new BusinessPopup.Params
//             {
//                 Code = 122,
//                 yesBtnLocaleCode = 622,
//                 sideContextLocaleCode = 621
//             };
//             return p;
//         }
//         
//         private void SetData()
//         {
//             var playerStorage = GameStorage.Instance.GetStorage<PlayerStorage>();
//             var idCardStorage = GameStorage.Instance.GetStorage<IDCardInfoStorage>();
//
//             this.idCardPools = idCardStorage.GetIDCardist();
//
//             this.data = new List<Params>();
//             this.data.Clear();
//             
//             // 데이터 셋팅
//             foreach (var idCardList in idCardPools)
//             {
//                 var otherPlayerItem = new Params();
//                 otherPlayerItem.idCode = idCardList.Code;
//                 otherPlayerItem.idIndex = idCardList.OderIndex;
//                 otherPlayerItem.imagePath = idCardStorage.GetIDCardImagePath(idCardList.Code);
//                 otherPlayerItem.desLocale = idCardList.DesLocale;
//
//                 WWWFile.DownloadPath downloadPath = new WWWFile.DownloadPath(
//                     WWWFile.TYPE.Bytes, String.Empty, otherPlayerItem.imagePath);
//                 otherPlayerItem.path = downloadPath;
//
//                 TextureController.GetTexture(otherPlayerItem.path, false, (_, texture) =>
//                 {
//                     otherPlayerItem.tex = texture;
//                 });
//
//                 otherPlayerItem.isLocked = false;
//                 //otherPlayerItem.isLocked= !playerStorage.CheckMyIdCard(otherPlayerItem.idCode);
//
//                 this.FilterCheck(otherPlayerItem);
//             }
//         }
//     }
// }