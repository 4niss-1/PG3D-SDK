namespace UnityEngine.UIElements;

[DefaultMember("Item")]
internal class ReadOnlyHierarchyViewModelList : IList, ICollection, IEnumerable
{
	private struct Enumerator : IEnumerator
	{
		private readonly HierarchyViewModel m_HierarchyViewModel; //Field offset: 0x0
		private Enumerator m_Enumerator; //Field offset: 0x8

		public object Current
		{
			 get { } //Length: 210
		}

		public Enumerator(HierarchyViewModel hierarchyViewModel) { }

		public object get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private readonly HierarchyViewModel m_HierarchyViewModel; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 29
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
		 get { } //Length: 62
	}

	public object Item
	{
		 get { } //Length: 139
		 set { } //Length: 62
	}

	public object SyncRoot
	{
		 get { } //Length: 62
	}

	public ReadOnlyHierarchyViewModelList(HierarchyViewModel viewModel) { }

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
