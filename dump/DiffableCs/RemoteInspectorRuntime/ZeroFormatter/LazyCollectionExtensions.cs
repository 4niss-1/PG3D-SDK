namespace ZeroFormatter;

[Extension]
internal static class LazyCollectionExtensions
{
	[DefaultMember("Item")]
	internal class DelegateDictionary`2 : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, ILazyDictionary<TKey, TValue>
	{
		private readonly IDictionary<TKey, TValue> dictionary; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 70
		}

		public bool IsReadOnly
		{
			 get { } //Length: 73
		}

		public TValue Item
		{
			 get { } //Length: 313
			 set { } //Length: 382
		}

		public ICollection<TKey> Keys
		{
			 get { } //Length: 72
		}

		public ICollection<TValue> Values
		{
			 get { } //Length: 72
		}

		public DelegateDictionary`2(IDictionary<TKey, TValue> dictionary) { }

		public void Add(KeyValuePair<TKey, TValue> item) { }

		public void Add(TKey key, TValue value) { }

		public void Clear() { }

		public bool Contains(KeyValuePair<TKey, TValue> item) { }

		public bool ContainsKey(TKey key) { }

		public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

		public int get_Count() { }

		public bool get_IsReadOnly() { }

		public TValue get_Item(TKey key) { }

		public ICollection<TKey> get_Keys() { }

		public ICollection<TValue> get_Values() { }

		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }

		public bool Remove(KeyValuePair<TKey, TValue> item) { }

		public bool Remove(TKey key) { }

		public void set_Item(TKey key, TValue value) { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public bool TryGetValue(TKey key, out TValue value) { }

	}

	[DefaultMember("Item")]
	internal class DelegateLookup`2 : ILookup<TKey, TElement>, IEnumerable<IGrouping<TKey, TElement>>, IEnumerable, ILazyLookup<TKey, TElement>
	{
		private readonly ILookup<TKey, TElement> lookup; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 69
		}

		public IEnumerable<TElement> Item
		{
			 get { } //Length: 356
		}

		public DelegateLookup`2(ILookup<TKey, TElement> lookup) { }

		public bool Contains(TKey key) { }

		public int get_Count() { }

		public IEnumerable<TElement> get_Item(TKey key) { }

		public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}


	[Extension]
	public static ILazyDictionary<TKey, TValue> AsLazyDictionary(IDictionary<TKey, TValue> dict) { }

	[Extension]
	public static ILazyLookup<TKey, TElement> AsLazyLookup(ILookup<TKey, TElement> lookup) { }

}
