namespace System.Collections.Generic.Enumerable;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal struct EnumerableIList`1 : IEnumerable<T>, IEnumerable, IList<T>, ICollection<T>
{
	private readonly IList<T> _list; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 86
	}

	public bool IsReadOnly
	{
		 get { } //Length: 89
	}

	public T Item
	{
		 get { } //Length: 200
		 set { } //Length: 121
	}

	public EnumerableIList`1(IList<T> list) { }

	public void Add(T item) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public T get_Item(int index) { }

	public EnumeratorIList<T> GetEnumerator() { }

	public int IndexOf(T item) { }

	public void Insert(int index, T item) { }

	public static EnumerableIList<T> op_Implicit(List<T> list) { }

	public bool Remove(T item) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, T value) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
