namespace Sentry.Internal;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal class AutoClearingList`1 : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	private readonly IList<T> _list; //Field offset: 0x0
	private bool _clearOnNextAdd; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 70
	}

	public bool IsReadOnly
	{
		 get { } //Length: 73
	}

	public T Item
	{
		 get { } //Length: 184
		 set { } //Length: 106
	}

	public AutoClearingList`1(IEnumerable<T> initialItems, bool clearOnNextAdd) { }

	public void Add(T item) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public T get_Item(int index) { }

	public IEnumerator<T> GetEnumerator() { }

	public int IndexOf(T item) { }

	public void Insert(int index, T item) { }

	public bool Remove(T item) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, T value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
