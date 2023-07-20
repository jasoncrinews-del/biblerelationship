using GameAnalyticsSDK;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityGameFramework.Runtime;

public class AD : MonoBehaviour
{
    #region 对外提供的接口

    private string _bannerAdUnitId = "";
    private string _interstitialId = "";
    private string _rewardedId = "";

    public void ShowInterstitial(string placement)
    {
        if (MaxSdk.IsInterstitialReady(_interstitialId))
        {
            // 播放广告
            MaxSdk.ShowInterstitial(_interstitialId, placement);

            ShareIt.Instance.TrackingManager.TrackEvent("ad_show", new Dictionary<object, object>()
            {
                    {"ad_position",placement }
            });
        }
    }

    /// <summary>
    /// 显示奖励视频
    /// </summary>
    /// <param name="placement">功能点名称</param>
    /// <param name="success"></param>
    /// <param name="failed"></param>
    public void ShowRewardedAd(string placement, Action success = null, Action failed = null)
    {
        _isRewarded = false;
        _rewardedAdsSuccess = success;
        _rewardedAdsFailed = failed;

        if (MaxSdk.IsRewardedAdReady(_rewardedId))
        {
            MaxSdk.ShowRewardedAd(_rewardedId, placement);
            ShareIt.Instance.TrackingManager.TrackEvent("ad_show", new Dictionary<object, object>()
            {
                {"ad_position",placement }
            });
        }
        else
        {
            _rewardedAdsFailed?.Invoke();
        }
    }

    public void ShowBanner()
    {
        MaxSdk.ShowBanner(_bannerAdUnitId);

        ShareIt.Instance.TrackingManager.TrackEvent("ad_show", new Dictionary<object, object>()
        {
                {"ad_position","bottom_of_screen" }
        });
    }

    public void HideBanner()
    {
        MaxSdk.HideBanner(_bannerAdUnitId);
    }

    #endregion

    #region 自身功能

    /// <summary>
    /// 初始化广告插件
    /// </summary>
    public void InitAds(string applovinSdkKey, string bannerAdUnitId, string interstitialId, string rewardedId)
    {
        _bannerAdUnitId = bannerAdUnitId;
        _interstitialId = interstitialId;
        _rewardedId = rewardedId;

        MaxSdkCallbacks.OnSdkInitializedEvent += _ =>
        {
            InitializeBannerAds();
            InitializeInterstitialAds();
            InitializeRewardedAds();
        };

        MaxSdk.SetSdkKey(applovinSdkKey);
        MaxSdk.SetUserId("USER_ID");
        MaxSdk.InitializeSdk();
    }

    #endregion

    #region Banner

    private void InitializeBannerAds()
    {
        // Banners are automatically sized to 320×50 on phones and 728×90 on tablets
        // You may call the utility method MaxSdkUtils.isTablet() to help with view sizing adjustments
        MaxSdk.CreateBanner(_bannerAdUnitId, MaxSdkBase.BannerPosition.BottomCenter);
        // Set background or background color for banners to be fully functional
        MaxSdk.SetBannerBackgroundColor(_bannerAdUnitId, Color.white);
        // 
        MaxSdk.SetBannerWidth(_bannerAdUnitId, Screen.width);
        MaxSdk.SetBannerExtraParameter(_bannerAdUnitId, "adaptive_banner", "true");

        MaxSdkCallbacks.Banner.OnAdLoadedEvent += OnBannerAdLoadedEvent;
        MaxSdkCallbacks.Banner.OnAdLoadFailedEvent += OnBannerAdLoadFailedEvent;
        MaxSdkCallbacks.Banner.OnAdClickedEvent += OnBannerAdClickedEvent;
        MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnBannerAdRevenuePaidEvent;
        MaxSdkCallbacks.Banner.OnAdExpandedEvent += OnBannerAdExpandedEvent;
        MaxSdkCallbacks.Banner.OnAdCollapsedEvent += OnBannerAdCollapsedEvent;
    }

    private void OnBannerAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        ShareIt.Instance.TrackingManager.OnAdEvent(GAAdAction.Loaded, GAAdType.Banner, adInfo.AdUnitIdentifier, adInfo.Placement);
    }

    private void OnBannerAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        ShareIt.Instance.TrackingManager.OnAdEvent(GAAdAction.FailedShow, GAAdType.Banner, "", "");
    }

    private void OnBannerAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        ShareIt.Instance.TrackingManager.OnAdEvent(GAAdAction.Clicked, GAAdType.Banner, adInfo.AdUnitIdentifier, adInfo.Placement);
    }

    private void OnBannerAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
    }

    private void OnBannerAdExpandedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
    }

    private void OnBannerAdCollapsedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
    }

    #endregion

    #region 插屏广告



    /// <summary>
    /// Interstial的重试加载次数
    /// </summary>
    private int _interstitialIdReloadTimes;

    /// <summary>
    /// 插屏计时
    /// </summary>
    private float _interstitialTime;

    /// <summary>
    /// 插屏定时器ID
    /// </summary>
    private int _interstitialTimerId;

    /// <summary>
    /// 
    /// </summary>
    private void InitializeInterstitialAds()
    {
        MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += OnInterstitialLoadedEvent;
        MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += OnInterstitialLoadFailedEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnInterstitialDisplayedEvent;
        MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnInterstitialClickedEvent;
        MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnInterstitialHiddenEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnInterstitialAdFailedToDisplayEvent;
        MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnAdRevenuePaidEvent;
        LoadInterstitial();
    }

    /// <summary>
    /// 
    /// </summary>
    private void OnAdRevenuePaidEvent(string arg1, MaxSdkBase.AdInfo adInfo)
    {
        var properties = new Dictionary<string, object>
            {
                { "ad_id", adInfo.AdUnitIdentifier },
                { "ad_positon", adInfo.Placement },
                { "ad_type", adInfo.AdFormat },
                { "ad_income", adInfo.Revenue },
                { "ad_id_date", $"{DateTime.UtcNow}+{adInfo.AdUnitIdentifier}" },
                { "ad_network", adInfo.NetworkName },
            };
    }

    /// <summary>
    /// 
    /// </summary>
    private void LoadInterstitial()
    {
        MaxSdk.LoadInterstitial(_interstitialId);
    }

    /// <summary>
    ///  成功加载广告
    /// </summary>
    private void OnInterstitialLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        _interstitialIdReloadTimes = 0;

        var properties = new Dictionary<string, object>
            {
                { "ad_id", adInfo.AdUnitIdentifier },
                { "ad_positon", adInfo.Placement },
                { "ad_type", adInfo.AdFormat },
                { "ad_income", adInfo.Revenue },
                { "ad_id_date", $"{DateTime.UtcNow}+{adInfo.AdUnitIdentifier}" },
                { "ad_network", adInfo.NetworkName },
                { "ad_loadsuccess", true },
            };
        ShareIt.Instance.TrackingManager.OnAdEvent(GAAdAction.Loaded, GAAdType.Interstitial, adInfo.AdUnitIdentifier, adInfo.Placement);

        //MaxSdk.ShowMediationDebugger();
    }

    /// <summary>
    /// 广告加载失败
    /// </summary>
    private void OnInterstitialLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        _interstitialIdReloadTimes++;
        Invoke(nameof(LoadInterstitial), Mathf.Pow(2, Mathf.Min(6, _interstitialIdReloadTimes)));

        var properties = new Dictionary<string, object>
            {
                { "error_code", errorInfo.Code },
                { "error_message", errorInfo.Message },
                { "ad_loadsuccess", false },
            };
    }

    /// <summary>
    /// 插屏广告显示成功
    /// </summary>
    private void OnInterstitialDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        var properties = new Dictionary<string, object>()
            {
                { "ad_id", adInfo.AdUnitIdentifier },
                { "ad_positon", adInfo.Placement },
                { "ad_type", adInfo.AdFormat },
                { "ad_income", adInfo.Revenue },
                { "ad_id_date", $"{DateTime.UtcNow}+{adInfo.AdUnitIdentifier}" },
                { "ad_network", adInfo.NetworkName },
            };
        ShareIt.Instance.TrackingManager.OnAdEvent(GAAdAction.Show, GAAdType.Interstitial, adInfo.AdUnitIdentifier, adInfo.Placement);
    }

    /// <summary>
    /// 插屏广告显示失败回调
    /// </summary>
    private void OnInterstitialAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
    {
        Log.Debug($"插屏广告显示失败adUnitId:{adUnitId},errorInfo:{errorInfo},adInfo{adInfo}");
        LoadInterstitial();
        ShareIt.Instance.TrackingManager.OnAdEvent(GAAdAction.FailedShow, GAAdType.Interstitial, "", errorInfo.Message);
    }

    /// <summary>
    /// 插屏广告点击事件
    /// </summary>
    private void OnInterstitialClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        var properties = new Dictionary<string, object>()
            {
                { "ad_id", adInfo.AdUnitIdentifier },
                { "ad_positon", adInfo.Placement },
                { "ad_type", adInfo.AdFormat },
                { "ad_income", adInfo.Revenue },
                { "ad_id_date", $"{DateTime.UtcNow}+{adInfo.AdUnitIdentifier}" },
            };
        ShareIt.Instance.TrackingManager.OnAdEvent(GAAdAction.Clicked, GAAdType.Interstitial, adInfo.AdUnitIdentifier, adInfo.Placement);
    }

    /// <summary>
    /// 插屏广告关闭
    /// </summary>
    private void OnInterstitialHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        LoadInterstitial();
    }

    #endregion

    #region 激励视频

    // 看视频广告成功
    private Action _rewardedAdsSuccess;

    // 看视频广告失败
    private Action _rewardedAdsFailed;

    private bool _isRewarded;

    private void ClearRewardedAction()
    {
        _isRewarded = false;
        _rewardedAdsSuccess = null;
        _rewardedAdsFailed = null;
    }

    private void InitializeRewardedAds()
    {
        // Attach callback
        MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += OnRewardedAdLoadedEvent;
        MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnRewardedAdLoadFailedEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnRewardedAdDisplayedEvent;
        MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnRewardedAdClickedEvent;
        MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnRewardedAdRevenuePaidEvent;
        MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnRewardedAdHiddenEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnRewardedAdFailedToDisplayEvent;
        MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardedAdReceivedRewardEvent;

        // Load the first rewarded ad
        LoadRewardedAd();
    }

    private void LoadRewardedAd()
    {
        MaxSdk.LoadRewardedAd(_rewardedId);
    }

    private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad is ready for you to show. MaxSdk.IsRewardedAdReady(adUnitId) now returns 'true'.

        // Reset retry attempt
        _interstitialIdReloadTimes = 0;
        ShareIt.Instance.TrackingManager.OnAdEvent(GAAdAction.Loaded, GAAdType.RewardedVideo, adInfo.AdUnitIdentifier, adInfo.Placement);
    }

    private void OnRewardedAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        // Rewarded ad failed to load 
        // AppLovin recommends that you retry with exponentially higher delays, up to a maximum delay (in this case 64 seconds).

        _interstitialIdReloadTimes++;
        double retryDelay = Mathf.Pow(2, Mathf.Min(6, _interstitialIdReloadTimes));

        Invoke("LoadRewardedAd", (float)retryDelay);

        Log.Debug("----------------->>>>OnRewardedAdLoadFailedEvent");
    }

    private void OnRewardedAdDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        Log.Debug("----------------->>>>OnRewardedAdDisplayedEvent");
        var properties = new Dictionary<string, object>()
            {
                { "ad_id", adInfo.AdUnitIdentifier },
                { "ad_positon", adInfo.Placement },
                { "ad_type", adInfo.AdFormat },
                { "ad_income", adInfo.Revenue },
                { "ad_id_date", $"{DateTime.UtcNow}+{adInfo.AdUnitIdentifier}" },
            };
        ShareIt.Instance.TrackingManager.OnAdEvent(GAAdAction.Show, GAAdType.RewardedVideo, adInfo.AdUnitIdentifier, adInfo.Placement);
    }

    private void OnRewardedAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad failed to display. AppLovin recommends that you load the next ad.
        LoadRewardedAd();

        Log.Debug("----------------->>>>OnRewardedAdFailedToDisplayEvent   " + errorInfo.ToString());

        _rewardedAdsFailed?.Invoke();
        ClearRewardedAction();
        ShareIt.Instance.TrackingManager.OnAdEvent(GAAdAction.FailedShow, GAAdType.RewardedVideo, adInfo.AdUnitIdentifier, adInfo.Placement);
    }

    private void OnRewardedAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        Log.Debug("----------------->>>>OnRewardedAdClickedEvent");
        var properties = new Dictionary<string, object>()
            {
                { "ad_id", adInfo.AdUnitIdentifier },
                { "ad_positon", adInfo.Placement },
                { "ad_type", adInfo.AdFormat },
                { "ad_income", adInfo.Revenue },
                { "ad_id_date", $"{DateTime.UtcNow}+{adInfo.AdUnitIdentifier}" },
            };
        ShareIt.Instance.TrackingManager.OnAdEvent(GAAdAction.Clicked, GAAdType.RewardedVideo, adInfo.AdUnitIdentifier, adInfo.Placement);
    }

    private void OnRewardedAdHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad is hidden. Pre-load the next ad
        LoadRewardedAd();

        Log.Debug("----------------->>>>OnRewardedAdHiddenEvent");

        if (_isRewarded)
        {
            _rewardedAdsSuccess?.Invoke();
        }
        else
        {
            _rewardedAdsFailed?.Invoke();
        }

        ClearRewardedAction();
    }

    private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdk.Reward reward, MaxSdkBase.AdInfo adInfo)
    {
        // The rewarded ad displayed and the user should receive the reward.

        Log.Debug("----------------->>>>OnRewardedAdReceivedRewardEvent   " + reward.ToString());

        _isRewarded = true;
        ShareIt.Instance.TrackingManager.OnAdEvent(GAAdAction.RewardReceived, GAAdType.RewardedVideo, adInfo.AdUnitIdentifier, adInfo.Placement);
    }

    private void OnRewardedAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Ad revenue paid. Use this callback to track user revenue.
        Log.Debug("----------------->>>>OnRewardedAdRevenuePaidEvent");
    }

    #endregion
}
