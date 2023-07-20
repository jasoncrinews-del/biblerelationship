using ShareIt.IShareIt;

namespace ShareIt
{
    public static class Instance
    {
        /// <summary>
        /// 对象池
        /// </summary>
        public static IPoolManager PoolManager => PoolMgr.Instance;

        /// <summary>
        /// 埋点统计
        /// </summary>
        public static ITracking TrackingManager => SDKMgr.Instance;

        /// <summary>
        /// 广告
        /// </summary>
        public static IAd AdManager => SDKMgr.Instance;

        /// <summary>
        /// 支付
        /// </summary>
        public static IPay PayManager => SDKMgr.Instance;

        /// <summary>
        /// 界面管理
        /// </summary>
        public static IUIManager UIManager => UIMgr.Instance;
    }
}