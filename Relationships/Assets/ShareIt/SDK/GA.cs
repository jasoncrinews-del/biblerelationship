using System;
using System.Collections.Generic;
using GameAnalyticsSDK;
using UnityEngine;

namespace ShareIt
{
    /// <summary>
    /// GameAnalytics 的包装
    /// </summary>
    public class GA : MonoBehaviour
    {
        #region 关卡

        /// <summary>
        /// 关卡开始
        /// </summary>
        public void TrackLevelStart(int level, Dictionary<string, object> others = null)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start, "Progression", level.ToString(), others);
        }

        /// <summary>
        /// 关卡结束
        /// </summary>
        public void TrackLevelComplete(int level, Dictionary<string, object> others = null)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, "Progression", level.ToString(), others);
        }

        /// <summary>
        /// 关卡失败
        /// </summary>
        public void TrackLevelFail(int level, Dictionary<string, object> others = null)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Fail, "Progression", level.ToString(), others);
        }

        /// <summary>
        /// 关卡放弃
        /// </summary>
        public void TrackLevelAbandon(int level, Dictionary<string, object> others = null)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Undefined, "Progression", level.ToString(), others);
        }

        #endregion

        #region 支付

        /// <summary>
        /// 拉起支付
        /// </summary>
        public void TrackShopBuyStart(string productId, string payType /*Currency code in ISO 4217 format.*/, int payAmount, string payReason, Dictionary<string, object> others = null)
        {
            //GameAnalytics.NewBusinessEvent("Purchase_Start", payAmount, payType, productId, payReason, others);
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Start, "Purchase_Progress", productId, payAmount.ToString(), others);
        }

        /// <summary>
        /// 支付成功
        /// </summary>
        public void TrackShopBuyComplete(string productId, string orderId, string payType, int payAmount, string payReason, Dictionary<string, object> others = null)
        {
            GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, "Purchase_Progress", productId, payAmount.ToString(), others);
#if UNITY_ANDROID
            GameAnalytics.NewBusinessEventGooglePlay("USD", payAmount, payType, productId, payReason, orderId, "", others);
#elif UNITY_IOS
            GameAnalytics.NewBusinessEventIOS("USD", payAmount, payType, productId, payReason, orderId, others);
#endif

        }

        #endregion

        #region 广告

        /// <summary>
        /// 
        /// </summary>
        public void OnAdEvent(GAAdAction action, GAAdType type, string adSdkName, string adPlacement, Dictionary<string, object> others = null)
        {
            GameAnalytics.NewAdEvent(action, type, adSdkName, adPlacement, others);
        }

        #endregion

        private void Start()
        {
            GameAnalytics.Initialize();
        }

        internal void EnableGA()
        {
            // 
        }

        internal void TrackEvent(string name, Dictionary<object, object> kv)
        {
            // 
        }

        internal void TrackProgress(string name, GAProgressionStatus s, string p1, string p2, Dictionary<string, object> others)
        {
            if (p1 != null && p2 == null)
            {
                GameAnalytics.NewProgressionEvent(s, name, p1, others);
                return;
            }

            if (p1 != null && p2 != null)
            {
                GameAnalytics.NewProgressionEvent(s, name, p1, p2, others);
                return;
            }
        }
    }
}