namespace ZeroFormatter.Segments;

[DefaultMember("Item")]
internal sealed class DictionarySegment`3 : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IZeroFormatterSegment, ILazyDictionary<TKey, TValue>
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__38 : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x0
		private KeyValuePair<TKey, TValue> <>2__current; //Field offset: 0x0
		public DictionarySegment<TTypeResolver, TKey, TValue> <>4__this; //Field offset: 0x0
		private int <index>5__1; //Field offset: 0x0

		private KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 172
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 173
		}

		[DebuggerHidden]
		public <GetEnumerator>d__38(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private int count; //Field offset: 0x0
	private IList<int> buckets; //Field offset: 0x0
	private IList<DictionaryEntry<TTypeResolver, TKey, TValue>> entries; //Field offset: 0x0
	private int freeCount; //Field offset: 0x0
	private int freeList; //Field offset: 0x0
	private DirtyTracker tracker; //Field offset: 0x0
	private ArraySegment<byte> originalBytes; //Field offset: 0x0
	private readonly IEqualityComparer<TKey> comparer; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 7
	}

	public TValue Item
	{
		 get { } //Length: 531
		 set { } //Length: 408
	}

	public IEnumerable<TKey> Keys
	{
		 get { } //Length: 73
	}

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		 get { } //Length: 3
	}

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		 get { } //Length: 73
	}

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		 get { } //Length: 73
	}

	public IEnumerable<TValue> Values
	{
		 get { } //Length: 73
	}

	internal DictionarySegment`3(DirtyTracker tracker, int size) { }

	private DictionarySegment`3(DirtyTracker tracker, ArraySegment<byte> originalBytes) { }

	public void Add(TKey key, TValue value) { }

	public bool CanDirectCopy() { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public bool ContainsValue(TValue value) { }

	private void CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	internal static DictionarySegment<TTypeResolver, TKey, TValue> Create(DirtyTracker tracker, byte[] bytes, int offset, out int byteSize) { }

	private int FindEntry(TKey key) { }

	public int get_Count() { }

	public TValue get_Item(TKey key) { }

	public IEnumerable<TKey> get_Keys() { }

	public IEnumerable<TValue> get_Values() { }

	public ArraySegment<byte> GetBufferReference() { }

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }

	private void Insert(TKey key, TValue value, bool add) { }

	public bool Remove(TKey key) { }

	private void Resize(int newSize) { }

	private void Resize() { }

	public int Serialize(ref byte[] bytes, int offset) { }

	public void set_Item(TKey key, TValue value) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	private IEnumerator<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetValue(TKey key, out TValue value) { }

}
