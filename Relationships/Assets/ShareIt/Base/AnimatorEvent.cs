using System;
using UnityEngine;

namespace ShareIt.Base
{
    /// <summary>
    /// 动画播放完毕监听
    /// 示例： var sc = gameObject.AddComponent(typeof(ShareIt.Base.AnimatorEvent));
    /// sc.SetCallBack(xxxFunction);
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AnimatorEvent : MonoBehaviour
    {
        /// <summary>
        /// 动画播放完毕执行
        /// </summary>
        private Action<AnimatorStateInfo> _onPlayEndCallback;

        /// <summary>
        /// 设置动画播放完毕的回调事件
        /// </summary>
        /// <param name="onPlayEndCallback"></param>
        public void SetCallBack(Action<AnimatorStateInfo> onPlayEndCallback)
        {
            _onPlayEndCallback = onPlayEndCallback;
        }

        /// <summary>
        /// 动画播放完毕 /* 动画文件中的结束事件需要命名为 OnPlayEnd */
        /// </summary>
        private void OnPlayEnd()
        {
            var anim = GetComponent<Animator>();
            if (anim == null)
            {
                return;
            }

            var sc = anim.GetCurrentAnimatorStateInfo(0);
            _onPlayEndCallback?.Invoke(sc);
        }
    }
}