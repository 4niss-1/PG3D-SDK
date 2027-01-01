namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(QueueDebugView`1))]
[TypeForwardedFrom("System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
public class Queue`1 : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
{
	public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		private readonly Queue<T> _q; //Field offset: 0x0
		private readonly int _version; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private T _currentElement; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 76
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 162
		}

		internal Enumerator(Queue<T> q) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void ThrowEnumerationNotStartedOrEnded() { }

	}

	private T[] _array; //Field offset: 0x0
	private int _head; //Field offset: 0x0
	private int _tail; //Field offset: 0x0
	private int _size; //Field offset: 0x0
	private int _version; //Field offset: 0x0
	private object _syncRoot; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 4
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 3
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 104
	}

	public Queue`1() { }

	public Queue`1(int capacity) { }

	public Queue`1(IEnumerable<T> collection) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public T Dequeue() { }

	public void Enqueue(T item) { }

	public int get_Count() { }

	public Enumerator<T> GetEnumerator() { }

	private void MoveNext(ref int index) { }

	public T Peek() { }

	private void SetCapacity(int capacity) { }

	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void ThrowForEmptyQueue() { }

	public T[] ToArray() { }

	public bool TryPeek(out T result) { }

}
