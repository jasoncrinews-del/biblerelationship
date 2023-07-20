using System;
using DG.Tweening;
using GameFramework.DataTable;
using ShareIt.Base;
using ShareIt.GF;
using UnityEngine;
using UnityGameFramework.Runtime;

namespace CasualFramework
{
    public class UIManager : MonoSingletonDontDestroy<UIManager>
    {
        //是否低内存设备
        public static bool isLowMemoryDevice = true;

        public static void OpenUIForm(UIFormId id, object arg = null, Action<UIForm> opened = null)
        {
            //Log.Debug("打开窗口" + type);
            if (Instance == null)
            {
#if UNITY_EDITOR
                Debug.LogError("OpenWindow m_self is Null");
#endif
                return;
            }

            DRUIForm drUIForm = GetUIFormDataTable(id);
            if (drUIForm == null)
            {
                return;
            }

            var assetName = AssetUtility.GetUIFormAsset(drUIForm.AssetName);
            ShareIt.Instance.UIManager.OpenUI(assetName, drUIForm.UIGroupName, drUIForm.PauseCoveredUIForm,
                drUIForm.AllowMultiInstance, arg, opened);
        }

        public static void CloseUIForm(UIFormLogic ui)
        {
            ShareIt.Instance.UIManager.CloseUI(ui);
        }

        public static void CloseUIForm(UIFormId uiFormId)
        {
            var uiForm = Entry.UI.GetUIForm(uiFormId);
            if (uiForm == null)
            {
                return;
            }

            CloseUIForm(uiForm);
        }

        private void Awake()
        {
#if !UNITY_EDITOR
        //内存小于2500M时定义为低内存，UI做关闭销毁处理
        isLowMemoryDevice = SystemInfo.systemMemorySize < 2500;
#endif
        }

        private void Start()
        {
            DOTween.defaultTimeScaleIndependent = true;
        }

        private static DRUIForm GetUIFormDataTable(UIFormId id)
        {
            IDataTable<DRUIForm> dtUIForm = Entry.DataTable.GetDataTable<DRUIForm>();
            DRUIForm drUIForm = dtUIForm.GetDataRow((int)id);
            if (drUIForm == null)
            {
#if UNITY_EDITOR
                Debug.LogError($"Can not load UI form '{id}' from data table.");
#endif
            }

            return drUIForm;
        }
    }
}