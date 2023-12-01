using System.Collections;
using System.Collections.Generic;
using Snowballs.Client.Model;
using Snowballs.Client.View;
using Unity.VisualScripting;
using UnityEngine;

public class TutorialVoiceSelectPopup : Popup
{
    [SerializeField] [Space(10)]
    private GameObject voiceSelectItemPrefab;

    [SerializeField] 
    private Transform voiceItemScrollTf;
    public new class Params : Popup.Params { }

    private List<TutorialVoiceSelectItemView> voiceSelectItemViews;
    
    private TutorialVoiceSelectItemView selectedItemView;

    public override void OnOpen()
    {
        base.OnOpen();

        this.voiceSelectItemViews = new List<TutorialVoiceSelectItemView>();
        
        var profileDisplayList = GameStorage.TutorialProfileStorage.DisplayList;
        foreach (KeyValuePair<int, TutorialProfileStorage.TutorialProfile> keyValuePair in profileDisplayList)
        {
            GameObject voiceItemObj = Instantiate(this.voiceSelectItemPrefab, this.voiceItemScrollTf);

            TutorialVoiceSelectItemView.Params voiceSelectItemView = new TutorialVoiceSelectItemView.Params(
                keyValuePair.Value.itemResourceCode, 
                keyValuePair.Value.artistCode,
                keyValuePair.Value.tutorialProfileDownloadPath,
                this.OnSelected
            );

            TutorialVoiceSelectItemView itemView = voiceItemObj.GetOrAddComponent<TutorialVoiceSelectItemView>();
            this.voiceSelectItemViews.Add(itemView);
            
            itemView.OnRefresh(voiceSelectItemView);
        }
        
        this.OnSelected(this.voiceSelectItemViews[0].ItemResourceCode);

        this.headerText.text = LocaleController.GetSystemLocale(20000);
        this.yesBtnText.text = LocaleController.GetSystemLocale(40079);
    }

    private void OnSelected(int selectedVoiceCode)
    {
        foreach (TutorialVoiceSelectItemView itemView in this.voiceSelectItemViews)
        {
            if (itemView.ItemResourceCode == selectedVoiceCode)
            {
                this.selectedItemView = itemView;
                itemView.OnSelected();
            }
            else { itemView.OnDeselected(); }
        }
        SBDebug.Log("On voice selected " + selectedVoiceCode);
    }

    public override void OnTriggerOk()
    {
        GameStorage.SelectedTutorialVoiceCode = this.selectedItemView.ArtistCode;
        GameStorage.SelectedTutorialVoiceResourceCode = this.selectedItemView.ItemResourceCode;
        SBDebug.Log("<color=yellow>Finally selected tutorialVoiceCode : " + GameStorage.SelectedTutorialVoiceResourceCode + "</color>");
        base.OnTriggerOk();
    }
}
