using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using GameFramework;
using ShareIt.Base;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityGameFramework.Runtime;

namespace Singleton
{
    /*
        // 实例化
        var saveMgr = SaveMgr<DRMusic>.Instance;
        // 获取存档
        var save = saveMgr.Get();
        // 保存存档
        saveMgr.Set(new DRMusic());
     */
    /// <summary>
    /// 存档管理
    /// </summary>
    public class SaveMgr<T> : ShareIt.Base.Singleton<SaveMgr<T>> where T : class, new()
    {
        #region 对外提供的接口

        public T Get()
        {
            return _save;
        }

        public void Set(T save)
        {
            _save = save;
            SaveDataImmediately();
        }

        #endregion

        #region 自身功能的实现

        // 存档文件
        private const string LocalFileName = "GameData.dat";

        // 文件路径
        private string _localDataPath;

        // 存档数据
        [ShowInInspector] private T _save;

        // 存档路径
        private string _mLocalDataPath;

        // 初始化
        protected override void Init()
        {
            _localDataPath = GameFramework.Utility.Path.GetRegularPath(Path.Combine(Application.persistentDataPath, LocalFileName));
            LoadData();
        }

        /// <summary>
        /// 读取本地存储
        /// </summary>
        private void LoadData()
        {
            try
            {
                if (File.Exists(_localDataPath))
                {
                    using var fileStream = new FileStream(_localDataPath, FileMode.Open, FileAccess.Read);
                    var formatter = new BinaryFormatter();
                    _save = (T)formatter.Deserialize(fileStream);
                }
                else
                {
                    _save = new T();
                }
            }
            catch (Exception exception)
            {
                Log.Warning("Load GameData failure with exception '{0}'.", exception);
            }
            finally
            {
                if (_save == null)
                {
                    _save = new T();
                    Debug.LogError("存档反序列化失败(可能是新版本改动存档的结构了),所以重新生成存档");
                }
            }
        }

        /// <summary>
        /// 立即保存本地存储
        /// </summary>
        private void SaveDataImmediately()
        {
            try
            {
                using var fileStream = new FileStream(_localDataPath, FileMode.Create, FileAccess.Write);
                var formatter = new BinaryFormatter();
                formatter.Serialize(fileStream, _save);
            }
            catch (Exception exception)
            {
                Log.Warning("Save GameData failure with exception '{0}'.", exception);
            }
        }

        #endregion
    }
}