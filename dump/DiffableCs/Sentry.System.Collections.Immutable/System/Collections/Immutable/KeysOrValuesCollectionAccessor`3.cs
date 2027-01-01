namespace System.Collections.Immutable;

[Nullable(0)]
[NullableContext(1)]
internal abstract class KeysOrValuesCollectionAccessor`3 : ICollection<T>, IEnumerable<T>, IEnumerable, ICollection
{
	private readonly IImmutableDictionary<TKey, TValue> _dictionary; //Field offset: 0x0
	private readonly IEnumerable<T> _keysOrValues; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 70
	}

	protected IImmutableDictionary<TKey, TValue> Dictionary
	{
		 get { } //Length: 5
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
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

	protected KeysOrValuesCollectionAccessor`3(IImmutableDictionary<TKey, TValue> dictionary, IEnumerable<T> keysOrValues) { }

	public void Add(T item) { }

	public void Clear() { }

	public abstract bool Contains(T item) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public int get_Count() { }

	protected IImmutableDictionary<TKey, TValue> get_Dictionary() { }

	public bool get_IsReadOnly() { }

	public IEnumerator<T> GetEnumerator() { }

	public bool Remove(T item) { }

	private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
