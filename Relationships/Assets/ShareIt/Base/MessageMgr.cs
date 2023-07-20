using System;
using System.Collections.Generic;

namespace ShareIt.Base
{
    public sealed class MessageMgr
    {
        private static readonly Dictionary<int, LinkedList<Action>> HandlerList = new();

        public static void Register(int id, Action handler)
        {
            if (!HandlerList.TryGetValue(id, out var linkedList))
            {
                linkedList = new LinkedList<Action>();
                linkedList.AddLast(handler);
                HandlerList.Add(id, linkedList);
            }
            else if (!linkedList.Contains(handler))
            {
                linkedList.AddLast(handler);
            }
        }

        public static void Unregister(int id, Action handler)
        {
            if (HandlerList.TryGetValue(id, out var linkedList))
            {
                linkedList.Remove(handler);
            }
        }

        public static void Fire(int id)
        {
            if (HandlerList.TryGetValue(id, out var linkedList) && linkedList.Count > 0)
            {
                LinkedListNode<Action> next;
                for (var linkedListNode = linkedList.First;
                     linkedListNode != null;
                     linkedListNode = next)
                {
                    next = linkedListNode.Next;
                    linkedListNode.Value();
                }
            }
        }

        public static void Clear()
        {
            HandlerList.Clear();
        }
    }

    public sealed class MessageMgr<T>
    {
        private static readonly Dictionary<int, LinkedList<Action<T>>> HandlerList = new();

        public static void Register(int id, Action<T> handler)
        {
            if (!HandlerList.TryGetValue(id, out var linkedList))
            {
                linkedList = new LinkedList<Action<T>>();
                linkedList.AddLast(handler);
                HandlerList.Add(id, linkedList);
            }
            else if (!linkedList.Contains(handler))
            {
                linkedList.AddLast(handler);
            }
        }

        public static void Unregister(int id, Action<T> handler)
        {
            if (HandlerList.TryGetValue(id, out var linkedList))
            {
                linkedList.Remove(handler);
            }
        }

        public static void Fire(int id, T arg)
        {
            if (HandlerList.TryGetValue(id, out var linkedList) && linkedList.Count > 0)
            {
                LinkedListNode<Action<T>> next;
                for (var linkedListNode = linkedList.First;
                     linkedListNode != null;
                     linkedListNode = next)
                {
                    next = linkedListNode.Next;
                    linkedListNode.Value(arg);
                }
            }
        }

        public static void Clear()
        {
            HandlerList.Clear();
        }
    }

    public sealed class MessageMgr<T, U>
    {
        private static readonly Dictionary<int, LinkedList<Action<T, U>>> HandlerList = new();

        public static void Register(int id, Action<T, U> handler)
        {
            if (!HandlerList.TryGetValue(id, out var linkedList))
            {
                linkedList = new LinkedList<Action<T, U>>();
                linkedList.AddLast(handler);
                HandlerList.Add(id, linkedList);
            }
            else if (!linkedList.Contains(handler))
            {
                linkedList.AddLast(handler);
            }
        }

        public static void Unregister(int id, Action<T, U> handler)
        {
            if (HandlerList.TryGetValue(id, out var linkedList))
            {
                linkedList.Remove(handler);
            }
        }

        public static void Fire(int id, T arg, U arg2)
        {
            if (HandlerList.TryGetValue(id, out var linkedList) && linkedList.Count > 0)
            {
                LinkedListNode<Action<T, U>> next;
                for (var linkedListNode = linkedList.First;
                     linkedListNode != null;
                     linkedListNode = next)
                {
                    next = linkedListNode.Next;
                    linkedListNode.Value(arg, arg2);
                }
            }
        }

        public static void Clear()
        {
            HandlerList.Clear();
        }
    }
}