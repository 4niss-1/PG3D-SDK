namespace ZeroFormatter.Segments;

internal class GroupingSegment`3 : IGrouping<TKey, TElement>, IEnumerable<TElement>, IEnumerable, IList<TElement>, ICollection<TElement>, IZeroFormatterSegment
{
	internal TKey key; //Field offset: 0x0
	internal int hashCode; //Field offset: 0x0
	internal IList<TElement> elements; //Field offset: 0x0
	internal DirtyTracker tracker; //Field offset: 0x0
	private ArraySegment<byte> originalBytes; //Field offset: 0x0

	public TKey Key
	{
		 get { } //Length: 168
	}

	private int System.Collections.Generic.ICollection<TElement>.Count
	{
		 get { } //Length: 111
	}

	private bool System.Collections.Generic.ICollection<TElement>.IsReadOnly
	{
		 get { } //Length: 3
	}

	private TElement System.Collections.Generic.IList<TElement>.Item
	{
		 get { } //Length: 528
		 set { } //Length: 57
	}

	private GroupingSegment`3() { }

	internal GroupingSegment`3(TKey key, int hashCode) { }

	internal void Add(TElement element) { }

	public bool CanDirectCopy() { }

	internal static GroupingSegment<TTypeResolver, TKey, TElement> Create(DirtyTracker tracker, byte[] bytes, int offset, out int byteSize) { }

	public TKey get_Key() { }

	public ArraySegment<byte> GetBufferReference() { }

	public IEnumerator<TElement> GetEnumerator() { }

	public int Serialize(ref byte[] bytes, int offset) { }

	private void System.Collections.Generic.ICollection<TElement>.Add(TElement item) { }

	private void System.Collections.Generic.ICollection<TElement>.Clear() { }

	private bool System.Collections.Generic.ICollection<TElement>.Contains(TElement item) { }

	private void System.Collections.Generic.ICollection<TElement>.CopyTo(TElement[] array, int arrayIndex) { }

	private int System.Collections.Generic.ICollection<TElement>.get_Count() { }

	private bool System.Collections.Generic.ICollection<TElement>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<TElement>.Remove(TElement item) { }

	private TElement System.Collections.Generic.IList<TElement>.get_Item(int index) { }

	private int System.Collections.Generic.IList<TElement>.IndexOf(TElement item) { }

	private void System.Collections.Generic.IList<TElement>.Insert(int index, TElement item) { }

	private void System.Collections.Generic.IList<TElement>.RemoveAt(int index) { }

	private void System.Collections.Generic.IList<TElement>.set_Item(int index, TElement value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
