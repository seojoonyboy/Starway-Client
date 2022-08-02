using System;
using System.Collections.Generic;

namespace com.snowballs.SWHJ.Ext.Event
{
    public static class BroadcastTunnel<K, V>
    {
        private static Dictionary<K, List<Action<V>>> dict;

        public static void Notify(K key, V arg)
        {
            if (dict != null)
            {
                List<Action<V>> list;
                if (dict.TryGetValue(key, out list))
                {
                    foreach (Action<V> action in list)
                    {
                        action(arg);
                    }
                }
            }
        }

        public static void Add(K key, Action<V> receiver)
        {
            if (dict == null)
                dict = new Dictionary<K, List<Action<V>>>();

            List<Action<V>> list;
            if (!dict.TryGetValue(key, out list))
                dict.Add(key, list = new List<Action<V>>());
            
            list.Add(receiver);
        }

        public static void Remove(K key, Action<V> value)
        {
            if(dict == null) return;

            List<Action<V>> list;
            if (!dict.TryGetValue(key, out list)) return;

            list.Remove(value);
            if (list.Count == 0) dict.Remove(key);
            if (dict.Count == 0) dict = null;
        }

        public static void RemoveAll()
        {
            if(dict == null) return;
            
            dict.Clear();
            dict = null;
        }
    }
}
