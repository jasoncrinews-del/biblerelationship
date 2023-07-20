using System;
using System.Collections.Generic;
using GameAnalyticsSDK;
using UnityEngine;
using UnityGameFramework.Runtime;

// ReSharper disable CheckNamespace

// 对外公开的各种接口
namespace ShareIt.IShareIt
{
    /// <summary>
    /// 对象池必须实现的接口
    /// </summary>
    public interface IPoolManager
    {
        /// <summary>
        /// 清除所有对象
        /// </summary>
        public void ClearAll();

        /// <summary>
        /// 获取一个实例
        /// </summary>
        /// <param name="key">路径 示例："Assets/GameMain/Entities/solider.prefab"</param>
        /// <param name="callBack">异步加载完毕回调事件</param>
        public void Pop(string key, Action<GameObject> callBack, bool recycle = true);

        /// <summary>
        /// 回收
        /// </summary>
        void Push(GameObject go);

        /// <summary>
        /// 获取一个对象
        /// </summary>
        /// <param name="path"></param>
        /// <param name="callBack"></param>
        public void PopObject(string path, Action<UnityEngine.Object> callBack);

        /// <summary>
        /// 归还一个对象
        /// </summary>
        /// <param name="go"></param>
        public void PushObject(UnityEngine.Object go);

        /// <summary>
        /// 变更节点的父级
        /// </summary>
        /// <param name="son"></param>
        void ChangParent(Transform son);
    }

    /// <summary>
    /// SDK的统计分析功能
    /// </summary>
    public interface ITracking
    {
        /// <summary>
        /// 跟踪事件
        /// </summary>
        /// <param name="name">事件名</param>
        /// <param name="kv">参数</param>
        public void TrackEvent(string name, Dictionary<object, object> kv = null);

        /// <summary>
        /// GA 广告事件
        /// </summary>
        public void OnAdEvent(GAAdAction action, GAAdType type, string adSdkName, string adPlacement, Dictionary<string, object> others = null);

        /// <summary>
        /// GA 进度
        /// </summary>
        public void TrackProgress(string name, GAProgressionStatus s, string p1 = null, string p2 = null, Dictionary<string, object> others = null);
    }

    /// <summary>
    /// 子模块：广告
    /// </summary>
    public interface IAd
    {
        /// <summary>
        /// 显示插屏
        /// </summary>
        /// <param name="placement">功能点名称</param>
        public void ShowInterstitial(string placement);

        /// <summary>
        /// 显示奖励视频
        /// </summary>
        /// <param name="placement">功能点名称</param>
        /// <param name="success"></param>
        /// <param name="failed"></param>
        public void ShowRewardedAd(string placement, Action success = null, Action failed = null);

        /// <summary>
        /// 显示Banner广告
        /// </summary>
        public void ShowBanner();

        /// <summary>
        /// 隐藏Banner广告
        /// </summary>
        public void HideBanner();
    }

    /// <summary>
    /// 子模块：支付
    /// </summary>
    public interface IPay
    {
        /// <summary>
        /// 初始化商品
        /// </summary>
        /// <param name="key"></param>
        public void Init(IEnumerable<string> key);

        /// <summary>
        /// 购买
        /// </summary>
        /// <param name="key"></param>
        /// <param name="complete"></param>
        public void Buy(string key, Action<bool> complete);

        /// <summary>
        /// 购买
        /// </summary>
        /// <param name="goodsId">咱们自己定的商品ID</param>
        /// <param name="moneyType">例如 USD这种缩写</param>
        /// <param name="payAmount">分</param>
        /// <param name="payReason">支付原因</param>
        /// <param name="key">google那边的key</param>
        /// <param name="complete"></param>
        public void Buy(string goodsId, string moneyType, int payAmount, string payReason, string key, Action<bool> complete);
    }

    /// <summary>
    /// UI界面管理
    /// </summary>
    public interface IUIManager
    {
        /// <summary>
        /// 打开界面。
        /// </summary>
        /// <param name="uiFormAssetName">界面资源名称。 示例: Assets/GameMain/UIForms/DialogForm.prefab </param>
        /// <param name="uiGroupName">界面组名称。</param>
        /// <param name="pauseCoveredUIForm">是否暂停被覆盖的界面。</param>
        /// <param name="allowMulti">是否允许多实例</param>
        /// <param name="userData">用户自定义数据。</param>
        /// <param name="opened">界面打开后回调</param>
        public void OpenUI(string uiFormAssetName, string uiGroupName, bool pauseCoveredUIForm, bool allowMulti = false,
            object userData = null, Action<UIForm> opened = null);

        /// <summary>
        /// 关闭UI
        /// </summary>
        public void CloseUI(UIFormLogic uiInstance);
    }
}