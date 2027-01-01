namespace ZeroFormatter.Segments;

[DefaultMember("Item")]
internal abstract class ListSegment`2 : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__22 : IEnumerator<T>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		public ListSegment<TTypeResolver, T> <>4__this; //Field offset: 0x0
		private int <i>5__1; //Field offset: 0x0

		private T System.Collections.Generic.IEnumerator<T>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 4
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 41
		}

		[DebuggerHidden]
		public <GetEnumerator>d__22(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	protected readonly ArraySegment<byte> originalBytes; //Field offset: 0x0
	protected readonly Formatter<TTypeResolver, T> formatter; //Field offset: 0x0
	protected DirtyTracker tracker; //Field offset: 0x0
	protected int length; //Field offset: 0x0
	protected T[] cache; //Field offset: 0x0
	protected bool[] isCached; //Field offset: 0x0
	protected bool isAllCached; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 4
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public abstract T Item
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal ListSegment`2(DirtyTracker tracker, int length) { }

	public ListSegment`2(DirtyTracker tracker, ArraySegment<byte> originalBytes, int length) { }

	public void Add(T item) { }

	protected void CacheAllWhenNotYet() { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	protected void CreateCacheWhenNotYet() { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public abstract T get_Item(int index) { }

	public IEnumerator<T> GetEnumerator() { }

	protected abstract int GetOffset(int index) { }

	public int IndexOf(T item) { }

	public void Insert(int index, T item) { }

	public bool Remove(T item) { }

	public void RemoveAt(int index) { }

	public abstract void set_Item(int index, T value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
