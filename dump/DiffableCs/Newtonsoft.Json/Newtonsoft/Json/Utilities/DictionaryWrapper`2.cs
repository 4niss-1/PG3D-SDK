namespace Newtonsoft.Json.Utilities;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal class DictionaryWrapper`2 : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IWrappedDictionary, IDictionary, ICollection
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<TKey, TValue> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DictionaryEntry, KeyValuePair<TKey, TValue>> <>9__29_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal KeyValuePair<TKey, TValue> <GetEnumerator>b__29_0(DictionaryEntry de) { }

	}

	[IsReadOnly]
	[Nullable(0)]
	private struct DictionaryEnumerator`2 : IDictionaryEnumerator, IEnumerator
	{
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
		private readonly IEnumerator<KeyValuePair<TEnumeratorKey, TEnumeratorValue>> _e; //Field offset: 0x0

		public object Current
		{
			 get { } //Length: 564
		}

		public DictionaryEntry Entry
		{
			 get { } //Length: 164
		}

		public object Key
		{
			 get { } //Length: 174
		}

		[Nullable(2)]
		public object Value
		{
			[NullableContext(2)]
			 get { } //Length: 175
		}

		public DictionaryEnumerator`2(IEnumerator<KeyValuePair<TEnumeratorKey, TEnumeratorValue>> e) { }

		public object get_Current() { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		[NullableContext(2)]
		public object get_Value() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	[Nullable(2)]
	private readonly IDictionary _dictionary; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private readonly IDictionary<TKey, TValue> _genericDictionary; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private readonly IReadOnlyDictionary<TKey, TValue> _readOnlyDictionary; //Field offset: 0x0
	[Nullable(2)]
	private object _syncRoot; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 195
	}

	internal IDictionary<TKey, TValue> GenericDictionary
	{
		 get { } //Length: 5
	}

	public bool IsReadOnly
	{
		 get { } //Length: 182
	}

	public TValue Item
	{
		 get { } //Length: 406
		 set { } //Length: 408
	}

	public ICollection<TKey> Keys
	{
		 get { } //Length: 283
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 78
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 107
	}

	private bool System.Collections.IDictionary.IsFixedSize
	{
		 get { } //Length: 103
	}

	[Nullable(2)]
	private object System.Collections.IDictionary.Item
	{
		 get { } //Length: 484
		 set { } //Length: 506
	}

	private ICollection System.Collections.IDictionary.Keys
	{
		 get { } //Length: 245
	}

	private ICollection System.Collections.IDictionary.Values
	{
		 get { } //Length: 248
	}

	public object UnderlyingDictionary
	{
		 get { } //Length: 29
	}

	public ICollection<TValue> Values
	{
		 get { } //Length: 289
	}

	public DictionaryWrapper`2(IDictionary dictionary) { }

	public DictionaryWrapper`2(IDictionary<TKey, TValue> dictionary) { }

	public void Add(TKey key, TValue value) { }

	public void Add(KeyValuePair<TKey, TValue> item) { }

	public void Clear() { }

	public bool Contains(KeyValuePair<TKey, TValue> item) { }

	public bool ContainsKey(TKey key) { }

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	public int get_Count() { }

	internal IDictionary<TKey, TValue> get_GenericDictionary() { }

	public bool get_IsReadOnly() { }

	public TValue get_Item(TKey key) { }

	public ICollection<TKey> get_Keys() { }

	public object get_UnderlyingDictionary() { }

	public ICollection<TValue> get_Values() { }

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }

	public bool Remove(TKey key) { }

	public bool Remove(KeyValuePair<TKey, TValue> item) { }

	public void Remove(object key) { }

	public void set_Item(TKey key, TValue value) { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private void System.Collections.IDictionary.Add(object key, object value) { }

	private bool System.Collections.IDictionary.Contains(object key) { }

	private bool System.Collections.IDictionary.get_IsFixedSize() { }

	private object System.Collections.IDictionary.get_Item(object key) { }

	private ICollection System.Collections.IDictionary.get_Keys() { }

	private ICollection System.Collections.IDictionary.get_Values() { }

	private IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator() { }

	private void System.Collections.IDictionary.set_Item(object key, object value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetValue(TKey key, out TValue value) { }

}
