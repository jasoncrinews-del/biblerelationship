using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.FamilyTree.DataTableHelper;
using CasualFramework;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Scripts.FamilyTree.Entities
{
    /// <summary>
    /// 族谱
    /// </summary>
    public sealed class Tree : MonoBehaviour
    {
        #region 变量

        /// <summary>
        /// 父节点
        /// </summary>
        public RectTransform ParentRectTransform { get; set; }

        /// <summary>
        /// 用来查找特定名字的点
        /// </summary>
        [SerializeField] private Transform _root;

        /// <summary>
        /// 全部的线段
        /// </summary>
        [Space][Header("族谱线")][SerializeField] private List<LineRenderer> _lines;

        /// <summary>
        /// 全部的点位
        /// </summary>
        [Space][Header("节点")][SerializeField] private List<TreeNode> _points;

        /// <summary>
        /// 节点树已经对号入座的头像ID
        /// </summary>
        [HideInInspector] public HashSet<int> LoadedPeople = new();

        #endregion


        #region 生命周期


        private void Awake()
        {
            _points.ForEach(o =>
            {
                if (o.TryGetComponent<TreeNode>(out var sc))
                {
                    sc.tree = this;
                }
            });
        }

        private void Start()
        {
            // 因为使用了LineRender,所以自定义渲染顺序
            var baseOrder = transform.parent.parent.GetComponent<Canvas>().sortingOrder;
            _lines.ForEach(o =>
            {
                if (o.TryGetComponent<LineRenderer>(out var sc))
                {
                    sc.sortingOrder = baseOrder + 1;
                }
            });

            _points.ForEach(o =>
            {
                if (o.TryGetComponent<Canvas>(out var sc))
                {
                    sc.sortingOrder = baseOrder + 2;
                }
            });
        }


        #endregion


        #region 对外接口

        /// <summary>
        /// 查找到节点数上的某个放头像的位置
        /// </summary>
        internal IAdsorber GetTreeNode(string v)
        {
            foreach (var it in _points)
            {
                if (it.name == v)
                {
                    return it.GetComponent<IAdsorber>();
                }
            }
            return null;
        }

        /// <summary>
        /// 所有的头像依次闪烁
        /// </summary>
        internal void BlinkAllAvatars(GameManager gameMgr, Action<object> complete)
        {
            var avatars = transform.GetComponentsInChildren<IAdsorbable>();
            Array.Sort(avatars, (a, b) => { return UnityEngine.Random.Range(0, 1f) > 0.5 ? -1 : 1; });

            var seq = DOTween.Sequence();

            foreach (var it in avatars)
            {
                seq.AppendCallback(() => { it.BlinkAllAvatars(); });
                seq.AppendInterval(UnityEngine.Random.Range(0.2f, 0.3f));
            }

            seq.AppendInterval(1.5f);
            seq.AppendCallback(() => { complete?.Invoke(null); });
        }

        /// <summary>
        /// 跳转到某个小节
        /// </summary>
        /// <param name="gameMgr"></param>
        /// <param name="onScale"></param>
        /// <param name="screenPos">小节显示在屏幕上的位置</param>
        internal void SetSummary(GameManager gameMgr, Action<Vector3, float> onScale, Action<object> complete)
        {
            // 显示或隐藏对应的点位
            ShowOrHideSomeNode(gameMgr);

            // 动画
            var seq = DOTween.Sequence();
            seq.AppendInterval(0.3f);

            var move = _root.Find("move" + gameMgr.SubLevelData.Id);
            if (move != null)
            {
                var src = transform.GetComponent<RectTransform>();
                var to = move.GetComponent<RectTransform>();

                seq.Append(DOTween.To(() => src.anchoredPosition3D, x => src.anchoredPosition3D = x, to.anchoredPosition3D, 1f));
                seq.Join(transform.DOScale(to.localScale, 1f));
                // 
                onScale?.Invoke(to.localScale, 1f);
            }

            seq.AppendCallback(() => { complete?.Invoke(null); });
        }

        /// <summary>
        /// 扣血动画
        /// </summary>
        /// <param name="posName"></param>
        internal void DoBloodReduceAni(string posName)
        {
            return;/*美术做动画了*/
            _points.ForEach(o =>
            {
                if (o.name != posName)
                {
                    return;
                }

                FlyHurt.NewFlyHurt(o.transform, new Vector3(0, 128, 0));
            });
        }

        /// <summary>
        /// 全部展示
        /// </summary>
        /// <param name="gameMgr"></param>
        /// <param name="complete"></param>
        internal void ShowAll(GameManager gameMgr, Action<object> complete)
        {
            // 显示全部的头像和连线

            var all = gameMgr.LevelData.GetUsedItemsName();

            _lines.ForEach(sc =>
            {
                if (all.Contains(sc.name))
                {
                    sc.gameObject.SetActive(true);
                    ColorUtility.TryParseHtmlString("#273542", out var color);
                    sc.startColor = color;
                    sc.endColor = color;
                }
            });
            _points.ForEach(sc =>
            {
                if (all.Contains(sc.name))
                {
                    sc.gameObject.SetActive(true);
                }
            });

            // 动画
            var seq = DOTween.Sequence();
            seq.AppendInterval(0.3f);
            var move = _root.Find("level" + gameMgr.LevelData.Id);
            if (move != null)
            {
                var src = transform.GetComponent<RectTransform>();
                var to = move.GetComponent<RectTransform>();

                seq.Append(DOTween.To(() => src.anchoredPosition3D, x => src.anchoredPosition3D = x, to.anchoredPosition3D, 1f));
                seq.Join(transform.DOScale(to.localScale, 1f));
            }

            seq.AppendCallback(() => { complete?.Invoke(null); });
        }

        #endregion


        #region 自身功能


        /// <summary>
        /// 根据sub_level表中配置显示或者隐藏一些内容
        /// </summary>
        /// <param name="gameMgr"></param>
        private void ShowOrHideSomeNode(GameManager gameMgr)
        {
            // 点位
            var show1 = gameMgr.SubLevelData.Display_People_Name_Unity.Split(',');
            var show2 = gameMgr.SubLevelData.Miss_People_Name_Unity.Split(',');
            foreach (var point in _points)
            {
                if (Array.Exists(show1, s => s == point.name) || Array.Exists(show2, s => s == point.name))
                {
                    point.gameObject.SetActive(true);
                }
                else
                {
                    point.gameObject.SetActive(false);
                }
            }

            // 线段
            var show3 = gameMgr.SubLevelData.Display_Line.Split(',');
            var gray = gameMgr.SubLevelData.Miss_Line.Split(',');

            foreach (var line in _lines)
            {
                if (Array.Exists(show3, s => s == line.name))
                {
                    if (line.TryGetComponent<LineRenderer>(out var sc))
                    {
                        ColorUtility.TryParseHtmlString("#273542", out var color);
                        sc.startColor = color;
                        sc.endColor = color;
                    }
                }
                else if (Array.Exists(gray, s => s == line.name))
                {
                    if (line.TryGetComponent<LineRenderer>(out var sc))
                    {
                        ColorUtility.TryParseHtmlString("#968d92", out var color);
                        sc.startColor = color;
                        sc.endColor = color;
                    }
                }
                else
                {
                    line.gameObject.SetActive(false);
                    continue;
                }

                line.gameObject.SetActive(true);
            }

            // 人物
            var avatars = gameMgr.SubLevelData.GetDisplayPeopleAvatarCfg();
            var pos = gameMgr.SubLevelData.GetDisplayPeople();

            // 新增(如果有性能问题,再考虑协程)
            foreach (var avatar in avatars)
            {
                if (LoadedPeople.Contains(avatar.Id))
                {
                    continue;
                }
                LoadedPeople.Add(avatar.Id);

                ShareIt.Instance.PoolManager.Pop("Assets/GameMain/Entities/Avatar.prefab", obj =>
                {
                    if (obj == null || !obj.TryGetComponent<IAdsorbable>(out var sc))
                    {
                        return;
                    }

                    var pt = GetTreeNode(pos[avatar.Id]);
                    obj.transform.SetParent(pt.Transform);
                    obj.transform.localScale = Vector3.one;
                    obj.transform.localPosition = new Vector3(0, -26, 0);
                    sc.Init(avatar, null);
                    sc.SetColliderEnable(false);
                    pt.SetItem(sc, true);
                });
            }
        }

        #endregion
    }
}