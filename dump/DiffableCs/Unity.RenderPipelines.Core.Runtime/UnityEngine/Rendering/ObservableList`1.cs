namespace UnityEngine.Rendering;

[DefaultMember("Item")]
public class ObservableList`1 : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	private List<T> m_List; //Field offset: 0x0
	private readonly Comparison<T> m_Comparison; //Field offset: 0x0
	[CompilerGenerated]
	private ListChangedEventHandler<T> ItemAdded; //Field offset: 0x0
	[CompilerGenerated]
	private ListChangedEventHandler<T> ItemRemoved; //Field offset: 0x0

	public event ListChangedEventHandler<T> ItemAdded
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public event ListChangedEventHandler<T> ItemRemoved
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
		 get { } //Length: 3
	}

	public T Item
	{
		 get { } //Length: 42
		 set { } //Length: 215
	}

	public ObservableList`1(IEnumerable<T> collection, Comparison<T> comparison = null) { }

	public ObservableList`1(int capacity, Comparison<T> comparison = null) { }

	public ObservableList`1() { }

	public void Add(T[] items) { }

	public void Add(T item) { }

	[CompilerGenerated]
	public void add_ItemAdded(ListChangedEventHandler<T> value) { }

	[CompilerGenerated]
	public void add_ItemRemoved(ListChangedEventHandler<T> value) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public T get_Item(int index) { }

	public IEnumerator<T> GetEnumerator() { }

	public int IndexOf(T item) { }

	public void Insert(int index, T item) { }

	private void OnEvent(ListChangedEventHandler<T> e, int index, T item) { }

	public bool Remove(T item) { }

	public int Remove(T[] items) { }

	[CompilerGenerated]
	public void remove_ItemAdded(ListChangedEventHandler<T> value) { }

	[CompilerGenerated]
	public void remove_ItemRemoved(ListChangedEventHandler<T> value) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, T value) { }

	private void Sort() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
