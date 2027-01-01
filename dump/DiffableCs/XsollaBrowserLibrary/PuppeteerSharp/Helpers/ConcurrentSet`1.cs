namespace PuppeteerSharp.Helpers;

[DebuggerDisplay("Count = {Count}")]
internal sealed class ConcurrentSet`1 : ICollection<T>, IEnumerable<T>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumeratorImpl>d__21 : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private T <>2__current; //Field offset: 0x0
		public ConcurrentSet<T> <>4__this; //Field offset: 0x0
		private IEnumerator<KeyValuePair<T, byte>> <>7__wrap1; //Field offset: 0x0

		private T System.Collections.Generic.IEnumerator<T>.Current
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
		public <GetEnumeratorImpl>d__21(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public struct KeyEnumerator
	{
		private readonly IEnumerator<KeyValuePair<T, byte>> _kvpEnumerator; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 240
		}

		internal KeyEnumerator(IEnumerable<KeyValuePair<T, byte>> data) { }

		public T get_Current() { }

		public bool MoveNext() { }

	}

	private readonly ConcurrentDictionary<T, byte> _dictionary; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 42
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public ConcurrentSet`1() { }

	public bool Add(T value) { }

	public void Clear() { }

	public bool Contains(T value) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public KeyEnumerator<T> GetEnumerator() { }

	[IteratorStateMachine(typeof(<GetEnumeratorImpl>d__21))]
	private IEnumerator<T> GetEnumeratorImpl() { }

	public bool Remove(T value) { }

	private void System.Collections.Generic.ICollection<T>.Add(T item) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
