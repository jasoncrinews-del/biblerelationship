using System;
using System.Collections.Generic;
using System.Reflection;
using ShareIt.Base;
using ShareIt.IShareIt;
using Sirenix.OdinInspector;
using UnityEngine;
using Object = UnityEngine.Object;

// ReSharper disable CheckNamespace

namespace ShareIt
{
    /// <summary>
    /// 对象池的一个实现
    /// </summary>
    internal class PoolMgr : MonoSingletonDontDestroy<PoolMgr>, IPoolManager
    {
        // 
        [ShowInInspector] [ReadOnly] private Transform _showNode;

        // 
        [ShowInInspector] [ReadOnly] private Transform _hideNode;

        // 
        [ShowInInspector] [ReadOnly] private readonly Dictionary<string, Queue<GameObject>> _poolGameObject = new();

        // 
        [ShowInInspector] [ReadOnly] private readonly Dictionary<int, Queue<Object>> _poolObj = new();


        #region 对GameObject的操作

        void IPoolManager.ChangParent(Transform son)
        {
            son.transform.SetParent(_showNode, true);
        }

        void IPoolManager.Pop(string key, Action<GameObject> callBack, bool recycle)
        {
            if (!_poolGameObject.ContainsKey(key))
            {
                _poolGameObject.Add(key, new Queue<GameObject>());
            }

            if (_poolGameObject[key].Count > 0) // 复用旧的
            {
                var go = _poolGameObject[key].Dequeue();
                go.transform.SetParent(_showNode, false);
                go.SetActive(true);

                // 借出前执行 private OnLend(借出) 方法
                foreach (var mono in go.GetComponents<MonoBehaviour>())
                {
                    var t = mono.GetType();
                    var info = t.GetMethod("OnLend", BindingFlags.NonPublic | BindingFlags.Instance);
                    info?.Invoke(mono, null);
                }

                // 为它添加回收标记
                if(recycle)
                {
                    var sc = go.GetOrAddComponent<ReUse>();
                    if (sc != null)
                    {
                        sc.recycleKey = key;
                    }
                }

                callBack?.Invoke(go);

                // 如果有拖尾，则重启
                foreach (var sc2 in go.GetComponentsInChildren<TrailRenderer>())
                {
                    sc2.Clear();
                }

                return;
            }

            ResourceMgr.Load(key, obj =>
            {
                if (obj is GameObject o)
                {
                    var go = Instantiate(o, _showNode, false);
                    go.SetActive(true);

                    // 借出前执行 private OnPop(借出) 方法
                    foreach (var mono in go.GetComponents<MonoBehaviour>())
                    {
                        var t = mono.GetType();
                        var info = t.GetMethod("OnPop", BindingFlags.NonPublic | BindingFlags.Instance);
                        info?.Invoke(mono, null);
                    }

                    // 为它添加回收标记
                    if (recycle)
                    {
                        var sc = go.GetOrAddComponent<ReUse>();
                        if (sc != null)
                        {
                            sc.recycleKey = key;
                        }
                    }

                    callBack?.Invoke(go);

                    // 如果有拖尾，则启用
                    foreach (var sc2 in go.GetComponentsInChildren<TrailRenderer>())
                    {
                        sc2.Clear();
                    }
                }
            });
        }

        void IPoolManager.Push(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            // 不允许重复使用的脚本
            {
                foreach (var d in go.GetComponentsInChildren<IDontReUseThisComponent>())
                {
                    // ReSharper disable once SuspiciousTypeConversion.Global
                    var it = d as MonoBehaviour;
                    if (it != null)
                    {
                        it.enabled = false;
                        Destroy(it);
                    }
                }
            }

            // 附带RecycleRecord脚本的对象会被拆解下来分别回收
            {
                var nodes = new Dictionary<string, Queue<GameObject>>();
                foreach (var sc in go.GetComponentsInChildren<ReUse>())
                {
                    if (!nodes.ContainsKey(sc.recycleKey))
                    {
                        nodes.Add(sc.recycleKey, new Queue<GameObject>());
                    }

                    nodes[sc.recycleKey].Enqueue(sc.gameObject);
                }

                foreach (var node in nodes)
                {
                    if (!_poolGameObject.ContainsKey(node.Key))
                    {
                        _poolGameObject.Add(node.Key, new Queue<GameObject>());
                    }

                    while (node.Value.Count > 0)
                    {
                        var obj = node.Value.Dequeue();

                        // 归还前执行 private OnPush(归还) 方法
                        foreach (var mono in obj.GetComponents<MonoBehaviour>())
                        {
                            var t = mono.GetType();
                            var info = t.GetMethod("OnPush", BindingFlags.NonPublic | BindingFlags.Instance);
                            info?.Invoke(mono, null);
                        }

                        // 加入回收池
                        obj.SetActive(false);
                        obj.transform.SetParent(_hideNode, false);
                        _poolGameObject[node.Key].Enqueue(obj);
                    }
                }
            }

            if (!go.GetComponent<ReUse>())
            {
                Destroy(go);
            }
        }

        void IPoolManager.ClearAll()
        {
            for (var i = 0; i < _showNode.childCount; ++i)
            {
                Destroy(_showNode.GetChild(i).gameObject);
            }

            for (var i = 0; i < _hideNode.childCount; ++i)
            {
                Destroy(_hideNode.GetChild(i).gameObject);
            }

            _poolGameObject.Clear();
            _poolObj.Clear();
        }

        #endregion

        #region 对Object的操作

        /// <summary>
        /// 获取
        /// </summary>
        public void PopObject(string path, Action<Object> callBack)
        {
            var key = Animator.StringToHash(path);

            if (!_poolObj.ContainsKey(key))
            {
                _poolObj.Add(key, new Queue<Object>());
            }

            if (_poolObj[key].Count > 0) // 复用旧的
            {
                var go = _poolObj[key].Dequeue();
                go.name = key.ToString();
                callBack?.Invoke(go);
                return;
            }

            ResourceMgr.Load(path, obj =>
            {
                if (obj is Object o)
                {
                    var go = o; // Instantiate(o);会报错Please mark the texture readable in the inspector or don't instantiate it.
                    go.name = key.ToString();
                    callBack?.Invoke(go);
                }
            });
        }

        /// <summary>
        /// 回收
        /// </summary>
        public void PushObject(Object go)
        {
            if (go == null)
            {
                return;
            }

            var key = int.Parse(go.name);

            if (!_poolObj.ContainsKey(key))
            {
                _poolObj.Add(key, new Queue<Object>());
            }

            _poolObj[key].Enqueue(go);
        }

        #endregion

        #region 自身功能的实现

        private void Awake()
        {
            _showNode = new GameObject("ShowNode").transform;
            _showNode.SetParent(transform);

            _hideNode = new GameObject("HideNode").transform;
            _hideNode.SetParent(transform);
        }

        #endregion
    }

    /// <summary>
    /// 表示不想复用该脚本
    /// </summary>
    internal interface IDontReUseThisComponent
    {
        public void CanNotReUse();
    }

    /// <summary>
    /// 表示想复用该脚本所在的对象
    /// </summary>
    [DisallowMultipleComponent]
    internal class ReUse : MonoBehaviour
    {
        [ShowInInspector] [ReadOnly] public string recycleKey;
    }
}