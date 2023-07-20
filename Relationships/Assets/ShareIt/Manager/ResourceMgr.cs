using System;
using GameFramework.Resource;
using ShareIt.GF;
using UnityEngine;

// ReSharper disable CheckNamespace

namespace ShareIt
{
    public static class ResourceMgr
    {
        public static void Load(string path, Action<object> callBack)
        {
            Entry.Resource.LoadAsset(path, new LoadAssetCallbacks(
                (string assetName, object asset, float duration, object userData) =>
                {
                    if (callBack != null)
                    {
                        callBack(asset);
                    }
                },
                (string assetName, LoadResourceStatus status, string errorMessage, object userData) =>
                {
                    Debug.LogError("资源加载失败  status ：" + status + "   errorMessage : " + errorMessage + "   assetName:" +
                                   assetName);
                    if (callBack != null)
                    {
                        callBack(null);
                    }
                }));
        }

        public static void Load(string path, Type type, Action<object> callBack)
        {
            Entry.Resource.LoadAsset(path, type, new LoadAssetCallbacks(
                (string assetName, object asset, float duration, object userData) =>
                {
                    if (typeof(Sprite) == type && asset is Texture2D)
                    {
                        Texture2D t = asset as Texture2D;
                        Sprite temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));
                        callBack?.Invoke(temp);
                        return;
                    }

                    callBack?.Invoke(asset);
                },
                (string assetName, LoadResourceStatus status, string errorMessage, object userData) =>
                {
                    Debug.LogError("资源加载失败  status ：" + status + "   errorMessage : " + errorMessage + "   assetName:" +
                                   assetName);
                    if (callBack != null)
                    {
                        callBack(null);
                    }
                }));
        }

        public static void UnLoadAsset(object obj)
        {
            if (obj != null)
            {
                Entry.Resource.UnloadAsset(obj);
            }
        }
    }
}