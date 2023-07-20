using System;
using CasualFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using Tree = Assets.Scripts.FamilyTree.Entities.Tree;

namespace Assets.Scripts.FamilyTree.Part
{
    /// <summary>
    /// 管理族谱的展示
    /// </summary>
    internal sealed class MainFormTree : MainFormPart
    {
        #region 变量

        /// <summary>
        /// 当前激活的族谱
        /// </summary>
        [ShowInInspector][ReadOnly] private Tree _tree;

        /// <summary>
        /// 特效
        /// </summary>
        [SerializeField] private ParticleSystem _effect;

        /// <summary>
        /// 本节点的屏幕位置
        /// </summary>
        public Vector2 ScreenPos { get; private set; }

        #endregion

        #region 生命周期

        private void Start()
        {
            ScreenPos = RectTransformUtility.WorldToScreenPoint(ShareIt.GF.Entry.UI.UICamera, transform.position);
        }

        #endregion

        #region 对外接口

        /// <summary>
        /// 加载关卡
        /// </summary>
        public void Init(GameManager gameMgr, Action<Vector3, float> onScale, Action<object> complete)
        {
            if (_tree != null)
            {
                ShareIt.Instance.PoolManager.Push(_tree.gameObject);
                _tree = null;
            }

            var path = $"Assets/GameMain/Entities/FamilyTree/{gameMgr.LevelData.Prefab_Name}";
            ShareIt.Instance.PoolManager.Pop(path, obj =>
            {
                if (obj == null || !obj.TryGetComponent<Tree>(out var t))
                {
                    complete?.Invoke(false);
                    return;
                }

                _tree = t;
                _tree.transform.SetParent(transform);
                _tree.ParentRectTransform = transform.GetComponent<RectTransform>();
                _tree.transform.localScale = Vector3.one;
                _tree.transform.localPosition = Vector3.zero;

                _tree.SetSummary(gameMgr, onScale, complete);
            }, false);
        }

        /// <summary>
        /// 跳转到下一个小结
        /// </summary>
        public void SetSummary(GameManager gameMgr, Action<Vector3, float> onScale, Action<object> complete)
        {
            if (_tree == null)
            {
                return;
            }

            _tree.SetSummary(gameMgr, onScale, complete);
        }

        public void DoBloodReduceAni(string posName)
        {
            if (_tree == null)
            {
                return;
            }

            _tree.DoBloodReduceAni(posName);
        }

        internal Entities.IAdsorber GetTreeNode(string v)
        {
            if (_tree == null)
            {
                return null;
            }

            return _tree.GetTreeNode(v);
        }

        /// <summary>
        /// 播放头像闪烁的动画
        /// </summary>
        /// <param name="complete"></param>
        internal void BlinkAllAvatars(GameManager gameMgr, Action<object> complete)
        {
            _tree?.BlinkAllAvatars(gameMgr, complete);
        }

        /// <summary>
        /// 展示全部
        /// </summary>
        internal void ShowAll(GameManager gameMgr, Action<object> complete)
        {
            _tree?.ShowAll(gameMgr, complete);
        }

        /// <summary>
        /// 播放赢的动画
        /// </summary>
        internal void PlayWinAni()
        {
            _effect?.Play(true);
        }

        #endregion

        #region 自身功能

        #endregion
    }
}