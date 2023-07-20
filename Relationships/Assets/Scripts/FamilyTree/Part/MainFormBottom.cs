using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.FamilyTree.DataTableHelper;
using Assets.Scripts.FamilyTree.Entities;
using CasualFramework;
using DG.Tweening;
using ShareIt.Base;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityGameFramework.Runtime;
using Avatar = Assets.Scripts.FamilyTree.Entities.Avatar;

namespace Assets.Scripts.FamilyTree.Part
{
    /// <summary>
    /// 管理人物列表
    /// </summary>
    internal sealed class MainFormBottom : MainFormPart, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        #region 变量

        /// <summary>
        /// 头像拖动结束处理
        /// </summary>
        public delegate void AvatarDragEndHandler();

        //
        [SerializeField] private CustomScrollRect _scrollView;

        //
        [SerializeField] private Transform _tmpHidePos;

        private enum FingerAction
        {
            Unknown,
            ScrollView,
            DragAvatar,
            Useless,
        }

        // 开始拖拽点
        private Vector2 _beginPoint = Vector2.zero;

        // 拖拽中的头像
        private Avatar _dragAvatar = null;

        // 判断玩家手指的行为
        private FingerAction _fingerAction = FingerAction.Unknown;

        //
        private AvatarDragEndHandler _avatarDragEndHandler;

        // 动画
        private Sequence _sequence;

        // 看广告的次数
        private int _watchAdCount;

        #endregion

        #region 生命周期

        private void Awake()
        {
#if !UNITY_EDITOR
            ShareIt.Instance.AdManager.ShowBanner();
#endif
        }

        private void Start()
        {
#if !UNITY_EDITOR
            if (TryGetComponent<RectTransform>(out var sc))
            {
                var pixels = MaxSdkUtils.GetAdaptiveBannerHeight(Screen.width);
                var density = MaxSdkUtils.GetScreenDensity();
                RectTransformUtility.ScreenPointToLocalPointInRectangle(sc, new Vector2(0, pixels * density),
                    ShareIt.GF.Entry.UI.UICamera, out var localPoint);
                sc.anchoredPosition = new Vector2(sc.anchoredPosition.x, localPoint.y);
            }
#endif
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (Input.anyKeyDown)
            {
                foreach (KeyCode keyCode in Enum.GetValues(typeof(KeyCode)))
                {
                    if (Input.GetKeyDown(keyCode))
                    {
                        if (keyCode == KeyCode.Space)
                        {
                            AutoOneStep();
                        }
                    }
                }
            }
#endif
        }

        #endregion

        /// <summary>
        /// 加载头像列表
        /// </summary>
        public void Init(GameManager gameMgr, Avatar.ResultJudgmentHandler judgment, AvatarDragEndHandler dragEnd)
        {
            // 清理状态
            _fingerAction = FingerAction.Unknown;
            _dragAvatar = null;

            var avatars = gameMgr.SubLevelData.GetMissPeopleAvatarCfg();
            // 回收
            var content = _scrollView.content.transform;
            for (var i = content.childCount - 1; i >= 0; --i)
            {
                var it = content.GetChild(i);
                it.SetParent(_tmpHidePos);
                ShareIt.Instance.PoolManager.Push(it.gameObject);
            }

            // 新增(如果有性能问题,再考虑协程)
            var total = avatars.Length;
            foreach (var avatar in avatars)
            {
                ShareIt.Instance.PoolManager.Pop("Assets/GameMain/Entities/Avatar.prefab", obj =>
                    {
                        total -= 1;
                        if (obj == null || !obj.TryGetComponent<Avatar>(out var sc))
                        {
                            return;
                        }

                        obj.transform.SetParent(content);
                        obj.transform.localScale = Vector3.one;
                        obj.transform.localPosition = Vector3.zero;
                        ((IAdsorbable)sc).Init(avatar, judgment);
                    }
                );
            }
            _avatarDragEndHandler = dragEnd;
        }

        /// <summary>
        /// 渐隐
        /// </summary>
        public void FadeOut(Action<object> complete)
        {
            if (TryGetComponent<CanvasGroup>(out var sc))
            {
                sc.blocksRaycasts = false;

                var seq = DOTween.Sequence();
                seq.Append(DOTween.To(() => sc.alpha, x => sc.alpha = x, 0f, 0.8f).SetEase(Ease.Linear).SetTarget(this));
                seq.AppendInterval(0.2f);
                seq.AppendCallback(() => { complete?.Invoke(null); });
                return;
            }
            complete?.Invoke(null);
        }

        /// <summary>
        /// 渐显
        /// </summary>
        public void FadeIn(Action<object> complete)
        {
            if (TryGetComponent<CanvasGroup>(out var sc))
            {
                sc.blocksRaycasts = false;

                var seq = DOTween.Sequence();
                seq.Append(DOTween.To(() => sc.alpha, x => sc.alpha = x, 1f, 0.8f).SetEase(Ease.Linear).SetTarget(this));
                seq.AppendInterval(0.2f);
                seq.AppendCallback(() => { sc.blocksRaycasts = true; complete?.Invoke(null); });
                return;
            }
            complete?.Invoke(null);
        }

        // 
        void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
        {
            _dragAvatar = null;
            _beginPoint = eventData.position;
            _fingerAction = FingerAction.Unknown;

            // 起点是否是头像?
            var rayCast = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, rayCast);
            if (rayCast.Count > 0)
            {
                foreach (var t in rayCast)
                {
                    if (t.gameObject.TryGetComponent(out Avatar avatar))
                    {
                        _dragAvatar = avatar;
                        break;
                    }
                }
            }
        }

        // 
        void IDragHandler.OnDrag(PointerEventData eventData)
        {
            if (_dragAvatar == null)
            {
                return;
            }

            if (_fingerAction == FingerAction.Unknown && Vector2.Distance(_beginPoint, eventData.position) > 60f)
            {
                // 判断玩家的行为是滑动列表还是拖拽列表中的头像
                var angle = Vector2.Angle((eventData.position - _beginPoint), Vector2.right);
                _fingerAction = angle is < 30.0f or > 150.0f ? FingerAction.Useless : FingerAction.DragAvatar;

                if (_fingerAction == FingerAction.DragAvatar)
                {
                    // 拖拽
                    _dragAvatar?.OnBeginDrag(eventData);
                    _scrollView.StopBubble = () => true;
                }

                return;
            }

            if (_fingerAction == FingerAction.DragAvatar)
            {
                _dragAvatar?.OnDrag(eventData);
            }
        }

        // 
        void IEndDragHandler.OnEndDrag(PointerEventData eventData)
        {
            if (_dragAvatar == null)
            {
                return;
            }

            if (_fingerAction == FingerAction.DragAvatar)
            {
                var sc = GetComponent<CanvasGroup>();
                sc.blocksRaycasts = false;

                // 结束拖动事件
                _dragAvatar.OnEndDrag(eventData, avatar =>
                {
                    sc.blocksRaycasts = true;
                    // 回调
                    _avatarDragEndHandler?.Invoke();
                });
                _scrollView.StopBubble = null;
                _beginPoint = eventData.position;
                _fingerAction = FingerAction.Unknown;
            }

            _dragAvatar = null;
        }

        // 
        internal void OnTreeScale(Vector3 scale, float t)
        {
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            _sequence.Append(transform.DOScale(scale, t));

            if (_scrollView.content.TryGetComponent<LayoutGroup>(out var sc))
            {
                var left = (int)(-Screen.width * (1 - scale.x) / 2);
                _sequence.Join(DOTween.To(() => sc.padding.left, o => sc.padding.left = o, left, t));
                _sequence.Join(DOTween.To(() => sc.padding.right, o => sc.padding.right = o, left, t));
            }
        }

        // 
        internal void OnHintBtnClicked()
        {
            ShareIt.Instance.AdManager.ShowRewardedAd("get_tips", () =>
            {
                //成功
                _watchAdCount += 1;

                if (_watchAdCount >= DRconstant_valueHelper.TIPS_AD_TIMES())
                {
                    _watchAdCount = 0;
                    AutoOneStep();
                }
            }, () =>
            {
                // 失败
            });
            SoundManager.PlaySound("9");
        }

        // 
        private void AutoOneStep()
        {
            // 从Bottom随机找到一个，然后执行移动操作
            var index = _scrollView.content.childCount > 0 ? UnityEngine.Random.Range(0, _scrollView.content.childCount - 1) : -1;
            if (index < 0)
            {
                return;
            }

            var avatar = _scrollView.content.GetChild(index);
            if (avatar == null)
            {
                return;
            }

            if (avatar.TryGetComponent<IAdsorbable>(out var sc))
            {
                // 
                var all = GameManager.Instance.SubLevelData.GetMissPeople();
                if (!all.ContainsKey(sc.Id))
                {
                    Debug.LogError("MissPeople");
                    return;
                }

                var name = all[sc.Id];
                var pos = mainForm.GetTreeNode(name);
                if (pos == null)
                {
                    Debug.LogError($"人物{sc.Id}对应的位置{name}没找到");
                    return;
                }

                // 移动头像到对应的点位
                sc.SetColliderEnable(false);
                sc.TweenToPos(pos.ScreenPoint, () =>
                {
                    sc.TryAdsorptionTo(pos);
                    sc.TriggerEndDragAction(_avatarDragEndHandler);
                });
            }
        }
    }
}