using UnityEditor;
using UnityEngine;

public class DeletePlayerPrefs : Editor
{
#if UNITY_EDITOR
    [MenuItem("Tools/PlayerPrefs_DeleteAll", false, 10)]
    static void PlayerPrefsDeleteAll()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("DeleteAll finish!");
    }
#endif

}