using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;

using UnityEngine;
using UnityEngine.UI;
using BestHTTP;
using ICSharpCode.SharpZipLib.Zip;

using Artistar.Network;
using Artistar.Puzzle.Network;

public class TestNetworkController : MonoBehaviour
{
    public Text textStatus;

    private AssetsResponse assets = null;
    private uint totalSize = 0;
    private uint position = 0;
    private readonly string zipPassword = "tmdkshansk";

    public void OnClickRequest()
    {
        this.TestSequentialProcess();
        this.TestSerialization();
    }

    public void OnClickReset()
    {
        PlayerPrefs.DeleteKey("AssetVersion");
        Debug.Log("에셋 버전 키를 삭제하였습니다.");
    }

    /*public async void OnClickRequestAssetsList()
    {
        // 설치되어 있는 에셋 정보를 얻는다.
        int currentVersion = 0;        
        if (PlayerPrefs.HasKey("AssetVersion")) {
            currentVersion = PlayerPrefs.GetInt("AssetVersion");
        }

        // 업데이트 해야할 에셋이 있는지 확인하고
        this.assets = await GetAssetsList.Request("SWHJ", "DEV", currentVersion);
        if (null == this.assets) {
            Debug.Log("에셋 다운로드 정보를 얻을 수 없습니다.");
            return;
        }

        // TODO: 다운로드할 총 에셋 사이즈를 사용자에게 알리고 다운 받을지 동의받도록 처리한다.
    }*/

    public async void OnClickDownloadAssets()
    {
        // 있으면 다운로드 한다.
        if (null != this.assets && 0 < this.assets.totalSize) {

            // 다운 진행바를 위한 값 설정
            this.totalSize = this.assets.totalSize;
            this.position = 0;
            try {
                foreach (File f in this.assets.files) {
                    HTTPRequest request = new HTTPRequest(new Uri(f.url));
                    // request.Tag = f;
                    request.ConnectTimeout = new TimeSpan(0, 0, 30);
                    request.OnStreamingData += this.OnData;

                    string zipFile = AssetPathController.PATH_FOLDER_TMP + f.name;

                    // 1.저장할 파일 핸들을 만들고
                    var fs = new System.IO.FileStream(zipFile, System.IO.FileMode.Create);
                    try {
                        request.Tag = fs;
                        // 2.다운 요청하고
                        await request.GetAsStringAsync();
                    } finally {
                        // 3.파일 핸들을 닫는다.
                        fs.Dispose();
                    }

                    // 비동기로 압축을 푼다.
                    await Task.Run(() => UnZipFiles(zipFile, AssetPathController.PATH_FOLDER_ASSETS.ToString(), this.zipPassword, true));
                }
                // 모두 다운로드 하였다.
                PlayerPrefs.SetInt("AssetVersion", this.assets.version);

                this.ShowStatus(1.0f, "완료");

            } catch (Exception e) {
                Debug.LogException(e);
            }

        } else {
            Debug.Log("에셋 파일 목록 요청을 먼저 해주세요.");
        }
    }

    private bool OnData(HTTPRequest req, HTTPResponse res, byte[] dataFragment, int dataFragmentLength)
    {
        if (res.IsSuccess) {
            // 파일에 저장하고
            var fs = req.Tag as System.IO.FileStream;
            fs.Write(dataFragment, 0, dataFragmentLength);
            // 진행바를 그리고
            this.position += (uint)dataFragmentLength;
            float ratio = (float)this.position / (float)this.totalSize;
            this.ShowStatus(ratio, string.Format("{0,10:N2}% {1} / {2}", ratio * 100, this.position, this.totalSize));
        }
        return true;
    }

    private void ShowStatus(float ratio, string message)
    {
        this.textStatus.text = message;
    }

    public static bool UnZipFiles(string zipFilePath, string unZipTargetFolderPath, string password, bool isDeleteZipFile)
    {
        bool retVal = false;
        // ZIP 파일이 있는 경우만 수행.
        if (System.IO.File.Exists(zipFilePath)) {
            // ZIP 스트림 생성.
            ZipInputStream zipInputStream = new ZipInputStream(System.IO.File.OpenRead(zipFilePath));
            // 패스워드가 있는 경우 패스워드 지정.
            if (password != null && password != String.Empty)
                zipInputStream.Password = password;
            try {
                ZipEntry theEntry;
                // 반복하며 파일을 가져옴.
                while ((theEntry = zipInputStream.GetNextEntry()) != null) {
                    // 폴더
                    string directoryName = System.IO.Path.GetDirectoryName(theEntry.Name);
                    string fileName = System.IO.Path.GetFileName(theEntry.Name); // 파일
                    // 폴더 생성
                    System.IO.Directory.CreateDirectory(unZipTargetFolderPath + directoryName);
                    // 파일 이름이 있는 경우
                    if (fileName != String.Empty) {
                        // 파일 스트림 생성.(파일생성)
                        System.IO.FileStream streamWriter = System.IO.File.Create((unZipTargetFolderPath + theEntry.Name));
                        int size = 2048;
                        byte[] data = new byte[2048];
                        // 파일 복사
                        while (true) {
                            size = zipInputStream.Read(data, 0, data.Length);
                            if (size > 0)
                                streamWriter.Write(data, 0, size);
                            else
                               break;
                        }
                        // 파일스트림 종료
                        streamWriter.Close();
                    }
                }
                retVal = true;
            } catch {
                retVal = false;
            } finally {
                // ZIP 파일 스트림 종료
                zipInputStream.Close();
            }
            // ZIP파일 삭제를 원할 경우 파일 삭제.
            if (isDeleteZipFile) {
                try {
                    System.IO.File.Delete(zipFilePath);
                } catch {}
            }
        }
        return retVal;
    }

    private void TestSerialization()
    {
        Job job = new Job();
        job.TestSerialization();
    }

    private async void TestSequentialProcess()
    {
        Job job = new Job();
        Debug.Log("BEGIN");
        string result = await job.Request();
        Debug.Log(result);
        Debug.Log("COMPLETED");
    }
}
