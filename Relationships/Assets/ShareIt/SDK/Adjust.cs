using UnityEngine;
using com.adjust.sdk;
using UnityGameFramework.Runtime;
using System.Collections.Generic;

namespace ShareIt
{
    /// <summary>
    /// 对Adjust SDK的包装
    /// </summary>
    public class Adjust : MonoBehaviour
    {
        #region 变量

        #endregion

        #region 生命周期

        #endregion

        #region 对外接口

        /// <summary>
        /// 激活Adjust
        /// </summary>
        public void EnableAdjust(string adjustTooken)
        {
            gameObject.SetActive(true);

            var adjustConfig = new AdjustConfig(adjustTooken, AdjustEnvironment.Production, true);
            adjustConfig.setLogLevel(AdjustLogLevel.Error);
            com.adjust.sdk.Adjust.start(adjustConfig);

            Log.Error($"Adjust ADID:{com.adjust.sdk.Adjust.getAdid()}");
            Log.Error($"Adjust IDFA:{com.adjust.sdk.Adjust.getIdfa()}");
            com.adjust.sdk.Adjust.getGoogleAdId(s => { Log.Error($"Adjust Google 广告 ID:{s}"); });
            Log.Error($"Adjust Amazon 广告 ID:{com.adjust.sdk.Adjust.getAmazonAdId()}");
            Log.Error($"Adjust SDK 版本编号:{com.adjust.sdk.Adjust.getSdkVersion()}");
        }

        /// <summary>
        /// 跟踪事件
        /// </summary>
        public void TrackEvent(string name, Dictionary<object, object> kv)
        {
            if (!com.adjust.sdk.Adjust.isEnabled())
            {
                Log.Debug("Adjust SDK 未启用");
                return;
            }

            var adjustEvent = new AdjustEvent(name);

            if (kv != null)
            {
                foreach (var it in kv)
                {
                    adjustEvent.addPartnerParameter(it.Key.ToString(), it.Value.ToString());
                }
            }
            com.adjust.sdk.Adjust.trackEvent(adjustEvent);
        }

        #endregion

        #region 自身功能

        #endregion
    }
}