using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEditor.SceneManagement;
using UnityEngine;

public class ClearStandardShader : AssetPostprocessor
{
    // [MenuItem("Tools/RefreshAlwaysIncludeShaders")]
    // public static void RefreshAlwaysIncludeShaders()
    // {
    //     SerializedObject graphicsSettings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]);
    //     SerializedProperty it = graphicsSettings.GetIterator();
    //     SerializedProperty dataPoint;
    //     while (it.NextVisible(true))
    //     {
    //         if (it.name == "m_AlwaysIncludedShaders")
    //         {
    //             int count = it.arraySize;
    //             foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
    //             {
    //                 if (scene.enabled)
    //                 {
    //                     string name = scene.path;
    //                     EditorSceneManager.OpenScene(name);
    //                     foreach (MeshRenderer mr in Resources.FindObjectsOfTypeAll(typeof(MeshRenderer)))
    //                     {
    //                         Material[] mats = mr.sharedMaterials;
    //                         if (mats != null && mats.Length > 0)
    //                         {
    //                             foreach (Material m in mats)
    //                             {
    //                                 if (m != null)
    //                                 {
    //                                     Shader s = m.shader;
    //                                     if (s != null)
    //                                     {
    //                                         if (s.name == "Standard")
    //                                         {
    //                                             Debug.LogWarning("Standard shader will not be included!!! sceneName:" + scene.path + "   obj name:" +
    //                                                       mr.gameObject.name + "    mat:" + m.name);
    //                                             continue;
    //                                         }
    //                                         bool find = false;
    //                                         for (int i = 0; i < it.arraySize; i++)
    //                                         {
    //                                             if (s == it.GetArrayElementAtIndex(i).objectReferenceValue)
    //                                             {
    //                                                 find = true;
    //                                                 break;
    //                                             }
    //                                         }
    //
    //                                         if (!find)
    //                                         {
    //                                             Debug.Log("Add:" + s.name);
    //                                             it.InsertArrayElementAtIndex(count);
    //                                             dataPoint = it.GetArrayElementAtIndex(count);
    //                                             dataPoint.objectReferenceValue = s;
    //                                             graphicsSettings.ApplyModifiedProperties();
    //
    //                                             count++;
    //                                         }
    //                                     }
    //                                 }
    //                             }
    //                         }
    //                     }
    //                 }
    //             }
    //         }
    //     }
    //     
    //     Debug.Log("Refresh Finished!");
    // }
    
    [InitializeOnLoadMethod]
    private static void Init()
    {
        EditorApplication.hierarchyChanged += ChangeDefaultMaterial;
    }
 
    private static void ChangeDefaultMaterial()
    {
        if (Selection.activeGameObject != null)
        {
            Renderer[] renders = Selection.activeGameObject.GetComponentsInChildren<Renderer>(true);
            if (null != renders)
            {
                Material targetMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/GameMain/Materials/Default_Material.mat");
                if (targetMat != null)
                {
                    foreach (Renderer render in renders)
                    {
                        //Debug.Log("change-------->>>"+render.gameObject.name);
                        if (render.sharedMaterials != null)
                        {
                            for (int i = 0; i < render.sharedMaterials.Length; i++)
                            {
                                if (render.sharedMaterials[i] != null && render.sharedMaterials[i].name == "Default-Material")
                                {
                                    render.sharedMaterials = new Material[render.sharedMaterials.Length];
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// 清除模型外部导入材质球
    /// </summary>
    /// <param name="model"></param>
    public void OnPostprocessModel(GameObject model)
    {
        var modelImporter = assetImporter as ModelImporter;
        if (modelImporter == null)
        {
            return;
        }
    
        modelImporter.materialImportMode = ModelImporterMaterialImportMode.None;
    
        Renderer[] renders = model.GetComponentsInChildren<Renderer>(true);
        if (null != renders)
        {
            foreach (Renderer render in renders)
            {
                render.sharedMaterials = new Material[render.sharedMaterials.Length];
                //render.sharedMaterials = new Material[0];
            }
        }
    }
}