namespace System.Runtime.CompilerServices;

public sealed class ConditionalWeakTable`2 : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	public delegate CreateValueCallback
	{

		public CreateValueCallback(object object, nint method) { }

		public virtual TValue Invoke(TKey key) { }

	}

	private sealed class Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator
	{
		private ConditionalWeakTable<TKey, TValue> _table; //Field offset: 0x0
		private int _currentIndex; //Field offset: 0x0
		private KeyValuePair<TKey, TValue> _current; //Field offset: 0x0

		public KeyValuePair<TKey, TValue> Current
		{
			 get { } //Length: 50
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 74
		}

		public Enumerator(ConditionalWeakTable<TKey, TValue> table) { }

		public void Dispose() { }

		protected override void Finalize() { }

		public KeyValuePair<TKey, TValue> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private Ephemeron[] data; //Field offset: 0x0
	private object _lock; //Field offset: 0x0
	private int size; //Field offset: 0x0

	public ConditionalWeakTable`2() { }

	public void Add(TKey key, TValue value) { }

	protected override void Finalize() { }

	public TValue GetValue(TKey key, CreateValueCallback<TKey, TValue> createValueCallback) { }

	private void RecomputeSize() { }

	private void Rehash() { }

	private void RehashWithoutResize() { }

	public bool Remove(TKey key) { }

	private IEnumerator<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetValue(TKey key, out TValue value) { }

}
