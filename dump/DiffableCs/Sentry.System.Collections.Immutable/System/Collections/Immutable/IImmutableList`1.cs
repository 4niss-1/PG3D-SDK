namespace System.Collections.Immutable;

[NullableContext(1)]
internal interface IImmutableList`1 : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
{

	public int IndexOf(T item, int index, int count, IEqualityComparer<T> equalityComparer) { }

}
