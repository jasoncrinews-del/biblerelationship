using System;
using ShareIt.Base;

namespace CasualFramework
{
    public class MessageManager
    {
        public static void Register(MessageId id, Action handler)
        {
            MessageMgr.Register((int)id, handler);
        }

        public static void Unregister(MessageId id, Action handler)
        {
            MessageMgr.Unregister((int)id, handler);
        }

        public static void Fire(MessageId id)
        {
            MessageMgr.Fire((int)id);
        }

        public static void Clear()
        {
            MessageMgr.Clear();
        }
    }

    public class MessageManager<T>
    {
        public static void Register(MessageId id, Action<T> handler)
        {
            MessageMgr<T>.Register((int)id, handler);
        }

        public static void Unregister(MessageId id, Action<T> handler)
        {
            MessageMgr<T>.Unregister((int)id, handler);
        }

        public static void Fire(MessageId id, T arg)
        {
            MessageMgr<T>.Fire((int)id, arg);
        }

        public static void Clear()
        {
            MessageMgr<T>.Clear();
        }
    }

    public class MessageManager<T, U>
    {
        public static void Register(MessageId id, Action<T, U> handler)
        {
            MessageMgr<T, U>.Register((int)id, handler);
        }

        public static void Unregister(MessageId id, Action<T, U> handler)
        {
            MessageMgr<T, U>.Unregister((int)id, handler);
        }

        public static void Fire(MessageId id, T arg, U arg2)
        {
            MessageMgr<T, U>.Fire((int)id, arg, arg2);
        }

        public static void Clear()
        {
            MessageMgr<T, U>.Clear();
        }
    }
}