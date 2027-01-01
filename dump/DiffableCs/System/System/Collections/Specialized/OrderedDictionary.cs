namespace System.Collections.Specialized;

[DefaultMember("Item")]
public class OrderedDictionary : IDictionary, ICollection, IEnumerable, ISerializable, IDeserializationCallback
{
	private class OrderedDictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		private int _objectReturnType; //Field offset: 0x10
		private IEnumerator _arrayEnumerator; //Field offset: 0x18

		public object Current
		{
			 get { } //Length: 523
		}

		public DictionaryEntry Entry
		{
			 get { } //Length: 269
		}

		public object Key
		{
			 get { } //Length: 131
		}

		public object Value
		{
			 get { } //Length: 132
		}

		internal OrderedDictionaryEnumerator(ArrayList array, int objectReturnType) { }

		public object get_Current() { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private class OrderedDictionaryKeyValueCollection : ICollection, IEnumerable
	{
		private ArrayList _objects; //Field offset: 0x10
		private bool _isKeys; //Field offset: 0x18

		private int System.Collections.ICollection.Count
		{
			 get { } //Length: 42
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 3
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 42
		}

		public OrderedDictionaryKeyValueCollection(ArrayList array, bool isKeys) { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private int System.Collections.ICollection.get_Count() { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private ArrayList _objectsArray; //Field offset: 0x10
	private Hashtable _objectsTable; //Field offset: 0x18
	private int _initialCapacity; //Field offset: 0x20
	private IEqualityComparer _comparer; //Field offset: 0x28
	private bool _readOnly; //Field offset: 0x30
	private object _syncRoot; //Field offset: 0x38
	private SerializationInfo _siInfo; //Field offset: 0x40

	public int Count
	{
		 get { } //Length: 48
	}

	public bool IsReadOnly
	{
		 get { } //Length: 5
	}

	public object Item
	{
		 get { } //Length: 57
		 set { } //Length: 677
	}

	public ICollection Keys
	{
		 get { } //Length: 113
	}

	private ArrayList objectsArray
	{
		 get { } //Length: 121
	}

	private Hashtable objectsTable
	{
		 get { } //Length: 138
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 3
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 107
	}

	private bool System.Collections.IDictionary.IsFixedSize
	{
		 get { } //Length: 5
	}

	public ICollection Values
	{
		 get { } //Length: 113
	}

	public OrderedDictionary() { }

	public OrderedDictionary(int capacity) { }

	public OrderedDictionary(int capacity, IEqualityComparer comparer) { }

	protected OrderedDictionary(SerializationInfo info, StreamingContext context) { }

	public void Add(object key, object value) { }

	public void Clear() { }

	public bool Contains(object key) { }

	public void CopyTo(Array array, int index) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public object get_Item(object key) { }

	public ICollection get_Keys() { }

	private ArrayList get_objectsArray() { }

	private Hashtable get_objectsTable() { }

	public ICollection get_Values() { }

	public virtual IDictionaryEnumerator GetEnumerator() { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	private int IndexOfKey(object key) { }

	protected virtual void OnDeserialization(object sender) { }

	public void Remove(object key) { }

	public void set_Item(object key, object value) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private bool System.Collections.IDictionary.get_IsFixedSize() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

}
