namespace Sentry.Internal;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal class ThreadsafeCounterDictionary`1 : IReadOnlyDictionary<TKey, int>, IEnumerable<KeyValuePair<TKey, int>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, int>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<TKey> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair<TKey, CounterItem<TKey>>, TKey> <>9__5_0; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair<TKey, CounterItem<TKey>>, int> <>9__5_1; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair<TKey, CounterItem<TKey>>, KeyValuePair<TKey, int>> <>9__6_0; //Field offset: 0x0
		[Nullable(0)]
		public static Func<CounterItem<TKey>, int> <>9__17_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <get_Values>b__17_0(CounterItem<TKey> x) { }

		[NullableContext(0)]
		internal KeyValuePair<TKey, int> <GetEnumerator>b__6_0(KeyValuePair<TKey, CounterItem<TKey>> x) { }

		[NullableContext(0)]
		internal TKey <ReadAllAndReset>b__5_0(KeyValuePair<TKey, CounterItem<TKey>> x) { }

		[NullableContext(0)]
		internal int <ReadAllAndReset>b__5_1(KeyValuePair<TKey, CounterItem<TKey>> x) { }

	}

	[NullableContext(0)]
	private class CounterItem
	{
		private int _value; //Field offset: 0x0

		public int Value
		{
			 get { } //Length: 4
		}

		public CounterItem() { }

		public void Add(int quantity) { }

		public int get_Value() { }

		public int ReadAndReset() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 0})]
	private readonly ConcurrentDictionary<TKey, CounterItem<TKey>> _items; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 45
	}

	public int Item
	{
		 get { } //Length: 97
	}

	public IEnumerable<TKey> Keys
	{
		 get { } //Length: 45
	}

	public IEnumerable<int> Values
	{
		 get { } //Length: 485
	}

	public ThreadsafeCounterDictionary`1() { }

	public void Add(TKey key, int quantity) { }

	public bool ContainsKey(TKey key) { }

	public int get_Count() { }

	public int get_Item(TKey key) { }

	public IEnumerable<TKey> get_Keys() { }

	public IEnumerable<int> get_Values() { }

	public IEnumerator<KeyValuePair<TKey, int>> GetEnumerator() { }

	public IReadOnlyDictionary<TKey, int> ReadAllAndReset() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetValue(TKey key, out int value) { }

}
