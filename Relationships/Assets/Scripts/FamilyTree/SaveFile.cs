using System;
using Singleton;

namespace Assets.Scripts.FamilyTree
{
    /// <summary>
    /// 存档文件
    /// </summary>
    [Serializable]
    public class SaveFile
    {
        /// <summary>
        /// 当前Level(关卡)
        /// </summary>
        public int Level
        {
            get => _level;
            set
            {
                _level = UnityEngine.Mathf.Clamp(value, 1, int.MaxValue);
                SaveMgr<SaveFile>.Instance.Set(this);
            }
        }

        private int _level = 1;


        /// <summary>
        /// 当前SubLevel 此处1对应数组序号0
        /// </summary>
        public int Summary
        {
            get => _summary;
            set
            {
                _summary = UnityEngine.Mathf.Clamp(value, 1, int.MaxValue);
                SaveMgr<SaveFile>.Instance.Set(this);
            }
        }

        private int _summary = 1;

        /// <summary>
        /// 设备震动
        /// </summary>
        public bool Vibrate
        {
            get => _vibrate;
            set
            {
                _vibrate = value;
                SaveMgr<SaveFile>.Instance.Set(this);
            }
        }

        private bool _vibrate = true;

        /// <summary>
        /// 声音
        /// </summary>
        public bool Sound
        {
            get => _sound;
            set
            {
                _sound = value;
                SaveMgr<SaveFile>.Instance.Set(this);
            }
        }

        private bool _sound = true;

        /// <summary>
        /// 剩余血量
        /// </summary>
        public int Blood
        {
            get => _blood;
            set
            {
                _blood = value;
                SaveMgr<SaveFile>.Instance.Set(this);
            }
        }

        private int _blood = 0;

        /// <summary>
        /// 是否初始化
        /// </summary>
        public bool Initialized = false;
    }
}