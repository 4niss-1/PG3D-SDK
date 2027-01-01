namespace Sentry.Internal;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal struct GrowableArray`1 : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
{
	[Nullable(0)]
	public struct GrowableArrayEnumerator : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int cur; //Field offset: 0x0
		private int end; //Field offset: 0x0
		private T[] array; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 112
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 112
		}

		internal GrowableArrayEnumerator(GrowableArray<T> growableArray) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private T[] array; //Field offset: 0x0
	private int arrayLength; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 4
	}

	public T Item
	{
		 get { } //Length: 42
	}

	public int get_Count() { }

	public T get_Item(int index) { }

	public IEnumerator<T> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override string ToString() { }

}
