namespace System.Collections.Immutable;

[NullableContext(1)]
internal interface IImmutableDictionary`2 : IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
{

}
