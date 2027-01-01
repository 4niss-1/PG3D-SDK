namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class ConcurrentQueueLite`1 : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{
	private readonly List<T> _queue; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 154
	}

	public bool IsEmpty
	{
		 get { } //Length: 34
	}

	public ConcurrentQueueLite`1() { }

	public void Enqueue(T item) { }

	public int get_Count() { }

	public bool get_IsEmpty() { }

	public IEnumerator<T> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[NullableContext(2)]
	public bool TryDequeue(out T item) { }

	[NullableContext(2)]
	public bool TryPeek(out T item) { }

}
