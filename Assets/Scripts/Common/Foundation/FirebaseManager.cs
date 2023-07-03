using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Analytics;
using UnityEngine;

public class FirebaseManager : MonoBehaviour
{
    private static string fcmToken = "";

    public static string FcmToken
    {
        get
        {
            return fcmToken;
        }
    }

    public void Open()
    {
        this.InitFirebase();
    }

    private async void InitFirebase()
    {
        await this.GetToken();
        
        var task = Firebase.FirebaseApp
            .CheckAndFixDependenciesAsync()
            .ContinueWith(task => 
                {
                    var dependencyStatus = task.Result;
                    if (dependencyStatus == Firebase.DependencyStatus.Available) {
                        // Create and hold a reference to your FirebaseApp,
                        // where app is a Firebase.FirebaseApp property of your application class.
                        //app = Firebase.FirebaseApp.DefaultInstance;

                        // Set a flag here to indicate whether Firebase is ready to use by your app.
                        Firebase.Messaging.FirebaseMessaging.TokenReceived += OnTokenReceived;
                        Firebase.Messaging.FirebaseMessaging.MessageReceived += OnMessageReceived;
                        
                        SBDebug.Log(string.Format("Firebase subscribe FCM"));

                        FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                    } else {
                        UnityEngine.Debug.LogError(System.String.Format(
                            "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
                        // Firebase Unity SDK is not safe to use here.
                    }
                }
                
            );
        await task;
    }

    public static async void SubscribeTopicMessage(Action cb)
    {
        var subscribeTask = Firebase.Messaging.FirebaseMessaging
            .SubscribeAsync("TopicMessage")
            .ContinueWith(topicTask =>
                {
                    SBDebug.Log(string.Format("Firebase subscribe state : {0}", topicTask.Status));

                    if (topicTask.IsCompletedSuccessfully)
                    {
                        SBDebug.Log(string.Format("Firebase subscribe success"));
                    }
                    else
                    {
                        SBDebug.Log(string.Format("Firebase subscribe failed"));
                    }
                }
            );
        await subscribeTask;
        cb?.Invoke();
    }

    public static async void UnSubscribeTopicMessage(Action cb)
    {
        var unSubscribeTask = Firebase.Messaging.FirebaseMessaging
            .UnsubscribeAsync("TopicMessage")
            .ContinueWith(topicTask =>
                {
                    SBDebug.Log(string.Format("Firebase unsubscribe state : {0}", topicTask.Status));

                    if (topicTask.IsCompletedSuccessfully)
                    {
                        SBDebug.Log(string.Format("Firebase unsubscribe success"));
                    }
                    else
                    {
                        SBDebug.Log(string.Format("Firebase unsubscribe failed"));
                    }
                }
            );
        await unSubscribeTask;
        cb?.Invoke();
    }
    
    private async Task GetToken()
    {
        var deleteTokenTask = Firebase.Messaging.FirebaseMessaging.DeleteTokenAsync();
        await deleteTokenTask;
        
        var getTokenTask = Firebase.Messaging.FirebaseMessaging.GetTokenAsync();

        await getTokenTask;
        if (getTokenTask.IsCompleted)
        {
            SBDebug.Log("GetToken is completed " + getTokenTask.Result);
        }
    }

    public void OnTokenReceived(object sender, Firebase.Messaging.TokenReceivedEventArgs token) {
        UnityEngine.Debug.Log("Received Registration Token: " + token.Token);
        fcmToken = token.Token;
    }

    public void OnMessageReceived(object sender, Firebase.Messaging.MessageReceivedEventArgs e) {
        UnityEngine.Debug.Log("Received a new message from: " + e.Message.From);
    }
}
