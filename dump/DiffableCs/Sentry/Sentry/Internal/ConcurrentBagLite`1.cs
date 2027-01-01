namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class ConcurrentBagLite`1 : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{
	private readonly List<T> _items; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 154
	}

	public ConcurrentBagLite`1() { }

	public ConcurrentBagLite`1(IEnumerable<T> collection) { }

	public void Add(T item) { }

	public void Clear() { }

	public int get_Count() { }

	public IEnumerator<T> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
