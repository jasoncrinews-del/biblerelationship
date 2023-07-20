using System;
using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using DG.Tweening;
using UnityEngine.UI;

public class EventTriggerListener : UnityEngine.EventSystems.EventTrigger, ICanvasRaycastFilter
{
    private RectTransform m_rect;

    public delegate void VoidDelegate(GameObject go);
    public VoidDelegate onClick;
    public VoidDelegate onOtherClick;
    public Action<GameObject, PointerEventData> onDown;
    public VoidDelegate onEnter;
    public VoidDelegate onExit;
    public Action<GameObject, PointerEventData> onUp;
    public VoidDelegate onSelect;
    public VoidDelegate onUpdateSelect;
    public VoidDelegate onDragEnd;
    public Action<GameObject, PointerEventData> onDrag;
    
    bool clickBreak = false;

    static public EventTriggerListener Get(GameObject go)
    {
        EventTriggerListener listener = go.GetComponent<EventTriggerListener>();
        if (listener == null) listener = go.AddComponent<EventTriggerListener>();
        return listener;
    }
    public override void OnPointerClick(PointerEventData eventData)
    {
        if (onOtherClick != null)
        {
            clickBreak = true;
            gameObject.GetComponent<RectTransform>().DOKill(true);
            if (m_rect == null)
                m_rect = GetComponent<RectTransform>();

            Tweener scaleOut = m_rect.DOScale(1.05f, 0.15f);
            Tweener scaleIn = m_rect.DOScale(1, 0.15f);
            Sequence seq = DOTween.Sequence();
            seq.Append(scaleOut);
            seq.Append(scaleIn);

            //seq.OnComplete(() =>
            //{
            clickBreak = false;
            onOtherClick(gameObject);
            //});
        }

        if (onClick != null)
        {
            clickBreak = true;
            gameObject.GetComponent<RectTransform>().DOKill(true);
            if (m_rect == null)
                m_rect = GetComponent<RectTransform>();

            Tweener scaleOut = m_rect.DOScale(1.05f, 0.15f).OnComplete(() =>
            {
                Tweener scaleIn = m_rect.DOScale(1, 0.15f);
            });
            
            clickBreak = false;
            onClick(gameObject);


        }
    }
    public override void OnPointerDown(PointerEventData eventData)
    {
        if (onDown != null) onDown(gameObject, eventData);
    }
    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (onEnter != null) onEnter(gameObject);
    }
    public override void OnPointerExit(PointerEventData eventData)
    {
        if (onExit != null) onExit(gameObject);
    }
    public override void OnPointerUp(PointerEventData eventData)
    {
        if (onUp != null) onUp(gameObject, eventData);
    }
    public override void OnSelect(BaseEventData eventData)
    {
        if (onSelect != null) onSelect(gameObject);
    }
    public override void OnUpdateSelected(BaseEventData eventData)
    {
        if (onUpdateSelect != null) onUpdateSelect(gameObject);
    }

    public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
    {
        if (clickBreak)
        {
            return false;
        }
        else
            return true;
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);
        if (onDragEnd != null)
            onDragEnd(gameObject);
    }

    public override void OnDrag(PointerEventData eventData)
    {
        base.OnDrag(eventData);
        if (onDrag != null)
            onDrag(gameObject, eventData);
    }
}