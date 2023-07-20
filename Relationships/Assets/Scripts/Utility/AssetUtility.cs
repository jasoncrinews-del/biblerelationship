//------------------------------------------------------------
// Game Framework
// Copyright © 2013-2021 Jiang Yin. All rights reserved.
// Homepage: https://gameframework.cn/
// Feedback: mailto:ellan@gameframework.cn
//------------------------------------------------------------

using GameFramework;
using ShareIt.GF;
using UnityEngine;

namespace CasualFramework
{
    public static class AssetUtility
    {
        public static string GetConfigAsset(string assetName, bool fromBytes)
        {
            return GameFramework.Utility.Text.Format("Assets/GameMain/Configs/{0}.{1}", assetName, fromBytes ? "bytes" : "txt");
        }

        public static string GetDataTableAsset(string assetName, bool fromBytes)
        {
            if(fromBytes)
                return GameFramework.Utility.Text.Format("Assets/GameMain/DataTables/{0}.bytes", assetName);
            else
                return GameFramework.Utility.Text.Format("Assets/DataTables/{0}.txt", assetName);
        }

        public static string GetDictionaryAsset(string assetName, bool fromBytes)
        {
            return GameFramework.Utility.Text.Format("Assets/GameMain/Localization/{0}/Dictionaries/{1}.{2}", Entry.Localization.Language.ToString(), assetName, fromBytes ? "bytes" : "xml");
        }

        public static string GetFontAsset(string assetName)
        {
            return GameFramework.Utility.Text.Format("Assets/GameMain/Fonts/{0}.ttf", assetName);
        }

        public static string GetSceneAsset(string assetName)
        {
            return GameFramework.Utility.Text.Format("Assets/GameMain/Scenes/{0}.unity", assetName);
        }

        public static string GetMusicAsset(string assetName)
        {
            return GameFramework.Utility.Text.Format("Assets/GameMain/Music/{0}.mp3", assetName);
        }

        public static string GetSoundAsset(string assetName)
        {
            return GameFramework.Utility.Text.Format("Assets/GameMain/Sounds/{0}.mp3", assetName);
        }

        public static string GetEntityAsset(string assetName)
        {
            return GameFramework.Utility.Text.Format("Assets/GameMain/Entities/{0}.prefab", assetName);
        }

        public static string GetUIFormAsset(string assetName)
        {
            return GameFramework.Utility.Text.Format("Assets/GameMain/UIForms/{0}.prefab", assetName);
        }

        public static string GetUISoundAsset(string assetName)
        {
            return GameFramework.Utility.Text.Format("Assets/GameMain/UI/UISounds/{0}.wav", assetName);
        }
        
        public static string GetUISpriteAsset(string assetName, string suffix = ".png")
        {
            return GameFramework.Utility.Text.Format("Assets/GameMain/UISprites/{0}{1}", assetName, suffix);
        }
        
        public static string GetTextureAsset(string assetName, string suffix = ".jpg")
        {
            return GameFramework.Utility.Text.Format("Assets/GameMain/Textures/{0}{1}", assetName, suffix);
        }
        
        public static string GetPictureAsset(string assetName)
        {
            return GameFramework.Utility.Text.Format("Pictures/{0}", assetName);
        }
    }
}
