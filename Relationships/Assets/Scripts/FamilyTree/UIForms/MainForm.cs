using Assets.Scripts.FamilyTree.DataTableHelper;
using Assets.Scripts.FamilyTree.Entities;
using Assets.Scripts.FamilyTree.Part;
using CasualFramework;
using System;
using LionStudios.Suite.Analytics;
using LionStudios.Suite.Debugging;
using UnityEngine;
using Avatar = Assets.Scripts.FamilyTree.Entities.Avatar;

namespace Assets.Scripts.FamilyTree.UIForms
{
    /// <summary>
    /// 游戏界面
    /// </summary>
    internal sealed class MainForm : UGuiForm
    {

        #region 变量

        /// <summary>
        /// 控制顶部 关卡进度等
        /// </summary>
        [SerializeField] private MainFormHead _head;

        /// <summary>
        /// 控制上部 人物关系描述等
        /// </summary>
        [SerializeField] private MainFormTop _top;

        /// <summary>
        /// 控制中部 族谱
        /// </summary>
        [SerializeField] private MainFormTree _center;

        /// <summary>
        /// 控制底部 头像列表
        /// </summary>
        [SerializeField] private MainFormBottom _bottom;

        /// <summary>
        /// 提示
        /// </summary>
        [SerializeField] private MainFormHint _hint;

        /// <summary>
        /// 头像拖拽结束瞬间的判断函数
        /// </summary>
        private Avatar.ResultJudgmentHandler _judgment;

        /// <summary>
        /// 本次拖拽行为（包括动画等）结束后执行
        /// </summary>
        private MainFormBottom.AvatarDragEndHandler _dragEnd;

        #endregion


        #region 生命周期

        //
        private void Awake()
        {
            _head ??= GetComponent<MainFormHead>();
            _top ??= GetComponent<MainFormTop>();
            _center ??= GetComponent<MainFormTree>();
            _bottom ??= GetComponent<MainFormBottom>();
            _hint ??= GetComponent<MainFormHint>();

            _head.mainForm =
            _top.mainForm =
            _center.mainForm =
            _bottom.mainForm =
            _hint.mainForm = this;

            LionDebugger.Hide();
        }

        private void Start()
        {
            // 由于在本界面上使用了LineRender，故需要咱们手动来设置sortingOrder
            var myOrder = GetComponent<Canvas>().sortingOrder;
            for (var i = 0; i < transform.childCount; ++i)
            {
                if (transform.GetChild(i).TryGetComponent<Canvas>(out var sc))
                {
                    sc.sortingOrder = myOrder + i * 10;
                }
            }

            LionAnalytics.GameStart();
        }

        #endregion


        #region 对外接口

        /// <summary>
        /// 重新加载关卡
        /// </summary>
        internal void ReloadLevel(GameManager gameMgr, Avatar.ResultJudgmentHandler judgment, MainFormBottom.AvatarDragEndHandler dragEnd)
        {
            _judgment = (a, b) =>
            {
                if (judgment.Invoke(a, b))
                {
                    _top.OnAvatarDragCorrect(a, null);
                    return true;
                }

                MessageManager.Fire(MessageId.UpdateBlood);
                MessageManager.Fire(MessageId.UpdateLevel);
                MessageManager.Fire(MessageId.UpdateProgress);

                _center.DoBloodReduceAni(b);

                if (gameMgr.Save.Vibrate)
                {
                    Handheld.Vibrate();
                }

                return false;
            };
            _dragEnd = dragEnd;

            // 加载提示语
            _top.Init(gameMgr);
            // 加载族谱图
            _center.Init(gameMgr, OnTreeScale, _ => { });
            // 加载头像
            _bottom.Init(gameMgr, _judgment, _dragEnd);
            // 加载教程
            _hint?.ShowHint(gameMgr);
            //
            _head?.ImmediatelyIn();
            _top?.FadeIn(null);
            _bottom?.FadeIn(null);
        }

        /// <summary>
        /// 下一小节
        /// </summary>
        /// <param name="gameMgr"></param>
        internal void NextSubLevel(GameManager gameMgr)
        {
            // 小节结束全部图标动画
            _center.BlinkAllAvatars(gameMgr, _ =>
            {
                // 提示栏与候选栏隐藏
                _top.FadeOut(_ => { });
                _bottom.FadeOut(_ =>
                {
                    // 加载提示语
                    _top.Init(gameMgr);
                    // 加载头像
                    _bottom.Init(gameMgr, _judgment, _dragEnd);
                    // 加载族谱图
                    _center.SetSummary(gameMgr, OnTreeScale, _ =>
                    {
                        // 渐显
                        _top.FadeIn(_ => { });
                        _bottom.FadeIn(_ =>
                        {
                            // 加载教程
                            _hint?.ShowHint(gameMgr);
                        });

                    });
                });
            });
            _hint?.HideHint(gameMgr);
            SoundManager.PlaySound("7.1");
            SoundManager.PlaySound("7.2");
            MessageManager.Fire(MessageId.UpdateBlood);
            MessageManager.Fire(MessageId.UpdateLevel);
            MessageManager.Fire(MessageId.UpdateProgress);
        }

        /// <summary>
        /// 结算
        /// </summary>
        internal void Settlement(GameManager gameMgr, Action complete)
        {
            if (DRconstant_valueHelper.NeedShowInterstitial(gameMgr.Save.Level, gameMgr.PlayLevelCount))
            {
                ShareIt.Instance.AdManager.ShowInterstitial("after_level");
            }
            ShowResult(gameMgr, complete);
        }

        /// <summary>
        /// 玩家点击了提示按钮
        /// </summary>
        internal void OnHintBtnClicked()
        {
            _bottom?.OnHintBtnClicked();
        }

        /// <summary>
        /// 族谱节点
        /// </summary>
        internal IAdsorber GetTreeNode(string v)
        {
            return _center?.GetTreeNode(v);
        }

        #endregion


        #region 自身功能

        /// <summary>
        /// 族谱树缩放事件
        /// </summary>
        /// <param name="scale"></param>
        /// <param name="t"></param>
        private void OnTreeScale(Vector3 scale, float t)
        {
            _bottom?.OnTreeScale(scale, t);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gameMgr"></param>
        /// <param name="complete"></param>
        private void ShowResult(GameManager gameMgr, Action complete)
        {

            if (gameMgr.Save.Blood <= 0)
            {
                // 失败
                _head.ScaleOut(_ =>
                {
                    UIManager.OpenUIForm(UIFormId.ResultForm, new ResultFormData()
                    {
                        Win = false,
                        OnCloseAction = () =>
                        {
                            _head.ScaleIn(_ => { });
                            complete?.Invoke();
                        }
                    }, null);
                });
            }
            else
            {
                // 提示栏与候选栏隐藏
                _top.FadeOut(_ => { });
                _bottom.FadeOut(_ =>
                {
                    _center.ShowAll(gameMgr, _ =>
                    {
                        _center.BlinkAllAvatars(gameMgr, _ =>
                        {
                            // 胜利
                            UIManager.OpenUIForm(UIFormId.ResultForm, new ResultFormData() { Win = true, OnCloseAction = complete, }, null);
                        });
                        _head.ScaleOut(_ => { });
                        _center.PlayWinAni();
                        SoundManager.PlaySound("8.1");
                        SoundManager.PlaySound("8.2");
                    });
                });
                _hint?.HideHint(gameMgr);
                MessageManager.Fire(MessageId.FullProgress);
            }
        }

        #endregion
    }
}