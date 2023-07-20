using System;
using System.Collections.Generic;
using GameAnalyticsSDK;
using ShareIt.Base;
using ShareIt.IShareIt;
using UnityEngine;

namespace ShareIt
{
    /// <summary>
    /// 统计 广告 支付
    /// </summary>
    [DefaultExecutionOrder(400)]
    internal class SDKMgr : MonoSingletonOnPrefab<SDKMgr>, ITracking, IAd, IPay
    {
        #region 变量

        /// <summary>
        /// 是否启用内购
        /// </summary>
        [SerializeField, Header("激活内购")] private bool _enableIAP = true;

        /// <summary>
        /// 是否启用广告
        /// </summary>
        [SerializeField, Header("激活广告")] private bool _enableAD = true;
        [SerializeField, Tooltip("")] private string _applovinSdkKey = "";
        [Space, SerializeField, Tooltip("")] private string _iosBannerAdUnitId = "";
        [SerializeField, Tooltip("")] private string _iosInterstitialId = "";
        [SerializeField, Tooltip("")] private string _iosRewardedId = "";
        [Space, SerializeField, Tooltip("")] private string _androidBannerAdUnitId = "";
        [SerializeField, Tooltip("")] private string _androidInterstitialId = "";
        [SerializeField, Tooltip("")] private string _androidRewardedId = "";

        /// <summary>
        /// 是否启用GA
        /// </summary>
        [SerializeField, Header("激活GA")] private bool _enableGA = true;

        /// <summary>
        /// 是否启用Adjust
        /// </summary>
        [SerializeField, Header("激活Adjust")] private bool _enableAdjust = true;
        [SerializeField, Tooltip("")] private string _adjustTooken = "";

        /// <summary>
        /// FacebookID
        /// </summary>
        [SerializeField, Header("FacebookID")] private string _FaceBookID = "";

        #endregion

        #region 生命周期

        protected override void Awake()
        {
            base.Awake();

            if (_enableAdjust)
            {
                _adjust = gameObject.GetOrAddComponent<Adjust>();
                _adjust.EnableAdjust(_adjustTooken);
            }

            if (_enableIAP)
            {
                _iap = gameObject.GetOrAddComponent<UnityIAP>();
                _iap.EnableIAP();
            }

            if (_enableGA)
            {
                _ga = gameObject.GetOrAddComponent<GA>();
                _ga.EnableGA();
            }

            if (_enableAD)
            {
#if UNITY_IOS
                _ad = gameObject.GetOrAddComponent<AD>();
                _ad.InitAds(_applovinSdkKey, _iosBannerAdUnitId, _iosInterstitialId, _iosRewardedId);
#else
                _ad = gameObject.GetOrAddComponent<AD>();
                _ad.InitAds(_applovinSdkKey, _androidBannerAdUnitId, _androidInterstitialId, _androidRewardedId);
#endif
            }
        }

        #endregion

        #region 支付

        // 
        private UnityIAP _iap;

        // 
        public void Init(IEnumerable<string> key)
        {
            _iap?.Init(key);
        }

        // 
        public void Buy(string key, Action<bool> complete)
        {
            _iap?.Buy(key, complete);
        }

        public void Buy(string goodsId, string moneyType, int payAmount, string payReason, string key, Action<bool> complete)
        {
            _iap?.Buy(goodsId, moneyType, payAmount, payReason, key, complete);
        }

        #endregion

        #region 广告

        private AD _ad;

        public void ShowInterstitial(string placement)
        {
            _ad?.ShowInterstitial(placement);
        }

        public void ShowRewardedAd(string placement, Action success = null, Action failed = null)
        {
            _ad?.ShowRewardedAd(placement, success, failed);
        }

        public void ShowBanner()
        {
            _ad?.ShowBanner();
        }

        public void HideBanner()
        {
            _ad?.HideBanner();
        }

        #endregion

        #region 埋点

        // GA
        private GA _ga;
        // Adjust
        private Adjust _adjust;

        /// <summary>
        /// 跟踪事件
        /// </summary>
        /// <param name="name"></param>
        /// <param name="kv"></param>
        public void TrackEvent(string name, Dictionary<object, object> kv = null)
        {
            if (_enableGA)
            {
                _ga.TrackEvent(name, kv);
            }

            if (_enableAdjust)
            {
                _adjust.TrackEvent(name, kv);
            }
        }

        /// <summary>
        /// GA广告事件
        /// </summary>
        public void OnAdEvent(GAAdAction action, GAAdType type, string adSdkName, string adPlacement, Dictionary<string, object> others = null)
        {
            _ga?.OnAdEvent(action, type, adSdkName, adPlacement, others);
        }

        /// <summary>
        /// GA 进度
        /// </summary>
        public void TrackProgress(string name, GAProgressionStatus s, string p1 = null, string p2 = null, Dictionary<string, object> others = null)
        {
            _ga?.TrackProgress(name, s, p1, p2, others);
        }

        #endregion
    }
}