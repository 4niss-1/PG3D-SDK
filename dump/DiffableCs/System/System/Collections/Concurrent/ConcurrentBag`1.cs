namespace System.Collections.Concurrent;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(IProducerConsumerCollectionDebugView`1))]
public class ConcurrentBag`1 : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
{
	private sealed class Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		private readonly T[] _array; //Field offset: 0x0
		private T _current; //Field offset: 0x0
		private int _index; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 11
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 149
		}

		public Enumerator(T[] array) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private sealed class WorkStealingQueue
	{
		private const int InitialSize; //Field offset: 0x0
		private const int StartIndex; //Field offset: 0x0
		private int _headIndex; //Field offset: 0x0
		private int _tailIndex; //Field offset: 0x0
		private T[] _array; //Field offset: 0x0
		private int _mask; //Field offset: 0x0
		private int _addTakeCount; //Field offset: 0x0
		private int _stealCount; //Field offset: 0x0
		internal int _currentOp; //Field offset: 0x0
		internal bool _frozen; //Field offset: 0x0
		internal readonly WorkStealingQueue<T> _nextQueue; //Field offset: 0x0
		internal readonly int _ownerThreadId; //Field offset: 0x0

		internal int DangerousCount
		{
			 get { } //Length: 7
		}

		internal WorkStealingQueue(WorkStealingQueue<T> nextQueue) { }

		internal int DangerousCopyTo(T[] array, int arrayIndex) { }

		internal int get_DangerousCount() { }

		internal void LocalPush(T item, ref long emptyToNonEmptyListTransitionCount) { }

		internal bool TryLocalPop(out T result) { }

		internal bool TrySteal(out T result, bool take) { }

	}

	private readonly ThreadLocal<WorkStealingQueue<T>> _locals; //Field offset: 0x0
	private WorkStealingQueue<T> _workStealingQueues; //Field offset: 0x0
	private long _emptyToNonEmptyListTransitionCount; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 224
	}

	private int DangerousCount
	{
		 get { } //Length: 138
	}

	private object GlobalQueuesLock
	{
		 get { } //Length: 5
	}

	private bool System.Collections.ICollection.IsSynchronized
	{
		 get { } //Length: 3
	}

	private object System.Collections.ICollection.SyncRoot
	{
		 get { } //Length: 73
	}

	public ConcurrentBag`1() { }

	public void Add(T item) { }

	private int CopyFromEachQueueToArray(T[] array, int index) { }

	public void CopyTo(T[] array, int index) { }

	private WorkStealingQueue<T> CreateWorkStealingQueueForCurrentThread() { }

	private void FreezeBag(ref bool lockTaken) { }

	public int get_Count() { }

	private int get_DangerousCount() { }

	private object get_GlobalQueuesLock() { }

	private WorkStealingQueue<T> GetCurrentThreadWorkStealingQueue(bool forceCreate) { }

	public IEnumerator<T> GetEnumerator() { }

	private WorkStealingQueue<T> GetUnownedWorkStealingQueue() { }

	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private bool System.Collections.ICollection.get_IsSynchronized() { }

	private object System.Collections.ICollection.get_SyncRoot() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public T[] ToArray() { }

	private bool TrySteal(out T result, bool take) { }

	private bool TryStealFromTo(WorkStealingQueue<T> startInclusive, WorkStealingQueue<T> endExclusive, out T result, bool take) { }

	public bool TryTake(out T result) { }

	private void UnfreezeBag(bool lockTaken) { }

}
