namespace System.Collections.ObjectModel;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(DictionaryDebugView`2))]
[DefaultMember("Item")]
public class ReadOnlyDictionary`2 : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
{
	private struct DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		private readonly IDictionary<TKey, TValue> _dictionary; //Field offset: 0x0
		private IEnumerator<KeyValuePair<TKey, TValue>> _enumerator; //Field offset: 0x0

		public object Current
		{
			 get { } //Length: 128
		}

		public DictionaryEntry Entry
		{
			 get { } //Length: 414
		}

		public object Key
		{
			 get { } //Length: 187
		}

		public object Value
		{
			 get { } //Length: 188
		}

		public DictionaryEnumerator(IDictionary<TKey, TValue> dictionary) { }

		public object get_Current() { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(CollectionDebugView`1))]
	public sealed class KeyCollection : ICollection<TKey>, IEnumerable<TKey>, IEnumerable, ICollection, IReadOnlyCollection<TKey>
	{
		private readonly ICollection<TKey> _collection; //Field offset: 0x0
		private object _syncRoot; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 177
		}

		private bool System.Collections.Generic.ICollection<TKey>.IsReadOnly
		{
			 get { } //Length: 3
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 3
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 212
		}

		internal KeyCollection(ICollection<TKey> collection) { }

		internal KeyCollection() { }

		public void CopyTo(TKey[] array, int arrayIndex) { }

		public int get_Count() { }

		public IEnumerator<TKey> GetEnumerator() { }

		private void System.Collections.Generic.ICollection<TKey>.Add(TKey item) { }

		private void System.Collections.Generic.ICollection<TKey>.Clear() { }

		private bool System.Collections.Generic.ICollection<TKey>.Contains(TKey item) { }

		private bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly() { }

		private bool System.Collections.Generic.ICollection<TKey>.Remove(TKey item) { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(CollectionDebugView`1))]
	public sealed class ValueCollection : ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection, IReadOnlyCollection<TValue>
	{
		private readonly ICollection<TValue> _collection; //Field offset: 0x0
		private object _syncRoot; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 177
		}

		private bool System.Collections.Generic.ICollection<TValue>.IsReadOnly
		{
			 get { } //Length: 3
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 3
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 212
		}

		internal ValueCollection(ICollection<TValue> collection) { }

		internal ValueCollection() { }

		public void CopyTo(TValue[] array, int arrayIndex) { }

		public int get_Count() { }

		public IEnumerator<TValue> GetEnumerator() { }

		private void System.Collections.Generic.ICollection<TValue>.Add(TValue item) { }

		private void System.Collections.Generic.ICollection<TValue>.Clear() { }

		private bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item) { }

		private bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }

		private bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item) { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private readonly IDictionary<TKey, TValue> m_dictionary; //Field offset: 0x0
	private object _syncRoot; //Field offset: 0x0
	private KeyCollection<TKey, TValue> _keys; //Field offset: 0x0
	private ValueCollection<TKey, TValue> _values; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 73
	}

	public TValue Item
	{
		 get { } //Length: 196
	}

	public KeyCollection<TKey, TValue> Keys
	{
		 get { } //Length: 215
	}

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		 get { } //Length: 3
	}

	private TValue System.Collections.Generic.IDictionary<TKey,TValue>.Item
	{
		 get { } //Length: 196
		 set { } //Length: 73
	}

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		 get { } //Length: 20
	}

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		 get { } //Length: 20
	}

	private IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		 get { } //Length: 20
	}

	private IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		 get { } //Length: 20
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 3
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 212
	}

	private bool System.Collections.IDictionary.IsFixedSize
	{
		 get { } //Length: 3
	}

	private bool System.Collections.IDictionary.IsReadOnly
	{
		 get { } //Length: 3
	}

	private object System.Collections.IDictionary.Item
	{
		 get { } //Length: 487
		 set { } //Length: 73
	}

	private ICollection System.Collections.IDictionary.Keys
	{
		 get { } //Length: 20
	}

	private ICollection System.Collections.IDictionary.Values
	{
		 get { } //Length: 20
	}

	public ValueCollection<TKey, TValue> Values
	{
		 get { } //Length: 215
	}

	public ReadOnlyDictionary`2(IDictionary<TKey, TValue> dictionary) { }

	public bool ContainsKey(TKey key) { }

	public int get_Count() { }

	public TValue get_Item(TKey key) { }

	public KeyCollection<TKey, TValue> get_Keys() { }

	public ValueCollection<TKey, TValue> get_Values() { }

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }

	private static bool IsCompatibleKey(object key) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> item) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Clear() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> item) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> item) { }

	private void System.Collections.Generic.IDictionary<TKey,TValue>.Add(TKey key, TValue value) { }

	private TValue System.Collections.Generic.IDictionary<TKey,TValue>.get_Item(TKey key) { }

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	private bool System.Collections.Generic.IDictionary<TKey,TValue>.Remove(TKey key) { }

	private void System.Collections.Generic.IDictionary<TKey,TValue>.set_Item(TKey key, TValue value) { }

	private IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	private IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private void System.Collections.IDictionary.Add(object key, object value) { }

	private void System.Collections.IDictionary.Clear() { }

	private bool System.Collections.IDictionary.Contains(object key) { }

	private bool System.Collections.IDictionary.get_IsFixedSize() { }

	private bool System.Collections.IDictionary.get_IsReadOnly() { }

	private object System.Collections.IDictionary.get_Item(object key) { }

	private ICollection System.Collections.IDictionary.get_Keys() { }

	private ICollection System.Collections.IDictionary.get_Values() { }

	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	private void System.Collections.IDictionary.Remove(object key) { }

	private void System.Collections.IDictionary.set_Item(object key, object value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetValue(TKey key, out TValue value) { }

}
