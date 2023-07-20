using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace Game
{
    public static class GameHelper
    {
        /// <summary>
        /// 是否无付费模式
        /// </summary>
#if UNITY_IOS
        public const bool NoPurchase = true;
#else
        public const bool NoPurchase = false;
#endif

        //刘海屏高度
        public const int NotchHeigth = 100;
        
        public static readonly byte[] Codes = { 13, 240, 153, 22 };
        public const int TextureWidth = 850;
        public const int TextureHeight = 1350;

        public static void LoadPicture(string path, Action<Sprite> callBack)
        {
            if (!string.IsNullOrEmpty(path))
            {
#if UNITY_EDITOR
                path = GameFramework.Utility.Path.GetRemotePath($"{Application.dataPath}/GameMain/{path}");
                ShareIt.GF.Entry.Resource.StartCoroutine(StartLoadTexture(path, callBack));
#else
                path = GameFramework.Utility.Path.GetRemotePath($"{Application.streamingAssetsPath}/{path.Replace(".jpg", ".bytes")}");
                ShareIt.GF.Entry.Resource.StartCoroutine(StartLoadBytesConvertToTexture(path, callBack));
#endif
            }
        }

        private static IEnumerator StartLoadTexture(string path, Action<Sprite> callBack)
        {
            var webRequest = UnityWebRequestTexture.GetTexture(path);
            yield return webRequest.SendWebRequest();
            if (!string.IsNullOrEmpty(webRequest.error))
            {
                Debug.LogError($"LoadSpriteFromStreamingAssets Error:{webRequest.error}.  path:{path}");
                callBack?.Invoke(null);
            }
            else if (webRequest.isDone)
            {
                if (webRequest.downloadHandler is DownloadHandlerTexture downloadHandlerTexture)
                {
                    Texture2D t = downloadHandlerTexture.texture;
                    Sprite sprite = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));
                    callBack?.Invoke(sprite);
                }
            }
        }
        
        private static IEnumerator StartLoadBytesConvertToTexture(string path, Action<Sprite> callBack)
        {
            var webRequest = UnityWebRequest.Get(path);
            yield return webRequest.SendWebRequest();
            if (!string.IsNullOrEmpty(webRequest.error))
            {
                Debug.LogError($"LoadSpriteFromStreamingAssets Error:{webRequest.error}.  path:{path}");
                callBack?.Invoke(null);
            }
            else if (webRequest.isDone)
            {
                byte[] bytes = webRequest.downloadHandler.data;
                GameFramework.Utility.Encryption.GetSelfXorBytes(bytes, Codes);
                Texture2D texture = new Texture2D(TextureWidth, TextureHeight, TextureFormat.ASTC_4x4, false);
                texture.LoadImage(bytes);
                Sprite sprite = Sprite.Create(texture, new Rect(0, 0, TextureWidth, TextureHeight), new Vector2(0.5f, 0.5f));
                callBack?.Invoke(sprite);
            }
        }


        /// <summary>
        /// 刘海屏适配位置
        /// </summary>
        /// <param name="trans"></param>
        public static void NotchAdapterPos(params Transform[] trans)
        {
            if (!GameUtility.HasNotch()) return;
            
            if (trans is { Length: > 0 })
            {
                for (int i = 0; i < trans.Length; i++)
                {
                    Vector3 localPos = trans[i].localPosition;
                    trans[i].localPosition = new Vector3(localPos.x, localPos.y - NotchHeigth, localPos.z);
                }
            }
        }
        
        /// <summary>
        /// 刘海屏适配高度
        /// </summary>
        /// <param name="trans"></param>
        public static void NotchAdapterHeight(params RectTransform[] trans)
        {
            if (!GameUtility.HasNotch()) return;
            
            if (trans is { Length: > 0 })
            {
                for (int i = 0; i < trans.Length; i++)
                {
                    Vector2 size = trans[i].sizeDelta;
                    trans[i].sizeDelta = new Vector2(size.x, size.y + NotchHeigth);
                }
            }
        }
        
        /// <summary>
        /// 刘海屏适配偏移
        /// </summary>
        /// <param name="trans"></param>
        public static void NotchAdapterOffset(params RectTransform[] trans)
        {
            if (!GameUtility.HasNotch()) return;
            
            if (trans is { Length: > 0 })
            {
                for (int i = 0; i < trans.Length; i++)
                {
                    Vector2 size = trans[i].offsetMax;
                    trans[i].offsetMax = new Vector2(size.x, size.y - NotchHeigth);
                }
            }
        }
    }
}