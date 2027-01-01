namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IDictionaryDebugView`2))]
[DefaultMember("Item")]
public class SortedList`2 : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
{
	private struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator, IDictionaryEnumerator
	{
		private SortedList<TKey, TValue> _sortedList; //Field offset: 0x0
		private TKey _key; //Field offset: 0x0
		private TValue _value; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private int _getEnumeratorRetType; //Field offset: 0x0

		public KeyValuePair<TKey, TValue> Current
		{
			 get { } //Length: 109
		}

		private DictionaryEntry System.Collections.IDictionaryEnumerator.Entry
		{
			 get { } //Length: 298
		}

		private object System.Collections.IDictionaryEnumerator.Key
		{
			 get { } //Length: 210
		}

		private object System.Collections.IDictionaryEnumerator.Value
		{
			 get { } //Length: 212
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 540
		}

		internal Enumerator(SortedList<TKey, TValue> sortedList, int getEnumeratorRetType) { }

		public void Dispose() { }

		public KeyValuePair<TKey, TValue> get_Current() { }

		public bool MoveNext() { }

		private DictionaryEntry System.Collections.IDictionaryEnumerator.get_Entry() { }

		private object System.Collections.IDictionaryEnumerator.get_Key() { }

		private object System.Collections.IDictionaryEnumerator.get_Value() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryKeyCollectionDebugView`2))]
	[DefaultMember("Item")]
	private sealed class KeyList : IList<TKey>, ICollection<TKey>, IEnumerable<TKey>, IEnumerable, ICollection
	{
		private SortedList<TKey, TValue> _dict; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 26
		}

		public bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public TKey Item
		{
			 get { } //Length: 42
			 set { } //Length: 73
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 3
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 73
		}

		internal KeyList(SortedList<TKey, TValue> dictionary) { }

		public void Add(TKey key) { }

		public void Clear() { }

		public bool Contains(TKey key) { }

		public void CopyTo(TKey[] array, int arrayIndex) { }

		public int get_Count() { }

		public bool get_IsReadOnly() { }

		public TKey get_Item(int index) { }

		public IEnumerator<TKey> GetEnumerator() { }

		public int IndexOf(TKey key) { }

		public void Insert(int index, TKey value) { }

		public bool Remove(TKey key) { }

		public void RemoveAt(int index) { }

		public void set_Item(int index, TKey value) { }

		private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private sealed class SortedListKeyEnumerator : IEnumerator<TKey>, IDisposable, IEnumerator
	{
		private SortedList<TKey, TValue> _sortedList; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private TKey _currentKey; //Field offset: 0x0

		public TKey Current
		{
			 get { } //Length: 4
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 147
		}

		internal SortedListKeyEnumerator(SortedList<TKey, TValue> sortedList) { }

		public void Dispose() { }

		public TKey get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	private sealed class SortedListValueEnumerator : IEnumerator<TValue>, IDisposable, IEnumerator
	{
		private SortedList<TKey, TValue> _sortedList; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private TValue _currentValue; //Field offset: 0x0

		public TValue Current
		{
			 get { } //Length: 11
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 149
		}

		internal SortedListValueEnumerator(SortedList<TKey, TValue> sortedList) { }

		public void Dispose() { }

		public TValue get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryValueCollectionDebugView`2))]
	[DefaultMember("Item")]
	private sealed class ValueList : IList<TValue>, ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection
	{
		private SortedList<TKey, TValue> _dict; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 26
		}

		public bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public TValue Item
		{
			 get { } //Length: 65
			 set { } //Length: 73
		}

		private bool System.Collections.ICollection.IsSynchronized
		{
			 get { } //Length: 3
		}

		private object System.Collections.ICollection.SyncRoot
		{
			 get { } //Length: 73
		}

		internal ValueList(SortedList<TKey, TValue> dictionary) { }

		public void Add(TValue key) { }

		public void Clear() { }

		public bool Contains(TValue value) { }

		public void CopyTo(TValue[] array, int arrayIndex) { }

		public int get_Count() { }

		public bool get_IsReadOnly() { }

		public TValue get_Item(int index) { }

		public IEnumerator<TValue> GetEnumerator() { }

		public int IndexOf(TValue value) { }

		public void Insert(int index, TValue value) { }

		public bool Remove(TValue value) { }

		public void RemoveAt(int index) { }

		public void set_Item(int index, TValue value) { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private TKey[] keys; //Field offset: 0x0
	private TValue[] values; //Field offset: 0x0
	private int _size; //Field offset: 0x0
	private int version; //Field offset: 0x0
	private IComparer<TKey> comparer; //Field offset: 0x0
	private KeyList<TKey, TValue> keyList; //Field offset: 0x0
	private ValueList<TKey, TValue> valueList; //Field offset: 0x0
	private object _syncRoot; //Field offset: 0x0

	public int Capacity
	{
		 set { } //Length: 464
	}

	public IComparer<TKey> Comparer
	{
		 get { } //Length: 5
	}

	public int Count
	{
		 get { } //Length: 4
	}

	public TValue Item
	{
		 get { } //Length: 277
		 set { } //Length: 219
	}

	public IList<TKey> Keys
	{
		 get { } //Length: 23
	}

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		 get { } //Length: 3
	}

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		 get { } //Length: 23
	}

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		 get { } //Length: 23
	}

	private IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		 get { } //Length: 23
	}

	private IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		 get { } //Length: 23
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
		 get { } //Length: 3
	}

	private bool System.Collections.IDictionary.IsReadOnly
	{
		 get { } //Length: 3
	}

	private object System.Collections.IDictionary.Item
	{
		 get { } //Length: 411
		 set { } //Length: 829
	}

	private ICollection System.Collections.IDictionary.Keys
	{
		 get { } //Length: 23
	}

	private ICollection System.Collections.IDictionary.Values
	{
		 get { } //Length: 23
	}

	public IList<TValue> Values
	{
		 get { } //Length: 23
	}

	public SortedList`2() { }

	public SortedList`2(IComparer<TKey> comparer) { }

	public void Add(TKey key, TValue value) { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public bool ContainsValue(TValue value) { }

	private void EnsureCapacity(int min) { }

	public IComparer<TKey> get_Comparer() { }

	public int get_Count() { }

	public TValue get_Item(TKey key) { }

	public IList<TKey> get_Keys() { }

	public IList<TValue> get_Values() { }

	private TValue GetByIndex(int index) { }

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }

	private TKey GetKey(int index) { }

	private KeyList<TKey, TValue> GetKeyListHelper() { }

	private ValueList<TKey, TValue> GetValueListHelper() { }

	public int IndexOfKey(TKey key) { }

	public int IndexOfValue(TValue value) { }

	private void Insert(int index, TKey key, TValue value) { }

	private static bool IsCompatibleKey(object key) { }

	public bool Remove(TKey key) { }

	public void RemoveAt(int index) { }

	public void set_Capacity(int value) { }

	public void set_Item(TKey key, TValue value) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair) { }

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	private IEnumerator<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Keys() { }

	private IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.get_Values() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private void System.Collections.IDictionary.Add(object key, object value) { }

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
