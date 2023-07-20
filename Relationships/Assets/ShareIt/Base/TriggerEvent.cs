using System;
using UnityEngine;
using UnityEngine.Assertions;

namespace ShareIt.Base
{
    /// <summary>
    /// 碰撞事件监听
    /// 示例： var sc = gameObject.AddComponent(typeof(ShareIt.Base.TriggerEvent));
    /// sc.SetOnTriggerEnterEvent(xxxFunction);
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TriggerEvent : MonoBehaviour
    {
        // 顶级节点; 该脚本可能挂在人的四肢上面,那么人就是顶级节点
        public Transform RootNode;

        // 
        private Action<Collider, Transform> _onTriggerEnterEvent;

        // 
        private Action<Collider, Transform> _onTriggerExitEvent;

        // 设置碰撞发生时的回调事件
        public void SetOnTriggerEnterEvent(Action<Collider, Transform> action)
        {
            _onTriggerEnterEvent = action;
        }

        // 设置碰撞离开时的回调事件
        public void SetOnTriggerExitEvent(Action<Collider, Transform> action)
        {
            _onTriggerExitEvent = action;
        }

        private void OnTriggerEnter(Collider other)
        {
            // 触发条件
            // 1.两个物体都必须有碰撞器（Collider）组件；
            // 2.其中一个物体的碰撞器（Collider）的IsTrigger属性必须勾上
            // 3.如果是一个运动的物体（如子弹）去碰撞一个静止的物体，则刚体（Rigidbody）组件必须加在运动的物体上，否则无法触发OnOnTriggerEnter函数。
            // 4.两个对象要么都收到碰撞事件，要么都收到触发事件，不会出现一个收到触发事件，一个收到碰撞事件的情况。

            Assert.IsNotNull(RootNode);
            _onTriggerEnterEvent?.Invoke(other, RootNode);
        }

        private void OnTriggerStay(Collider other)
        {
        }

        private void OnTriggerExit(Collider other)
        {
            Assert.IsNotNull(RootNode);
            _onTriggerExitEvent?.Invoke(other, RootNode);
        }
    }
}