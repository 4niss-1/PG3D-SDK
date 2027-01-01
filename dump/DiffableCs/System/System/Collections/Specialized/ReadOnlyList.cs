namespace System.Collections.Specialized;

[DefaultMember("Item")]
internal sealed class ReadOnlyList : IList, ICollection, IEnumerable
{
	private readonly IList _list; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 73
	}

	public bool IsFixedSize
	{
		 get { } //Length: 3
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public bool IsSynchronized
	{
		 get { } //Length: 73
	}

	public object Item
	{
		 get { } //Length: 84
		 set { } //Length: 78
	}

	public object SyncRoot
	{
		 get { } //Length: 73
	}

	internal ReadOnlyList(IList list) { }

	public int Add(object value) { }

	public void Clear() { }

	public bool Contains(object value) { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public bool get_IsFixedSize() { }

	public bool get_IsReadOnly() { }

	public bool get_IsSynchronized() { }

	public object get_Item(int index) { }

	public object get_SyncRoot() { }

	public IEnumerator GetEnumerator() { }

	public int IndexOf(object value) { }

	public void Insert(int index, object value) { }

	public void Remove(object value) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, object value) { }

}
