using System;
using Assets.Scripts.FamilyTree.DataTableHelper;
using CasualFramework;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Assets.Scripts.FamilyTree.Entities.Avatar;
using static Assets.Scripts.FamilyTree.Part.MainFormBottom;

namespace Assets.Scripts.FamilyTree.Entities
{
    /// <summary>
    /// 那些可以拖拽的人物头像
    /// </summary>
    internal class Avatar : MonoBehaviour, IAdsorbable
    {
        #region 变量

        /// <summary>
        /// 处理吸附的结果
        /// </summary>
        /// <returns></returns>
        public delegate bool ResultJudgmentHandler(int peopleId, string posName);

        /// <summary>
        /// 触发器
        /// </summary>
        [SerializeField] private Collider _collider;

        /// <summary>
        /// 头像
        /// </summary>
        [SerializeField] private Image _avatar;

        /// <summary>
        /// 头像背景
        /// </summary>
        [SerializeField] private Image _avatarBg;

        /// <summary>
        /// 动画
        /// </summary>
        [SerializeField] private Animator _animator;

        /// <summary>
        /// 名字标签
        /// </summary>
        [SerializeField] private TextMeshProUGUI _name;

        // 在列表中的初始位置
        private Vector3 _initialPosition;

        // 父亲(最初所在的那个ScrollView)
        private RectTransform _parentRectTransform;

        // 自身
        private RectTransform _rectTransform;

        // 尝试吸附到指定位置
        Transform IAdsorbable.Parent
        {
            get => transform.parent;
            set => transform.SetParent(value);
        }

        // 临时吸附点位
        private Vector2? _adsorptionScreenPos;

        // UI相机
        private Camera UiCamera => ShareIt.GF.Entry.UI.UICamera;

        // 
        public int Id => _data.Id;

        public Vector2 LocalPosition
        {
            get => transform.localPosition;
            set => transform.localPosition = value;
        }

        // 最终成功吸附我的那个东西
        private IAdsorber _finalAdsorber;

        // 临时吸附我(拖拽松手后才能决定是否吸附)
        private IAdsorber _temporaryAdsorber;

        // 处理吸附的结果
        private ResultJudgmentHandler _resultJudgmentHandler;

        // 配置
        private DRpeople _data;

        // 随机颜色
        private static string[] _coloStrings = { "#548fc6", "#bb4586", "#4a136a", "#841647", "#b7c8d7", "#b191c3 ", "#fff7cd", "#68cb89" };

        #endregion

        #region 对外接口

        /// <summary>
        /// 初始化
        /// </summary>
        void IAdsorbable.Init(DRpeople dt, ResultJudgmentHandler handler)
        {
            _collider.enabled = false;
            _rectTransform = transform.GetComponent<RectTransform>();
            _parentRectTransform = transform.parent.GetComponent<RectTransform>();

            _data = dt;
            _resultJudgmentHandler = handler;

            dt.GetPeopleAvatar(spr => { _avatar.sprite = spr; });
            _name.text = dt.People_Name;

            ColorUtility.TryParseHtmlString(_coloStrings[UnityEngine.Random.Range(0, _coloStrings.Length)], out var color);
            _avatarBg.color = color;
        }

        // 
        public void OnBeginDrag(PointerEventData eventData)
        {
            _initialPosition = _rectTransform.anchoredPosition3D;
            _adsorptionScreenPos = null;
            _collider.enabled = true;

            if (transform.TryGetComponent<Canvas>(out var canvas))
            {
                canvas.overrideSorting = true;
                canvas.sortingOrder = 12345;
            }

            SoundManager.PlaySound("2");
            MoveToFingerPos(eventData);
        }

        // 
        public void OnDrag(PointerEventData eventData)
        {
            MoveToFingerPos(eventData);
        }

        /// <summary>
        /// 头像拖拽结束要处理很多事情,处理完毕后会执行你传递的complete参数
        /// </summary>
        /// <param name="eventData">触摸</param>
        /// <param name="complete">Avatar处理完自身事情后回调</param>
        public void OnEndDrag(PointerEventData eventData, Action<Avatar> complete)
        {
            if (transform.TryGetComponent<Canvas>(out var canvas))
            {
                canvas.overrideSorting = false;
            }

            _collider.enabled = false;
            if (_temporaryAdsorber != null)
            {
                // 判断你的操作是否正确,不正确则返回列表
                var correct = _resultJudgmentHandler?.Invoke(_data.Id, _temporaryAdsorber.PosName) ?? false;
                if (!correct)
                {
                    // 创建一个拷贝吸附上去
                    var copy = Instantiate(this, _temporaryAdsorber.Transform);
                    copy.transform.localScale = Vector3.one;
                    _temporaryAdsorber.SetItem(copy, correct);
                    copy.PlayWrongAni();

                    if (TryGetComponent<CanvasGroup>(out var canvasG))
                    {
                        canvasG.alpha = 0f;
                    }

                    var seq = DOTween.Sequence();
                    seq.AppendInterval(0.8f);
                    seq.AppendCallback(() =>
                    {
                        if (canvasG != null)
                        {
                            canvasG.alpha = 1f;
                        }

                        _temporaryAdsorber.RemoveItem();
                        Destroy(copy.gameObject);

                        var seq2 = DOTween.Sequence();
                        seq2.Append(transform.DOLocalMove(_initialPosition, 0.3f));
                        SoundManager.PlaySound("5");
                        seq2.AppendCallback(() =>
                        {
                            (this as IAdsorbable).RemoveAdsorption();
                            complete?.Invoke(this);
                        });
                    });
                }
                else
                {
                    // 吸附上去
                    _temporaryAdsorber.SetItem(this, correct);

                    (this as IAdsorbable).RemoveAdsorption();
                    _finalAdsorber = _temporaryAdsorber;

                    _animator.Play("right");

                    var seq = DOTween.Sequence();
                    seq.AppendInterval(1.4f);
                    seq.AppendCallback(() => { complete?.Invoke(this); });
                }

                return;
            }

            // 还原位置
            transform.DOKill();
            var seq6 = DOTween.Sequence();
            seq6.Append(transform.DOLocalMove(_initialPosition, 0.3f));
            seq6.AppendCallback(() =>
            {
                (this as IAdsorbable).RemoveAdsorption();
                complete?.Invoke(this);
            });
        }

        // 吸附
        void IAdsorbable.TryAdsorptionTo(IAdsorber target)
        {
            // 吸附点在屏幕上的位置
            _adsorptionScreenPos = target.ScreenPoint;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_parentRectTransform, _adsorptionScreenPos.Value, UiCamera, out var localPoint))
            {
                // 把自己靠上去
                _rectTransform.anchoredPosition = localPoint + new Vector2(0, -27f)/*自身并非用中心点去吸附*/;
                // 临时吸附我的人
                _temporaryAdsorber = target;
            }
        }

        // 清除吸附
        void IAdsorbable.RemoveAdsorption()
        {
            _temporaryAdsorber = null;
            _finalAdsorber = null;
            _adsorptionScreenPos = null;
        }

        // 移动到对应的点位
        void IAdsorbable.TweenToPos(Vector2 screenPos, Action complete)
        {
            _initialPosition = _rectTransform.anchoredPosition3D;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_parentRectTransform, screenPos, UiCamera, out var localPoint))
            {
                var seq = DOTween.Sequence();
                seq.Append(DOTween.To(() => _rectTransform.anchoredPosition, x => _rectTransform.anchoredPosition = x, localPoint, 0.3f).SetTarget(this));
                seq.AppendCallback(() => complete?.Invoke());

                return;
            }
            complete?.Invoke();
        }

        // 禁用触发器，防止在自动移动的过程中触发事件
        void IAdsorbable.SetColliderEnable(bool v)
        {
            _collider.enabled = v;
        }

        //
        void IAdsorbable.TriggerEndDragAction(AvatarDragEndHandler complete)
        {
            OnEndDrag(null, _ => complete?.Invoke());
        }

        /// <summary>
        /// 闪烁
        /// </summary>
        public void BlinkAllAvatars()
        {
            _animator.Play("flash");
        }

        /// <summary>
        /// 
        /// </summary>
        public void PlayWrongAni()
        {
            _animator.Play("wrongs");
        }

        #endregion

        #region 自身功能

        // 移动到手指处
        private void MoveToFingerPos(PointerEventData eventData)
        {
            // 如果处于吸附状态,那么只有距离>吸附距离才允许离开
            if (_adsorptionScreenPos.HasValue)
            {
                var distance = Vector2.Distance(_adsorptionScreenPos.Value, eventData.position);
                if (distance < 250f)
                {
                    return;
                }

                (this as IAdsorbable).RemoveAdsorption();
            }

            // 跟随手指
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_parentRectTransform, eventData.position, UiCamera, out var localPoint))
            {
                _rectTransform.anchoredPosition = localPoint;
            }
        }


        #endregion
    }

    /// <summary>
    /// 可被别人吸附的
    /// </summary>
    internal interface IAdsorbable
    {
        /// <summary>
        /// 父节点
        /// </summary>
        Transform Parent { get; set; }

        /// <summary>
        /// 坐标
        /// </summary>
        Vector2 LocalPosition { get; set; }

        /// <summary>
        /// 
        /// </summary>
        int Id { get; }

        /// <summary>
        /// 尝试吸附
        /// </summary>
        /// <param name="target">吸附到谁身上</param>
        void TryAdsorptionTo(IAdsorber target);

        /// <summary>
        /// 撤销吸附
        /// </summary>
        void RemoveAdsorption();

        /// <summary>
        /// 禁用触发器
        /// </summary>
        /// <param name="v"></param>
        void SetColliderEnable(bool v);

        /// <summary>
        /// 移动位置
        /// </summary>
        void TweenToPos(Vector2 screenPos, Action value);

        /// <summary>
        /// 触发松手操作
        /// </summary>
        void TriggerEndDragAction(AvatarDragEndHandler complete);

        /// <summary>
        /// 初始化
        /// </summary>
        void Init(DRpeople dt, ResultJudgmentHandler handler);

        /// <summary>
        /// 闪烁一下
        /// </summary>
        void BlinkAllAvatars();
    }
}