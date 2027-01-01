//Type is in global namespace

[DefaultMember("Item")]
internal class ListWithEvents`1 : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	private List<T> m_List; //Field offset: 0x0
	[CompilerGenerated]
	private Action<T> OnElementAdded; //Field offset: 0x0
	[CompilerGenerated]
	private Action<T> OnElementRemoved; //Field offset: 0x0

	public event Action<T> OnElementAdded
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public event Action<T> OnElementRemoved
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public int Count
	{
		 get { } //Length: 26
	}

	public bool IsReadOnly
	{
		 get { } //Length: 73
	}

	public T Item
	{
		 get { } //Length: 42
		 set { } //Length: 191
	}

	public ListWithEvents`1() { }

	public void Add(T item) { }

	[CompilerGenerated]
	public void add_OnElementAdded(Action<T> value) { }

	[CompilerGenerated]
	public void add_OnElementRemoved(Action<T> value) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public T get_Item(int index) { }

	public IEnumerator<T> GetEnumerator() { }

	public int IndexOf(T item) { }

	public void Insert(int index, T item) { }

	private void InvokeAdded(T element) { }

	private void InvokeRemoved(T element) { }

	public bool Remove(T item) { }

	[CompilerGenerated]
	public void remove_OnElementAdded(Action<T> value) { }

	[CompilerGenerated]
	public void remove_OnElementRemoved(Action<T> value) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, T value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
