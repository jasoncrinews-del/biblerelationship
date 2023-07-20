using UnityEditor;
using UnityEngine;
using StarForce.Editor.ResourceTools;
using UnityGameFramework.Editor;
using UnityGameFramework.Editor.ResourceTools;
using System;
using System.Collections.Generic;
using System.IO;
using Game;
using Object = UnityEngine.Object;

namespace EditorTool
{
    public class BuildTool : EditorWindow
    {
        private static BuildTarget platform = BuildTarget.Android;//平台
        private static bool isTestModel;//是否测试模式
        private static string version = string.Empty;//版本号
        private static int versionCode = 1;//code值
        //private static bool buildAPK = true;//.apk包
        private static bool buildAAB;//.aab包

        [MenuItem("Build/Build", false, 0)]
        static void BuildAPK()
        {
            version = PlayerSettings.bundleVersion;
            CreateVersionCode();
            GetWindow(typeof(BuildTool), true, "Build");
        }
        
        private void OnGUI()
        {
            platform = (BuildTarget)EditorGUILayout.EnumPopup(platform);
            isTestModel = EditorGUILayout.Toggle("Test Model", isTestModel);
            //buildAPK = EditorGUILayout.Toggle("Build APK", buildAPK);
            buildAAB = EditorGUILayout.Toggle("Build App Bundle", buildAAB);
            
            version = EditorGUILayout.TextField("Version：", version);
            CreateVersionCode();
            
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Bundle Version Code:", GUILayout.Width(140));
            GUILayout.Label(versionCode.ToString(), GUILayout.Width(120));
            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("Build"))
            {
                StartBuild();

                Close();
            }
        }

        static void StartBuild()
        {
            try
            {
                if (isTestModel)
                {
                    LogScriptingDefineSymbols.EnableAllLogs();
                }
                else
                {
                    LogScriptingDefineSymbols.DisableAllLogs();
                }
                
                GenerateDataTable.Generate();
                ResourceRuleEditor resourceRule = ResourceRuleEditor.Instance();
                resourceRule.RefreshResourceCollection();
                resourceRule.Close();
                BuildSettings.DefaultScenes();
                ResourceBuilder resourceBuilder = ResourceBuilder.Instance();
                resourceBuilder.BuildResources();
                resourceBuilder.Close();
                CopyJpgTextureToStreamingAssets();

                PlayerSettings.bundleVersion = version;

                BuildPlayerOptions options = new BuildPlayerOptions
                {
                    target = platform
                };
                
                if (platform == BuildTarget.Android)
                {
                    PlayerSettings.Android.bundleVersionCode = versionCode;

                    PlayerSettings.Android.keystoreName = "./Publish/shareit.keystore";
                    PlayerSettings.Android.keystorePass = "Bakkhos";
                    PlayerSettings.Android.keyaliasName = "shareit";
                    PlayerSettings.Android.keyaliasPass = "Bakkhos";

                    EditorUserBuildSettings.buildAppBundle = buildAAB;

                    
                    if (buildAAB)
                    {
                        options.locationPathName =
                            $"../APK/{PlayerSettings.productName.Replace(":", "_")}_{version}_{(isTestModel ? "Debug" : "Release")}.aab";
                    }
                    else
                    {
                        options.locationPathName =
                            $"../APK/{PlayerSettings.productName.Replace(":", "_")}_{version}_{(isTestModel ? "Debug" : "Release")}.apk";
                    }
                }
                else if(platform == BuildTarget.iOS)
                {
                    options.locationPathName = $"../XCode/{PlayerSettings.productName.Replace(":", "_")}";
                }
                else
                {
                    Debug.LogError($"platform error:{Enum.GetName(typeof(BuildTarget), platform)}");
                    return;
                }

                BuildPipeline.BuildPlayer(options);
                
                BuildSettings.AllScenes();
                
                Debug.Log("Build Finish");
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        /// <summary>
        /// 生成versionCode
        /// </summary>
        private static void CreateVersionCode()
        {
            int startVersionCode = 1;
            int startDotPos = version.IndexOf(".");
            if (startDotPos <= 0)
            {
                return;
            }

            if (int.TryParse(version.Substring(0, startDotPos), out startVersionCode))
            {
                versionCode = startVersionCode * 1000000;
            }

            int lastDotPos = version.LastIndexOf('.');
            if (lastDotPos <= startDotPos)
            {
                return;
            }

            string midVersionCodeStr = version.Substring(startDotPos + 1, lastDotPos - startDotPos - 1);
            int midVersionCode = 0;
            if (int.TryParse(midVersionCodeStr, out midVersionCode))
            {
                midVersionCode *= (int)Mathf.Pow(10, 6 - midVersionCode.ToString().Length);
                versionCode += midVersionCode;
            }

            string endVersionCodeStr = version.Substring(lastDotPos + 1);
            int endVersionCode = 1;
            if (int.TryParse(endVersionCodeStr, out endVersionCode))
            {
                versionCode += endVersionCode;
            }
        }

        private static string jpgTextureDir = $"{Application.dataPath}/GameMain/Pictures";
        private static void CopyJpgTextureToStreamingAssets()
        {
            if (!Directory.Exists(jpgTextureDir))
            {
                Debug.LogError($"{jpgTextureDir} not exist!");
                return;
            }

            string[] files = Directory.GetFiles(jpgTextureDir, "*.jpg", SearchOption.AllDirectories);
            int length = files.Length;
            for (int i = 0; i < length; i++)
            {
                EditorUtility.DisplayProgressBar("CopyJpgTextureToStreamingAssets...", $"{i}/{length}",
                    (float)i / length);
                string copyPath = $"{Application.streamingAssetsPath}/Pictures/{files[i].Replace(jpgTextureDir, "").Replace(".jpg", ".bytes")}";
                FileInfo fileinfo = new FileInfo(copyPath);
                if (!Directory.Exists(fileinfo.DirectoryName))
                {
                    Directory.CreateDirectory(fileinfo.DirectoryName);
                }

                byte[] bytes = File.ReadAllBytes(files[i]);
                GameFramework.Utility.Encryption.GetSelfXorBytes(bytes, GameHelper.Codes);
                File.WriteAllBytes(copyPath, bytes);
            }
            EditorUtility.ClearProgressBar();
        }

        [MenuItem("Tools/CheckJpgSize")]
        private static void CheckJpgSize()
        {
            Object[] arr = Selection.GetFiltered(typeof(Texture2D), SelectionMode.DeepAssets);
            if (arr is not { Length: > 0 }) return;
            foreach (var obj in arr)
            {
                Texture2D tex = obj as Texture2D;
                if (tex == null) continue;
                if (tex.width == GameHelper.TextureWidth && tex.height == GameHelper.TextureHeight) continue;
                string path = AssetDatabase.GetAssetPath(tex);
                Debug.LogError($"jpg:{path}");
            }

            Debug.Log($"CheckJpgSize Finish:{arr.Length}");
        }
    }
}