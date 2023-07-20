using System;
using System.Collections;
using GameFramework.Event;
using CasualFramework;
using ShareIt.GF;
using UnityEngine;
using UnityGameFramework.Runtime;
using UnityEngine.Rendering.Universal;

public class SceneManager : MonoBehaviour
{
    public static SceneManager Instance { get; private set; }

    private Action OnSceneLoaded;
    private Action OnSceneUnloaded;

    void Start()
    {
        Instance = this;

        Entry.Event.Subscribe(LoadSceneSuccessEventArgs.EventId, OnLoadSceneSuccess);
        Entry.Event.Subscribe(LoadSceneFailureEventArgs.EventId, OnLoadSceneFailure);
        //GameEntry.Event.Subscribe(LoadSceneUpdateEventArgs.EventId, OnLoadSceneUpdate);
        Entry.Event.Subscribe(UnloadSceneSuccessEventArgs.EventId, OnUnloadSceneSuccess);
        Entry.Event.Subscribe(UnloadSceneFailureEventArgs.EventId, OnUnloadSceneFailure);
    }

    private void OnLoadSceneSuccess(object sender, GameEventArgs e)
    {
        LoadSceneSuccessEventArgs ne = (LoadSceneSuccessEventArgs)e;
        if (ne.UserData != this)
        {
            return;
        }

        //Delay a Frame Callback
        StartCoroutine(CallNextFrame());
    }

    private IEnumerator CallNextFrame()
    {
        yield return null;

        Camera uiCamera = Entry.UI.UICamera;
        if (uiCamera != null)
        {
            UniversalAdditionalCameraData uiCameraData = uiCamera.GetUniversalAdditionalCameraData();
            uiCameraData.renderType = CameraRenderType.Overlay;

            UniversalAdditionalCameraData cameraData = Entry.Scene.MainCamera.GetUniversalAdditionalCameraData();
            if (!cameraData.cameraStack.Contains(uiCamera))
                cameraData.cameraStack.Add(uiCamera);
        }

        OnSceneLoaded?.Invoke();
        OnSceneLoaded = null;
    }

    private void OnLoadSceneFailure(object sender, GameEventArgs e)
    {
        LoadSceneFailureEventArgs ne = (LoadSceneFailureEventArgs)e;
        if (ne.UserData != this)
        {
            return;
        }

        Debug.LogError("OnLoadSceneFailure name:" + ne.SceneAssetName);
    }

    //private void OnLoadSceneUpdate(object sender, GameEventArgs e) { }

    private void OnUnloadSceneSuccess(object sender, GameEventArgs e)
    {
        UnloadSceneSuccessEventArgs ne = (UnloadSceneSuccessEventArgs)e;
        if (ne.UserData != this)
        {
            return;
        }

        OnSceneUnloaded?.Invoke();
        OnSceneUnloaded = null;
    }

    private void OnUnloadSceneFailure(object sender, GameEventArgs e)
    {
        UnloadSceneFailureEventArgs ne = (UnloadSceneFailureEventArgs)e;

        Debug.LogError("OnUnloadSceneFailure name:" + ne.SceneAssetName);
    }

    /// <summary>
    /// Closes all current loaded Scenes and loads a Scene.
    /// </summary>
    public void LoadScene(string sceneName, Action callBack = null)
    {
        OnSceneLoaded = callBack;

        // 停止所有声音
        Entry.Sound.StopAllLoadingSounds();
        Entry.Sound.StopAllLoadedSounds();

        // 隐藏所有实体
        Entry.Entity.HideAllLoadingEntities();
        Entry.Entity.HideAllLoadedEntities();

        // 卸载所有场景
        string[] loadedSceneAssetNames = Entry.Scene.GetLoadedSceneAssetNames();
        for (int i = 0; i < loadedSceneAssetNames.Length; i++)
        {
            Entry.Scene.UnloadScene(loadedSceneAssetNames[i]);
        }

        // 还原游戏速度
        Entry.Base.ResetNormalGameSpeed();

        //加载下一个场景
        Entry.Scene.LoadScene(AssetUtility.GetSceneAsset(sceneName), Constant.AssetPriority.SceneAsset, this);
    }

    /// <summary>
    /// Adds the Scene to the current loaded Scenes.
    /// </summary>
    public void LoadSceneAdditive(string sceneName, Action callBack = null)
    {
        OnSceneLoaded = callBack;

        //加载下一个场景
        Entry.Scene.LoadScene(AssetUtility.GetSceneAsset(sceneName), Constant.AssetPriority.SceneAsset, this);
    }

    /// <summary>
    /// Unload Scene.
    /// </summary>
    public void UnloadScene(string sceneName, Action callBack = null)
    {
        OnSceneUnloaded = callBack;

        Entry.Scene.UnloadScene(AssetUtility.GetSceneAsset(sceneName), this);
    }
}