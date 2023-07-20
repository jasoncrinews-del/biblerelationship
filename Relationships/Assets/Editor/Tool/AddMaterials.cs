using System;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using Object = UnityEngine.Object;

public class AddMaterials : EditorWindow
{
    // private static GameObject targetObject;
    // //private static Object[] arr;
    //
    // /// <summary>
    // /// 添加材质球
    // /// </summary>
    // [MenuItem("Tool/AddMaterials")]
    // static void ShowWindow()
    // {
    //     AddMaterials window = (AddMaterials) EditorWindow.GetWindow(typeof(AddMaterials), false, "AddMaterials", true);
    //     window.Show();
    // }
    //
    // private void OnGUI()
    // {
    //     EditorGUILayout.BeginVertical();
    //     EditorGUILayout.Space(20);
    //     EditorGUILayout.EndVertical();
    //     
    //     EditorGUILayout.BeginHorizontal();
    //     targetObject =
    //         EditorGUILayout.ObjectField(targetObject, typeof(GameObject), true, GUILayout.Width(200)) as GameObject;
    //     if (GUILayout.Button("Add", GUILayout.Width(100)))
    //     {
    //         if (targetObject == null)
    //             return;
    //
    //         Renderer rd = targetObject.GetComponent<Renderer>();
    //         if (rd == null)
    //             return;
    //
    //         Object[] arr = Selection.GetFiltered(typeof(Material), SelectionMode.DeepAssets);
    //         Debug.Log("----------->>len:"+arr.Length);
    //         Material[] ms = rd.sharedMaterials = new Material[arr.Length];
    //         for (int i = 0; i < arr.Length; i++)
    //         {
    //             ms[i] = arr[i] as Material;
    //         }
    //
    //         rd.sharedMaterials = ms;
    //
    //         //EditorUtility.SetDirty(targetObject);
    //         AssetDatabase.SaveAssets();
    //         AssetDatabase.Refresh();
    //
    //         EditorGUILayout.BeginVertical();
    //         EditorGUILayout.Space(20);
    //         EditorGUILayout.LabelField("添加完成！");
    //         EditorGUILayout.EndVertical();
    //         
    //         EditorUtility.ClearProgressBar();
    //     }
    //
    //     EditorGUILayout.EndHorizontal();
    // }
    //
    // private void OnDestroy()
    // {
    //     targetObject = null;
    //     //arr = null;
    // }

    [MenuItem("Tools/MaterialToGameobject")]
    public static void Create()
    {
        Object[] arr = Selection.GetFiltered(typeof(Material), SelectionMode.DeepAssets);
        
        if(arr == null || arr.Length < 1)
            return;
        
        GameObject go = new GameObject("Parent");
        for (int i = 0; i < arr.Length; i++)
        {
            GameObject tm = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tm.transform.SetParent(go.transform);
            tm.name = arr[i].name;
            MeshRenderer mr = tm.GetComponent<MeshRenderer>();
            Material[] mt = mr.sharedMaterials = new Material[1];
            mt[0] = arr[i] as Material;
            mr.sharedMaterials = mt;
        }
    }
}
