using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

public class AtlasPack : Editor
{
    public static string openPath = Application.dataPath + "/Art/Atlas/";

    public static string savePath = Application.dataPath + "/Art/AtlasPack/";

    [MenuItem("Tools/AtlasPack/Create")]
    public static void AutoPack()
    {
        if (!Directory.Exists(openPath))
        {
            Debug.LogError("不存在图片资源路径：" + openPath);
            return;
        }

        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }

        string platformName = GetPlatformName(EditorUserBuildSettings.activeBuildTarget);

        string[] dirs = Directory.GetDirectories(openPath, "*", SearchOption.AllDirectories);
        foreach (var dir in dirs)
        {
            string[] files = Directory.GetFiles(dir, "*.png", SearchOption.TopDirectoryOnly);
            List<Sprite> sprites = new List<Sprite>();
            for (int i = 0; i < files.Length; i++)
            {
                Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(FileUtil.GetProjectRelativePath(files[i]));
                if (s != null && s.texture.width < 1000 && s.texture.height < 1000)
                {
                    sprites.Add(s);
                }
            }
            //Debug.Log("dir:"+dir+"   count:"+sprites.Count);
            if(sprites.Count == 0)
                continue;

            string assetPath = FileUtil.GetProjectRelativePath(savePath) +
                               dir.Replace(openPath, "").Replace("\\", "_") + ".spriteatlas";
            string fullPath = Path.Combine(Application.dataPath.Replace("Assets", ""), assetPath);
            // if (!File.Exists(fullPath))
            // {
                SpriteAtlas spriteAtlas = new SpriteAtlas();
            
                TextureImporterPlatformSettings
                    textureSetting = spriteAtlas.GetPlatformSettings(platformName);
                textureSetting.overridden = true;
                textureSetting.maxTextureSize = 2048;
                //textureSetting.textureCompression = TextureImporterCompression.CompressedHQ;
                textureSetting.format = TextureImporterFormat.ASTC_4x4;
                textureSetting.compressionQuality = (int) TextureCompressionQuality.Normal;
                spriteAtlas.SetPlatformSettings(textureSetting);
            
                SpriteAtlasPackingSettings spriteSetting = spriteAtlas.GetPackingSettings();
                spriteSetting.blockOffset = 1;
                spriteSetting.enableRotation = false;
                spriteSetting.enableTightPacking = false;
                //spriteSetting.padding = 2;
                spriteAtlas.SetPackingSettings(spriteSetting);
            
                //Object file = AssetDatabase.LoadMainAssetAtPath(dir.Replace(Application.dataPath, "Assets/"));
                //spriteAtlas.Add(new Object[] {file});
                spriteAtlas.Add(sprites.ToArray());
                
                //Debug.Log("AtlasPack AssetPath:" + assetPath);
                AssetDatabase.CreateAsset(spriteAtlas, assetPath);
            // }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("AtlasPack Finish!");
    }

    [MenuItem("Tools/AtlasPack/Preview")]
    public static void ExportAltas()
    {
        List<SpriteAtlas> atlasList = new List<SpriteAtlas>();
        if (Selection.objects != null && Selection.objects.Length > 0)
        {
            foreach (var obj in Selection.objects)
            {
                if (obj.GetType() == typeof(SpriteAtlas))
                {
                    atlasList.Add(obj as SpriteAtlas);
                }
            }
        }

        if (atlasList.Count == 0)
        {
            EditorUtility.DisplayDialog("Tips", "Please Selected SpriteAtlas", "OK");
            return;
        }

        string dirPath = EditorUtility.OpenFolderPanel("Save Dir", "D:/", "");
        if (string.IsNullOrEmpty(dirPath))
        {
            EditorUtility.DisplayDialog("Tips", "Please Selected a folder", "OK");
            return;
        }

        foreach (var atlas in atlasList)
        {
            Export(atlas, dirPath);
        }

        //ExplorerUtil.OpenExplorerFolder(dirPath);
    }

    private static string[] Export(SpriteAtlas atlas, string dirPath)
    {
        string platformName = GetPlatformName(EditorUserBuildSettings.activeBuildTarget);

        TextureImporterPlatformSettings tips = atlas.GetPlatformSettings(platformName);
        TextureImporterPlatformSettings cachedTips = new TextureImporterPlatformSettings();
        tips.CopyTo(cachedTips);

        tips.overridden = true;
        tips.format = TextureImporterFormat.RGBA32;
        atlas.SetPlatformSettings(tips);

        List<string> texturePathList = new List<string>();

        SpriteAtlasUtility.PackAtlases(new SpriteAtlas[] {atlas}, EditorUserBuildSettings.activeBuildTarget);
        MethodInfo getPreviewTextureMI =
            typeof(SpriteAtlasExtensions).GetMethod("GetPreviewTextures", BindingFlags.Static | BindingFlags.NonPublic);
        Texture2D[] atlasTextures = (Texture2D[]) getPreviewTextureMI.Invoke(null, new object[] {atlas});
        if (atlasTextures != null && atlasTextures.Length > 0)
        {
            for (int i = 0; i < atlasTextures.Length; i++)
            {
                Texture2D packTexture = atlasTextures[i];
                byte[] rawBytes = packTexture.GetRawTextureData();

                Texture2D nTexture = new Texture2D(packTexture.width, packTexture.height, packTexture.format, false,
                    false);
                nTexture.LoadRawTextureData(rawBytes);
                nTexture.Apply();
                string textPath = string.Format("{0}/{1}_{2}.png", dirPath, atlas.name, i);
                File.WriteAllBytes(textPath, nTexture.EncodeToPNG());

                texturePathList.Add(textPath);
            }
        }

        atlas.SetPlatformSettings(cachedTips);

        return texturePathList.ToArray();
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
}
    