using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ShareIt.Base
{
    /// <summary>
    /// 滑动列表把事件透传给另外一个对象
    /// </summary>
    public class CustomScrollRect : ScrollRect
    {
        public delegate bool StopEventBubble();

        /// <summary>
        /// 是否阻止事件继续冒泡
        /// </summary>
        public StopEventBubble StopBubble;


        /// <summary>
        /// 事件想要透传的对象
        /// </summary>
        [SerializeField] private GameObject eventPassedTo;

        /// <summary>
        /// 开始拖拽
        /// </summary>
        /// <param name="eventData"></param>
        public override void OnBeginDrag(PointerEventData eventData)
        {
            if (eventPassedTo != null)
            {
                ExecuteEvents.Execute(eventPassedTo.gameObject, eventData, ExecuteEvents.beginDragHandler);
            }

            if (StopBubble != null && StopBubble())
            {
                return;
            }

            base.OnBeginDrag(eventData);
        }

        /// <summary>
        /// 拖拽进行中
        /// </summary>
        /// <param name="eventData"></param>
        public override void OnDrag(PointerEventData eventData)
        {
            if (eventPassedTo != null)
            {
                ExecuteEvents.Execute(eventPassedTo.gameObject, eventData, ExecuteEvents.dragHandler);
            }

            if (StopBubble != null && StopBubble())
            {
                return;
            }

            base.OnDrag(eventData);
        }

        /// <summary>
        /// 拖拽结束
        /// </summary>
        /// <param name="eventData"></param>
        public override void OnEndDrag(PointerEventData eventData)
        {
            if (eventPassedTo != null)
            {
                ExecuteEvents.Execute(eventPassedTo.gameObject, eventData, ExecuteEvents.endDragHandler);
            }

            if (StopBubble != null && StopBubble())
            {
                return;
            }

            base.OnEndDrag(eventData);
        }

        /// <summary>
        /// 滚动
        /// </summary>
        /// <param name="eventData"></param>
        public override void OnScroll(PointerEventData eventData)
        {
            if (eventPassedTo != null)
            {
                ExecuteEvents.Execute(eventPassedTo.gameObject, eventData, ExecuteEvents.scrollHandler);
            }

            if (StopBubble != null && StopBubble())
            {
                return;
            }

            base.OnScroll(eventData);
        }
    }

#if UNITY_EDITOR

    /// <summary>
    /// 扩展编辑器，否则不显示新加的属性
    /// </summary>
    [CustomEditor(typeof(CustomScrollRect))]
    public class CustomClassEditor : Editor
    {
    }

#endif
}