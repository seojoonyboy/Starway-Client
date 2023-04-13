using System;
using System.Collections.Generic;
using System.Text;
using Snowballs.Network.Dto;
using Snowballs.Util;
using UnityEngine;

namespace Snowballs.Network
{
	class JWTHeader
    {
		public string type;
		public string alg;
    }

	class JWTPayload
    {
		public string iss;
		public string sub;
		public UInt64 iat;
		public UInt64 exp;
		public string code;
    }

	public class SBConfigs
	{
		private static SBConfigs instance;
		public static SBConfigs Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new SBConfigs();
				}
				return instance;
			}
		}
		private SBConfigs() { }

		private string accessInfoUrl;
		public string AccessInfoUrl
		{
			get
			{
				return accessInfoUrl;
			}
		}

		private string resourcePath;
		public string ResourcePath
		{
			get
			{
				return resourcePath;
			}
		}

		private string resourceInfo;
		public string ResourceInfo
		{
			get
			{
				return resourceInfo;
			}
		}

		private string queueServerUrl;
		public string QueueServerUrl
        {
			get
            {
				return queueServerUrl;
            }
        }

		private string loginUrl;
		public string LoginUrl
        {
			get
            {
				return loginUrl;
            }
        }

		private List<string> API_URLS = new List<string>();
		private List<string> EVENT_URLS = new List<string>();

		private List<string> bgImages = new List<string>();
		public List<string> BgImages
		{
			get
			{
				return this.bgImages;
			}
		}

		private List<string> bgVideos = new List<string>();
		public List<string> BgVideos
		{
			get
			{
				return this.bgVideos;
			}
		}

		public void init(string _accessInfoUrl)
		{
			this.accessInfoUrl = _accessInfoUrl;
		}

		public void UpdateResourcePath(string path)
        {
			this.resourcePath = path;
		}

		public void UpdateResourceInfo(string info)
		{
			this.resourceInfo = info;
		}

		public void UpdateQueueServerUrl(string url)
        {
			this.queueServerUrl = url;
        }

		public void UpdateLoginUrl(string url)
		{
			this.loginUrl = url;
		}

		public void UpdateServerUrls(string[] apiUrls, string[] eventUrls)
		{
			this.API_URLS.AddRange(apiUrls);
			this.EVENT_URLS.AddRange(eventUrls);
		}

		public void UpdateBgImages(string[] bgImages)
		{
			foreach (string bgImage in bgImages)
			{
				this.bgImages.Add(bgImage);
			}
		}

		public void UpdateBgVideos(string[] bgVideos)
		{
			foreach (string bgVideo in bgVideos)
			{
				this.bgVideos.Add(bgVideo);
			}
		}

		public string GetAPIServerAddress()
		{
			return API_URLS[UnityEngine.Random.Range(0, API_URLS.Count)];
		}

		public string GetEventServerAddress()
		{
			return EVENT_URLS[UnityEngine.Random.Range(0, EVENT_URLS.Count)];
		}

		private string accessToken;
		public string GetAccessToken()
		{
			return this.accessToken;
		}
		private string refreshToken;
		public string GetRefreshToken()
		{
			return this.refreshToken;
		}
		private DateTime accessTokenExpiresIn;
		public DateTime GetAccessTokenExpiresIn()
		{
			return this.accessTokenExpiresIn;
		}
		private DateTime refreshTokenExpiresIn;
		public DateTime GetRefreshTokenExpiresIn()
		{
			return this.refreshTokenExpiresIn;
		}

		public void ResetToken()
		{
			this.accessToken = null;
			this.accessTokenExpiresIn = default;
			this.refreshToken = null;
			this.refreshTokenExpiresIn = default;
		}

		public void SetToken(AuthDto auth, JWTDto _token)
		{
			SBDebug.Log("Access Token : " + _token.accessToken);
			SBDebug.Log("Refresh Token : " + _token.refreshToken);

			string[] idTokens = _token.accessToken.Split('.');
			string header = Encoding.UTF8.GetString(Convert.FromBase64String(idTokens[0]));
			JWTHeader jwtHeader = JsonUtility.FromJson<JWTHeader>(header);
			string payload = Encoding.UTF8.GetString(Convert.FromBase64String(idTokens[1]));
			JWTPayload jwtPayload = JsonUtility.FromJson<JWTPayload>(payload);
			string signature = idTokens[2];
			this.accessToken = _token.accessToken;
			this.accessTokenExpiresIn = SBTime.Instance
				.ecma262ToServerTime((jwtPayload.iat + _token.expiresIn) * 1000);
			this.refreshToken = _token.refreshToken;
			this.refreshTokenExpiresIn = SBTime.Instance
				.ecma262ToServerTime((jwtPayload.iat + _token.refreshTokenExpiresIn) * 1000);

			if (auth != null && auth.type == AuthKind.GUEST)
            {
				PlayerPrefs.SetString("GUEST", jwtPayload.code);
            }
			PlayerPrefs.SetString("REFRESH_TOKEN", refreshToken);
			PlayerPrefs.SetString("REFRESH_TOKEN_EXPIRES_IN", this.refreshTokenExpiresIn.ToString("o"));


		}

		public AuthDto GetAuthDtoByPlayerPrefs()
		{
			String guest = PlayerPrefs.GetString("GUEST", null);
#if UNITY_EDITOR
			Debug.Log("GetAuthDtoByPlayerPrefs()> GUEST: " + guest);
#endif
			if (!String.IsNullOrEmpty(guest))
			{
				return new AuthDto(AuthKind.GUEST, guest, false);
			}

			String _refreshTokenExpiresIn = PlayerPrefs.GetString("REFRESH_TOKEN_EXPIRES_IN", null);
#if UNITY_EDITOR
			Debug.Log("GetAuthDtoByPlayerPrefs()> REFRESH_TOKEN_EXPIRES_IN: " + _refreshTokenExpiresIn);
#endif
			if (!String.IsNullOrEmpty(_refreshTokenExpiresIn))
			{
				DateTime refreshTokenExpiresIn = SBTime.Instance.dtoTimeToServerTime(_refreshTokenExpiresIn);
				if (SBTime.Instance.CompareDateTime(refreshTokenExpiresIn) >= 0)
				{
					String refreshToken = PlayerPrefs.GetString("REFRESH_TOKEN", null);
#if UNITY_EDITOR
					Debug.Log("GetAuthDtoByPlayerPrefs()> REFRESH_TOKEN: " + refreshToken);
#endif
					return new AuthDto(AuthKind.REFRESH_TOKEN, refreshToken, false);
				}
			}

			return null;
		}

		public bool IsExistToken()
		{
			return this.accessToken != null;
		}
		public bool CheckAccessToken()
		{
			// 토큰 만료 체크
			if (!this.IsExistToken()) return false;
			return SBTime.Instance.CompareDateTime(this.accessTokenExpiresIn) >= 0;
		}
		public bool CheckRefreshToken()
		{
			// 토큰 만료 체크
			if (this.refreshToken == null) return false;
			return SBTime.Instance.CompareDateTime(this.refreshTokenExpiresIn) >= 0;
		}
		public bool CanTokenRefresh()
		{
			// 토큰이 자주 갱신되지 않도록 만료 65초 전부터 갱신을 하도록 한다
			if (!this.IsExistToken()) return true;
			return false;// SBTime.Instance.CompareDateTime(this.accessTokenExpiresIn.AddSeconds(-65)) < 0;
		}
	}
}
