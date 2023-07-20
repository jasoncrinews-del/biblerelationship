using Assets.Scripts.FamilyTree.DataTableHelper;
using CasualFramework;
using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.FamilyTree.Part
{
    /// <summary>
    /// 管理关卡进度等
    /// </summary>
    internal sealed class MainFormHead : MainFormPart
    {
        #region 变量

        /// <summary>
        /// 血条
        /// </summary>
        [SerializeField] private TextMeshProUGUI _blood;

        /// <summary>
        /// 关卡
        /// </summary>
        [SerializeField] private TextMeshProUGUI _level;

        /// <summary>
        /// 进度条
        /// </summary>
        [SerializeField] private Image _levelImg;

        /// <summary>
        /// 特效
        /// </summary>
        [SerializeField] private RectTransform _levelEffect;

        #endregion


        #region 生命周期

        private void Awake()
        {
            MessageManager.Register(MessageId.UpdateBlood, SetBlood);
            MessageManager.Register(MessageId.UpdateLevel, SetLevel);
            MessageManager.Register(MessageId.UpdateProgress, SetProgress);
            MessageManager.Register(MessageId.FullProgress, SetFullProgress);
        }

        private void Start()
        {
            SetBlood();
            SetLevel();
            SetProgress();
        }

        private void OnDestroy()
        {
            MessageManager.Unregister(MessageId.UpdateBlood, SetBlood);
            MessageManager.Unregister(MessageId.UpdateLevel, SetLevel);
            MessageManager.Unregister(MessageId.UpdateProgress, SetProgress);
            MessageManager.Unregister(MessageId.FullProgress, SetFullProgress);
        }

        #endregion


        #region 对外公开

        /// <summary>
        /// 设置按钮
        /// </summary>
        internal void OnSetupBtnClicked()
        {
            UIManager.OpenUIForm(UIFormId.SetupForm);
        }

        /// <summary>
        /// 渐隐
        /// </summary>
        internal void ScaleOut(Action<object> value)
        {
            var seq = DOTween.Sequence();
            seq.Append(transform.DOScale(Vector3.zero, 0.8f));
            if (TryGetComponent<CanvasGroup>(out var canvas))
            {
                seq.Join(DOTween.To(() => canvas.alpha, x => canvas.alpha = x, 0.0f, 0.3f));
            }
            seq.AppendInterval(0.2f);
            seq.AppendCallback(() => { value?.Invoke(null); });
        }

        /// <summary>
        /// 渐显
        /// </summary>
        /// <param name="value"></param>
        internal void ScaleIn(Action<object> value)
        {
            var seq = DOTween.Sequence();
            seq.Append(transform.DOScale(Vector3.one, 0.8f));
            if (TryGetComponent<CanvasGroup>(out var canvas))
            {
                seq.Join(DOTween.To(() => canvas.alpha, x => canvas.alpha = x, 1.0f, 0.5f));
            }
            seq.AppendInterval(0.2f);
            seq.AppendCallback(() => { value?.Invoke(null); });
        }

        /// <summary>
        /// 立即显示出来
        /// </summary>
        internal void ImmediatelyIn()
        {
            transform.localScale = Vector3.one;
            if (TryGetComponent<CanvasGroup>(out var canvas))
            {
                canvas.alpha = 1.0f;
            }
        }

        #endregion


        #region 自身功能


        private void SetFullProgress()
        {
            _levelImg.DOFillAmount(1f, 0.2f);
            _levelEffect.anchoredPosition = new Vector2(335, 0);
            SoundManager.PlaySound("6");
        }

        /// <summary>
        /// 设置血量
        /// </summary>
        private void SetBlood()
        {
            _blood.text = GameManager.Instance.Save.Blood.ToString();
        }

        /// <summary>
        /// 设置关卡
        /// </summary>
        private void SetLevel()
        {
            _level.text = $"Level {GameManager.Instance.Save.Level}";
        }

        /// <summary>
        /// 设置进度
        /// </summary>
        private void SetProgress()
        {
            var step = GameManager.Instance.Save.Summary - 1;
            var total = GameManager.Instance.LevelData.GetSubLevelCount();
            var prog = step * 1.0f / total;
            _levelImg.DOFillAmount(prog, 0.2f);
            _levelEffect.anchoredPosition = new Vector2(335 * prog, 0);
            SoundManager.PlaySound("6");
        }

        #endregion
    }
}