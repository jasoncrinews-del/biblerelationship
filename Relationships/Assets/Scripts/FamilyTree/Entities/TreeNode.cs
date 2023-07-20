using DG.Tweening;
using ShareIt.Base;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.FamilyTree.Entities
{
    /// <summary>
    /// 族谱上面的点位
    /// </summary>
    internal class TreeNode : MonoBehaviour, IAdsorber
    {
        #region 变量

        // 触发器
        [SerializeField] private Collider _collider;

        // 外圈
        [SerializeField] private Image _border;

        // 
        [SerializeField] private Transform _centerPoint;

        // 
        [SerializeField][ReadOnly] private bool _rotateBorder;

        // 被吸附的物品
        [SerializeField][ReadOnly] private IAdsorbable _adsorbable;

        // 节点树
        [HideInInspector] public Tree tree;

        public string PosName => gameObject.name;

        // 自身的位置
        Vector3 IAdsorber.Position => transform.position;

        // 自身的屏幕位置
        Vector2 IAdsorber.ScreenPoint => RectTransformUtility.WorldToScreenPoint(ShareIt.GF.Entry.UI.UICamera, _centerPoint.position);

        // 自身的变换
        Transform IAdsorber.Transform => transform;

        #endregion


        #region 生命周期

        private void Start()
        {
            var sc = _collider.gameObject.GetOrAddComponent<TriggerEvent>();
            sc.RootNode = transform;
            sc.SetOnTriggerEnterEvent(OnTriggerEnterEvent);
            sc.SetOnTriggerExitEvent(OnTriggerExitEvent);
        }

        private void Update()
        {
            if (_rotateBorder)
            {
                _border.transform.Rotate(0, 0, -1);
            }
        }

        #endregion


        #region 对外公开

        void IAdsorber.SetItem(IAdsorbable item, bool correct)
        {
            if (_adsorbable != null)
            {
                // 我已经吸附其他人了
                return;
            }

            _adsorbable = item;
            item.Parent = transform;
            item.LocalPosition = new Vector3(-0.345001221f, -27.3000031f, 0f);

            if (correct)
            {
                // 取消框接着转
                _border.gameObject.SetActive(false);
                _rotateBorder = false;
                tree.LoadedPeople.Add(item.Id);
            }
            else
            {
                // 框仍然接着转,变红
                _border.color = Color.red;
            }

            _collider.enabled = false;
        }

        void IAdsorber.RemoveItem()
        {
            if (_adsorbable != null)
            {
                _adsorbable.RemoveAdsorption();
                _adsorbable = null;
            }

            // 框变黄
            _border.gameObject.SetActive(true);
            if (ColorUtility.TryParseHtmlString("#821649", out var color))
            {
                _border.color = color;
            }

            transform.DOKill();
            var seq = DOTween.Sequence();
            seq.Append(_border.transform.DOScale(Vector3.one, 0.4f));
            seq.AppendCallback(() =>
            {
                _collider.enabled = true;
                _rotateBorder = false;
            });
        }

        IAdsorbable IAdsorber.GetItem()
        {
            return _adsorbable;
        }


        #endregion


        #region 自身功能

        private void OnTriggerEnterEvent(Collider collider, Transform rootNode)
        {
            // 放大并旋转外框
            _border.transform.DOKill();
            _border.transform.localScale = Vector3.one;
            _border.transform.DOScale(Vector3.one * 1.3f, 0.4f);
            _rotateBorder = true;

            // 把碰撞的东西吸附过来
            var sc = collider.GetComponent<IAdsorbable>();
            if (sc == null)
            {
                var p = collider.GetComponent<TriggerEvent>();
                sc = (p != null ? p.RootNode.GetComponent<IAdsorbable>() : null);
            }

            sc?.TryAdsorptionTo(this);
        }

        private void OnTriggerExitEvent(Collider collider, Transform rootNode)
        {
            _border.transform.DOKill();
            _border.transform.DOScale(Vector3.one, 0.4f);
            _border.transform.localRotation = Quaternion.identity;
            _rotateBorder = false;   
        }

        #endregion
    }

    /// <summary>
    /// 可以吸附别人的
    /// </summary>
    internal interface IAdsorber
    {
        /// <summary>
        /// 
        /// </summary>
        Vector3 Position { get; }

        /// <summary>
        /// 
        /// </summary>
        Vector2 ScreenPoint { get; }

        /// <summary>
        /// 
        /// </summary>
        string PosName { get; }

        /// <summary>
        /// 
        /// </summary>
        Transform Transform { get; }

        /// <summary>
        /// 设置被吸附的物品
        /// </summary>
        /// <param name="item">被吸附</param>
        /// <param name="correct">是否正确,动画表现效果不一样哈</param>
        void SetItem(IAdsorbable item, bool correct);

        /// <summary>
        /// 移除被吸附的物品
        /// </summary>
        void RemoveItem();

        /// <summary>
        /// 获取被吸附的物品
        /// </summary>
        IAdsorbable GetItem();
    }
}