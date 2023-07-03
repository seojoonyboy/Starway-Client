using System;
using System.Collections;
using System.Threading.Tasks;
using System.Threading;
using UnityEngine;

using BestHTTP;
using Newtonsoft.Json;

namespace Artistar.Network
{
    public class Job
    {
        public T Factory<T>(string json) //where T : new()
        {
            return JsonConvert.DeserializeObject<T>(json);
        }

        public void TestSerialization()
        {
            Test t0 = new Test();
            t0.Company = "스노우볼스";
            t0.Name = "장대훈";
            t0.Age = 50;

            var e = new Element();
            e.key = "키";
            e.value = 99;
            t0.Numbers.Add(e);
            string json = t0.ToJson();
            Debug.Log(json);

            var t1 = this.Factory<Test>(json);
            Debug.Log(t1.Name);
            Debug.Log(t1.Age);
            Debug.Log(t1.Numbers.Count);
            foreach (Element e1 in t1.Numbers)
                Debug.Log(e1.key + ", " + e1.value);
        }

        private HTTPRequest request = null;
        private Uri uri = new Uri("https://www.google.com");

        public async Task<string> Request()
        {
            string result = null;
            this.request = new HTTPRequest(this.uri, HTTPMethods.Get, false, false, null);
            this.request.Tag = DateTime.Now;
            this.request.ConnectTimeout = new TimeSpan(0, 0, 5); // 5초 이내 접속해야.
            this.request.Timeout = new TimeSpan(0, 0, 30); // 30초이내 서버에서 처리해서 리턴해야.
            this.request.OnDownloadProgress = OnDownloadProgress;
            CancellationTokenSource tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            try {
                result = await request.GetAsStringAsync(tokenSource.Token);
            } catch (AsyncHTTPException ex) {
                Debug.Log("Status Code: " + ex.StatusCode);
                Debug.Log("Message: " + ex.Message);
                Debug.Log("Content: " + ex.Content);
            } catch (Exception ex) {
                Debug.LogException(ex);
            } finally {
                tokenSource.Dispose();
                this.request = null;
            }
            return result;
        }

        /*
        public IEnumerator Request(string data)
        {
            if (null == this.request) {
                Debug.Log("OnClickRequest()");
                this.request = new HTTPRequest(new Uri("https://www.google.com"), HTTPMethods.Get, false, false, this.OnRequestFinished);
                this.request.Tag = DateTime.Now;
                this.request.ConnectTimeout = new TimeSpan(0, 0, 5); // 5초 이내 접속해야.
                this.request.Timeout = new TimeSpan(0, 0, 30); // 30초이내 서버에서 처리해서 리턴해야.
                this.request.OnDownloadProgress = OnDownloadProgress;
                Debug.Log("OnClickRequest() Tag = " + this.request.Tag.ToString());
                this.request.Send();
            } else
                this.request.Abort();

            yield return null;
        }
        */

        // private void OnRequestFinished(HTTPRequest req, HTTPResponse resp)
        // {
        //     Debug.Log("OnRequestFinished()");
        //     switch (req.State) {
        //         case HTTPRequestStates.Finished:
        //             if (resp.IsSuccess) {
        //                 DateTime downloadStarted = (DateTime)req.Tag;
        //                 TimeSpan diff = DateTime.Now - downloadStarted;
        //                 Debug.Log(string.Format("Streaming finished in {0:N0}ms", diff.TotalMilliseconds));
        //             } else {
        //                 Debug.LogError(string.Format("Request finished Successfully, but the server sent an error. Status Code: {0}-{1} Message: {2}",
        //                     resp.StatusCode,
        //                     resp.Message,
        //                     resp.DataAsText));
        //             }
        //             break;
        //         case HTTPRequestStates.Error:
        //             // The request finished with an unexpected error.
        //             // The request's Exception property may contain more info about the error.
        //             Debug.LogError("Request Finished with Error! " + (req.Exception != null ? (req.Exception.Message + "\n" + req.Exception.StackTrace) : "No Exception"));
        //             break;
        //         case HTTPRequestStates.Aborted:
        //             // The request aborted, initiated by the user.
        //             Debug.LogWarning("Request Aborted");
        //             break;
        //         case HTTPRequestStates.ConnectionTimedOut:
        //             // Connecting to the server is timed out.
        //             Debug.LogError("Connection Timed Out!");
        //             break;
        //         case HTTPRequestStates.TimedOut:
        //             // The request didn't finished in the given time.
        //             Debug.LogError("Processing the request Timed Out!");
        //             break;
        //     }
        //     this.request = null;
        // }

        private void OnDownloadProgress(HTTPRequest request, long downloaded, long length) {
            float progressPercent = (downloaded / (float)length) * 100.0f;
            Debug.Log("Downloaded: " + progressPercent.ToString("F2") + "%");
        }

    }
}
