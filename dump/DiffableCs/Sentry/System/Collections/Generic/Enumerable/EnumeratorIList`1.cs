namespace System.Collections.Generic.Enumerable;

[Nullable(0)]
[NullableContext(1)]
internal struct EnumeratorIList`1 : IEnumerator<T>, IEnumerator, IDisposable
{
	private readonly IList<T> _list; //Field offset: 0x0
	private int _index; //Field offset: 0x0

	public T Current
	{
		 get { } //Length: 200
	}

	[Nullable(2)]
	private object System.Collections.IEnumerator.Current
	{
		[NullableContext(2)]
		 get { } //Length: 54
	}

	public EnumeratorIList`1(IList<T> list) { }

	public void Dispose() { }

	public T get_Current() { }

	public bool MoveNext() { }

	public void Reset() { }

	[NullableContext(2)]
	private object System.Collections.IEnumerator.get_Current() { }

}
