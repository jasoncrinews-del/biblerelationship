using System;
using System.Collections.Generic;
using Assets.Scripts.FamilyTree.DataTableHelper;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.FamilyTree.Part
{
    /// <summary>
    /// 管理族谱线索列表
    /// </summary>
    internal sealed class MainFormTop : MainFormPart
    {
        /// <summary>
        /// 线索预制体
        /// </summary>
        [SerializeField] private Clue _clue;

        /// <summary>
        /// 列表
        /// </summary>
        [SerializeField] private ScrollRect _scroll;

        /// <summary>
        /// 广告图标
        /// </summary>
        [SerializeField] private Image _ad;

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

        /// <summary>
        /// 初始化
        /// </summary>
        public void Init(GameManager gameMgr)
        {
            var data = gameMgr.SubLevelData.GetTips();

            var content = _scroll.content;
            for (var i = 0; i < content.transform.childCount; ++i)
            {
                var child = content.transform.GetChild(i);
                ShareIt.Instance.PoolManager.Push(child.gameObject);
            }

            foreach (var dt in data)
            {
                var prefab = Instantiate(_clue.gameObject, content.transform, false);
                var sc = prefab.GetComponent<Clue>();
                sc.Init(dt);
            }
        }

        /// <summary>
        /// 头像拖拽正确,请调用该方法
        /// </summary>
        public void OnAvatarDragCorrect(int peopleId, Action<int> complete)
        {
            var content = _scroll.content;
            for (var i = 0; i < content.transform.childCount; ++i)
            {
                var sc = content.transform.GetChild(i).GetComponent<Clue>();
                sc.OnAvatarRight(peopleId, () => { complete?.Invoke(peopleId); });
            }
        }

        /// <summary>
        /// 提示一次
        /// </summary>
        public void OnHintBtnClicked()
        {
            mainForm?.OnHintBtnClicked();

            ShareIt.Instance.TrackingManager.TrackEvent("ra_click", new Dictionary<object, object>()
            {
                { "ad_position","get_tips" },
            });
        }

        internal void FadeIn(Action<object> value)
        {
            if (TryGetComponent<CanvasGroup>(out var sc))
            {
                sc.alpha = 0f;

                var seq = DOTween.Sequence();
                seq.Append(DOTween.To(() => sc.alpha, v => sc.alpha = v, 1f, 0.8f).SetTarget(this));
                seq.AppendInterval(0.2f);
                seq.AppendCallback(() => { value?.Invoke(null); });
            }
        }

        /// <summary>
        /// 渐隐
        /// </summary>
        /// <param name="value"></param>
        internal void FadeOut(Action<object> value)
        {
            if (TryGetComponent<CanvasGroup>(out var sc))
            {
                sc.alpha = 1f;
                var seq = DOTween.Sequence();
                seq.Append(DOTween.To(() => sc.alpha, v => sc.alpha = v, 0f, 0.8f).SetTarget(this));
                seq.AppendInterval(0.2f);
                seq.AppendCallback(() => { value?.Invoke(null); });
            }
        }
    }
}