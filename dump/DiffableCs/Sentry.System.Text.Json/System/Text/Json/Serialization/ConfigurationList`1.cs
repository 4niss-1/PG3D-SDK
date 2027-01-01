namespace System.Text.Json.Serialization;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
[DebuggerTypeProxy(typeof(ConfigurationListDebugView))]
[DefaultMember("Item")]
internal abstract class ConfigurationList`1 : IList<TItem>, ICollection<TItem>, IEnumerable<TItem>, IEnumerable
{
	private sealed class ConfigurationListDebugView
	{

	}

	protected readonly List<TItem> _list; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 26
	}

	public abstract bool IsReadOnly
	{
		 get { } //Length: 0
	}

	public TItem Item
	{
		 get { } //Length: 65
		 set { } //Length: 155
	}

	public ConfigurationList`1(IEnumerable<TItem> source = null) { }

	public void Add(TItem item) { }

	public void Clear() { }

	public bool Contains(TItem item) { }

	public void CopyTo(TItem[] array, int arrayIndex) { }

	public int get_Count() { }

	public abstract bool get_IsReadOnly() { }

	public TItem get_Item(int index) { }

	public Enumerator<TItem> GetEnumerator() { }

	public int IndexOf(TItem item) { }

	public void Insert(int index, TItem item) { }

	protected abstract void OnCollectionModifying() { }

	public bool Remove(TItem item) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, TItem value) { }

	private IEnumerator<TItem> System.Collections.Generic.IEnumerable<TItem>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	protected virtual void ValidateAddedValue(TItem item) { }

}
