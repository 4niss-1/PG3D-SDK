namespace ZeroFormatter.Segments;

[DefaultMember("Item")]
internal class LookupSegment`3 : ILookup<TKey, TElement>, IEnumerable<IGrouping<TKey, TElement>>, IEnumerable, ILazyLookup<TKey, TElement>, IZeroFormatterSegment
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__14 : IEnumerator<IGrouping<TKey, TElement>>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private IGrouping<TKey, TElement> <>2__current; //Field offset: 0x0
		public LookupSegment<TTypeResolver, TKey, TElement> <>4__this; //Field offset: 0x0
		private int <i>5__1; //Field offset: 0x0
		private IEnumerator<GroupingSegment<TTypeResolver, TKey, TElement>> <>7__wrap1; //Field offset: 0x0

		private IGrouping<TKey, TElement> System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey,TElement>>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetEnumerator>d__14(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IGrouping<TKey, TElement> System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey,TElement>>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static TElement[] EmptyArray; //Field offset: 0x0
	private readonly IEqualityComparer<TKey> comparer; //Field offset: 0x0
	private int count; //Field offset: 0x0
	private IList<IList<GroupingSegment<TTypeResolver, TKey, TElement>>> groupings; //Field offset: 0x0
	internal DirtyTracker tracker; //Field offset: 0x0
	private ArraySegment<byte> originalBytes; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 4
	}

	public IEnumerable<TElement> Item
	{
		 get { } //Length: 365
	}

	private static LookupSegment`3() { }

	internal LookupSegment`3(ILookup<TKey, TElement> source) { }

	private LookupSegment`3() { }

	public bool CanDirectCopy() { }

	public bool Contains(TKey key) { }

	public static LookupSegment<TTypeResolver, TKey, TElement> Create(DirtyTracker tracker, byte[] bytes, int offset, out int byteSize) { }

	public int get_Count() { }

	public IEnumerable<TElement> get_Item(TKey key) { }

	public ArraySegment<byte> GetBufferReference() { }

	public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator() { }

	private GroupingSegment<TTypeResolver, TKey, TElement> GetGrouping(TKey key, bool create) { }

	public int Serialize(ref byte[] bytes, int offset) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
