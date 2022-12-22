using Snowballs.Sheets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Assist = MyProfileSelectAssist;

public class MyProfileSelectAssist
{
    static Assist Instance = null;

    public delegate void CompleteCallback(bool isOk);

    CompleteCallback completeCallback;

    //MyProfileSelectView MyProfileSelectView;
    //ProfilePopup profilePopup;

    //public static void Open(CompleteCallback callback = null)
    //{
    //    if (Assist.Instance == null)
    //        Assist.Instance = new Assist();

    //    Assist.Instance.Start(callback);
    //}

    //public static void Close()
    //{
    //    Assist.Instance = null;
    //}

    //void Complete(bool isOk)
    //{
    //    var callback = this.completeCallback;
    //    if (callback != null)
    //        callback(isOk);

    //    this.completeCallback = null;

    //    Assist.Close();
    //}

    //void Start(CompleteCallback callback)
    //{
    //    // 팝업 띄우기전에 서버에서 데이터를 가져와야할경우 이때 서버통신 코드를 넣어서 통신후 팝업을 띄우도록 정보를 가져올수도있다. ex) 랭킹 팝업.

    //    this.completeCallback = callback;

    //    myCardSelectPopup = (MyCardSelectPopup)Popup.Load("MyCardSelectPopup", this.GetMyCardSelectPopupParam(), (popup, result) =>
    //    {
    //        // 뭐가 바뀌거나 처리해야할게 있다면 여기서 Model쪽의 데이터를 처리하거나 하면 될듯.

    //        this.Complete(result.isOnOk);
    //    }, (popup) =>
    //    {
    //        myCardSelectPopup.BindEvent(DecoPackageInfoPopup.EVENT.Left, (e, arg) => { this.OnEventPopup(popup); }); // MyCardSelectPopup.EVENT 여야하는데 지금은 EVENT가 없어서 임의로 DecoPackageInfoPopup 꺼 넣어둠.
    //        myCardSelectPopup.BindEvent(DecoPackageInfoPopup.EVENT.Right, (e, arg) => { this.OnEventPopup2(popup); });  // MyCardSelectPopup.EVENT 여야하는데 지금은 EVENT가 없어서 임의로 DecoPackageInfoPopup 꺼 넣어둠.
    //    });
    //}

    //MyCardSelectPopup.Params GetMyCardSelectPopupParam()
    //{
    //    MyCardSelectPopup.Params param = new MyCardSelectPopup.Params();

    //    param.Code = 110;
    //    param.isCloseBtnNeed = SBDataSheet.Instance.PopupInfo[param.Code].CloseBtnBool;

    //    param.type = MyCardSelectPopup.PopupType.NoramlMode;

    //    param.noneText = LocaleController.GetSystemLocale(511);
    //    var data = SBDataSheet.Instance.PopupInfo[param.Code].GetPopUpLocale();
    //    param.yesBtnLocaleCode = data[1].DesLocale;

    //    return param;
    //}

    void OnEventPopup(Popup popup)
    {
        popup.Hide();

        // 새로운 팝업을 띄우던가 또 해당하는 팝업의 Assist 를 오픈하던가.
    }

    void OnEventPopup2(Popup popup)
    {
        popup.Hide();

        // 새로운 팝업을 띄우던가 또 해당하는 팝업의 Assist 를 오픈하던가.
    }

}