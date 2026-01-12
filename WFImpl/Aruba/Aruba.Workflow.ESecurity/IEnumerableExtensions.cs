using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity
{
    internal static class IEnumerableExtensions
    {

        [DebuggerStepThrough]
        public static IDictionary<TKey, TValue> ToDictionary<TItem, TKey, TValue>(
            this IEnumerable<TItem> seq,
            Func<TItem, TKey> keySelector,
            Func<TItem, TValue> valueSelector)
        {
            IDictionary<TKey, TValue> map = new Dictionary<TKey, TValue>();
            seq.Aggregate(map, (dict, item) =>
            {
                var key = keySelector(item);
                dict[key] = valueSelector(item);
                return dict;
            });

            return map;
        }

        [DebuggerStepThrough]
        public static IDictionary<TKey, IEnumerable<TInnerValue>> ToDictionaryAggregateOnDuplicateKey<TKey, TValue, TInnerValue>(
            this IEnumerable<TValue> seq,
            Func<TValue, TKey> keySelector,
            Func<TValue, TInnerValue> valueSelector)
        {
            return Enumerable.ToDictionary(seq.Aggregate(new Dictionary<TKey, List<TInnerValue>>(),
                                                         (dict, element) =>
                                                         {
                                                             var key = keySelector(element);
                                                             List<TInnerValue> list;
                                                             if(!dict.TryGetValue(key, out list))
                                                             {
                                                                 dict[key] = list = new List<TInnerValue>();
                                                             }
                                                             list.Add(valueSelector(element));
                                                             return dict;
                                                         })
                                              .Select(kvp => new KeyValuePair<TKey, IEnumerable<TInnerValue>>(kvp.Key, kvp.Value)),
                                           kvp => kvp.Key,
                                           kvp => kvp.Value);
        }

        [DebuggerStepThrough]
        public static IDictionary<TKey, IEnumerable<TValue>> ToDictionaryAggregateOnDuplicateKey<TKey, TValue>(
            this IEnumerable<TValue> seq,
            Func<TValue, TKey> keySelector)
        {
            return Enumerable.ToDictionary(seq.Aggregate(new Dictionary<TKey, List<TValue>>(),
                                                         (dict, element) =>
                                                         {
                                                             var key = keySelector(element);
                                                             List<TValue> list;
                                                             if(!dict.TryGetValue(key, out list))
                                                             {
                                                                 dict[key] = list = new List<TValue>();
                                                             }
                                                             list.Add(element);
                                                             return dict;
                                                         })
                                              .Select(kvp => new KeyValuePair<TKey, IEnumerable<TValue>>(kvp.Key, kvp.Value)),
                                           kvp => kvp.Key,
                                           kvp => kvp.Value);
        }

        [DebuggerStepThrough]
        public static IDictionary<TKey, TValue> ToDictionaryReplaceOnDuplicateKey<TKey, TValue>(
            this IEnumerable<TValue> seq,
            Func<TValue, TKey> keySelector)
        {
            return seq.Aggregate(new Dictionary<TKey, TValue>(), (dict, value) =>
            {
                dict[keySelector(value)] = value; return dict;
            });
        }

        [DebuggerStepThrough]
        public static IDictionary<TKey, TInnerValue> ToDictionaryReplaceOnDuplicateKey<TKey, TValue, TInnerValue>(
            this IEnumerable<TValue> seq,
            Func<TValue, TKey> keySelector,
            Func<TValue, TInnerValue> valueSelector)
        {
            return seq.Aggregate(new Dictionary<TKey, TInnerValue>(), (dict, value) =>
            {
                dict[keySelector(value)] = valueSelector(value); return dict;
            });
        }

    }
}
