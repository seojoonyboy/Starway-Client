using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;

using UnityEngine;
using BestHTTP;
using Newtonsoft.Json;

namespace Artistar.Puzzle.Network
{
    public class File
    {
        public string name;
        public int version;
        public uint size;
        public string url;
    }

    public class AssetsResponse
    {
        public uint totalSize;
        public int version;
        public List<File> files = new List<File>();
    }

    public static class GetAssetsList
    {
        public static async Task<AssetsResponse> Request(string appName, string env, int currentVersion)
        {
            Uri uri = GetUri(env);
            HTTPRequest request = new HTTPRequest(uri, HTTPMethods.Post, false, false, null);
            request.SetHeader("Content-Type", "application/json");
            request.RawData = Encoding.UTF8.GetBytes("{\"appName\":\"" + appName + "\",\"env\":\"" + env + "\",\"version\":" + currentVersion.ToString() + "}");
            request.Tag = DateTime.Now;
            request.ConnectTimeout = new TimeSpan(0, 0, 10); // 10초 이내 접속해야.
            request.Timeout = new TimeSpan(0, 0, 30); // 30초이내 서버에서 처리해서 리턴해야.
            CancellationTokenSource tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            AssetsResponse response = null;
            try {
                string result = await request.GetAsStringAsync(tokenSource.Token);
                Debug.Log(result);
                response = JsonConvert.DeserializeObject<AssetsResponse>(result);
            } catch (AsyncHTTPException ex) {
                Debug.Log("Status Code: " + ex.StatusCode);
                Debug.Log("Message: " + ex.Message);
                Debug.Log("Content: " + ex.Content);
            } catch (Exception ex) {
                Debug.LogException(ex);
            } finally {
                tokenSource.Dispose();
                request = null;
            }
            // return result;
            return response;
        }

        private static Uri GetUri(string env)
        {
            // switch (env) {
            //     case "LIVE":
            //         return new Uri("https://asia-northeast3-artistar-kimhojoong-live.cloudfunctions.net/GET_ASSETS_LIST");
            //     default: // "DEV", "QA", "REVIEW" etc
            //         return new Uri("https://asia-northeast3-artistar-kimhojoong-dev.cloudfunctions.net/GET_ASSETS_LIST");
            // }
            return new Uri("https://asia-northeast3-puzzle-336003.cloudfunctions.net/GET_ASSETS_LIST");
        }
    }
}
