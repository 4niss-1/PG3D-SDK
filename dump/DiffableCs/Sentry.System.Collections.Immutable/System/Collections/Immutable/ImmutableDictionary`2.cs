namespace System.Collections.Immutable;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ImmutableDictionaryDebuggerProxy`2))]
[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class ImmutableDictionary`2 : IImmutableDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IImmutableDictionaryInternal<TKey, TValue>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TKey, TValue> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__107_0(KeyValuePair<int, HashBucket<TKey, TValue>> kv) { }

	}

	[CompilerGenerated]
	private sealed class <get_Keys>d__25 : IEnumerable<TKey>, IEnumerable, IEnumerator<TKey>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TKey <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public ImmutableDictionary<TKey, TValue> <>4__this; //Field offset: 0x0
		private Enumerator<HashBucket<TKey, TValue>> <>7__wrap1; //Field offset: 0x0
		private Enumerator<TKey, TValue> <>7__wrap2; //Field offset: 0x0

		private TKey System.Collections.Generic.IEnumerator<TKey>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public <get_Keys>d__25(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TKey> System.Collections.Generic.IEnumerable<TKey>.GetEnumerator() { }

		[DebuggerHidden]
		private TKey System.Collections.Generic.IEnumerator<TKey>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <get_Values>d__27 : IEnumerable<TValue>, IEnumerable, IEnumerator<TValue>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TValue <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		public ImmutableDictionary<TKey, TValue> <>4__this; //Field offset: 0x0
		private Enumerator<HashBucket<TKey, TValue>> <>7__wrap1; //Field offset: 0x0
		private Enumerator<TKey, TValue> <>7__wrap2; //Field offset: 0x0

		private TValue System.Collections.Generic.IEnumerator<TValue>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public <get_Values>d__27(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

		[DebuggerHidden]
		private TValue System.Collections.Generic.IEnumerator<TValue>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ImmutableDictionaryBuilderDebuggerProxy`2))]
	[DefaultMember("Item")]
	[Nullable(0)]
	public sealed class Builder
	{
		private int _version; //Field offset: 0x0

		internal int Version
		{
			 get { } //Length: 4
		}

		internal int get_Version() { }

	}

	[Nullable(0)]
	internal sealed class Comparers : IEqualityComparer<HashBucket<TKey, TValue>>, IEqualityComparer<KeyValuePair<TKey, TValue>>
	{
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 0})]
		internal static readonly Comparers<TKey, TValue> Default; //Field offset: 0x0
		private readonly IEqualityComparer<TKey> _keyComparer; //Field offset: 0x0
		private readonly IEqualityComparer<TValue> _valueComparer; //Field offset: 0x0

		internal IEqualityComparer<TKey> KeyComparer
		{
			 get { } //Length: 5
		}

		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
		internal IEqualityComparer<KeyValuePair<TKey, TValue>> KeyOnlyComparer
		{
			 get { } //Length: 4
		}

		internal IEqualityComparer<TValue> ValueComparer
		{
			 get { } //Length: 5
		}

		private static Comparers() { }

		internal Comparers(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

		[NullableContext(0)]
		public bool Equals(HashBucket<TKey, TValue> x, HashBucket<TKey, TValue> y) { }

		internal static Comparers<TKey, TValue> Get(IEqualityComparer<TKey> keyComparer, IEqualityComparer<TValue> valueComparer) { }

		internal IEqualityComparer<TKey> get_KeyComparer() { }

		internal IEqualityComparer<KeyValuePair<TKey, TValue>> get_KeyOnlyComparer() { }

		internal IEqualityComparer<TValue> get_ValueComparer() { }

		[NullableContext(0)]
		public int GetHashCode(HashBucket<TKey, TValue> obj) { }

		private bool System.Collections.Generic.IEqualityComparer<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Equals(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y) { }

		private int System.Collections.Generic.IEqualityComparer<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetHashCode(KeyValuePair<TKey, TValue> obj) { }

	}

	[NullableContext(0)]
	public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
	{
		private readonly Builder<TKey, TValue> _builder; //Field offset: 0x0
		private Enumerator<HashBucket<TKey, TValue>> _mapEnumerator; //Field offset: 0x0
		private Enumerator<TKey, TValue> _bucketEnumerator; //Field offset: 0x0
		private int _enumeratingBuilderVersion; //Field offset: 0x0

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public KeyValuePair<TKey, TValue> Current
		{
			 get { } //Length: 202
		}

		[Nullable(1)]
		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 122
		}

		internal Enumerator(SortedInt32KeyNode<HashBucket<TKey, TValue>> root, Builder<TKey, TValue> builder = null) { }

		public void Dispose() { }

		public KeyValuePair<TKey, TValue> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void ThrowIfChanged() { }

	}

	[IsReadOnly]
	[NullableContext(0)]
	internal struct HashBucket : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		internal struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
		{
			private enum Position
			{
				BeforeFirst = 0,
				First = 1,
				Additional = 2,
				End = 3,
			}

			private readonly HashBucket<TKey, TValue> _bucket; //Field offset: 0x0
			private Position<TKey, TValue> _currentPosition; //Field offset: 0x0
			private Enumerator<KeyValuePair<TKey, TValue>> _additionalEnumerator; //Field offset: 0x0

			[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
			public KeyValuePair<TKey, TValue> Current
			{
				 get { } //Length: 255
			}

			[Nullable(1)]
			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 122
			}

			internal Enumerator(HashBucket<TKey, TValue> bucket) { }

			public void Dispose() { }

			public KeyValuePair<TKey, TValue> get_Current() { }

			public bool MoveNext() { }

			public void Reset() { }

			private object System.Collections.IEnumerator.get_Current() { }

		}

		private readonly KeyValuePair<TKey, TValue> _firstValue; //Field offset: 0x0
		private readonly Node<KeyValuePair<TKey, TValue>> _additionalElements; //Field offset: 0x0

		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
		internal Node<KeyValuePair<TKey, TValue>> AdditionalElements
		{
			 get { } //Length: 5
		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		internal KeyValuePair<TKey, TValue> FirstValue
		{
			 get { } //Length: 118
		}

		internal bool IsEmpty
		{
			 get { } //Length: 9
		}

		[NullableContext(2)]
		public override bool Equals(object obj) { }

		internal void Freeze() { }

		internal Node<KeyValuePair<TKey, TValue>> get_AdditionalElements() { }

		internal KeyValuePair<TKey, TValue> get_FirstValue() { }

		internal bool get_IsEmpty() { }

		public Enumerator<TKey, TValue> GetEnumerator() { }

		public override int GetHashCode() { }

		private IEnumerator<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[NullableContext(1)]
		internal bool TryGetValue(TKey key, Comparers<TKey, TValue> comparers, out TValue value) { }

	}

	[IsReadOnly]
	private struct MutationInput
	{
		private readonly SortedInt32KeyNode<HashBucket<TKey, TValue>> _root; //Field offset: 0x0
		private readonly Comparers<TKey, TValue> _comparers; //Field offset: 0x0

		internal Comparers<TKey, TValue> Comparers
		{
			 get { } //Length: 5
		}

		internal IEqualityComparer<TKey> KeyComparer
		{
			 get { } //Length: 48
		}

		internal SortedInt32KeyNode<HashBucket<TKey, TValue>> Root
		{
			 get { } //Length: 4
		}

		internal IEqualityComparer<TValue> ValueComparer
		{
			 get { } //Length: 48
		}

		internal MutationInput(ImmutableDictionary<TKey, TValue> map) { }

		internal Comparers<TKey, TValue> get_Comparers() { }

		internal IEqualityComparer<TKey> get_KeyComparer() { }

		internal SortedInt32KeyNode<HashBucket<TKey, TValue>> get_Root() { }

		internal IEqualityComparer<TValue> get_ValueComparer() { }

	}

	public static readonly ImmutableDictionary<TKey, TValue> Empty; //Field offset: 0x0
	private static readonly Action<KeyValuePair<int, HashBucket<TKey, TValue>>> s_FreezeBucketAction; //Field offset: 0x0
	private readonly int _count; //Field offset: 0x0
	private readonly SortedInt32KeyNode<HashBucket<TKey, TValue>> _root; //Field offset: 0x0
	private readonly Comparers<TKey, TValue> _comparers; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 4
	}

	public bool IsEmpty
	{
		 get { } //Length: 8
	}

	public TValue Item
	{
		 get { } //Length: 480
	}

	public IEnumerable<TKey> Keys
	{
		[IteratorStateMachine(typeof(<get_Keys>d__25))]
		 get { } //Length: 143
	}

	[Nullable(0)]
	private MutationInput<TKey, TValue> Origin
	{
		 get { } //Length: 47
	}

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		 get { } //Length: 3
	}

	private TValue System.Collections.Generic.IDictionary<TKey,TValue>.Item
	{
		 get { } //Length: 23
		 set { } //Length: 57
	}

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.Keys
	{
		 get { } //Length: 115
	}

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.Values
	{
		 get { } //Length: 115
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 3
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 4
	}

	private bool System.Collections.IDictionary.IsFixedSize
	{
		 get { } //Length: 3
	}

	private bool System.Collections.IDictionary.IsReadOnly
	{
		 get { } //Length: 3
	}

	[Nullable(2)]
	private object System.Collections.IDictionary.Item
	{
		 get { } //Length: 141
		 set { } //Length: 57
	}

	private ICollection System.Collections.IDictionary.Keys
	{
		 get { } //Length: 115
	}

	private ICollection System.Collections.IDictionary.Values
	{
		 get { } //Length: 115
	}

	public IEqualityComparer<TValue> ValueComparer
	{
		 get { } //Length: 27
	}

	public IEnumerable<TValue> Values
	{
		[IteratorStateMachine(typeof(<get_Values>d__27))]
		 get { } //Length: 143
	}

	private static ImmutableDictionary`2() { }

	private ImmutableDictionary`2(Comparers<TKey, TValue> comparers = null) { }

	private static bool Contains(KeyValuePair<TKey, TValue> keyValuePair, MutationInput<TKey, TValue> origin) { }

	public bool Contains(KeyValuePair<TKey, TValue> pair) { }

	private static bool ContainsKey(TKey key, MutationInput<TKey, TValue> origin) { }

	public bool ContainsKey(TKey key) { }

	public bool ContainsValue(TValue value) { }

	public int get_Count() { }

	public bool get_IsEmpty() { }

	public TValue get_Item(TKey key) { }

	[IteratorStateMachine(typeof(<get_Keys>d__25))]
	public IEnumerable<TKey> get_Keys() { }

	private MutationInput<TKey, TValue> get_Origin() { }

	public IEqualityComparer<TValue> get_ValueComparer() { }

	[IteratorStateMachine(typeof(<get_Values>d__27))]
	public IEnumerable<TValue> get_Values() { }

	[NullableContext(0)]
	public Enumerator<TKey, TValue> GetEnumerator() { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> item) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Clear() { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> item) { }

	private void System.Collections.Generic.IDictionary<TKey,TValue>.Add(TKey key, TValue value) { }

	private TValue System.Collections.Generic.IDictionary<TKey,TValue>.get_Item(TKey key) { }

	private ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys() { }

	private ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values() { }

	private bool System.Collections.Generic.IDictionary<TKey,TValue>.Remove(TKey key) { }

	private void System.Collections.Generic.IDictionary<TKey,TValue>.set_Item(TKey key, TValue value) { }

	private IEnumerator<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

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

	private static bool TryGetValue(TKey key, MutationInput<TKey, TValue> origin, out TValue value) { }

}
