namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IDictionaryDebugView`2))]
[DefaultMember("Item")]
public class SortedDictionary`2 : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public bool found; //Field offset: 0x0
		public TValue value; //Field offset: 0x0

		public <>c__DisplayClass34_0() { }

		internal bool <ContainsValue>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_1
	{
		public EqualityComparer<TValue> valueComparer; //Field offset: 0x0
		public <>c__DisplayClass34_0<TKey, TValue> CS$<>8__locals1; //Field offset: 0x0

		public <>c__DisplayClass34_1() { }

		internal bool <ContainsValue>b__1(Node<KeyValuePair<TKey, TValue>> node) { }

	}

	public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator, IDictionaryEnumerator
	{
		private Enumerator<KeyValuePair<TKey, TValue>> _treeEnum; //Field offset: 0x0
		private int _getEnumeratorRetType; //Field offset: 0x0

		public KeyValuePair<TKey, TValue> Current
		{
			 get { } //Length: 132
		}

		internal bool NotStartedOrEnded
		{
			 get { } //Length: 132
		}

		private DictionaryEntry System.Collections.IDictionaryEnumerator.Entry
		{
			 get { } //Length: 399
		}

		private object System.Collections.IDictionaryEnumerator.Key
		{
			 get { } //Length: 241
		}

		private object System.Collections.IDictionaryEnumerator.Value
		{
			 get { } //Length: 247
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 705
		}

		internal Enumerator(SortedDictionary<TKey, TValue> dictionary, int getEnumeratorRetType) { }

		public void Dispose() { }

		public KeyValuePair<TKey, TValue> get_Current() { }

		internal bool get_NotStartedOrEnded() { }

		public bool MoveNext() { }

		internal void Reset() { }

		private DictionaryEntry System.Collections.IDictionaryEnumerator.get_Entry() { }

		private object System.Collections.IDictionaryEnumerator.get_Key() { }

		private object System.Collections.IDictionaryEnumerator.get_Value() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryKeyCollectionDebugView`2))]
	public sealed class KeyCollection : ICollection<TKey>, IEnumerable<TKey>, IEnumerable, ICollection, IReadOnlyCollection<TKey>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public TKey[] array; //Field offset: 0x0
			public int index; //Field offset: 0x0

			public <>c__DisplayClass5_0() { }

			internal bool <CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public int index; //Field offset: 0x0
			public object[] objects; //Field offset: 0x0

			public <>c__DisplayClass6_0() { }

			internal bool <System.Collections.ICollection.CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		public struct Enumerator : IEnumerator<TKey>, IDisposable, IEnumerator
		{
			private Enumerator<TKey, TValue> _dictEnum; //Field offset: 0x0

			public TKey Current
			{
				 get { } //Length: 90
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 284
			}

			internal Enumerator(SortedDictionary<TKey, TValue> dictionary) { }

			public void Dispose() { }

			public TKey get_Current() { }

			public bool MoveNext() { }

			private object System.Collections.IEnumerator.get_Current() { }

			private void System.Collections.IEnumerator.Reset() { }

		}

		private SortedDictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 45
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
			 get { } //Length: 73
		}

		public KeyCollection(SortedDictionary<TKey, TValue> dictionary) { }

		public void CopyTo(TKey[] array, int index) { }

		public int get_Count() { }

		private void System.Collections.Generic.ICollection<TKey>.Add(TKey item) { }

		private void System.Collections.Generic.ICollection<TKey>.Clear() { }

		private bool System.Collections.Generic.ICollection<TKey>.Contains(TKey item) { }

		private bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly() { }

		private bool System.Collections.Generic.ICollection<TKey>.Remove(TKey item) { }

		private IEnumerator<TKey> System.Collections.Generic.IEnumerable<TKey>.GetEnumerator() { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	internal sealed class KeyValuePairComparer
	{
		internal IComparer<TKey> keyComparer; //Field offset: 0x0

		public KeyValuePairComparer(IComparer<TKey> keyComparer) { }

		public override int Compare(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y) { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(DictionaryValueCollectionDebugView`2))]
	public sealed class ValueCollection : ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection, IReadOnlyCollection<TValue>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public TValue[] array; //Field offset: 0x0
			public int index; //Field offset: 0x0

			public <>c__DisplayClass5_0() { }

			internal bool <CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public int index; //Field offset: 0x0
			public object[] objects; //Field offset: 0x0

			public <>c__DisplayClass6_0() { }

			internal bool <System.Collections.ICollection.CopyTo>b__0(Node<KeyValuePair<TKey, TValue>> node) { }

		}

		public struct Enumerator : IEnumerator<TValue>, IDisposable, IEnumerator
		{
			private Enumerator<TKey, TValue> _dictEnum; //Field offset: 0x0

			public TValue Current
			{
				 get { } //Length: 94
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 290
			}

			internal Enumerator(SortedDictionary<TKey, TValue> dictionary) { }

			public void Dispose() { }

			public TValue get_Current() { }

			public bool MoveNext() { }

			private object System.Collections.IEnumerator.get_Current() { }

			private void System.Collections.IEnumerator.Reset() { }

		}

		private SortedDictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 45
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
			 get { } //Length: 73
		}

		public ValueCollection(SortedDictionary<TKey, TValue> dictionary) { }

		public void CopyTo(TValue[] array, int index) { }

		public int get_Count() { }

		private void System.Collections.Generic.ICollection<TValue>.Add(TValue item) { }

		private void System.Collections.Generic.ICollection<TValue>.Clear() { }

		private bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item) { }

		private bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }

		private bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item) { }

		private IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

		private void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private bool System.Collections.ICollection.get_IsSynchronized() { }

		private object System.Collections.ICollection.get_SyncRoot() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private KeyCollection<TKey, TValue> _keys; //Field offset: 0x0
	private ValueCollection<TKey, TValue> _values; //Field offset: 0x0
	private TreeSet<KeyValuePair<TKey, TValue>> _set; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 52
	}

	public TValue Item
	{
		 get { } //Length: 247
		 set { } //Length: 296
	}

	public KeyCollection<TKey, TValue> Keys
	{
		 get { } //Length: 154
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
		 get { } //Length: 73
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
		 get { } //Length: 422
		 set { } //Length: 913
	}

	private ICollection System.Collections.IDictionary.Keys
	{
		 get { } //Length: 23
	}

	private ICollection System.Collections.IDictionary.Values
	{
		 get { } //Length: 23
	}

	public ValueCollection<TKey, TValue> Values
	{
		 get { } //Length: 154
	}

	public SortedDictionary`2() { }

	public SortedDictionary`2(IDictionary<TKey, TValue> dictionary, IComparer<TKey> comparer) { }

	public SortedDictionary`2(IComparer<TKey> comparer) { }

	public void Add(TKey key, TValue value) { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public bool ContainsValue(TValue value) { }

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int index) { }

	public int get_Count() { }

	public TValue get_Item(TKey key) { }

	public KeyCollection<TKey, TValue> get_Keys() { }

	public ValueCollection<TKey, TValue> get_Values() { }

	public Enumerator<TKey, TValue> GetEnumerator() { }

	private static bool IsCompatibleKey(object key) { }

	public bool Remove(TKey key) { }

	public void set_Item(TKey key, TValue value) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair) { }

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
