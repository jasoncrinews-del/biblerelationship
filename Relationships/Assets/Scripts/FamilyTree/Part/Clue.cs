using System;
using System.Text.RegularExpressions;
using Assets.Scripts.FamilyTree.DataTableHelper;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.FamilyTree.Part
{
    /// <summary>
    /// 
    /// </summary>
    public class Clue : MonoBehaviour
    {
        /// <summary>
        /// 状态
        /// </summary>
        [SerializeField] private Image _nor;

        /// <summary>
        /// 
        /// </summary>
        [SerializeField] private Image _sel;

        /// <summary>
        /// 文字
        /// </summary>
        [SerializeField] private TextMeshProUGUI _text;

        /// <summary>
        /// 配置信息
        /// </summary>
        private Tips _tips;

        /// <summary>
        /// 提示消失
        /// </summary>
        private bool _succ;

        private Sequence _seq;


        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="dt"></param>
        public void Init(Tips dt)
        {
            _tips = dt;
            SetChecked(false);
            SetString(dt.Text);
        }

        private void OnDestroy()
        {
            _seq?.Kill();
        }

        /// <summary>
        /// 头像拖拽正确
        /// </summary>
        public void OnAvatarRight(int key, Action complete)
        {
            if (_tips == null || _succ)
            {
                return;
            }

            if (GameManager.Instance.IsHintComplete(_tips.People))
            {
                _succ = true;
                // 切换状态
                SetChecked(true);
                // 切换颜色
                var regex = new Regex(@"<color=#.{6,8}>");
                _text.text = "<color=#26C23B><s>" + regex.Replace(_text.text, "") + "</s>";

                var sc = GetComponent<CanvasGroup>();
                // 渐隐消失
                _seq?.Kill();
                _seq = DOTween.Sequence();
                _seq.AppendInterval(0.3f);
                _seq.Append(DOTween.To(() => sc.alpha, x => sc.alpha = x, 0f, 1f));
                _seq.AppendCallback(() =>
                {
                    _succ = false;
                    Destroy(gameObject);
                });
            }
        }

        /// <summary>
        /// 图标状态
        /// </summary>
        /// <param name="b"></param>
        private void SetChecked(bool b)
        {
            if (b)
            {
                _nor.gameObject.SetActive(false);
                _sel.gameObject.SetActive(true);
            }
            else
            {
                _nor.gameObject.SetActive(true);
                _sel.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 文本内容
        /// </summary>
        /// <param name="s"></param>
        private void SetString(string s)
        {
            _text.text = s;
        }
    }
}