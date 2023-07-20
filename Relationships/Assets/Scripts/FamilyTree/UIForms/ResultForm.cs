using System;
using System.Collections.Generic;
using CasualFramework;
using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts.FamilyTree.UIForms
{
    /// <summary>
    /// 结算界面
    /// </summary>
    public class ResultForm : UGuiForm
    {
        /// <summary>
        /// 
        /// </summary>
        [SerializeField] private GameObject _winNode;

        [SerializeField] private GameObject _winTitle;
        [SerializeField] private GameObject _winImg;
        [SerializeField] private GameObject _winBtn;
        [SerializeField] private Animator _winAni;
        [SerializeField] private ParticleSystem _winEffect;

        /// <summary>
        /// 
        /// </summary>
        [Space()][SerializeField] private GameObject _loseNode;

        [SerializeField] private GameObject _loseTitle;
        [SerializeField] private GameObject _loseImg;
        [SerializeField] private GameObject _loseBtn;
        [SerializeField] private Animator _loseAni;
        [SerializeField] private ParticleSystem _loseEffect;

        private ResultFormData _resultFormData;

        protected override void OnOpen(object userData)
        {
            base.OnOpen(userData);

            if (userData is ResultFormData dt)
            {
                _resultFormData = dt;
                if (dt.Win)
                {
                    ShowWin(dt);
                }
                else
                {
                    ShowLose(dt);
                }
            }
        }

        public void OnWinClicked()
        {
            _resultFormData?.OnCloseAction?.Invoke();
            _resultFormData = null;
            UIManager.CloseUIForm(this);
            SoundManager.PlaySound("9");
        }

        public void OnLoseClicked()
        {
            ShareIt.Instance.AdManager.ShowRewardedAd("get_love_chance", () =>
            {
                ShareIt.Instance.TrackingManager.TrackEvent("ra_click", new Dictionary<object, object>()
                {
                    { "ad_position","get_love_chance" },
                });

                _resultFormData?.OnCloseAction?.Invoke();
                _resultFormData = null;
                UIManager.CloseUIForm(this);

            }, () =>
            {
                // 失败
            });
            SoundManager.PlaySound("9");
        }

        private void ShowWin(ResultFormData dt)
        {
            _loseNode.gameObject.SetActive(false);
            _winNode.gameObject.SetActive(true);

            _winTitle.transform.localScale = Vector3.zero;
            _winImg.transform.localScale = Vector3.zero;
            _winBtn.transform.localScale = Vector3.zero;

            var seq = DOTween.Sequence();
            seq.Append(_winTitle.transform.DOScale(Vector3.one, 0.2f));
            seq.Append(_winImg.transform.DOScale(Vector3.one, 0.2f));
            seq.Append(_winBtn.transform.DOScale(Vector3.one, 0.2f));

            _winEffect?.Play(true);
            SoundManager.PlaySound("10");
        }

        private void ShowLose(ResultFormData dt)
        {
            _loseNode.gameObject.SetActive(true);
            _winNode.gameObject.SetActive(false);

            _loseTitle.transform.localScale = Vector3.zero;
            _loseImg.transform.localScale = Vector3.zero;
            _loseBtn.transform.localScale = Vector3.zero;

            var seq = DOTween.Sequence();
            seq.Append(_loseTitle.transform.DOScale(Vector3.one, 0.2f));
            seq.Append(_loseImg.transform.DOScale(Vector3.one, 0.2f));
            seq.Append(_loseBtn.transform.DOScale(Vector3.one, 0.2f));
            SoundManager.PlaySound("11");
        }
    }

    public class ResultFormData
    {
        /// <summary>
        /// 输赢
        /// </summary>
        public bool Win;

        /// <summary>
        /// 关闭界面
        /// </summary>
        public Action OnCloseAction;
    }
}