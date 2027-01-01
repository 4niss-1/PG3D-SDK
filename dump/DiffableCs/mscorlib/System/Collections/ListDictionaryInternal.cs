namespace System.Collections;

[DefaultMember("Item")]
internal class ListDictionaryInternal : IDictionary, ICollection, IEnumerable
{
	private class DictionaryNode
	{
		public object key; //Field offset: 0x10
		public object value; //Field offset: 0x18
		public DictionaryNode next; //Field offset: 0x20

		public DictionaryNode() { }

	}

	private class NodeEnumerator : IDictionaryEnumerator, IEnumerator
	{
		private ListDictionaryInternal list; //Field offset: 0x10
		private DictionaryNode current; //Field offset: 0x18
		private int version; //Field offset: 0x20
		private bool start; //Field offset: 0x24

		public object Current
		{
			 get { } //Length: 204
		}

		public DictionaryEntry Entry
		{
			 get { } //Length: 150
		}

		public object Key
		{
			 get { } //Length: 106
		}

		public object Value
		{
			 get { } //Length: 106
		}

		public NodeEnumerator(ListDictionaryInternal list) { }

		public object get_Current() { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private class NodeKeyValueCollection : ICollection, IEnumerable
	{
		private class NodeKeyValueEnumerator : IEnumerator
		{
			private ListDictionaryInternal list; //Field offset: 0x10
			private DictionaryNode current; //Field offset: 0x18
			private int version; //Field offset: 0x20
			private bool isKeys; //Field offset: 0x24
			private bool start; //Field offset: 0x25

			public object Current
			{
				 get { } //Length: 121
			}

			public NodeKeyValueEnumerator(ListDictionaryInternal list, bool isKeys) { }

			public object get_Current() { }

			public bool MoveNext() { }

			public void Reset() { }

		}

		private ListDictionaryInternal list; //Field offset: 0x10
		private bool isKeys; //Field offset: 0x18

		private int System.Collections.ICollection.Count
		{
			 get { } //Length: 53
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 3
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 115
		}

		public NodeKeyValueCollection(ListDictionaryInternal list, bool isKeys) { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private int System.Collections.ICollection.get_Count() { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private DictionaryNode head; //Field offset: 0x10
	private int version; //Field offset: 0x18
	private int count; //Field offset: 0x1C
	private object _syncRoot; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 4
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
		 get { } //Length: 3
	}

	public object Item
	{
		 get { } //Length: 204
		 set { } //Length: 399
	}

	public ICollection Keys
	{
		 get { } //Length: 100
	}

	public object SyncRoot
	{
		 get { } //Length: 104
	}

	public ICollection Values
	{
		 get { } //Length: 100
	}

	public ListDictionaryInternal() { }

	public void Add(object key, object value) { }

	public void Clear() { }

	public bool Contains(object key) { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public bool get_IsFixedSize() { }

	public bool get_IsReadOnly() { }

	public bool get_IsSynchronized() { }

	public object get_Item(object key) { }

	public ICollection get_Keys() { }

	public object get_SyncRoot() { }

	public ICollection get_Values() { }

	public IDictionaryEnumerator GetEnumerator() { }

	public void Remove(object key) { }

	public void set_Item(object key, object value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
