using System;
using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts.FamilyTree.Entities
{
    public class FlyHurt : MonoBehaviour
    {
        /// <summary>
        /// 
        /// </summary>
        public static void NewFlyHurt(Transform parent, Vector3 offset = default, Action<FlyHurt> loaded = null)
        {
            ShareIt.Instance.PoolManager.Pop("Assets/GameMain/Entities/FlyHurt.prefab", obj =>
            {
                if (obj == null || !obj.TryGetComponent<FlyHurt>(out var sc))
                {
                    loaded?.Invoke(null);
                    return;
                }

                sc.DoFly(parent, offset);
                loaded?.Invoke(sc);
            });
        }

        private void DoFly(Transform parent, Vector3 offset)
        {
            transform.SetParent(parent);
            transform.localPosition = offset;
            transform.localScale = Vector3.one;

            transform.DOKill();
            var seq = DOTween.Sequence();
            seq.Append(transform.DOLocalMoveY(offset.y + 50f, 0.2f));
            seq.AppendInterval(0.3f);
            seq.AppendCallback(() => { ShareIt.Instance.PoolManager.Push(gameObject); });
        }
    }
}