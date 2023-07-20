using System;
using System.Collections.Generic;
using TMPro.SpriteAssetUtilities;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public class ConvertTextureFormat : Editor
{
    // [MenuItem("Tool/ConvertTextureFormat/ASTC 4x4")]
    // public static void ConvertToASTC4x4()
    // {
    //     ConvertToASTC(TextureImporterFormat.ASTC_4x4);
    // }
    //
    // [MenuItem("Tool/ConvertTextureFormat/ASTC 5x5")]
    // public static void ConvertToASTC5x5()
    // {
    //     ConvertToASTC(TextureImporterFormat.ASTC_5x5);
    // }
    //
    // [MenuItem("Tool/ConvertTextureFormat/ASTC 6x6")]
    // public static void ConvertToASTC6x6()
    // {
    //     ConvertToASTC(TextureImporterFormat.ASTC_6x6);
    // }
    //
    // [MenuItem("Tool/ConvertTextureFormat/ASTC 8x8")]
    // public static void ConvertToASTC8x8()
    // {
    //     ConvertToASTC(TextureImporterFormat.ASTC_8x8);
    // }
    //
    // [MenuItem("Tool/ConvertTextureFormat/ASTC 10x10")]
    // public static void ConvertToASTC10x10()
    // {
    //     ConvertToASTC(TextureImporterFormat.ASTC_10x10);
    // }
    //
    // [MenuItem("Tool/ConvertTextureFormat/ASTC 12x12")]
    // public static void ConvertToASTC12x12()
    // {
    //     ConvertToASTC(TextureImporterFormat.ASTC_12x12);
    // }
    
    [MenuItem("Tools/ConvertTextureFormatToASTC")]
    public static void ConvertToASTC()
    {
        ConvertToASTC(TextureImporterFormat.ASTC_4x4);
    }

    private static bool IsASTCFormat(TextureFormat format)
    {
        switch (format)
        {
            case TextureFormat.ASTC_4x4:
            case TextureFormat.ASTC_5x5:
            case TextureFormat.ASTC_6x6:
            case TextureFormat.ASTC_8x8:
            case TextureFormat.ASTC_10x10:
            case TextureFormat.ASTC_12x12:
                return true;
        }

        return false;
    }

    private static void ConvertToASTC(TextureImporterFormat format)
    {
        Object[] arr = Selection.GetFiltered(typeof(Texture2D), SelectionMode.DeepAssets);

        List<Texture2D> textureList = new List<Texture2D>();
        if (arr != null && arr.Length > 0)
        {
            foreach (var obj in arr)
            {
                if (obj is Texture2D)
                {
                    textureList.Add(obj as Texture2D);
                }
            }
        }

        if (textureList.Count == 0)
        {
            EditorUtility.DisplayDialog("Tips", "Please Selected Texture2D", "OK");
            return;
        }
        //Debug.Log("Convert Count:" + textureList.Count);

        string platformName = GetPlatformName(EditorUserBuildSettings.activeBuildTarget);
        int length = textureList.Count;
        int i = 0;
        int convertCount = 0;
        foreach (var tex in textureList)
        {
            ShowProgress((float) i / (float) length, length, i);
            i++;

            string path = AssetDatabase.GetAssetPath(tex);
            TextureImporter textureImporter = AssetImporter.GetAtPath(path) as TextureImporter;
            TextureImporterPlatformSettings textureSetting = textureImporter.GetPlatformTextureSettings(platformName);

            int textureSize = Math.Max(tex.height, tex.width);
            int defaultMaxTextureSize = Math.Min(textureSize, 2048);
            int targetSize = GetValidSize(defaultMaxTextureSize);

            if (IsASTCFormat(tex.format) && textureSetting.maxTextureSize == targetSize)
            {
                if (textureSize >= 1024 && (int) tex.format == (int) TextureImporterFormat.ASTC_6x6)
                    continue;
                    
                if (textureSize >= 512 && (int) tex.format == (int) TextureImporterFormat.ASTC_5x5)
                    continue;
            }

            if (textureSize < 512)
            {
                textureSetting.format = TextureImporterFormat.ASTC_4x4;
            }
            else if(textureSize < 1024)
            {
                textureSetting.format = TextureImporterFormat.ASTC_5x5;
            }
            else
            {
                textureSetting.format = TextureImporterFormat.ASTC_6x6;
            }

            convertCount++;
            
            textureSetting.overridden = true;
            textureSetting.compressionQuality = (int) TextureCompressionQuality.Normal;
            textureSetting.maxTextureSize = targetSize;

            textureImporter.SetPlatformTextureSettings(textureSetting);
            
            AssetDatabase.SaveAssets();
            DoAssetReimport(path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.ClearProgressBar();
        Debug.Log("ConvertTextureFormat count:" + convertCount);
        Debug.Log("ConvertTextureFormat Finish!");
    }

    private static void ShowProgress(float val, int total, int cur)
    {
        EditorUtility.DisplayProgressBar("图片格式转换中...", string.Format("({0}/{1}) ", cur, total), val);
    }
    
    private static int GetValidSize(int size)
    {
        int result = 0;
        if (size <= 32)
        {
            result = 32;
        }
        else if (size <= 64)
        {
            result = 64;
        }
        else if (size <= 128)
        {
            result = 128;
        }
        else if (size <= 256)
        {
            result = 256;
        }
        else if (size <= 512)
        {
            result = 512;
        }
        else if (size <= 1024)
        {
            result = 1024;
        }
        else
        {
            result = 2048;
        }

        return result;
    }

    private static string GetPlatformName(BuildTarget target)
    {
        string platformName = "";
        switch (target)
        {
            case BuildTarget.Android:
                platformName = "Android";
                break;
            case BuildTarget.iOS:
                platformName = "iPhone";
                break;
            case BuildTarget.PS4:
                platformName = "PS4";
                break;
            case BuildTarget.XboxOne:
                platformName = "XboxOne";
                break;
            case BuildTarget.NoTarget:
                platformName = "DefaultTexturePlatform";
                break;
            default:
                platformName = "Standalone";
                break;
        }

        return platformName;
    }
    
    public static void DoAssetReimport(string path, ImportAssetOptions options)
    {
        try
        {
            AssetDatabase.StartAssetEditing();
            AssetDatabase.ImportAsset(path, options);
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
    }
}