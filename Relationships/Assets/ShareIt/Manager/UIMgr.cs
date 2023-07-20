using System;
using System.Collections.Generic;
using GameFramework.Event;
using ShareIt.Base;
using ShareIt.GF;
using ShareIt.IShareIt;
using UnityEngine;
using UnityGameFramework.Runtime;

// ReSharper disable CheckNamespace

namespace ShareIt
{
    internal class UIMgr : MonoSingletonDontDestroy<UIMgr>, IUIManager
    {
        // 界面打开后的回调
        private readonly Dictionary<string, Queue<Action<UIForm>>> _onOpened = new();

        private void Start()
        {
            try
            {
                Entry.Event.Subscribe(OpenUIFormSuccessEventArgs.EventId, OnOpenUIFormSuccess);
                Entry.Event.Subscribe(OpenUIFormFailureEventArgs.EventId, OnOpenUIFormFailure);
            }
            catch (Exception e)
            {
                Debug.LogError("无法监听界面打开关闭事件");
                throw;
            }
        }

        private void OnDestroy()
        {
            try
            {
                Entry.Event.Unsubscribe(OpenUIFormSuccessEventArgs.EventId, OnOpenUIFormSuccess);
                Entry.Event.Unsubscribe(OpenUIFormFailureEventArgs.EventId, OnOpenUIFormFailure);
            }
            catch (Exception e)
            {
                // ignored
            }
        }

        private void OnOpenUIFormSuccess(object sender, GameEventArgs e)
        {
            Log.Debug("界面打开成功");
            var ne = (OpenUIFormSuccessEventArgs)e;
            if (!_onOpened.ContainsKey(ne.UIForm.UIFormAssetName))
            {
                return;
            }

            var cb = _onOpened[ne.UIForm.UIFormAssetName].Dequeue();
            cb?.Invoke(ne.UIForm);
        }

        private void OnOpenUIFormFailure(object sender, GameEventArgs e)
        {
            throw new Exception("界面打开失败");
        }

        void IUIManager.OpenUI(string uiFormAssetName, string uiGroupName, bool pauseCoveredUIForm, bool allowMulti,
            object userData, Action<UIForm> opened)
        {
            if (!allowMulti)
            {
                var uiForm = Entry.UI.GetUIForm(uiFormAssetName);
                if (uiForm != null)
                {
                    if (!uiForm.Logic.Visible)
                    {
                        Entry.UI.RefocusUIForm(uiForm, userData);
                    }

                    opened?.Invoke(uiForm);
                    return;
                }

                if (Entry.UI.IsLoadingUIForm(uiFormAssetName))
                {
                    // 正在加载中，等会就显示了
                    return;
                }
            }

            if (!_onOpened.ContainsKey(uiFormAssetName))
            {
                _onOpened.Add(uiFormAssetName, new Queue<Action<UIForm>>());
            }

            _onOpened[uiFormAssetName].Enqueue(opened);

            Entry.UI.OpenUIForm(uiFormAssetName, uiGroupName, pauseCoveredUIForm, userData);
        }

        void IUIManager.CloseUI(UIFormLogic uiInstance)
        {
            if (uiInstance == null || uiInstance.UIForm == null)
            {
                return;
            }

            Entry.UI.CloseUIForm(uiInstance.UIForm.SerialId);
        }
    }
}