using UnityEngine;

namespace ShareIt.Base
{
    /// <summary>
    /// 切换场景不销毁的单例 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class MonoSingletonDontDestroy<T> : MonoBehaviour where T : MonoSingletonDontDestroy<T>
    {
        public static T Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }

                var obj = new GameObject
                {
                    name = typeof(T).Name
                };
                DontDestroyOnLoad(obj);
                _instance = obj.AddComponent<T>();
                _instance.Init();

                return _instance;
            }
        }

        private static T _instance;

        protected virtual void Init()
        {
            // DO NOTHING
        }
    }

    /// <summary>
    /// 放在当前场景单例(场景销毁则单例销毁)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class MonoSingletonInScene<T> : MonoBehaviour where T : MonoSingletonInScene<T>
    {
        public static T Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }

                var obj = new GameObject
                {
                    name = typeof(T).Name
                };

                _instance = obj.AddComponent<T>();
                _instance.Init();

                return _instance;
            }
        }

        private static T _instance;

        protected virtual void Init()
        {
            // DO NOTHING
        }
    }

    /// <summary>
    /// 挂在prefab上的单例
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class MonoSingletonOnPrefab<T> : MonoBehaviour where T : MonoSingletonOnPrefab<T>
    {
        public static T Instance
        {
            get
            {
                // 可能为NULL,调用者自行判断
                if (_instance == null)
                {
                    Debug.LogWarning($"过早的调用了{typeof(T).Name},可能存在BUG");
                }
                return _instance;
            }
        }

        private static T _instance;

        protected virtual void Awake()
        {
            _instance = this as T;
            _instance.name = typeof(T).Name;
        }
    }

    /// <summary>
    /// 单例
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class Singleton<T> where T : Singleton<T>, new()
    {
        /// <summary>
        /// 
        /// </summary>
        private static T _instance;

        /// <summary>
        /// 
        /// </summary>
        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new T();
                    _instance.Init();
                }

                return _instance;
            }
        }

        protected virtual void Init()
        {
        }
    }
}